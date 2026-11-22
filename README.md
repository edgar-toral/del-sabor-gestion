# Del Sabor Pastelería — Sistema Integral de Gestión

Plataforma integrada ERP + CRM + POS para administrar progresivamente la operación de Del Sabor Pastelería.

La definición funcional, técnica y visual vive en [PROJECT_CONTEXT.md](PROJECT_CONTEXT.md). Antes de incorporar funcionalidades o cambiar decisiones de arquitectura, consultar ese documento.

## Estructura

```text
src/
  DelSabor.Api/            API ASP.NET Core
  DelSabor.Application/    Casos de uso y lógica de aplicación
  DelSabor.Domain/         Modelo y reglas de dominio
  DelSabor.Infrastructure/ Persistencia e integraciones
tests/
  DelSabor.UnitTests/
  DelSabor.IntegrationTests/
frontend/
  del-sabor-web/           Aplicación Angular
```

## Requisitos

- .NET SDK 10
- Node.js 24.0 o superior para Angular 21
- npm 11+

## Arranque local

```powershell
dotnet restore DelSabor.sln
npm install
npm --prefix frontend/del-sabor-web install
npm run dev
```

En PowerShell con la ejecución de scripts restringida, usar `npm.cmd` en lugar de `npm`:

```powershell
npm.cmd run dev
```

El comando único inicia:

- API: `http://localhost:5150` (perfil HTTP).
- Angular: puerto que asigne `ng serve` —normalmente `http://localhost:4200`.
- Proxy de desarrollo: solicitudes del frontend a `/api/*` se redirigen a la API, sin configuración CORS adicional.

Para iniciar por separado:

```powershell
dotnet run --project src/DelSabor.Api --launch-profile http

Set-Location frontend/del-sabor-web
npm install
npm start
```

La API expone `GET /health` como verificación de infraestructura. No contiene módulos de negocio todavía.

## Base de datos

El proyecto parte de una base SQL Server existente y utiliza Entity Framework Core con enfoque database-first. La guía para configurar secretos locales y regenerar el contexto está en [docs/DATABASE_CONTEXT.md](docs/DATABASE_CONTEXT.md).

La primera iteración funcional de MVP 1 está documentada en [docs/MVP1_CATALOGS.md](docs/MVP1_CATALOGS.md).

## Próximo paso

Diseñar formalmente el MVP 1, comenzando por el módulo que maximice dependencia y valor de negocio, conforme a `PROJECT_CONTEXT.md`.
