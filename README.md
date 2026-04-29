# AIReport

一个基于人工智能的智能报表系统，用户可以通过自然语言对话方式生成数据分析报表。

<div align="center">

![.NET](https://img.shields.io/badge/.NET-10.0-purple)
![React](https://img.shields.io/badge/React-19.2.0-blue)
![License](https://img.shields.io/badge/License-MIT-green)

[English](README.en.md) | 简体中文

</div>

---

## 项目简介

AIReport 是一个智能报表生成系统，采用前后端分离架构，集成了 Semantic Kernel、向量数据库等前沿 AI 技术。用户只需使用自然语言描述需求，系统即可自动理解并生成相应的数据分析报表和可视化图表。

### 核心特性

- 自然语言交互 - 通过对话方式生成报表，无需编写 SQL
- 多轮对话记忆 - 支持上下文理解，可连续追问
- 实时数据可视化 - 基于 ECharts 的动态图表展示
- 多数据源支持 - MySQL、SQL Server 等多种数据库
- AI 模型扩展 - 支持 QWen、GLM 等多种大模型
- 向量记忆存储 - 利用 Qdrant 提供语义搜索能力

---

## 技术栈

### 后端

| 技术 | 版本 | 说明 |
|------|------|------|
| .NET | 10.0 | 核心框架 |
| ASP.NET Core Web API | - | RESTful API |
| SqlSugarCore | 5.1.4 | ORM 框架 |
| Semantic Kernel | 1.68.0 | AI 编排框架 |
| Qdrant.Client | 1.16.1 | 向量数据库客户端 |
| BCrypt.Net-Next | 4.0.3 | 密码加密 |

### 前端

| 技术 | 版本 | 说明 |
|------|------|------|
| React | 19.2.0 | UI 框架 |
| Vite | 7.2.4 | 构建工具 |
| React Router | 7.12.0 | 路由管理 |
| ECharts | 6.0.0 | 数据可视化 |

---

## 项目结构

```
AIReport/
├── Controllers/              # API 控制器
│   ├── AuthController.cs    # 认证相关
│   ├── ReportController.cs  # 报表/对话核心
│   ├── DataSourceController.cs
│   └── AliasController.cs   # 别名管理
├── Models/                   # 数据模型
│   ├── Api/                 # API 传输模型
│   ├── Entities/            # 数据库实体
│   └── DSL/                 # 领域特定语言
├── Services/                 # 业务服务层
│   ├── AIService.cs         # AI 核心服务
│   ├── DSL/                 # DSL 解析器
│   ├── Qdrant/              # 向量数据库服务
│   └── VectorMemoryService.cs
├── Prompts/                  # AI 提示词模板
├── Schema/                   # 数据库架构文件
├── Program.cs               # 应用入口
├── appsettings.json         # 配置文件

aireport-web/
├── src/
│   ├── components/          # React 组件
│   │   ├── common/         # 通用组件
│   │   ├── ChatArea.jsx    # 聊天区域
│   │   ├── DataVisualizer.jsx
│   │   └── DataSourceList.jsx
│   ├── api.js              # API 服务封装
│   ├── App.jsx             # 主应用组件
│   └── main.jsx            # 入口文件
├── public/
├── package.json
└── vite.config.js
```

---

## 快速开始

### 环境要求

- .NET 10.0 SDK
- Node.js 18+
- MySQL 8.0+
- Qdrant (可选，用于向量记忆)

### 后端配置

1. 克隆项目

```bash
git clone https://github.com/yourusername/AIReport.git
cd AIReport
```

2. 配置数据库

执行 `Schema/` 目录下的 SQL 文件：

```bash
mysql -u root -p < Schema/table.sql
mysql -u root -p < Schema/t_user.sql
```

3. 配置 `appsettings.json`

```json
{
  "ConnectionStrings": {
    "MySqlConnection": "Server=localhost;Database=smart_report;UID=root;Password=your_password;"
  },
  "AI": {
    "Provider": "GLM",
    "ModelId": "glm-4.7",
    "Endpoint": "https://open.bigmodel.cn/api/paas/v4/",
    "ApiKey": "your_api_key"
  },
  "Embedding": {
    "Provider": "QWen",
    "ModelId": "text-embedding-v4",
    "Endpoint": "https://dashscope.aliyuncs.com/compatible-mode/v1",
    "ApiKey": "your_embedding_api_key"
  },
  "Qdrant": {
    "url": "http://localhost:6333",
    "ApiKey": "your_qdrant_api_key"
  }
}
```

4. 运行后端

```bash
dotnet run
```

API 文档地址: `http://localhost:5000/swagger`

### 前端配置

1. 进入前端目录

```bash
cd aireport-web
```

2. 安装依赖

```bash
npm install
```

3. 配置 API 地址

在 `vite.config.js` 或环境变量中配置后端 API 地址

4. 启动开发服务器

```bash
npm run dev
```

访问地址: `http://localhost:5173`

---

## API 文档

### 认证相关

| 方法 | 路径 | 说明 |
|------|------|------|
| POST | /api/auth/register | 用户注册 |
| POST | /api/auth/login | 用户登录 |
| POST | /api/auth/logout | 用户登出 |

### 报表对话

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | /api/report/sessions | 获取会话列表 |
| POST | /api/report/sessions | 创建新会话 |
| GET | /api/report/{id}/messages | 获取会话消息 |
| POST | /api/report/{id}/messages | 发送消息 |

### 数据源管理

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | /api/data-source | 获取数据源列表 |
| POST | /api/data-source | 创建数据源 |
| GET | /api/data-source/{id}/schema | 获取数据源架构 |

---

## 配置说明

### AI 模型配置

当前支持以下 AI 提供商：

- **GLM** (智谱 AI) - 推荐，支持 glm-4.7 等模型
- **QWen** (通义千问) - 阿里云大模型服务
- **OpenAI** - 可通过 OpenAI SDK 适配

### 数据源配置

支持连接以下数据库类型：

- MySQL
- SQL Server
- PostgreSQL (需额外配置)

---

## 开发指南

### 后端开发

```bash
# 恢复依赖
dotnet restore

# 构建项目
dotnet build

# 运行测试
dotnet test
```

### 前端开发

```bash
# 开发模式
npm run dev

# 构建生产版本
npm run build

# 代码检查
npm run lint
```

---

## 路线图

- [ ] 支持更多数据库类型 (PostgreSQL, MongoDB)
- [ ] 报表导出功能 (PDF, Excel)
- [ ] 数据源连接池管理
- [ ] 多租户支持
- [ ] 报表模板系统
- [ ] 权限管理系统

---

## 贡献指南

欢迎提交 Issue 和 Pull Request！

1. Fork 本仓库
2. 创建特性分支 (`git checkout -b feat/AmazingFeature`)
3. 提交更改 (`git commit -m 'Add some AmazingFeature'`)
4. 推送到分支 (`git push origin feat/AmazingFeature`)
5. 开启 Pull Request

---

## 许可证

本项目采用 MIT 许可证 - 详见 [LICENSE](LICENSE) 文件

---

## 联系方式

如有问题或建议，请通过以下方式联系：

- 提交 Issue
- 发送邮件至: your-email@example.com

---

## 致谢

感谢以下开源项目：

- [Semantic Kernel](https://github.com/microsoft/semantic-kernel)
- [Qdrant](https://github.com/qdrant/qdrant)
- [ECharts](https://echarts.apache.org/)
- [React](https://react.dev/)
