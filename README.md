<div align="center">

# ⚙️ PLC Code Generator

### AI-Powered IEC 61131-3 Structured Text Generator for Industrial PLCs

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![React](https://img.shields.io/badge/React-18-61DAFB?style=for-the-badge&logo=react)](https://react.dev/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-336791?style=for-the-badge&logo=postgresql)](https://www.postgresql.org/)
[![IEC 61131-3](https://img.shields.io/badge/IEC_61131--3-Structured_Text-009999?style=for-the-badge)](https://en.wikipedia.org/wiki/IEC_61131-3)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=for-the-badge)](LICENSE)

**Transform natural language descriptions into validated, ready-to-import PLC control code.**  
Supports Siemens TIA Portal (SCL/XML) and ABB Automation Builder / Codesys (PLCopen XML).

[🌐 Live Demo](https://sspezado.github.io/plc-code-generator) · [📖 Docs](#documentation) · [🚀 Quick Start](#quick-start) · [🐛 Issues](https://github.com/SSpezado/plc-code-generator/issues)

</div>

---

## 📋 Table of Contents

- [Overview](#overview)
- [Screenshots](#screenshots)
- [Architecture](#architecture)
- [Features](#features)
- [Tech Stack](#tech-stack)
- [Quick Start](#quick-start)
- [Usage Guide](#usage-guide)
- [API Reference](#api-reference)
- [Export Formats](#export-formats)
- [Roadmap](#roadmap)
- [Contributing](#contributing)
- [License](#license)

---

## Overview

**PLC Code Generator** is a full-stack web application that bridges the gap between automation engineers and IEC 61131-3 programming. By describing control logic in plain language (English or Spanish), the AI engine generates production-ready **Structured Text (ST)** code that can be directly imported into:

- **Siemens TIA Portal** via TIA Portal Openness XML
- **ABB Automation Builder** and **Codesys** via PLCopen XML TC6_0201

The built-in static linter validates the generated code for IEC 61131-3 compliance before allowing export, ensuring that the downloaded file is syntactically correct and ready for compilation inside the PLC engineering environment.

---

## Screenshots

> _Start the app and take your own screenshots! Run `npm run dev` in `Frontend/` and navigate to http://localhost:5173_

---

## Architecture

```
┌─────────────────────────────────────────────────────────┐
│                  Browser (React App)                     │
│  ┌──────────────┐  ┌───────────────┐  ┌─────────────┐  │
│  │ Monaco Editor│  │Generator Panel│  │ Block Editor │  │
│  │  (ST syntax) │  │ (NLP prompt) │  │(Lint + Export│  │
│  └──────────────┘  └───────────────┘  └─────────────┘  │
└─────────────────────────┬───────────────────────────────┘
                          │ REST API (HTTP/JSON)
┌─────────────────────────▼───────────────────────────────┐
│              .NET 8 Web API (ASP.NET Core)               │
│  ┌────────────────┐  ┌──────────────┐  ┌─────────────┐  │
│  │ LinterService  │  │GeneratorSvc  │  │ ExportService│  │
│  │ (ST Analysis) │  │(NLP→ST engine│  │(XML Generator│  │
│  └────────────────┘  └──────────────┘  └─────────────┘  │
│                         EF Core 8                        │
└─────────────────────────┬───────────────────────────────┘
                          │
        ┌─────────────────▼──────────────────┐
        │     PostgreSQL 16 (Docker)          │
        │  Projects · CodeBlocks · Versions   │
        │      · HardwareTemplates            │
        └─────────────────────────────────────┘
```

> **⚠️ No Docker?** The backend auto-detects PostgreSQL availability and falls back to an **in-memory database** — perfect for local development and demos.

---

## Features

| Feature | Description |
|---|---|
| 🤖 **AI Code Generation** | Describe control logic in natural language → get IEC 61131-3 ST code |
| 🎨 **Monaco Editor** | Full syntax highlighting, autocomplete, and code snippets for Structured Text |
| ✅ **Static Linter** | Detects missing semicolons, unclosed blocks, undeclared variables, and type mismatches |
| 📦 **Multi-Vendor Export** | Siemens TIA Portal XML and ABB/Codesys PLCopen XML |
| 🗂️ **Project Management** | Organize code blocks into projects with full revision history |
| 🔄 **Version Control** | Every edit creates a snapshot with change notes |
| 🖥️ **Hardware Templates** | Pre-configured templates for Siemens S7-1500 and ABB AC500 |
| 🌑 **Dark Industrial UI** | Premium glassmorphism dark theme optimized for industrial engineers |

### Supported Control Patterns

The AI engine recognizes and generates complete function blocks for:
- ⏱️ **Timers** (TON, TOF)
- 🔢 **Counters** (CTU, CTD)
- 🏭 **Conveyor Belt Control**
- ⚡ **Motor Control** (with overload protection)
- 🚨 **Alarm Management** (with latching and acknowledge)
- 🌡️ **PID Controllers** (temperature, pressure, flow)

---

## Tech Stack

### Backend
| Technology | Version | Purpose |
|---|---|---|
| **ASP.NET Core** | 8.0 | REST Web API |
| **Entity Framework Core** | 8.0.0 | ORM + Migrations |
| **Npgsql** | 8.0.0 | PostgreSQL driver |
| **EF Core InMemory** | 8.0.0 | Dev fallback without Docker |
| **Swashbuckle (Swagger)** | — | API documentation |

### Frontend
| Technology | Version | Purpose |
|---|---|---|
| **React** | 18 | UI framework |
| **Vite** | 7 | Build tool + dev server |
| **Monaco Editor** | latest | Code editor (VS Code engine) |
| **Axios** | latest | HTTP client |

### Infrastructure
| Technology | Purpose |
|---|---|
| **PostgreSQL 16** | Persistent data storage |
| **Docker Compose** | Database containerization |

---

## Quick Start

### Prerequisites

- [Node.js](https://nodejs.org/) 18+
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) _(optional — app works without it)_
- .NET 8 Runtime _(SDK included locally in `Backend/.dotnet/`)_

### 1. Clone the Repository

```bash
git clone https://github.com/SSpezado/plc-code-generator.git
cd plc-code-generator
```

### 2. Start the Database (optional but recommended)

```bash
docker-compose up -d
```

> Without Docker, the app automatically uses an in-memory database. Data will not persist between restarts.

### 3. Start the Backend

```bash
cd Backend
.\.dotnet\dotnet.exe run --urls http://localhost:5000
```

The API will be available at `http://localhost:5000`.
Swagger UI: `http://localhost:5000/swagger`

### 4. Start the Frontend

```bash
cd Frontend
npm install
npm run dev
```

Open **http://localhost:5173** in your browser. 🚀

---

## Usage Guide

### Creating Your First PLC Block

1. **Create a Project** — Click `+` in the sidebar and name your project (e.g., `"Bottling Line Control"`)
2. **Describe the Logic** — In the Generator panel, type what you want, for example:
   > _"Create a conveyor belt control with start, stop and emergency stop buttons"_
3. **Select the Vendor** — Choose Siemens (TIA Portal) or ABB (Automation Builder)
4. **Generate** — Click ⚡ **Generate Structured Text**
5. **Review & Edit** — The Monaco editor shows the generated ST code. Edit freely.
6. **Lint** — Click 🔍 **Lint** to validate IEC 61131-3 compliance
7. **Export** — Click 📦 **Export** to download the XML file ready for import

### Example Prompts

```
"Create a timer that activates a pump output for 30 seconds after a start signal"
"Design a motor control function block with overload protection"
"Build a PID temperature controller with 0-100% output range"
"Implement an alarm that latches on high pressure and requires operator acknowledge"
```

---

## API Reference

Base URL: `http://localhost:5000/api`

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/projects` | List all projects |
| `POST` | `/projects` | Create a project |
| `DELETE` | `/projects/{id}` | Delete a project |
| `POST` | `/codeblocks/generate` | Generate ST from NLP prompt |
| `POST` | `/codeblocks/{id}/lint` | Run static analysis |
| `PUT` | `/codeblocks/{id}` | Update a block (creates version) |
| `GET` | `/codeblocks/{id}/export` | Download XML export file |
| `GET` | `/hardwaretemplates` | List hardware templates |

Full interactive documentation available at `http://localhost:5000/swagger`.

---

## Export Formats

### Siemens TIA Portal (SCL/XML)
Compatible with **TIA Portal V16+** via the **Openness API**.

```xml
<Document>
  <Engineering version="V19"/>
  <SW.Blocks.FB>
    <AttributeList>
      <ProgrammingLanguage>SCL</ProgrammingLanguage>
      <NetworkSource>
        <StructuredText><![CDATA[
          (* Your generated ST code *)
        ]]></StructuredText>
      </NetworkSource>
    </AttributeList>
  </SW.Blocks.FB>
</Document>
```

### ABB / Codesys (PLCopen XML)
Compatible with **ABB Automation Builder**, **Codesys 3.5+**, and any IEC 61131-3 environment supporting PLCopen XML TC6_0201.

```xml
<project xmlns="http://www.plcopen.org/xml/tc6_0201">
  <types>
    <pous>
      <pou name="FB_Generated" pouType="functionBlock">
        <body><ST><xhtml><![CDATA[ ... ]]></xhtml></ST></body>
      </pou>
    </pous>
  </types>
</project>
```

---

## Project Structure

```
plc-code-generator/
├── Backend/                    # .NET 8 Web API
│   ├── Controllers/            # REST endpoints
│   ├── Data/                   # EF Core DbContext + Migrations
│   ├── Models/                 # Domain entities
│   ├── Services/
│   │   ├── LinterService.cs    # ST static analysis
│   │   ├── GeneratorService.cs # NLP → ST engine
│   │   └── ExportService.cs    # XML generation
│   ├── Program.cs              # App entry point + DI
│   └── appsettings.json        # Config (connection string)
├── Frontend/                   # React 18 + Vite
│   └── src/
│       ├── components/
│       │   ├── CodeEditor.jsx  # Monaco + ST language
│       │   ├── GeneratorPanel.jsx
│       │   └── BlockEditor.jsx
│       ├── App.jsx             # Main shell
│       ├── api.js              # Axios client
│       └── index.css           # Design system
├── docs/                       # GitHub Pages static site
├── docker-compose.yml          # PostgreSQL 16
├── Seguimiento.md              # Technical retrospective
└── README.md
```

---

## Roadmap

- [ ] 🤖 **Real LLM Integration** — OpenAI / Azure OpenAI for context-aware ST generation
- [ ] 🔐 **JWT Authentication** — Secure API with role-based access
- [ ] 🧪 **Automated Testing** — xUnit (backend) + Vitest (frontend)
- [ ] ✅ **XSD Validation** — Validate against official TIA Portal Openness and PLCopen schemas
- [ ] 🐳 **Full Docker Compose** — Single `docker-compose up` for all services
- [ ] 📊 **Code Metrics** — Complexity analysis and best practices suggestions

---

## Contributing

Contributions are welcome! Please:

1. Fork the repository
2. Create your feature branch: `git checkout -b feature/my-feature`
3. Commit your changes: `git commit -m 'feat: add my feature'`
4. Push to the branch: `git push origin feature/my-feature`
5. Open a Pull Request

---

## License

This project is licensed under the **MIT License** — see the [LICENSE](LICENSE) file for details.

---

<div align="center">

Made with ❤️ for the **industrial automation** community  
**Stack**: .NET 8 · React 18 · Monaco Editor · PostgreSQL · IEC 61131-3

</div>
