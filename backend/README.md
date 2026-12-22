# Backend de FinCoTrack

Guía para ejecutar la API en un entorno de desarrollo local.

## Requisitos

- .NET 10 SDK.
- PostgreSQL instalado y en ejecución (es el único proveedor de base de datos implementado actualmente).
- Una base de datos local y credenciales con permiso para conectarse a ella.

## Configurar el proveedor y la conexión

El proveedor se elige mediante `Database:Provider` en `FinCoTrack.Api/appsettings.json`; actualmente el valor configurado es `PostgreSQL`. La API lee la cadena `ConnectionStrings:FinCoTrack_Dev` en desarrollo y `ConnectionStrings:FinCoTrack_Prod` en otros entornos. Configura la cadena de desarrollo con User Secrets para no guardar credenciales en el repositorio.

Desde la raíz del repositorio, ejecuta este comando y reemplaza los valores de usuario y contraseña por los de tu PostgreSQL:

```powershell
dotnet user-secrets set "ConnectionStrings:FinCoTrack_Dev" "Host=localhost;Port=5432;Database=FinCoTrack_Dev;Username=postgres;Password=TU_PASSWORD" --project .\backend\FinCoTrack\FinCoTrack.Api\FinCoTrack.Api.csproj
```

Para agregar soporte para otro motor, se necesita un proveedor EF Core compatible, una implementación de `IDatabaseProvider` en Infrastructure y su selección por `Database:Provider`. También hay que configurar una cadena de conexión válida para ese proveedor y generar/aplicar migraciones compatibles con el nuevo motor. La interfaz permite aislar la configuración del proveedor; no hace que todos los motores compartan automáticamente dialectos, esquemas o migraciones.

## Ejecutar la API

Desde la raíz del repositorio:

```powershell
cd .\backend\FinCoTrack
dotnet restore .\FinCoTrack.slnx
dotnet run --project .\FinCoTrack.Api\FinCoTrack.Api.csproj --launch-profile https
```

La API se inicia con el perfil HTTPS en `https://localhost:7219`. El perfil también habilita `http://localhost:5160`. Para detenerla, presiona `Ctrl+C` en la terminal.

Si .NET solicita confiar en el certificado HTTPS de desarrollo, ejecútalo una vez desde una terminal:

```powershell
dotnet dev-certs https --trust
```
Confirma la instalación del certificado cuando Windows lo solicite.

## Swagger

En el entorno de desarrollo, abre Swagger UI en:

```text
https://localhost:7219/swagger
```

El documento OpenAPI generado por Swashbuckle está disponible en:

```text
https://localhost:7219/swagger/v1/swagger.json
```

Swagger UI y su documento se habilitan cuando `ASPNETCORE_ENVIRONMENT` es `Development`.

## Migraciones de Entity Framework Core

Los comandos siguientes se ejecutan desde `backend\FinCoTrack`. La migración inicial de Identity ya está incluida en el proyecto y fue creada para PostgreSQL. Antes de ejecutar comandos, configura `ConnectionStrings:FinCoTrack_Dev` como se indica arriba y verifica que `Database:Provider` esté en `PostgreSQL`.

Si aún no tienes instalada la herramienta de EF Core, instálala una vez:

```powershell
dotnet tool install --global dotnet-ef
```

### Crear una migración

Después de modificar entidades o configuraciones de EF Core, crea una migración con un nombre descriptivo. No vuelvas a crear la migración inicial que ya existe:

```powershell
dotnet ef migrations add AddFinancialPeriods --project .\FinCoTrack.Infrastructure\FinCoTrack.Infrastructure.csproj --startup-project .\FinCoTrack.Api\FinCoTrack.Api.csproj --context FinCoTrackDbContext --output-dir Persistence\Migrations
```

Reemplaza `AddFinancialPeriods` por un nombre que describa el cambio. EF Core guarda la migración en Infrastructure, en `Persistence\Migrations`.

### Aplicar las migraciones a la base de datos

```powershell
dotnet ef database update --project .\FinCoTrack.Infrastructure\FinCoTrack.Infrastructure.csproj --startup-project .\FinCoTrack.Api\FinCoTrack.Api.csproj --context FinCoTrackDbContext
```

Este comando crea o actualiza el esquema de la base configurada para el entorno de desarrollo.

### Consultar las migraciones

```powershell
dotnet ef migrations list --project .\FinCoTrack.Infrastructure\FinCoTrack.Infrastructure.csproj --startup-project .\FinCoTrack.Api\FinCoTrack.Api.csproj --context FinCoTrackDbContext
```

### Retirar una migración recién creada

Si la última migración todavía no se aplicó a la base de datos, puedes retirarla del código:

```powershell
dotnet ef migrations remove --project .\FinCoTrack.Infrastructure\FinCoTrack.Infrastructure.csproj --startup-project .\FinCoTrack.Api\FinCoTrack.Api.csproj --context FinCoTrackDbContext
```

No retires migraciones que ya se aplicaron a una base compartida o de producción. Para deshacer cambios aplicados, planifica una migración correctiva o revierte la base a una migración anterior con cuidado; hacerlo puede eliminar datos. Si cambias el motor de base de datos, genera y revisa migraciones para el proveedor de destino en vez de reutilizar sin revisión las migraciones de PostgreSQL.

## Solución de problemas

- **Falta la cadena de conexión:** vuelve a ejecutar el comando de User Secrets y verifica que usas el proyecto `FinCoTrack.Api`.
- **Proveedor ausente o no soportado:** comprueba que `Database:Provider` tenga el nombre de un proveedor registrado en Infrastructure; actualmente solo se admite `PostgreSQL`.
- **No se puede conectar a PostgreSQL:** confirma que el servicio esté iniciado y que el host, puerto, base de datos y credenciales sean correctos.
- **Error de certificado HTTPS:** ejecuta `dotnet dev-certs https --trust` y vuelve a iniciar la API.
- **No aparece Swagger ni el documento OpenAPI:** verifica que la API esté corriendo con el entorno `Development` y abre las direcciones anteriores.
