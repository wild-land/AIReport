document.addEventListener('DOMContentLoaded', () => {
    const chatContainer = document.getElementById('chat-container');
    const userInput = document.getElementById('user-input');
    const sendBtn = document.getElementById('send-btn');
    const statusIndicator = document.getElementById('connection-status');
    const historyList = document.getElementById('history-list');
    const newChatBtn = document.getElementById('new-chat-btn');

    let currentSessionId = null;
    let isProcessing = false;

    // --- Modal Logic ---
    const modalOverlay = document.createElement('div');
    modalOverlay.className = 'modal-overlay';
    modalOverlay.innerHTML = `
        <div class="modal-content">
            <div class="modal-header">
                <button class="close-btn">&times;</button>
            </div>
            <div class="modal-body"></div>
        </div>
    `;
    document.body.appendChild(modalOverlay);
    const modalBody = modalOverlay.querySelector('.modal-body');
    const closeBtn = modalOverlay.querySelector('.close-btn');

    function closeModal() {
        modalOverlay.classList.remove('show');
        setTimeout(() => { modalBody.innerHTML = ''; }, 300);
    }
    closeBtn.onclick = closeModal;
    modalOverlay.onclick = (e) => { if (e.target === modalOverlay) closeModal(); };
    document.addEventListener('keydown', (e) => { 
        if (e.key === 'Escape' && modalOverlay.classList.contains('show')) closeModal(); 
    });

    // --- Chart & Data Analysis Logic ---
    function analyzeDataStructure(data) {
        if (!data || data.length === 0) return null;
        const firstRow = data[0];
        const keys = Object.keys(firstRow);
        
        let categoryKey = null;
        let valueKeys = [];

        for (const key of keys) {
            const val = firstRow[key];
            if (typeof val === 'number') {
                valueKeys.push(key);
            } else if (!categoryKey) {
                categoryKey = key;
            }
        }

        const supportedTypes = ['table'];
        if (valueKeys.length > 0) {
            supportedTypes.push('bar');
            supportedTypes.push('bar-horizontal');
            supportedTypes.push('line');
            if (valueKeys.length === 1 && categoryKey) {
                supportedTypes.push('pie');
            }
        }
        return { categoryKey, valueKeys, supportedTypes };
    }

    function getChartOption(type, data, config) {
        const categoryData = config.categoryKey 
            ? data.map(item => item[config.categoryKey])
            : data.map((_, index) => `Row ${index + 1}`);

        const baseOption = {
            tooltip: { trigger: 'axis', axisPointer: { type: 'shadow' } },
            grid: { left: '3%', right: '4%', bottom: '10%', containLabel: true },
            legend: { data: config.valueKeys, bottom: 0 }
        };

        if (type === 'pie') {
            return {
                tooltip: { trigger: 'item', formatter: '{a} <br/>{b} : {c} ({d}%)' },
                legend: { bottom: 0 },
                series: config.valueKeys.map(key => ({
                    name: key,
                    type: 'pie',
                    radius: '50%',
                    data: data.map((item, idx) => ({ value: item[key], name: categoryData[idx] })),
                    emphasis: { itemStyle: { shadowBlur: 10, shadowOffsetX: 0, shadowColor: 'rgba(0, 0, 0, 0.5)' } }
                }))
            };
        } else if (type === 'bar-horizontal') {
            return {
                ...baseOption,
                xAxis: { type: 'value' },
                yAxis: { type: 'category', data: categoryData, axisLabel: { interval: 0, rotate: 0 } },
                series: config.valueKeys.map(key => ({
                    name: key, type: 'bar', data: data.map(item => item[key]),
                    label: { show: true, position: 'right' }
                }))
            };
        } else if (type === 'line') {
            return {
                ...baseOption,
                xAxis: { type: 'category', data: categoryData, axisLabel: { interval: 0, rotate: 30 } },
                yAxis: { type: 'value' },
                series: config.valueKeys.map(key => ({
                    name: key, type: 'line', data: data.map(item => item[key]),
                    label: { show: true, position: 'top' }, smooth: true
                }))
            };
        } else { // default bar
            return {
                ...baseOption,
                xAxis: { type: 'category', data: categoryData, axisLabel: { interval: 0, rotate: 30 } },
                yAxis: { type: 'value' },
                series: config.valueKeys.map(key => ({
                    name: key, type: 'bar', data: data.map(item => item[key]),
                    label: { show: true, position: 'top' }
                }))
            };
        }
    }

    function createChart(data, chartConfig, initialType) {
        const wrapper = document.createElement('div');
        wrapper.className = 'chart-wrapper';
        const container = document.createElement('div');
        container.className = 'chart-container';
        const chartId = 'chart-' + Math.random().toString(36).substr(2, 9);
        container.id = chartId;
        wrapper.appendChild(container);

        wrapper.render = (type) => {
            // 只有当容器可见时才进行渲染/调整大小
            if (wrapper.style.display === 'none') return;

            const chartDom = document.getElementById(chartId);
            if (!chartDom) return;

            let myChart = echarts.getInstanceByDom(chartDom);
            if (!myChart) {
                myChart = echarts.init(chartDom);
                window.addEventListener('resize', () => myChart.resize());
            }

            myChart.setOption(getChartOption(type, data, chartConfig), true);
            
            // 强制重新计算大小，解决隐藏转显示时的尺寸问题
            setTimeout(() => {
                myChart.resize();
            }, 0);
        };

        return wrapper;
    }

    function createTable(data) {
        if (!data || data.length === 0) return null;
        const wrapper = document.createElement('div');
        wrapper.className = 'table-wrapper';
        const table = document.createElement('table');
        const thead = document.createElement('thead');
        const trHead = document.createElement('tr');
        
        const keys = Object.keys(data[0]);
        keys.forEach(key => {
            const th = document.createElement('th');
            th.textContent = key;
            trHead.appendChild(th);
        });
        thead.appendChild(trHead);
        table.appendChild(thead);

        const tbody = document.createElement('tbody');
        data.forEach(row => {
            const tr = document.createElement('tr');
            keys.forEach(key => {
                const td = document.createElement('td');
                let val = row[key];
                if (typeof val === 'number') {
                    if (key.toLowerCase().includes('amount') || key.toLowerCase().includes('price') || key.toLowerCase().includes('额')) {
                        td.textContent = val.toLocaleString(undefined, { minimumFractionDigits: 2 });
                        td.style.textAlign = 'right';
                    } else {
                        td.textContent = val;
                    }
                } else {
                    td.textContent = val;
                }
                tr.appendChild(td);
            });
            tbody.appendChild(tr);
        });
        table.appendChild(tbody);
        wrapper.appendChild(table);
        return wrapper;
    }

    // --- Rendering Visuals ---
    function renderDataVisuals(data, dsl, elementsArray) {
        if (!data || data.length === 0) return;
        
        const chartConfig = analyzeDataStructure(data);
        // 如果支持多种图表，显示切换控件
        if (chartConfig && chartConfig.supportedTypes.length > 1) {
             const controls = document.createElement('div');
             controls.className = 'view-controls';

             // 默认显示表格
             let currentType = 'table';
             const defaultChartType = chartConfig.supportedTypes.find(t => t !== 'table');

             let chartWrapper = null;
             let tableWrapper = null;

             if (defaultChartType) {
                 chartWrapper = createChart(data, chartConfig, defaultChartType);
                 // 默认显示表格，所以隐藏图表
                 chartWrapper.style.display = 'none';
             }
             
             tableWrapper = createTable(data);
             // 默认显示表格，所以显示表格
             tableWrapper.style.display = 'block';

             const typeLabels = { 'table': '📄 表格', 'bar': '📊 柱状图', 'bar-horizontal': '➖ 条形图', 'line': '📈 折线图', 'pie': '🍩 饼图' };

             chartConfig.supportedTypes.forEach(type => {
                 const btn = document.createElement('button');
                 btn.className = 'view-btn';
                 if (type === currentType) btn.classList.add('active');
                 btn.textContent = typeLabels[type] || type;
                 
                 btn.onclick = () => {
                     controls.querySelectorAll('.view-btn').forEach(b => { 
                         if(!b.classList.contains('view-btn-fullscreen')) b.classList.remove('active'); 
                     });
                     btn.classList.add('active');
                     currentType = type;

                     if (type === 'table') {
                         if (chartWrapper) chartWrapper.style.display = 'none';
                         if (tableWrapper) tableWrapper.style.display = 'block';
                     } else {
                         if (tableWrapper) tableWrapper.style.display = 'none';
                         if (chartWrapper) {
                             chartWrapper.style.display = 'block'; // 先显示
                             chartWrapper.render(type);          // 后渲染
                         }
                     }
                 };
                 controls.appendChild(btn);
             });

             // 全屏按钮
             const fullScreenBtn = document.createElement('button');
             fullScreenBtn.className = 'view-btn view-btn-fullscreen';
             fullScreenBtn.innerHTML = '⛶ 全屏';
             fullScreenBtn.onclick = () => {
                 modalOverlay.classList.add('show');
                 modalBody.innerHTML = '';
                 if (currentType === 'table') {
                     modalBody.appendChild(createTable(data));
                 } else {
                     const newChart = createChart(data, chartConfig, currentType);
                     newChart.style.display = 'block'; // 确保可见
                     modalBody.appendChild(newChart);
                     // 延迟调用 render 以确保容器已插入 DOM 且可见
                     setTimeout(() => {
                         newChart.render(currentType);
                     }, 150);
                 }
             };
             controls.appendChild(fullScreenBtn);

             elementsArray.push(controls);
             if (chartWrapper) elementsArray.push(chartWrapper);
             if (tableWrapper) elementsArray.push(tableWrapper);
        } else {
            // 只支持表格
            const controls = document.createElement('div');
            controls.className = 'view-controls';
            const fullScreenBtn = document.createElement('button');
            fullScreenBtn.className = 'view-btn view-btn-fullscreen';
            fullScreenBtn.innerHTML = '⛶ 全屏';
            fullScreenBtn.style.marginLeft = '0';
            fullScreenBtn.onclick = () => {
                modalOverlay.classList.add('show');
                modalBody.innerHTML = '';
                modalBody.appendChild(createTable(data));
            };
            controls.appendChild(fullScreenBtn);
            elementsArray.push(controls);

            const tableWrapper = createTable(data);
            if (tableWrapper) elementsArray.push(tableWrapper);
        }
    }

    // --- Chat & History Logic ---

    function scrollToBottom() {
        chatContainer.scrollTo({ top: chatContainer.scrollHeight, behavior: 'smooth' });
    }

    function addMessage(content, role, elements = [], originalPrompt = null, parentId = null) {
        if (content === 'thinking') {
            const existing = document.querySelector('.loading-row');
            if (existing) existing.remove();
        }
        const row = document.createElement('div');
        row.className = `message-row ${role}-row`;
        if (content === 'thinking') row.classList.add('loading-row');

        const msgDiv = document.createElement('div');
        msgDiv.className = `message-content ${role}-message`;

        if (content === 'thinking') {
            msgDiv.innerHTML = '<div class="typing-indicator"><span></span><span></span><span></span></div>';
        } else {
            msgDiv.innerHTML = (content || '').replace(/\n/g, '<br>');
        }

        // 重新询问逻辑
        if (role === 'ai' && (parentId || originalPrompt)) {
            const retryBtn = document.createElement('div');
            retryBtn.className = 'retry-btn';
            retryBtn.innerHTML = '↺'; 
            retryBtn.title = '重新询问';
            retryBtn.onclick = async (e) => {
                e.stopPropagation();
                if (isProcessing) {
                    alert('AI 正在思考中，请稍候再试...');
                    return;
                }

                let promptToRetry = originalPrompt;

                // 如果有 ParentId，优先从后端获取最新的/原始的输入内容
                if (parentId) {
                    try {
                        const res = await fetch(`/api/report/message/${parentId}`);
                        if (res.ok) {
                            const msg = await res.json();
                            if (msg && msg.content) {
                                promptToRetry = msg.content;
                            }
                        } else {
                            console.warn('Failed to fetch parent message, falling back to local content');
                        }
                    } catch (err) {
                        console.error('Error fetching parent message', err);
                    }
                }

                if (promptToRetry) {
                    userInput.value = promptToRetry;
                    handleSend();
                }
            };
            msgDiv.appendChild(retryBtn);
        }

        if (elements && elements.length > 0) {
            elements.forEach(el => msgDiv.appendChild(el));
        }

        row.appendChild(msgDiv);
        chatContainer.appendChild(row);
        scrollToBottom();
    }

    async function loadSessions() {
        try {
            const res = await fetch('/api/report/sessions');
            if (!res.ok) return;
            const sessions = await res.json();
            
            historyList.innerHTML = '';
            sessions.forEach(session => {
                const item = document.createElement('div');
                item.className = 'history-item';
                item.textContent = session.title || '未命名会话';
                if (session.id === currentSessionId) item.classList.add('active');
                
                item.onclick = () => loadSessionMessages(session.id);
                historyList.appendChild(item);
            });
        } catch (e) {
            console.error('Failed to load sessions', e);
        }
    }

    async function loadSessionMessages(sessionId) {
        if (currentSessionId === sessionId) return;
        currentSessionId = sessionId;
        
        // Update Active UI
        await loadSessions(); // Refresh UI to show active class

        chatContainer.innerHTML = '';
        statusIndicator.textContent = '加载中...';

        try {
            const res = await fetch(`/api/report/session/${sessionId}`);
            const messages = await res.json();

            let lastUserContent = null;
            messages.forEach(msg => {
                const elements = [];
                if (msg.dataJson) {
                    try {
                        const data = JSON.parse(msg.dataJson);
                        renderDataVisuals(data, msg.dsl, elements);
                    } catch (err) {
                        console.error('Parse data json failed', err);
                    }
                }
                
                if (msg.role === 'user') {
                    lastUserContent = msg.content;
                    // User 消息不需要 retry 按钮，所以不传 parentId
                    addMessage(msg.content, msg.role, elements);
                } else {
                    // AI 消息，传入 parentId 和 fallback 的 lastUserContent
                    addMessage(msg.content, msg.role, elements, lastUserContent, msg.parentId);
                }
            });
            statusIndicator.textContent = '历史会话';
        } catch (e) {
            console.error(e);
            addMessage('加载历史记录失败', 'ai');
        }
    }

    function startNewChat() {
        currentSessionId = null;
        chatContainer.innerHTML = '';
        addMessage('您好！我是您的 AI 报表助手。<br>您可以试着对我说：“统计过去一周各门店的订单金额”。', 'ai');
        
        // Remove active class
        const items = document.querySelectorAll('.history-item');
        items.forEach(el => el.classList.remove('active'));
        
        statusIndicator.textContent = '新对话';
    }

    async function handleSend() {
        const text = userInput.value.trim();
        if (!text || isProcessing) return;

        if (!currentSessionId) {
            currentSessionId = 'sess-' + Date.now() + '-' + Math.random().toString(36).substr(2, 9);
        }

        isProcessing = true;
        addMessage(text, 'user');
        userInput.value = '';
        addMessage('thinking', 'ai');
        statusIndicator.textContent = '思考中...';

        try {
            const response = await fetch('/api/report/chat', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json', 'X-Session-ID': currentSessionId },
                body: JSON.stringify({ prompt: text })
            });
            const result = await response.json();
            
            const loadingRow = document.querySelector('.loading-row');
            if (loadingRow) loadingRow.remove();

            if (response.ok) {
                const elements = [];
                // 兼容大小写
                const message = result.Message || result.message;
                const data = result.Data || result.data;
                const dsl = result.DSL || result.dsl;
                const userMsgId = result.UserMessageId || result.userMessageId;

                loadSessions(); 

                if (data && data.length > 0) {
                    renderDataVisuals(data, dsl, elements);
                    statusIndicator.textContent = '查询成功';
                } else if (dsl) {
                     statusIndicator.textContent = '完成';
                } else {
                    statusIndicator.textContent = '就绪';
                }
                addMessage(message, 'ai', elements, text, userMsgId);
            } else {
                addMessage(`处理失败：${result.error || '未知错误'}`, 'ai');
                statusIndicator.textContent = '失败';
            }
        } catch (error) {
            console.error(error);
            const loadingRow = document.querySelector('.loading-row');
            if (loadingRow) loadingRow.remove();
            addMessage('网络请求失败', 'ai');
        } finally {
            isProcessing = false;
        }
    }

    newChatBtn.onclick = startNewChat;
    sendBtn.addEventListener('click', handleSend);
    userInput.addEventListener('keypress', (e) => { if (e.key === 'Enter') handleSend(); });

    // Init
    loadSessions();
    // Default show welcome if no session selected, which is handled by static HTML but let's clear it to be safe
    // 页面初始加载时，保持 index.html 里默认的欢迎语，只有点击“新建”或“历史”时才清空
    // 所以这里什么都不做，currentSessionId 为 null
});
