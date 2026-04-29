# 前端开发约束文档 (Frontend Guidelines)

## 1. 技术栈 (Tech Stack)
- **核心框架**: React 19 + Vite
- **语言**: JavaScript (ES6+) / JSX
- **样式**: CSS (采用 BEM 命名规范或 CSS Variables 进行主题管理)
- **图表库**: ECharts
- **路由**: React Router DOM v7

## 2. 目录结构 (Directory Structure)
建议的目录结构如下：

```
src/
  ├── assets/          # 静态资源 (images, global css)
  ├── components/      # 组件目录
  │   ├── common/      # [封装] 通用 UI 组件 (Button, Input, Modal, Card, etc.)
  │   └── features/    # [业务] 业务功能组件 (Login, DataSourceList, Chat, etc.)
  ├── context/         # 全局上下文 (AuthContext, etc.)
  ├── utils/           # 工具函数 (api.js, host.js)
  ├── hooks/           # 自定义 Hooks
  ├── App.jsx
  └── main.jsx
```

## 3. UI 组件封装规范 (UI Component Encapsulation)

为了保持风格统一，禁止在业务代码中直接手写原生 HTML 控件样式。所有通用 UI 元素必须使用 `src/components/common` 下的封装组件。

### 3.1 预设通用组件
计划封装以下组件：

- **Button**: 支持 `variant` (primary, secondary, danger, ghost) 和 `size` (sm, md, lg)。
- **Input**: 标准输入框，包含 `label`, `error` 提示支持。
- **Modal**: 通用弹窗容器，包含 `Header`, `Body`, `Footer`。
- **Card**: 通用卡片容器，统一阴影和圆角。
- **Loading**: 统一的加载动画组件。
- **Icon**: 统一图标管理 (建议使用 SVG 组件或 Lucide/Feather 等图标库的统一封装)。

### 3.2 样式规范 (Styling)
- **主题色 (Tech Blue)**: 
  - Primary: `#1677FF` (科技蓝)
  - Secondary: `#4096FF`
  - Success: `#52C41A`
  - Warning: `#FAAD14`
  - Error: `#FF4D4F`
- **CSS 变量**: 在 `index.css` 中定义全局 CSS 变量。
- **命名**: 使用 BEM (Block Element Modifier) 命名法。

## 4. 开发流程 (Development Workflow)
1.  **新功能开发前**: 检查 `common` 目录是否有可用组件。
2.  **样式变更**: 优先修改 CSS 变量，而不是硬编码颜色值。
3.  **API 交互**: 所有 API 请求必须封装在 `src/api.js` 或独立的服务文件中，禁止在组件内直接 fetch/axios。

## 5. 示例 (Examples)

### Button 使用
```jsx
// ❌ 错误
<button className="my-btn" style={{ background: 'blue' }}>提交</button>

// ✅ 正确
<Button variant="primary" onClick={handleSubmit}>提交</Button>
```

### Input 使用
```jsx
// ❌ 错误
<div className="form-group">
  <label>用户名</label>
  <input type="text" />
</div>

// ✅ 正确
<Input label="用户名" value={username} onChange={setUsername} />
```
