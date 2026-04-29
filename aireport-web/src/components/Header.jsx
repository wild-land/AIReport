import React from 'react';
import './Header.css';

export default function Header({ user, onLogout, activeTab = '智能报表', onTabChange }) {
    const navItems = ['智能报表', '数据模型', '数据源', '大模型'];

    const handleTabClick = (item) => {
        if (onTabChange) {
            onTabChange(item);
        }
    };

    return (
        <header className="app-header">
            <nav className="header-nav">
                {navItems.map((item) => (
                    <div
                        key={item}
                        className={`nav-item ${activeTab === item ? 'active' : ''}`}
                        onClick={() => handleTabClick(item)}
                    >
                        {item}
                    </div>
                ))}
            </nav>

            <div className="header-user">
                <div className="user-profile">
                    <div className="header-avatar">👤</div>
                    <span className="header-username">{user?.username || '管理员'}</span>
                </div>
                <button className="header-logout-btn" onClick={onLogout}>
                    退出登录
                </button>
            </div>
        </header>
    );
}

