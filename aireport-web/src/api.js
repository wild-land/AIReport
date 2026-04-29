// API 服务层
const API_BASE = import.meta.env.VITE_API_BASE || 'http://localhost:5068';

/**
 * 获取存储的 Token
 */
export function getToken() {
  return localStorage.getItem('auth_token');
}

/**
 * 保存 Token
 */
export function setToken(token) {
  localStorage.setItem('auth_token', token);
}

/**
 * 清除 Token
 */
export function clearToken() {
  localStorage.removeItem('auth_token');
}

/**
 * 带认证的 fetch 请求
 */
async function authFetch(url, options = {}) {
  const token = getToken();
  const headers = {
    'Content-Type': 'application/json',
    ...options.headers,
  };
  if (token) {
    headers['Authorization'] = `Bearer ${token}`;
  }
  const response = await fetch(`${API_BASE}${url}`, { ...options, headers });
  return response;
}

// ============= 认证 API =============

export async function register(username, password) {
  const res = await authFetch('/api/auth/register', {
    method: 'POST',
    body: JSON.stringify({ username, password }),
  });
  const data = await res.json();
  if (!res.ok) throw new Error(data.error || '注册失败');
  return data;
}

export async function login(username, password) {
  const res = await authFetch('/api/auth/login', {
    method: 'POST',
    body: JSON.stringify({ username, password }),
  });
  const data = await res.json();
  if (!res.ok) throw new Error(data.error || '登录失败');
  return data;
}

export async function getCurrentUser() {
  const res = await authFetch('/api/auth/me');
  if (!res.ok) return null;
  return await res.json();
}

// ============= 报表 API =============

export async function getSessions() {
  const res = await authFetch('/api/report/sessions');
  if (!res.ok) {
    if (res.status === 401) throw new Error('未登录');
    throw new Error('获取会话列表失败');
  }
  return await res.json();
}

export async function getSessionMessages(sessionId) {
  const res = await authFetch(`/api/report/session/${sessionId}`);
  if (!res.ok) throw new Error('获取会话消息失败');
  return await res.json();
}

export async function sendChatMessage(prompt, sessionId) {
  const headers = { 'X-Session-ID': sessionId };
  const res = await authFetch('/api/report/chat', {
    method: 'POST',
    headers,
    body: JSON.stringify({ prompt }),
  });
  const data = await res.json();
  if (!res.ok) throw new Error(data.error || '发送消息失败');
  return data;
}

export async function getMessage(id) {
  const res = await authFetch(`/api/report/message/${id}`);
  if (!res.ok) throw new Error('获取消息失败');
  return await res.json();
}

// ============= 数据源 API =============

/**
 * 获取所有数据源
 */
export async function getDataSources() {
  const res = await authFetch('/api/datasource');
  if (!res.ok) throw new Error('获取数据源列表失败');
  return await res.json();
}

/**
 * 获取单个数据源
 */
export async function getDataSource(id) {
  const res = await authFetch(`/api/datasource/${id}`);
  if (!res.ok) throw new Error('获取数据源失败');
  return await res.json();
}

/**
 * 创建数据源
 */
export async function createDataSource(data) {
  const res = await authFetch('/api/datasource', {
    method: 'POST',
    body: JSON.stringify(data),
  });
  const result = await res.json();
  if (!res.ok) throw new Error(result.error || '创建数据源失败');
  return result;
}

/**
 * 更新数据源
 */
export async function updateDataSource(id, data) {
  const res = await authFetch(`/api/datasource/${id}`, {
    method: 'PUT',
    body: JSON.stringify(data),
  });
  const result = await res.json();
  if (!res.ok) throw new Error(result.error || '更新数据源失败');
  return result;
}

/**
 * 删除数据源
 */
export async function deleteDataSource(id) {
  const res = await authFetch(`/api/datasource/${id}`, {
    method: 'DELETE',
  });
  if (!res.ok) throw new Error('删除数据源失败');
}

/**
 * 测试数据源连接
 */
export async function testConnection(data) {
  const res = await authFetch('/api/datasource/test-connection', {
    method: 'POST',
    body: JSON.stringify(data),
  });
  return await res.json();
}

/**
 * 拉取远程表列表
 */
export async function fetchTables(id) {
  const res = await authFetch(`/api/datasource/${id}/tables`);
  const result = await res.json();
  if (!res.ok) throw new Error(result.error || '拉取表列表失败');
  return result;
}

/**
 * 保存选中的表
 */
export async function saveSelectedTables(id, tableNames) {
  const res = await authFetch(`/api/datasource/${id}/tables/save`, {
    method: 'POST',
    body: JSON.stringify({ tableNames }),
  });
  const result = await res.json();
  if (!res.ok) throw new Error(result.error || '保存表失败');
  return result;
}

/**
 * 获取已选中的表
 */
export async function getSelectedTables(id) {
  const res = await authFetch(`/api/datasource/${id}/selected-tables`);
  if (!res.ok) throw new Error('获取已选表失败');
  return await res.json();
}

/**
 * 获取表的字段列表
 */
export async function getTableColumns(tableId) {
  const res = await authFetch(`/api/datasource/table/${tableId}/columns`);
  if (!res.ok) throw new Error('获取字段列表失败');
  return await res.json();
}

/**
 * 更新字段描述
 */
export async function updateColumnDescription(columnId, userDescription) {
  const res = await authFetch(`/api/datasource/column/${columnId}`, {
    method: 'PUT',
    body: JSON.stringify({ userDescription }),
  });
  const result = await res.json();
  if (!res.ok) throw new Error(result.error || '更新字段描述失败');
  return result;
}

