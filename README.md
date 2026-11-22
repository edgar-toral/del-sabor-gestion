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
dotnet build DelSabor.sln
dotnet run --project src/DelSabor.Api

Set-Location frontend/del-sabor-web
npm install
npm start
```

La API expone `GET /health` como verificación de infraestructura. No contiene módulos de negocio todavía.

## Próximo paso

Diseñar formalmente el MVP 1, comenzando por el módulo que maximice dependencia y valor de negocio, conforme a `PROJECT_CONTEXT.md`.
