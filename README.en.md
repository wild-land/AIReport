# AIReport

An intelligent reporting system powered by AI, allowing users to generate data analysis reports through natural language conversations.

<div align="center">

![.NET](https://img.shields.io/badge/.NET-10.0-purple)
![React](https://img.shields.io/badge/React-19.2.0-blue)
![License](https://img.shields.io/badge/License-MIT-green)

English | [简体中文](README.md)

</div>

---

## Overview

AIReport is an intelligent report generation system with a frontend-backend separated architecture. It integrates cutting-edge AI technologies such as Semantic Kernel and vector databases. Users simply describe their requirements in natural language, and the system automatically understands and generates corresponding data analysis reports and visualizations.

### Key Features

- Natural Language Interaction - Generate reports through conversation, no SQL writing required
- Multi-turn Conversation Memory - Supports context understanding for continuous follow-up queries
- Real-time Data Visualization - Dynamic chart display powered by ECharts
- Multi-datasource Support - MySQL, SQL Server, and more
- AI Model Extensibility - Supports QWen, GLM, and other large language models
- Vector Memory Storage - Semantic search capability powered by Qdrant

---

## Tech Stack

### Backend

| Technology | Version | Description |
|------------|---------|-------------|
| .NET | 10.0 | Core Framework |
| ASP.NET Core Web API | - | RESTful API |
| SqlSugarCore | 5.1.4 | ORM Framework |
| Semantic Kernel | 1.68.0 | AI Orchestration Framework |
| Qdrant.Client | 1.16.1 | Vector Database Client |
| BCrypt.Net-Next | 4.0.3 | Password Encryption |

### Frontend

| Technology | Version | Description |
|------------|---------|-------------|
| React | 19.2.0 | UI Framework |
| Vite | 7.2.4 | Build Tool |
| React Router | 7.12.0 | Routing |
| ECharts | 6.0.0 | Data Visualization |

---

## Project Structure

```
AIReport/
├── Controllers/              # API Controllers
│   ├── AuthController.cs    # Authentication
│   ├── ReportController.cs  # Report/Chat Core
│   ├── DataSourceController.cs
│   └── AliasController.cs   # Alias Management
├── Models/                   # Data Models
│   ├── Api/                 # API Transfer Models
│   ├── Entities/            # Database Entities
│   └── DSL/                 # Domain Specific Language
├── Services/                 # Business Service Layer
│   ├── AIService.cs         # AI Core Service
│   ├── DSL/                 # DSL Parser
│   ├── Qdrant/              # Vector Database Service
│   └── VectorMemoryService.cs
├── Prompts/                  # AI Prompt Templates
├── Schema/                   # Database Schema Files
├── Program.cs               # Application Entry
├── appsettings.json         # Configuration File

aireport-web/
├── src/
│   ├── components/          # React Components
│   │   ├── common/         # Common Components
│   │   ├── ChatArea.jsx    # Chat Area
│   │   ├── DataVisualizer.jsx
│   │   └── DataSourceList.jsx
│   ├── api.js              # API Service Wrapper
│   ├── App.jsx             # Main App Component
│   └── main.jsx            # Entry File
├── public/
├── package.json
└── vite.config.js
```

---

## Quick Start

### Prerequisites

- .NET 10.0 SDK
- Node.js 18+
- MySQL 8.0+
- Qdrant (Optional, for vector memory)

### Backend Setup

1. Clone the repository

```bash
git clone https://github.com/yourusername/AIReport.git
cd AIReport
```

2. Configure Database

Execute SQL files in the `Schema/` directory:

```bash
mysql -u root -p < Schema/table.sql
mysql -u root -p < Schema/t_user.sql
```

3. Configure `appsettings.json`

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

4. Run Backend

```bash
dotnet run
```

API Documentation: `http://localhost:5000/swagger`

### Frontend Setup

1. Navigate to frontend directory

```bash
cd aireport-web
```

2. Install Dependencies

```bash
npm install
```

3. Configure API Address

Configure backend API address in `vite.config.js` or environment variables

4. Start Development Server

```bash
npm run dev
```

Access at: `http://localhost:5173`

---

## API Documentation

### Authentication

| Method | Path | Description |
|--------|------|-------------|
| POST | /api/auth/register | User Registration |
| POST | /api/auth/login | User Login |
| POST | /api/auth/logout | User Logout |

### Report/Chat

| Method | Path | Description |
|--------|------|-------------|
| GET | /api/report/sessions | Get Session List |
| POST | /api/report/sessions | Create New Session |
| GET | /api/report/{id}/messages | Get Session Messages |
| POST | /api/report/{id}/messages | Send Message |

### Data Source Management

| Method | Path | Description |
|--------|------|-------------|
| GET | /api/data-source | Get Data Source List |
| POST | /api/data-source | Create Data Source |
| GET | /api/data-source/{id}/schema | Get Data Source Schema |

---

## Configuration

### AI Model Configuration

Currently supports the following AI providers:

- **GLM** (Zhipu AI) - Recommended, supports glm-4.7 and other models
- **QWen** (Tongyi Qianwen) - Alibaba Cloud Large Language Model Service
- **OpenAI** - Can be adapted via OpenAI SDK

### Data Source Configuration

Supports connecting to the following database types:

- MySQL
- SQL Server
- PostgreSQL (Requires additional configuration)

---

## Development Guide

### Backend Development

```bash
# Restore dependencies
dotnet restore

# Build project
dotnet build

# Run tests
dotnet test
```

### Frontend Development

```bash
# Development mode
npm run dev

# Build for production
npm run build

# Code linting
npm run lint
```

---

## Roadmap

- [ ] Support more database types (PostgreSQL, MongoDB)
- [ ] Report export functionality (PDF, Excel)
- [ ] Data source connection pool management
- [ ] Multi-tenant support
- [ ] Report template system
- [ ] Permission management system

---

## Contributing

Issues and Pull Requests are welcome!

1. Fork this repository
2. Create a feature branch (`git checkout -b feat/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feat/AmazingFeature`)
5. Open a Pull Request

---

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details

---

## Contact

For questions or suggestions, please contact us via:

- Submit an Issue
- Email: your-email@example.com

---

## Acknowledgments

Thanks to the following open source projects:

- [Semantic Kernel](https://github.com/microsoft/semantic-kernel)
- [Qdrant](https://github.com/qdrant/qdrant)
- [ECharts](https://echarts.apache.org/)
- [React](https://react.dev/)
