# TalentoPlus API

Sistema de Gestión de Talento Humano con integración de IA (Google Gemini).

## 🚀 Características

- **Gestión de Empleados**: CRUD completo con importación desde CSV/Excel
- **Autenticación JWT**: Login y registro con tokens seguros
- **Generación de PDFs**: Hojas de vida con diseño profesional
- **Dashboard KPIs**: Métricas en tiempo real de empleados
- **Integración IA**: Consultas en lenguaje natural con Google Gemini
- **Email SMTP**: Notificaciones automáticas de bienvenida

## 🛠️ Tecnologías

- .NET 8.0 / ASP.NET Core Web API
- Entity Framework Core 9.0 + MySQL (Aiven)
- MailKit (SMTP), QuestPDF (PDFs), Google Gemini (IA)
- Docker + Docker Compose
- xUnit + Moq (Testing)

## ⚙️ Configuración

### 1. API Key de Google Gemini

1. Obtén tu API Key en [Google AI Studio](https://makersuite.google.com/app/apikey)
2. Configura la clave de una de estas formas:

**Opción A - appsettings.json:**
```json
{
  "GeminiSettings": {
    "ApiKey": "tu-api-key-aqui",
    "Model": "gemini-pro"
  }
}
```

**Opción B - Variable de entorno:**
```bash
export GEMINI_API_KEY="tu-api-key-aqui"
```

### 2. Base de Datos MySQL

La conexión a MySQL (Aiven) se configura mediante:

**Opción A - appsettings.json:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tu-host;Port=puerto;Database=db;Uid=user;Pwd=pass;SslMode=Required;"
  }
}
```

**Opción B - Variable de entorno:**
```bash
export ConnectionStrings__DefaultConnection="Server=...;SslMode=Required;"
```

## 🐳 Docker

### Ejecutar con Docker Compose

```bash
# Configurar variables de entorno
export ConnectionStrings__DefaultConnection="Server=mysql-739e514-tekazp-72b8.j.aivencloud.com;Port=24308;Database=talentoplus;Uid=avnadmin;Pwd=AVNS_PafylCF01yaOZ6rmnbc;SslMode=Required;"
export GEMINI_API_KEY="tu-api-key"

# Construir y ejecutar
docker-compose up --build

# O en segundo plano
docker-compose up -d --build
```

### Acceso a la API

- **API Base**: http://localhost:5000
- **Swagger**: http://localhost:5000/swagger

## 📚 Endpoints Principales

| Método | Endpoint | Descripción | Auth |
|--------|----------|-------------|------|
| POST | `/api/auth/registro` | Registrar empleado | No |
| POST | `/api/auth/login` | Obtener JWT | No |
| POST | `/api/import/upload` | Importar CSV/Excel | No |
| GET | `/api/dashboard/resumen` | KPIs Dashboard | No |
| POST | `/api/ai/ask` | Pregunta a IA | No |
| GET | `/api/empleados/{doc}/pdf` | PDF Empleado | JWT |
| GET | `/api/me/cv` | Mi CV | JWT |

## 📝 Ejemplos de Uso (JSON)

### 1. Crear Departamento
**POST** `/api/departamentos`
```json
{
  "nombre": "Tecnología"
}
```

### 2. Registrar Empleado
**POST** `/api/auth/registro`
```json
{
  "documento": "123456789",
  "nombres": "Juan",
  "apellidos": "Perez",
  "fechaNacimiento": "1990-05-15T00:00:00",
  "direccion": "Calle 123 # 45-67",
  "telefono": "3001234567",
  "email": "juan.perez@example.com",
  "cargo": "Desarrollador Senior",
  "salario": 5000000,
  "fechaIngreso": "2024-01-01T00:00:00",
  "estado": "Activo",
  "nivelEducativo": "Profesional",
  "perfilProfesional": "Desarrollador Full Stack con 5 años de experiencia en .NET y React.",
  "departamentoId": 1
}
```

### 3. Login
**POST** `/api/auth/login`
```json
{
  "documento": "123456789",
  "email": "juan.perez@example.com"
}
```

### 4. Consultar IA
**POST** `/api/ai/ask`
```json
{
  "question": "¿Cuál es el salario promedio del departamento de Tecnología?"
}
```

## 🧪 Ejecutar Tests

```bash
# Ejecutar todos los tests
dotnet test

# Con cobertura
dotnet test --collect:"XPlat Code Coverage"
```

## 🏗️ Desarrollo Local

```bash
# Restaurar dependencias
dotnet restore

# Aplicar migraciones
dotnet ef database update --project TalentoPlus.Infrastructure --startup-project TalentoPlus.API

# Ejecutar API
dotnet run --project TalentoPlus.API
```

## 📁 Estructura del Proyecto

```
TalentoPlus/
├── TalentoPlus.Domain/         # Entidades y Repositorios (interfaces)
├── TalentoPlus.Application/    # Servicios y DTOs
├── TalentoPlus.Infrastructure/ # EF Core, Repositorios (impl)
├── TalentoPlus.API/            # Controladores, Program.cs
├── TalentoPlus.Tests/          # Unit + Integration Tests
├── Dockerfile
└── docker-compose.yml
```

## 📄 Licencia

MIT License
