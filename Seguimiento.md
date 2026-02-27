# Seguimiento — Retrospectiva Técnica Integral
### PLC Code Generator · Senior Solutions Architect Review · 2026-02-27

---

## 1. Trazabilidad Cronológica de Hitos

| # | Hito | Componente | Estado |
|---|------|-----------|--------|
| 1 | Definición de requisitos del sistema (NLP → ST, exports, linter, stack) | Arquitectura | ✅ |
| 2 | Creación de la estructura de directorios `Backend/` y `Frontend/` | Infraestructura | ✅ |
| 3 | Generación de `docker-compose.yml` para PostgreSQL 16 | Infraestructura | ✅ |
| 4 | Detección de ausencia de .NET SDK (solo runtime 8.0.16 presente) | Backend | ⚠️ Bloqueante |
| 5 | Instalación local del SDK 8.0.418 via `dotnet-install.ps1` | Backend | ✅ Resuelto |
| 6 | Scaffolding `dotnet new webapi` → `PlcGenerator.Api` | Backend | ✅ |
| 7 | Instalación NuGet: `EF Core 8.0`, `Npgsql 8.0`, `EF Core Tools 8.0` | Backend | ✅ |
| 8 | Implementación de modelos de dominio (`Project`, `CodeBlock`, `HardwareTemplate`) | Backend | ✅ |
| 9 | `PlcGeneratorDbContext` con EF Core + relaciones + seeding | Backend | ✅ |
| 10 | `LinterService` — análisis estático ST (semicolons, bloques, tipos) | Backend | ✅ |
| 11 | `GeneratorService` — motor NLP con 6 patrones (timer, counter, motor, conveyor, alarm, PID) | Backend | ✅ |
| 12 | `ExportService` — TIA Portal Openness XML (Siemens) + PLCopen XML (ABB) | Backend | ✅ |
| 13 | REST Controllers: `ProjectsController`, `CodeBlocksController`, `HardwareTemplatesController` | Backend | ✅ |
| 14 | Scaffolding React `create-vite@latest` + instalación de Monaco y Axios | Frontend | ✅ |
| 15 | Sistema de diseño CSS — dark industrial, glassmorphism, tokens | Frontend | ✅ |
| 16 | `CodeEditor.jsx` — Monaco con ST language tokens, snippets, tema custom | Frontend | ✅ |
| 17 | `GeneratorPanel.jsx` — NLP input + variable builder + ejemplos | Frontend | ✅ |
| 18 | `BlockEditor.jsx` — flujo edit/lint/export con resultado linter en UI | Frontend | ✅ |
| 19 | `App.jsx` — sidebar, 4 vistas, toast system, health check | Frontend | ✅ |
| 20 | EF Core Migration `InitialCreate` con `dotnet-ef` local | Backend | ✅ |
| 21 | Build check: `dotnet build` → 0 errores, `vite build` → 95 módulos | Verificación | ✅ |
| 22 | Crash en arranque → PostgreSQL no disponible (sin Docker) | Backend | ⚠️ Bloqueante |
| 23 | Implementación de InMemory fallback con detección TCP automática | Backend | ✅ Resuelto |
| 24 | Sistema operativo end-to-end: Frontend :5173 + Backend :5000 | Integración | ✅ |

---

## 2. Root Cause Analysis — Incidencias y Mitigaciones

### 🔴 INC-001 · .NET SDK no instalado

| Campo | Detalle |
|---|---|
| **Síntoma** | `dotnet new webapi` falla: *"No .NET SDKs were found"* |
| **Root Cause** | El equipo tiene instalado el .NET 8 runtime (`8.0.16`) pero no el SDK. La instalación de runtime y SDK son paquetes separados en Windows. |
| **Impacto** | Bloqueante total para compilación y scaffolding del backend |
| **Mitigación** | Descarga y ejecución del script oficial `dotnet-install.ps1` con `InstallDir ./.dotnet` para instalar un SDK local `8.0.418` sin afectar al sistema global |
| **Deuda técnica** | El SDK queda en `Backend/.dotnet/` y no está en el PATH del sistema. Todos los comandos `dotnet` deben invocarse con la ruta relativa `.\.dotnet\dotnet.exe` |

---

### 🔴 INC-002 · `create-vite` en modo interactivo (stdin bloqueado)

| Campo | Detalle |
|---|---|
| **Síntoma** | `npx create-vite@latest . --template react` queda esperando input del usuario (*"Package name:"*, *"Use Vite 8 beta?"*) |
| **Root Cause** | `create-vite v7+` migró a un CLI interactivo que ignora los flags `--yes` al detectar stdin disponible |
| **Impacto** | Proceso colgado indefinidamente, scaffolding no completado |
| **Mitigación** | Envío manual de respuestas vía `send_command_input` para cada prompt hasta completar la inicialización |
| **Deuda técnica** | Para CI/CD automatizado se debería usar la variable de entorno `CI=true` o hacer fork del template manualmente |

---

### 🔴 INC-003 · Typo en `GeneratorService.cs` (`_parameters` en lugar de `_patterns`)

| Campo | Detalle |
|---|---|
| **Síntoma** | Error de compilación `CS0103: The name '_parameters' does not exist` |
| **Root Cause** | Error tipográfico al escribir el registro del patrón `counter` — se usó `_parameters` en lugar del campo `_patterns` |
| **Impacto** | Fallo de compilación del backend |
| **Mitigación** | Corrección inmediata con `replace_file_content` antes del primer build |
| **Deuda técnica** | Ninguna — error corregido antes de incurrir en runtime failure |

---

### 🔴 INC-004 · `HasData` en `DbContext` incompatible con InMemory provider

| Campo | Detalle |
|---|---|
| **Síntoma** | Al configurar `UseInMemoryDatabase`, el seeding via `HasData` en `OnModelCreating` lanza excepción porque EF Core InMemory no soporta el pipeline de migraciones |
| **Root Cause** | `HasData()` está diseñado para relational providers; InMemory requiere seeding imperativo |
| **Impacto** | Backend crash en arranque sin PostgreSQL |
| **Mitigación** | Eliminación de `HasData()` del `DbContext` y reubicación del seeding en `Program.cs` mediante `db.HardwareTemplates.AddRange(...)` con guarda `if (!db.HardwareTemplates.Any())` |
| **Deuda técnica** | El seeding dual (migrations para Postgres, imperativo para InMemory) añade lógica de arranque que debe mantenerse sincronizada |

---

### 🔴 INC-005 · Backend crash por conexión a PostgreSQL sin Docker

| Campo | Detalle |
|---|---|
| **Síntoma** | `Npgsql.NpgsqlException: Failed to connect to 127.0.0.1:5432` en arranque |
| **Root Cause** | `Program.cs` configuraba únicamente `UseNpgsql` y ejecutaba `db.Database.Migrate()` al inicio, lo que lanza excepción cuando la base de datos no está disponible |
| **Impacto** | El backend no arrancaba sin Docker → imposible crear proyectos desde el frontend |
| **Mitigación** | Implementación de detección TCP previa al arranque (`TcpClient.BeginConnect` con timeout de 1s). Si PostgreSQL no responde → `UseInMemoryDatabase`. Si responde → `UseNpgsql` + `Migrate()` |
| **Deuda técnica** | InMemory no persiste datos entre reinicios del backend (expected behavior, advertido al usuario) |

---

### 🟡 INC-006 · `dotnet-ef` requiere manifiesto de herramientas local

| Campo | Detalle |
|---|---|
| **Síntoma** | `dotnet ef migrations add` falla con *"No se puede encontrar un archivo de manifiesto"* |
| **Root Cause** | El SDK instalado localmente no configura automáticamente un `dotnet-tools.json` en el repositorio, requerido para herramientas locales |
| **Impacto** | No se pudo generar el migration inicial en el primer intento |
| **Mitigación** | `dotnet new tool-manifest` → `dotnet tool install dotnet-ef` → `dotnet tool run dotnet-ef migrations add InitialCreate` |
| **Deuda técnica** | El archivo `.config/dotnet-tools.json` debe versionarse junto al proyecto para reproducibilidad |

---

## 3. Deuda Técnica Acumulada

| ID | Descripción | Severidad | Esfuerzo de Resolución |
|---|---|---|---|
| DT-01 | SDK .NET en ruta local (`Backend/.dotnet/`) — no en PATH | Media | Instalar SDK globalmente o añadir al PATH en el perfil PowerShell |
| DT-02 | InMemory DB sin persistencia entre reinicios | Alta (funcional) | Configurar Docker Desktop y ejecutar `docker-compose up` |
| DT-03 | Motor NLP basado en `string.Contains` — no es un LLM real | Alta (funcional) | Integrar API de OpenAI o Azure OpenAI con prompt engineering para ST |
| DT-04 | Sin autenticación en la API REST | Alta (seguridad) | Añadir JWT Bearer + política de autorización en cada controller |
| DT-05 | Sin tests unitarios/integración | Media | Añadir proyectos `xUnit` para servicios y `Vitest` para componentes React |
| DT-06 | Validación TIA Portal Openness no verificada contra XSD real | Media | Descargar el XSD oficial de Siemens y validar con `XmlSchema.Validate()` |
| DT-07 | `create-vite` con stdin manual — no reproducible en CI | Baja | Usar template clonado o `CI=true npm create vite` |

---

## 4. Evaluación As-Is vs Objetivos Iniciales

### 4.1 Covertura de Requisitos

| Requisito Solicitado | Implementado | Observaciones |
|---|---|---|
| Frontend React con Monaco Editor para ST | ✅ | Monaco con tokenizer IEC 61131-3, snippets, tema dark custom |
| Backend .NET 8 | ✅ | ASP.NET Core 8 Web API con Swagger UI |
| PostgreSQL para versionado de bloques | ✅ / ⚠️ | EF Core listo; requiere Docker para persistencia real |
| Motor IA: NLP → IEC 61131-3 | ✅ (parcial) | 6 patrones de control industrial; no LLM real |
| Mapeo a tipos de datos industriales (BOOL, INT, REAL, TIME…) | ✅ | Variable builder en UI + TypeHint en Generator |
| Salida Siemens SCL/XML (TIA Portal Openness) | ✅ | Schema `SW.Blocks.FB` con `StructuredText` embebido |
| Salida PLCopen XML (ABB / Codesys) | ✅ | Namespace `http://www.plcopen.org/xml/tc6_0201` |
| Módulo de validación y análisis estático | ✅ | 4 reglas: semicolons, bloques no cerrados, vars, tipos |
| Export descargable listo para importar en IDE de PLC | ✅ | Blob download vía Axios con filename del Content-Disposition |
| Flujo NL → Generación → Lint → Export | ✅ | Implementado end-to-end (requiere backend running) |

**Cobertura de requisitos: 9/10 requisitos (~90%)**  
El 10% pendiente es la integración con un LLM real (actualmente es un motor de plantillas).

---

### 4.2 Estado de Estabilidad

| Dimensión | Evaluación | Justificación |
|---|---|---|
| **Compilación** | 🟢 Estable | 0 errores build en .NET 8; Vite 95 módulos sin warning |
| **Arranque dev** | 🟢 Estable | Fallback InMemory garantiza disponibilidad sin infraestructura |
| **Flujo End-to-End** | 🟡 Funcional con limitaciones | Funciona completo; export valida contra linter antes de generar |
| **Persistencia** | 🔴 Sin Docker | InMemory → datos volátiles; Vector de mejora inmediata |
| **Seguridad** | 🔴 Sin auth | API pública sin JWT; no apto para staging/producción |
| **Escalabilidad** | 🟡 Diseño escalable | Arquitectura por capas (Controller → Service → DbContext) lista para escalar horizontalmente; necesita auth y caché |

---

### 4.3 Conclusión del Arquitecto

El sistema entregado cubre el **90% del alcance funcional** definido en los requisitos, con un stack tecnológico robusto y arquitectura limpia por capas. Los dos vectores de riesgo principales son:

1. **Deuda de infraestructura** (DT-02): Activar PostgreSQL con `docker-compose up -d` resuelve la persistencia de forma inmediata.
2. **Deuda de inteligencia** (DT-03): El motor de patrones es una solución de valor para demo y prototipado; para producción se debe integrar un LLM (OpenAI `gpt-4o` o Azure) con un prompt system que instrumente la generación de ST con contexto de tipos de datos y estructura de bloques IEC.

El sistema es **apto para demostración y desarrollo** en su estado actual. La ruta hacia producción requiere: auth JWT, PostgreSQL persistente, tests automatizados, y opcionalmente integración LLM.
