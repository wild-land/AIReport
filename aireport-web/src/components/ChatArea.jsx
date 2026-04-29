import { useState, useEffect, useRef } from 'react';
import { getSessionMessages, sendChatMessage, getMessage } from '../api';
import Button from './common/Button';
import Input from './common/Input';
import DataVisualizer from './DataVisualizer';
import './ChatArea.css';

export default function ChatArea({ sessionId, onSessionCreated, onSessionIdChange }) {
  const [messages, setMessages] = useState([]);
  const [input, setInput] = useState('');
  const [isProcessing, setIsProcessing] = useState(false);
  const [status, setStatus] = useState('就绪');
  const [inputError, setInputError] = useState(false);
  const chatContainerRef = useRef(null);
  const isNewSessionRef = useRef(false); // 标记是否正在发送新会话的第一条消息

  // 加载会话消息
  useEffect(() => {
    if (sessionId) {
      // 如果是新会话发送中，跳过 loadMessages 避免覆盖用户消息
      if (isNewSessionRef.current) {
        isNewSessionRef.current = false;
        return;
      }
      loadMessages();
    } else {
      // 新对话，显示欢迎语
      setMessages([
        {
          id: 'welcome',
          role: 'ai',
          content: '您好！我是您的 AI 报表助手。\n您可以试着对我说："统计过去一周各门店的订单金额"。',
        },
      ]);
      setStatus('新对话');
    }
  }, [sessionId]);

  const loadMessages = async () => {
    setStatus('加载中...');
    try {
      const data = await getSessionMessages(sessionId);
      setMessages(data);
      setStatus('历史会话');
    } catch (err) {
      console.error('Failed to load messages', err);
      setMessages([{ id: 'error', role: 'ai', content: '加载历史记录失败' }]);
    }
  };

  // 滚动到底部
  const scrollToBottom = () => {
    if (chatContainerRef.current) {
      chatContainerRef.current.scrollTop = chatContainerRef.current.scrollHeight;
    }
  };

  useEffect(() => {
    scrollToBottom();
  }, [messages]);

  // 发送消息
  const handleSend = async () => {
    const text = input.trim();
    if (isProcessing) return;
    if (!text) {
      setInputError(true);
      return;
    }

    // 确定 sessionId
    let activeSessionId = sessionId;
    if (!activeSessionId) {
      activeSessionId = 'sess-' + Date.now() + '-' + Math.random().toString(36).substr(2, 9);
      isNewSessionRef.current = true; // 标记新会话，防止 useEffect 中 loadMessages 覆盖消息
      onSessionIdChange(activeSessionId);
    }

    setIsProcessing(true);
    setInput('');
    setStatus('思考中...');

    // 添加用户消息
    const userMsg = { id: 'user-' + Date.now(), role: 'user', content: text };
    const thinkingMsg = { id: 'thinking', role: 'ai', content: null, isThinking: true };
    setMessages((prev) => [...prev, userMsg, thinkingMsg]);

    try {
      const result = await sendChatMessage(text, activeSessionId);

      // 使用后端返回的 sessionId 更新状态（确保与数据库一致）
      const realSessionId = result.sessionId || result.SessionId || activeSessionId;
      if (realSessionId !== sessionId) {
        onSessionIdChange(realSessionId);
      }

      // 移除 thinking 消息，添加 AI 回复
      const aiMsg = {
        id: 'ai-' + Date.now(),
        role: 'ai',
        content: result.message || result.Message,
        dataJson: result.data || result.Data ? JSON.stringify(result.data || result.Data) : null,
        recommendedChart: result.recommendedChart || result.RecommendedChart,
        parentId: result.userMessageId || result.UserMessageId,
        originalPrompt: text,
      };

      setMessages((prev) => prev.filter((m) => m.id !== 'thinking').concat(aiMsg));
      setStatus(aiMsg.dataJson ? '查询成功' : '就绪');

      // 通知父组件刷新会话列表
      if (!sessionId) {
        onSessionCreated();
      }
    } catch (err) {
      console.error('Failed to send message', err);
      setMessages((prev) =>
        prev.filter((m) => m.id !== 'thinking').concat({
          id: 'error-' + Date.now(),
          role: 'ai',
          content: `处理失败：${err.message}`,
        })
      );
      setStatus('失败');
    } finally {
      setIsProcessing(false);
    }
  };

  // 重新询问
  const handleRetry = async (msg) => {
    if (isProcessing) {
      alert('AI 正在思考中，请稍候再试...');
      return;
    }

    let promptToRetry = msg.originalPrompt;

    // 尝试从后端获取原始问题
    if (msg.parentId && !promptToRetry) {
      try {
        const parentMsg = await getMessage(msg.parentId);
        if (parentMsg?.content) {
          promptToRetry = parentMsg.content;
        }
      } catch (err) {
        console.error('Failed to get parent message', err);
      }
    }

    if (promptToRetry) {
      setInput(promptToRetry);
      // 自动触发发送
      setTimeout(() => {
        document.getElementById('send-btn')?.click();
      }, 100);
    }
  };

  const handleKeyPress = (e) => {
    if (e.key === 'Enter' && !e.shiftKey) {
      e.preventDefault();
      handleSend();
    }
  };

  return (
    <div className="chat-area">
      <header className="chat-header">
        <h2>AI 智能报表助手</h2>
        <div className="status-indicator">{status}</div>
      </header>

      <div className="chat-container" ref={chatContainerRef}>
        {messages.map((msg) => (
          <div key={msg.id} className={`message-row ${msg.role}-row`}>
            <div className={`message-content ${msg.role}-message`}>
              {msg.isThinking ? (
                <div className="typing-indicator">
                  <span></span>
                  <span></span>
                  <span></span>
                </div>
              ) : (
                <>
                  <div
                    className="message-text"
                    dangerouslySetInnerHTML={{
                      __html: (msg.content || '').replace(/\n/g, '<br>'),
                    }}
                  />
                  {msg.role === 'ai' && msg.parentId && (
                    <button
                      className="retry-btn"
                      title="重新询问"
                      onClick={() => handleRetry(msg)}
                    >
                      ↺
                    </button>
                  )}
                  {msg.dataJson && <DataVisualizer dataJson={msg.dataJson} recommendedChart={msg.recommendedChart} />}
                </>
              )}
            </div>
          </div>
        ))}
      </div>

      <div className="input-area">
        <div className="chat-input-wrapper">
          <Input
            className={inputError ? 'input-error' : ''}
            value={input}
            onChange={(e) => {
              setInput(e.target.value);
              if (inputError) setInputError(false);
            }}
            onKeyPress={handleKeyPress}
            placeholder="输入您的报表需求..."
            disabled={isProcessing}
            autoComplete="off"
          />
          <Button
            className="chat-send-btn"
            variant="primary"
            onClick={handleSend}
            loading={isProcessing}
            disabled={isProcessing}
          >
            发送
          </Button>
        </div>
      </div>
    </div>
  );
}
