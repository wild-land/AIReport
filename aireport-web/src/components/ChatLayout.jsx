import { useState, useEffect } from 'react';
import { useAuth } from '../AuthContext';
import Sidebar from './Sidebar';
import ChatArea from './ChatArea';
import Header from './Header';
import { getSessions } from '../api';
import './ChatLayout.css';

export default function ChatLayout() {
  const { user, logout } = useAuth();
  const [sessions, setSessions] = useState([]);
  const [currentSessionId, setCurrentSessionId] = useState(null);
  const [sidebarOpen, setSidebarOpen] = useState(true);

  // 加载会话列表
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

  // 新建对话
  const handleNewChat = () => {
    setCurrentSessionId(null);
  };

  // 选择会话
  const handleSelectSession = (sessionId) => {
    setCurrentSessionId(sessionId);
  };

  // 会话创建后刷新列表
  const handleSessionCreated = () => {
    loadSessions();
  };

  return (
    <div className="chat-layout">
      {/* 顶部导航 */}
      <Header user={user} onLogout={logout} />

      {/* 主体内容区：左右双栏 */}
      <div className="main-content">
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
    </div>
  );
}
