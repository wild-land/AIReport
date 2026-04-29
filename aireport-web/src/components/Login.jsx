import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { useAuth } from '../AuthContext';
import { login as apiLogin, register as apiRegister } from '../api';
import './Login.css';
import Button from './common/Button';
import Input from './common/Input';

export default function Login() {
  const [isRegister, setIsRegister] = useState(false);
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const { login } = useAuth();
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');

    if (!username.trim() || !password.trim()) {
      setError('请输入用户名和密码');
      return;
    }

    if (isRegister && password !== confirmPassword) {
      setError('两次输入的密码不一致');
      return;
    }

    setLoading(true);
    try {
      let userData;
      if (isRegister) {
        userData = await apiRegister(username, password);
      } else {
        userData = await apiLogin(username, password);
      }
      login(userData);
      navigate('/');
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="login-page">
      {/* Left Side - Visual & Branding */}
      <div className="login-visual" style={{ backgroundImage: `url('/bg.png')` }}>
        <div className="visual-content">
          <div className="brand-badge">AI REPORT</div>
          <h1>智能数据洞察</h1>
          <p>对话式生成专业报表，让数据分析从未如此简单。</p>
        </div>
      </div>

      {/* Right Side - Login Form */}
      <div className="login-form-side">
        <div className="form-container">
          <div className="login-header">
            <h2>{isRegister ? '创建账户' : '欢迎回来'}</h2>
            <p>{isRegister ? '填写以下信息完成注册' : '请输入您的账号密码登录系统'}</p>
          </div>

          <form onSubmit={handleSubmit} className="login-form">
            {error && <div className="error-message">{error}</div>}

            <Input
              label="账号"
              id="username"
              value={username}
              onChange={(e) => setUsername(e.target.value)}
              placeholder="请输入用户名"
              autoComplete="username"
            />

            <Input
              label="密码"
              id="password"
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              placeholder="请输入密码"
              autoComplete={isRegister ? 'new-password' : 'current-password'}
            />

            {isRegister && (
              <Input
                label="确认密码"
                id="confirmPassword"
                type="password"
                value={confirmPassword}
                onChange={(e) => setConfirmPassword(e.target.value)}
                placeholder="请再次输入密码"
                autoComplete="new-password"
              />
            )}

            <Button
              type="submit"
              variant="primary"
              size="lg"
              block
              loading={loading}
              style={{ marginTop: '24px' }}
            >
              {isRegister ? '立即注册' : '立即登录'}
            </Button>
          </form>

          <div className="login-footer">
            <span>{isRegister ? '已有账户？' : '没有账户？'}</span>
            <Button
              type="button"
              variant="ghost"
              onClick={() => {
                setIsRegister(!isRegister);
                setError('');
              }}
            >
              {isRegister ? '去登录' : '去注册'}
            </Button>
          </div>
        </div>
      </div>
    </div>
  );
}
