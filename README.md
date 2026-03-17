# NoteIT

Diario de apuntes para Ingenieros de Soporte / Help Desk. Registra problemas de usuarios, convierte anotaciones en tickets de Autotask y consulta con IA usando el contexto de tus notas.

## Funcionalidades

- **Bloques de notas**: Crea bloques y anotaciones con un botón **+**.
- **Conversión a tickets**: Convierte una anotación en ticket de Autotask (Company, Resource, Contact, Estado, Prioridad, Due Date).
- **IA para tickets**: Opción de usar IA para generar una descripción clara y pasos a realizar a partir de una anotación breve.
- **Consulta IA (estilo Copilot)**: Pregunta sobre tus anotaciones; la IA usa el contexto del bloque y guarda la conversación en memoria para respuestas más certeras.
- **Módulo Tickets**: Lista de tickets creados desde anotaciones, con sincronización de estado desde Autotask.
- **Historial**: Tickets filtrados por estado. Solo se muestran los estados: **Complete**, **Waiting vendor**, **Waiting Customer**, **In Progress**, **On Hold**. Los cerrados/concluidos son los que están en **Complete**.

## Stack

- **Backend**: .NET 8, Clean Architecture (Domain, Application, Infrastructure, API).
- **Frontend**: React 18, TypeScript, Vite, Tailwind CSS.
- **Base de datos**: SQLite por defecto (desarrollo); PostgreSQL configurable para producción.
- **Integraciones**: Autotask REST API (tickets), OpenAI (agente IA).

## Estructura del proyecto

```
NoteIT/
├── src/
│   ├── NoteIT.Domain/           # Entidades, enums, interfaces
│   ├── NoteIT.Application/      # Casos de uso (CQRS con MediatR)
│   ├── NoteIT.Infrastructure/   # EF Core, Autotask, OpenAI
│   └── NoteIT.API/               # Web API
├── client/                      # Frontend React + Vite
└── NoteIT.sln
```

## Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Node.js 18+
- Cuenta Autotask con API (usuario/contraseña API)
- Clave API de OpenAI (opcional, para IA)

## Configuración

### Backend

1. En `src/NoteIT.API/appsettings.json` (o variables de entorno / User Secrets):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=noteit.db"
  },
  "Autotask": {
    "BaseUrl": "https://webservices.autotask.net/ATServicesRest/V1.0",
    "ApiUsername": "TU_USUARIO_API",
    "ApiPassword": "TU_PASSWORD_API",
    "DefaultQueueId": 123456
  },
  "OpenAI": {
    "ApiKey": "sk-...",
    "Model": "gpt-4o-mini"
  },
  "Cors": {
    "Origins": "http://localhost:5173"
  }
}
```

2. `DefaultQueueId` es el ID de la cola en Autotask donde se crearán los tickets (obligatorio según tu categoría de ticket).

### Integración API Autotask

La API de Autotask está integrada para:

- **Lookup de Companies**: búsqueda por nombre (`GET /api/Autotask/companies?q=...`) para rellenar empresa al crear tickets.
- **Lookup de Contacts**: por companyId (`GET /api/Autotask/companies/{id}/contacts?q=...`) para elegir contacto.
- **Lookup de Resources**: listado de recursos asignables (`GET /api/Autotask/resources`) para asignar el ticket.
- **Recientes**: Companies y Contacts usados recientemente (`GET /api/Autotask/recent`) para acceso rápido en el formulario "Convertir a ticket".

El formulario **Convertir a ticket** usa estos endpoints con combos de búsqueda (autocomplete) y envía `companyId`, `contactId` y `resourceId` a Autotask al crear el ticket. Los datos de lookup se cachean en servidor para no recargar en cada petición.

### Frontend

El cliente usa un proxy en desarrollo: las peticiones a `/api` se redirigen al backend en `http://localhost:5000`. Ajusta `vite.config.ts` y la variable de entorno si usas otro puerto.

## Base de datos (creación y población)

- **Creación**: La base de datos se crea **automáticamente** la primera vez que ejecutas la API (`dotnet run` en `src/NoteIT.API`). No hace falta ejecutar migraciones a mano en desarrollo.
- **Ubicación**: Con SQLite, el archivo `noteit.db` se crea en el directorio de trabajo de la API (por defecto `src/NoteIT.API`).
- **Si la BD no existe o está corrupta**: Al arrancar, si falla el seed por tablas inexistentes, la API borra la BD, la vuelve a crear y vuelve a insertar las plantillas por defecto. Para empezar desde cero, borra el archivo `noteit.db` y vuelve a ejecutar la API.
- **Población inicial**: Al arrancar se insertan automáticamente plantillas por defecto (Reset contraseña, Cambio de correo, etc.) si la tabla está vacía. Bloques y notas se crean desde la propia aplicación (Anotaciones).
- **PostgreSQL (producción)**: Cambia `DefaultConnection` en `appsettings.json` a una cadena tipo `Host=...;Database=noteit;...`. La primera ejecución con EF Core creará las tablas con `EnsureCreatedAsync`. Para flujos con migraciones, en el futuro se pueden añadir migraciones de EF Core.

## Cómo ejecutar

### Backend

```bash
cd src/NoteIT.API
dotnet run
```

La API quedará en `http://localhost:5000` (o el puerto que indique la consola). La primera vez se creará `noteit.db` y se poblarán las plantillas.

### Frontend

```bash
cd client
npm install
npm run dev
```

Abre `http://localhost:5173`.

### Producción

- Backend: publicar con `dotnet publish` y ejecutar el binario o hospedar en IIS / Linux.
- Frontend: `npm run build` y servir la carpeta `client/dist` (o configurar el backend para servir estáticos).
- Base de datos: para producción se recomienda PostgreSQL; cambia `DefaultConnection` a una cadena de conexión a PostgreSQL y asegura que las migraciones se apliquen.

## Subir a GitHub

1. Inicializa el repositorio y añade el remoto:

```bash
git init
git add .
git commit -m "Initial commit: NoteIT - diario Help Desk con Autotask y IA"
git remote add origin https://github.com/TU_USUARIO/NoteIT.git
git branch -M main
git push -u origin main
```

2. No subas credenciales: usa `appsettings.Development.json` local o User Secrets / variables de entorno en el servidor.

## Licencia

Proyecto de uso interno / según tu organización.
