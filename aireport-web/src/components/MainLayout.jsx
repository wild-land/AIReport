import { useState } from 'react';
import { useAuth } from '../AuthContext';
import Header from './Header';
import ChatLayout from './ChatLayout';
import DataSourceList from './DataSourceList';
import './MainLayout.css';

/**
 * 主布局组件 - 管理顶部导航和页面切换
 */
export default function MainLayout() {
    const { user, logout } = useAuth();
    const [activeTab, setActiveTab] = useState('智能报表');

    // 根据当前 Tab 渲染对应内容
    const renderContent = () => {
        switch (activeTab) {
            case '智能报表':
                return <ChatLayoutContent />;
            case '数据源':
                return <DataSourceList />;
            case '数据模型':
                return <PlaceholderPage title="数据模型" description="数据模型管理功能开发中..." />;
            case '大模型':
                return <PlaceholderPage title="大模型配置" description="大模型配置功能开发中..." />;
            default:
                return <ChatLayoutContent />;
        }
    };

    return (
        <div className="main-layout">
            <Header
                user={user}
                onLogout={logout}
                activeTab={activeTab}
                onTabChange={setActiveTab}
            />
            <div className="main-layout-content">
                {renderContent()}
            </div>
        </div>
    );
}

/**
 * 聊天布局内容（不包含 Header）
 */
import Sidebar from './Sidebar';
import ChatArea from './ChatArea';
import { getSessions } from '../api';
import { useEffect } from 'react';

/**
 * 聊天布局内容（不包含 Header）
 */
function ChatLayoutContent() {
    const [sessions, setSessions] = useState([]);
    const [currentSessionId, setCurrentSessionId] = useState(null);
    const [sidebarOpen, setSidebarOpen] = useState(true);

    const loadSessions = async () => {
        try {
            const data = await getSessions();
            setSessions(data);
        } catch (err) {
            console.error('Failed to load sessions', err);
        }
    };

    useEffect(() => {
        loadSessions();
    }, []);

    const handleNewChat = () => {
        setCurrentSessionId(null);
    };

    const handleSelectSession = (sessionId) => {
        setCurrentSessionId(sessionId);
    };

    const handleSessionCreated = () => {
        loadSessions();
    };

    return (
        <div className="chat-content-wrapper">
            <Sidebar
                sessions={sessions}
                currentSessionId={currentSessionId}
                onNewChat={handleNewChat}
                onSelectSession={handleSelectSession}
                isOpen={sidebarOpen}
                onToggle={() => setSidebarOpen(!sidebarOpen)}
            />
            <ChatArea
                sessionId={currentSessionId}
                onSessionCreated={handleSessionCreated}
                onSessionIdChange={setCurrentSessionId}
            />
        </div>
    );
}


/**
 * 占位页面
 */
function PlaceholderPage({ title, description }) {
    return (
        <div className="placeholder-page">
            <div className="placeholder-icon">🚧</div>
            <h2>{title}</h2>
            <p>{description}</p>
        </div>
    );
}
