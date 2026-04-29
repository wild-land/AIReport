import React, { useState, useEffect } from 'react';
import {
    getDataSources,
    createDataSource,
    updateDataSource,
    deleteDataSource,
    testConnection,
    fetchTables,
    saveSelectedTables,
    getSelectedTables,
    getTableColumns,
    updateColumnDescription
} from '../api';
import './DataSourceList.css';
import Button from './common/Button';
import Input from './common/Input';
import Modal from './common/Modal';
import Card from './common/Card';
import Icon from './common/Icon';

// 数据库类型常量
const DB_TYPES = {
    SQLSERVER: 1,
    MYSQL: 2
};

// 默认端口
const DEFAULT_PORTS = {
    [DB_TYPES.SQLSERVER]: 1433,
    [DB_TYPES.MYSQL]: 3306
};

export default function DataSourceList() {
    const [dataSources, setDataSources] = useState([]);
    const [loading, setLoading] = useState(true);
    const [showForm, setShowForm] = useState(false);
    const [editingId, setEditingId] = useState(null);
    const [showTableSelector, setShowTableSelector] = useState(false);
    const [selectedDataSourceId, setSelectedDataSourceId] = useState(null);
    const [showColumnEditor, setShowColumnEditor] = useState(false);
    const [selectedTableId, setSelectedTableId] = useState(null);
    const [selectedTableName, setSelectedTableName] = useState('');

    // 表单数据
    const [formData, setFormData] = useState({
        name: '',
        dbType: DB_TYPES.MYSQL,
        host: '',
        port: DEFAULT_PORTS[DB_TYPES.MYSQL],
        databaseName: '',
        username: '',
        password: ''
    });

    // 测试连接状态
    const [testResult, setTestResult] = useState(null);
    const [testing, setTesting] = useState(false);
    const [saving, setSaving] = useState(false);

    // 表选择器数据
    const [tables, setTables] = useState([]);
    const [selectedTables, setSelectedTables] = useState(new Set());
    const [loadingTables, setLoadingTables] = useState(false);
    const [savingTables, setSavingTables] = useState(false);

    // 字段编辑器数据
    const [columns, setColumns] = useState([]);
    const [loadingColumns, setLoadingColumns] = useState(false);

    // 加载数据源列表
    useEffect(() => {
        loadDataSources();
    }, []);

    const loadDataSources = async () => {
        try {
            setLoading(true);
            const data = await getDataSources();
            setDataSources(data);
        } catch (error) {
            console.error('加载数据源失败:', error);
        } finally {
            setLoading(false);
        }
    };

    // 打开新增表单
    const handleAdd = () => {
        setFormData({
            name: '',
            dbType: DB_TYPES.MYSQL,
            host: '',
            port: DEFAULT_PORTS[DB_TYPES.MYSQL],
            databaseName: '',
            username: '',
            password: ''
        });
        setEditingId(null);
        setTestResult(null);
        setShowForm(true);
    };

    // 打开编辑表单
    const handleEdit = (ds) => {
        setFormData({
            name: ds.name,
            dbType: ds.dbType,
            host: ds.host,
            port: ds.port,
            databaseName: ds.databaseName,
            username: ds.username,
            password: '' // 密码不回显
        });
        setEditingId(ds.id);
        setTestResult(null);
        setShowForm(true);
    };

    // 删除数据源
    const handleDelete = async (id) => {
        if (!window.confirm('确定要删除此数据源吗？相关的表和字段信息也会被删除。')) {
            return;
        }
        try {
            await deleteDataSource(id);
            loadDataSources();
        } catch (error) {
            alert(error.message);
        }
    };

    // 数据库类型变更
    const handleDbTypeChange = (e) => {
        const dbType = parseInt(e.target.value);
        setFormData({
            ...formData,
            dbType,
            port: DEFAULT_PORTS[dbType]
        });
    };

    // 测试连接
    const handleTestConnection = async () => {
        setTesting(true);
        setTestResult(null);
        try {
            const result = await testConnection(formData);
            setTestResult(result);
        } catch (error) {
            setTestResult({ success: false, message: error.message });
        } finally {
            setTesting(false);
        }
    };

    // 保存数据源
    const handleSave = async () => {
        if (!formData.name || !formData.host || !formData.databaseName || !formData.username) {
            alert('请填写完整信息');
            return;
        }

        setSaving(true);
        try {
            if (editingId) {
                await updateDataSource(editingId, formData);
            } else {
                if (!formData.password) {
                    alert('请填写密码');
                    setSaving(false);
                    return;
                }
                await createDataSource(formData);
            }
            setShowForm(false);
            loadDataSources();
        } catch (error) {
            alert(error.message);
        } finally {
            setSaving(false);
        }
    };

    // 打开表选择器
    const handleSyncTables = async (id) => {
        setSelectedDataSourceId(id);
        setLoadingTables(true);
        setShowTableSelector(true);

        try {
            // 同时获取远程表和已选表
            const [remoteTables, selectedTablesList] = await Promise.all([
                fetchTables(id),
                getSelectedTables(id)
            ]);

            setTables(remoteTables);
            setSelectedTables(new Set(selectedTablesList.map(t => t.tableName)));
        } catch (error) {
            alert(error.message);
            setShowTableSelector(false);
        } finally {
            setLoadingTables(false);
        }
    };

    // 切换表选择
    const toggleTableSelection = (tableName) => {
        const newSet = new Set(selectedTables);
        if (newSet.has(tableName)) {
            newSet.delete(tableName);
        } else {
            newSet.add(tableName);
        }
        setSelectedTables(newSet);
    };

    // 保存选中的表
    const handleSaveTables = async () => {
        setSavingTables(true);
        try {
            await saveSelectedTables(selectedDataSourceId, Array.from(selectedTables));
            setShowTableSelector(false);
            alert('表结构同步成功！');
        } catch (error) {
            alert(error.message);
        } finally {
            setSavingTables(false);
        }
    };

    // ----------------------------
    // 查看器相关逻辑 (Viewer)
    // ----------------------------
    const [showViewer, setShowViewer] = useState(false);
    const [viewerTables, setViewerTables] = useState([]);
    const [activeTableId, setActiveTableId] = useState(null);
    const [activeTable, setActiveTable] = useState(null);

    // 打开查看器
    const handleViewSelectedTables = async (id) => {
        setSelectedDataSourceId(id);
        setShowViewer(true);
        setViewerTables([]);
        setActiveTableId(null);
        setActiveTable(null);

        try {
            const tables = await getSelectedTables(id);
            setViewerTables(tables);
            if (tables.length > 0) {
                // 默认选中第一个
                handleSelectViewerTable(tables[0]);
            }
        } catch (error) {
            alert(error.message);
        }
    };

    // 选中某个表查看详情
    const handleSelectViewerTable = async (table) => {
        setActiveTableId(table.id);
        setActiveTable(table);
        setLoadingColumns(true);
        try {
            const cols = await getTableColumns(table.id);
            setColumns(cols);
        } catch (error) {
            console.error(error);
        } finally {
            setLoadingColumns(false);
        }
    };

    // 更新字段描述
    const handleUpdateColumn = async (columnId, description) => {
        try {
            await updateColumnDescription(columnId, description);
        } catch (error) {
            alert(error.message);
        }
    };

    return (
        <div className="datasource-page">
            <div className="datasource-header">
                <h2>数据源管理</h2>
                <Button variant="primary" onClick={handleAdd}>
                    <Icon>
                        <path d="M12 5v14M5 12h14" />
                    </Icon>
                    添加数据源
                </Button>
            </div>

            {/* 数据源列表 Grid */}
            {loading ? (
                <div className="empty-state">
                    <div className="loading-spinner"></div>
                    <p>加载中...</p>
                </div>
            ) : dataSources.length === 0 ? (
                <div className="empty-state">
                    <div className="empty-icon">🗄️</div>
                    <p>暂无数据源，点击上方按钮添加</p>
                </div>
            ) : (
                <div className="datasource-grid">
                    {dataSources.map(ds => (
                        <Card
                            key={ds.id}
                            className="datasource-card"
                            title={(
                                <div className="card-title-content">
                                    <div className={`db-icon ${ds.dbType === 1 ? 'sqlserver' : 'mysql'}`}>
                                        {ds.dbType === 1 ? '📊' : '🐬'}
                                    </div>
                                    <div className="title-text">
                                        <h3>{ds.name}</h3>
                                        <span className="db-type-badge">{ds.dbTypeName}</span>
                                    </div>
                                </div>
                            )}
                            extra={(
                                <>
                                    <span className={`status-badge ${ds.isActive ? 'active' : 'inactive'}`}>
                                        {ds.isActive ? '已启用' : '已禁用'}
                                    </span>
                                </>
                            )}
                        >
                            <div className="card-info">
                                <div className="info-row">
                                    <span className="icon">🖥️</span>
                                    <span>{ds.host}:{ds.port}</span>
                                </div>
                                <div className="info-row">
                                    <span className="icon">💾</span>
                                    <span>{ds.databaseName}</span>
                                </div>
                                <div className="info-row">
                                    <span className="icon">👤</span>
                                    <span>{ds.username}</span>
                                </div>
                            </div>

                            <div className="card-actions-row">
                                <Button size="sm" onClick={() => handleEdit(ds)} title="编辑">
                                    <Icon>
                                        <path d="M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7"></path>
                                        <path d="M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z"></path>
                                    </Icon>
                                </Button>
                                <Button size="sm" variant="primary" onClick={() => handleSyncTables(ds.id)} title="同步表结构">
                                    <Icon>
                                        <path d="M23 4v6h-6"></path>
                                        <path d="M1 20v-6h6"></path>
                                        <path d="M3.51 9a9 9 0 0 1 14.85-3.36L23 10M1 14l4.64 4.36A9 9 0 0 0 20.49 15"></path>
                                    </Icon>
                                </Button>
                                <Button size="sm" onClick={() => handleViewSelectedTables(ds.id)} title="管理模型">
                                    <Icon>
                                        <rect x="3" y="3" width="18" height="18" rx="2" ry="2"></rect>
                                        <line x1="3" y1="9" x2="21" y2="9"></line>
                                        <line x1="9" y1="21" x2="9" y2="9"></line>
                                    </Icon>
                                </Button>
                                <Button size="sm" variant="danger" onClick={() => handleDelete(ds.id)} title="删除">
                                    <Icon>
                                        <polyline points="3 6 5 6 21 6"></polyline>
                                        <path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"></path>
                                        <line x1="10" y1="11" x2="10" y2="17"></line>
                                        <line x1="14" y1="11" x2="14" y2="17"></line>
                                    </Icon>
                                </Button>
                            </div>
                        </Card>
                    ))}
                </div>
            )}

            {/* 编辑/新增 数据源 Modal */}
            <Modal
                isOpen={showForm}
                onClose={() => setShowForm(false)}
                title={editingId ? '编辑数据源' : '添加数据源'}
                footer={(
                    <>
                        <Button onClick={handleTestConnection} disabled={testing}>
                            {testing ? '测试中...' : '测试连接'}
                        </Button>
                        <Button onClick={() => setShowForm(false)}>取消</Button>
                        <Button variant="primary" onClick={handleSave} disabled={saving} loading={saving}>
                            保存
                        </Button>
                    </>
                )}
            >
                <div className="form-group">
                    <Input
                        label="数据源名称"
                        value={formData.name}
                        onChange={e => setFormData({ ...formData, name: e.target.value })}
                        placeholder="例如：生产数据库"
                    />
                </div>

                <div className="form-group">
                    <label className="input-label">数据库类型</label>
                    <select
                        className="input-field"
                        value={formData.dbType}
                        onChange={handleDbTypeChange}
                    >
                        <option value={DB_TYPES.MYSQL}>MySQL</option>
                        <option value={DB_TYPES.SQLSERVER}>SqlServer</option>
                    </select>
                </div>

                <div className="form-row">
                    <Input
                        className="flex-1"
                        label="服务器地址"
                        value={formData.host}
                        onChange={e => setFormData({ ...formData, host: e.target.value })}
                        placeholder="例如：192.168.1.100"
                    />
                    <Input
                        className="flex-1"
                        label="端口"
                        type="number"
                        value={formData.port}
                        onChange={e => setFormData({ ...formData, port: parseInt(e.target.value) || 0 })}
                    />
                </div>

                <div className="form-group">
                    <Input
                        label="数据库名"
                        value={formData.databaseName}
                        onChange={e => setFormData({ ...formData, databaseName: e.target.value })}
                        placeholder="例如：my_database"
                    />
                </div>

                <div className="form-row">
                    <Input
                        className="flex-1"
                        label="用户名"
                        value={formData.username}
                        onChange={e => setFormData({ ...formData, username: e.target.value })}
                        placeholder="数据库用户名"
                    />
                    <Input
                        className="flex-1"
                        label={`密码 ${editingId ? '(留空则不修改)' : ''}`}
                        type="password"
                        value={formData.password}
                        onChange={e => setFormData({ ...formData, password: e.target.value })}
                        placeholder="数据库密码"
                    />
                </div>

                {testResult && (
                    <div className={`test-result ${testResult.success ? 'success' : 'error'}`}>
                        {testResult.success ? '✅' : '❌'} {testResult.message}
                    </div>
                )}
            </Modal>

            {/* 同步表选择器 Modal */}
            <Modal
                isOpen={showTableSelector}
                onClose={() => setShowTableSelector(false)}
                title="选择要同步的表"
                width={800}
                footer={(
                    <>
                        <span style={{ color: 'var(--text-secondary)', marginRight: 'auto' }}>
                            已选择 {selectedTables.size} 个表
                        </span>
                        <Button onClick={() => setShowTableSelector(false)}>取消</Button>
                        <Button variant="primary" onClick={handleSaveTables} disabled={savingTables} loading={savingTables}>
                            保存并同步
                        </Button>
                    </>
                )}
            >
                {loadingTables ? (
                    <div className="empty-state">
                        <div className="loading-spinner"></div>
                        <p>加载表列表中...</p>
                    </div>
                ) : (
                    <div className="table-list">
                        {tables.map(table => (
                            <div
                                key={table.tableName}
                                className={`table-item ${selectedTables.has(table.tableName) ? 'selected' : ''}`}
                                onClick={() => toggleTableSelection(table.tableName)}
                            >
                                <input
                                    type="checkbox"
                                    checked={selectedTables.has(table.tableName)}
                                    onChange={() => toggleTableSelection(table.tableName)}
                                />
                                <div className="table-info">
                                    <span className="table-name">{table.tableName}</span>
                                    {table.tableComment && (
                                        <span className="table-comment">{table.tableComment}</span>
                                    )}
                                </div>
                            </div>
                        ))}
                    </div>
                )}
            </Modal>

            {/* 新版 Viewer 模态框 (Master-Detail) */}
            <Modal
                isOpen={showViewer}
                onClose={() => setShowViewer(false)}
                title={activeTable ? `${activeTable.tableName} ${activeTable.tableComment || ''}` : '已选数据表'}
                width={1000}
                style={{ height: '80vh' }}
                footer={null}
            >
                <div className="viewer-layout">
                    {/* 左侧：表列表 */}
                    <div className="viewer-sidebar">
                        <div className="viewer-header">
                            <h3>已选数据表 ({viewerTables.length})</h3>
                        </div>
                        <div className="viewer-list">
                            {viewerTables.length === 0 ? (
                                <div className="empty-text">暂无数据表</div>
                            ) : (
                                viewerTables.map(t => (
                                    <div
                                        key={t.id}
                                        className={`viewer-item ${activeTableId === t.id ? 'active' : ''}`}
                                        onClick={() => handleSelectViewerTable(t)}
                                    >
                                        <div className="item-name">{t.tableName}</div>
                                        <div className="item-meta">{t.tableComment || '无备注'}</div>
                                    </div>
                                ))
                            )}
                        </div>
                    </div>

                    {/* 右侧：字段详情 */}
                    <div className="viewer-main">
                        <div className="viewer-body">
                            {!activeTable ? (
                                <div className="empty-state">
                                    <p>请从左侧选择一个数据表查看详情</p>
                                </div>
                            ) : loadingColumns ? (
                                <div className="empty-state">
                                    <div className="loading-spinner"></div>
                                    <p>加载字段中...</p>
                                </div>
                            ) : (
                                <div className="table-wrapper">
                                    <table className="column-table">
                                        <thead>
                                            <tr>
                                                <th style={{ width: '20%' }}>字段名</th>
                                                <th style={{ width: '15%' }}>类型</th>
                                                <th style={{ width: '10%' }}>主键</th>
                                                <th style={{ width: '10%' }}>可空</th>
                                                <th style={{ width: '20%' }}>备注</th>
                                                <th style={{ width: '25%' }}>业务说明</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            {columns.map(col => (
                                                <tr key={col.id}>
                                                    <td className="font-mono">{col.columnName}</td>
                                                    <td className="font-mono-small">{col.dataType}</td>
                                                    <td>{col.isPrimaryKey ? '🔑' : ''}</td>
                                                    <td>{col.isNullable ? '✓' : ''}</td>
                                                    <td className="text-muted">{col.columnComment || '-'}</td>
                                                    <td>
                                                        <input
                                                            className="description-input"
                                                            type="text"
                                                            value={col.userDescription || ''}
                                                            placeholder="添加业务含义..."
                                                            onChange={e => {
                                                                setColumns(columns.map(c =>
                                                                    c.id === col.id ? { ...c, userDescription: e.target.value } : c
                                                                ));
                                                            }}
                                                            onBlur={e => handleUpdateColumn(col.id, e.target.value)}
                                                        />
                                                    </td>
                                                </tr>
                                            ))}
                                        </tbody>
                                    </table>
                                </div>
                            )}
                        </div>
                    </div>
                </div>
            </Modal>
        </div>
    );
}
