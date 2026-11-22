# Contexto de la base de datos

## Estrategia actual

La base de datos de Del Sabor ya existe y es la fuente de verdad del esquema. El proyecto usa el enfoque **database-first** con Entity Framework Core.

- Contexto: `DelSaborDbContext`.
- Entidades: `src/DelSabor.Infrastructure/Persistence/Entities/`.
- Configuración Fluent API: `src/DelSabor.Infrastructure/Persistence/DelSaborDbContext.cs`.
- Proveedor: Microsoft SQL Server mediante `Microsoft.EntityFrameworkCore.SqlServer`.
- Registro de DI: `src/DelSabor.Api/Program.cs`.

No generar ni aplicar migraciones contra esta base mientras la estrategia siga siendo database-first. Un cambio al esquema debe realizarse primero de forma explícita en SQL Server y después regenerar este contexto.

## Configuración local segura

La cadena de conexión no se versiona. Cada desarrollador debe configurarla en User Secrets para `DelSabor.Api`:

```powershell
dotnet user-secrets set "ConnectionStrings:DelSaborDatabase" "<cadena de conexión>" --project src/DelSabor.Api
```

La aplicación obtiene el valor mediante `ConnectionStrings:DelSaborDatabase` al iniciar. Si falta, falla con un mensaje explícito en vez de usar una configuración insegura.

## Regenerar el contexto

Ejecutar desde la raíz del repositorio después de que el esquema de SQL Server cambie:

```powershell
dotnet tool restore
dotnet tool run dotnet-ef dbcontext scaffold "Name=ConnectionStrings:DelSaborDatabase" Microsoft.EntityFrameworkCore.SqlServer `
  --project src/DelSabor.Infrastructure `
  --startup-project src/DelSabor.Api `
  --context DelSaborDbContext `
  --context-dir Persistence `
  --output-dir Persistence/Entities `
  --no-onconfiguring `
  --use-database-names `
  --no-pluralize `
  --force
```

`--no-onconfiguring` evita que la cadena de conexión se escriba en código. `--no-pluralize` conserva nombres de dominio en español, como `Campania`, `Receta` y `UnidadMedida`.

Revisar los cambios generados antes de confirmarlos. EF Core no elimina automáticamente archivos de entidades que desaparezcan del esquema; esos archivos residuales deben retirarse manualmente.
