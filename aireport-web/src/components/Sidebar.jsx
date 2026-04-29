import './Sidebar.css';

export default function Sidebar({
  sessions,
  currentSessionId,
  onNewChat,
  onSelectSession,
  isOpen,
  onToggle,
}) {
  return (
    <div className={`sidebar ${isOpen ? 'open' : 'collapsed'}`}>
      <div className="sidebar-header">
        <button className="new-chat-btn" onClick={onNewChat}>
          ＋ 新建对话
        </button>
      </div>

      <div className="history-list">
        {sessions.map((session) => (
          <div
            key={session.id}
            className={`history-item ${session.id === currentSessionId ? 'active' : ''}`}
            onClick={() => onSelectSession(session.id)}
          >
            {session.title || '未命名会话'}
          </div>
        ))}
        {sessions.length === 0 && (
          <div className="history-empty">暂无会话记录</div>
        )}
      </div>
    </div>
  );
}
