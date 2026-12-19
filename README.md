<div align="center">

# 📦 InventarioApi
**Microservicio RESTful de Gestión de Inventario construido con .NET 10, Clean Architecture, DDD, Docker y PostgreSQL.**
</div>

---

## 📋 Descripción General

**InventarioApi** es un microservicio backend diseñado bajo principios de **Domain-Driven Design (DDD)** y **Clean Architecture**, optimizado para un bajo consumo de memoria en entornos contenerizados y listo para despliegues multi-entorno (`dev`, `cert`, `prod`).

### ✨ Características Principales
* **Arquitectura Desacoplada:** Separación clara entre dominio, lógica de aplicación, infraestructura y presentación.
* **Persistencia Automatizada:** Integración con **PostgreSQL 16** mediante **Entity Framework Core** con ejecución automática de migraciones al iniciar el contenedor.
* **Optimización de Recursos:** Compilación multi-etapa (*multi-stage build*) sobre imágenes base **Alpine** y configuración de recolección de basura (*Workstation GC*) ideal para entornos con recursos limitados.
* **Listo para Orquestación:** Incluye orquestación local con **Docker Compose** y manifiestos declarativos con **Kustomize** para clústeres de Kubernetes.

---

## 🏗️ Arquitectura y Estructura del Proyecto

```text
InventarioApi/
├── deploy/                          # Manifiestos declarativos para Kubernetes (Kustomize)
│   ├── base/                        # Recursos base compartidos (Deployment, Service)
│   └── overlays/                    # Configuraciones específicas por ambiente
│       ├── dev/                     # Desarrollo (1 réplica, 256Mi RAM)
│       ├── cert/                    # Certificación (2 réplicas, 512Mi RAM)
│       └── prod/                    # Producción (3 réplicas, 1Gi RAM)
├── src/
│   ├── InventarioApi.Domain/        # Entidades de negocio e interfaces de repositorio (IRepository<T>)
│   ├── InventarioApi.Application/   # Servicios de aplicación, casos de uso y DTOs
│   ├── InventarioApi.Infrastructure/# AppDbContext, EfRepository<T>, configuraciones EF y Migraciones
│   └── InventarioApi.Api/           # Controladores REST, Swagger UI e inyección de dependencias
├── .dockerignore
├── .gitignore
├── Dockerfile                       # Imagen de producción multi-etapa (.NET 10 Alpine)
├── docker-compose.yml               # Orquestación local (API + PostgreSQL + Volúmenes)
├── InventarioApi.slnx               # Archivo de solución
└── README.md
```

---

## 🛠️ Stack Tecnológico

| Categoría | Tecnología | Uso en el proyecto |
| :--- | :--- | :--- |
| **Framework** | .NET 10 / ASP.NET Core | Desarrollo de API RESTful y pipeline HTTP |
| **ORM** | Entity Framework Core 10 | Mapeo objeto-relacional y migraciones *Code-First* |
| **Base de Datos** | PostgreSQL 16 (Alpine) | Persistencia relacional con volúmenes persistentes |
| **Documentación** | Swashbuckle (Swagger) | Interfaz interactiva de pruebas OpenAPI |
| **Contenedores** | Docker & Docker Compose | Empaquetado aislado y red interna entre servicios |
| **Orquestación** | Kubernetes (Kustomize) | Gestión de réplicas, límites de recursos y ambientes |

---

## ⚡ Guía de Inicio Rápido

### Prerrequisitos
* **Docker Engine** y **Docker Compose** instalados.
* *(Opcional para desarrollo fuera de contenedores)* **.NET 10 SDK** y la herramienta global `dotnet-ef`.

### 1. Clonar el repositorio
```bash
git clone https://github.com
cd InventarioApi
```

### 2. Levantar el entorno con Docker Compose
```bash
docker compose up -d --build
```
> **Nota:** Al arrancar por primera vez, la API ejecutará `db.Database.Migrate()` automáticamente, creando la base de datos `InventarioDb` y todas sus tablas en PostgreSQL.

### 3. Probar la API
Abre tu navegador e ingresa a la interfaz de Swagger:
* **Local:** `http://localhost:8080/swagger`
* **Red local (desde móvil u otro equipo en el mismo Wi-Fi):** `http://<IP-DE-TU-EQUIPO>:8080/swagger`

---

## 🗄️ Conexión a Base de Datos

Puedes conectarte desde cualquier cliente SQL (extensión **PostgreSQL de Microsoft en VS Code**, **DBeaver** o **pgAdmin**) utilizando los siguientes parámetros:

| Parámetro | Valor Local (Host) | Valor Red Interna (Docker) |
| :--- | :--- | :--- |
| **Host / Servidor** | `localhost` | `postgres-db` |
| **Puerto** | `5432` | `5432` |
| **Base de Datos** | `InventarioDb` | `InventarioDb` |
| **Usuario** | `admin` | `admin` |
| **Contraseña** | `AdminPassword123!` | `AdminPassword123!` |

---

## 🔌 Endpoints Principales

| Método | Ruta | Descripción |
| :--- | :--- | :--- |
| `GET` | `/api/productos` | Obtiene el listado completo de productos registrados |
| `GET` | `/api/productos/{id}` | Consulta el detalle de un producto por su `Guid` |
| `POST` | `/api/productos` | Registra un nuevo producto en el inventario |
| `PUT` | `/api/productos/{id}` | Actualiza la información de un producto existente |
| `DELETE` | `/api/productos/{id}` | Elimina un producto del sistema |

---

## 🧰 Comandos de Administración

### Docker Compose
```bash
# Recompilar y reiniciar tras cambios en el código
docker compose up -d --build

# Detener servicios conservando los datos en PostgreSQL
docker compose down

# Detener servicios y eliminar volúmenes (reinicio limpio de BD)
docker compose down -v

# Ver logs de la API en tiempo real
docker compose logs -f inventario-api

# Monitorear consumo de RAM y CPU de los contenedores
docker stats
```

### Entity Framework Core (Migraciones)
```bash
# Generar una nueva migración tras modificar entidades en Domain
dotnet ef migrations add NombreDelCambio \
  --project src/InventarioApi.Infrastructure \
  --startup-project src/InventarioApi.Api

# Aplicar migraciones pendientes manualmente
dotnet ef database update \
  --project src/InventarioApi.Infrastructure \
  --startup-project src/InventarioApi.Api
```

### Despliegue en Kubernetes (Kustomize)
```bash
# Desplegar en Desarrollo
kubectl apply -k deploy/overlays/dev

# Desplegar en Certificación
kubectl apply -k deploy/overlays/cert

# Desplegar en Producción
kubectl apply -k deploy/overlays/prod
```

---

## 👨‍💻 Autor

Desarrollado por **Miguel** — *Full Stack & Backend Software Engineer*
