# Guía de despliegue — IGym (Vercel + MonsterASP)

Estado actual:

- **Frontend**: Vercel → URL final a confirmar en el dashboard (el proyecto debe estar desplegado).
- **Base de datos**: MonsterASP SQL Server (`db84564`) — connection string aplicada.
- **API**: MonsterASP → `https://igym.runasp.net` — **desplegada y verificada** (`/health`, login admin, CORS y consultas autorizadas OK).

La API sigue siendo .NET 9 con SQL Server, sin migrar a Postgres.

---

## 1. Lo que ya quedó configurado en el repo

| Archivo | Cambio |
|---|---|
| `IGym.Api/appsettings.Production.json` | Connection string de MonsterASP, JWT, password del admin, Gemini y `Database:AutoMigrate=true`. **Está en `.gitignore`**: no se sube a git, pero sí se publica con la API. |
| `IGym.Api/appsettings.json` | `Cors:AllowedOrigins` con el dominio de Vercel (y `localhost:4200` para pruebas). |
| `IGym.Api/Program.cs` | CORS configurable por entorno y `camera=(self)` para que funcione el escaneo con cámara. |
| `IGym.Api/web.config` | Configuración IIS / `AspNetCoreModuleV2` para publicar por FTP o Web Deploy. |
| `IGym.Front/src/environments/environment.prod.ts` | Apunta a `https://igym.runasp.net/api` y `/hubs/ingresos`. |
| `IGym.Front/angular.json` | El build de producción usa `environment.prod.ts`. |

> Si publicás con **GitHub/Git deploy** en MonsterASP, `appsettings.Production.json` NO se sube porque está ignorado. En ese caso cargá los valores como **variables de entorno** en el panel de MonsterASP (ver sección 2, paso 3).

---

## 2. Desplegar la API en MonsterASP

### Opción A: Visual Studio (recomendada)

1. Entrá a https://admin.monsterasp.net → **Websites** → el website cuya URL es `https://igym.runasp.net` → pestaña **Deploy** → en **Visual Studio access** habilitá **WebDeploy** → **Download publish profile**. Se descarga un archivo `.publishSettings`.
2. En Visual Studio: click derecho en `IGym.Api` → **Publish** → **Import profile** → elegí ese `.publishSettings` → **Publish**.
   > El `.publishSettings` contiene credenciales: no lo subas a git (ya agregué `*.publishSettings` a `.gitignore`).
3. Publicá. Visual Studio sube los archivos y genera/usa el `web.config`.
4. Confirmá que en la carpeta publicada esté `appsettings.Production.json`.

### Opción B: FTP / ZIP

1. `dotnet publish IGym.Api/IGym.Api.csproj -c Release -o .\publish`
2. Subí **todo** el contenido de `.\publish` al `wwwroot` del website (o comprimilo y extraelo en el File manager).
3. Verificá que estén `IGym.Api.dll`, `web.config` y `appsettings.Production.json`.

### Opción C: variables de entorno en el panel (alternativa a appsettings.Production.json)

MonsterASP soporta environment variables. Cargá estas si no subiste el archivo:

```
ConnectionStrings__GymDb = <la connection string que te dio MonsterASP>
Jwt__Key                  = <la clave JWT (≥ 32 caracteres)>
Jwt__Issuer               = IGym.Api
Jwt__Audience             = IGym.Clientes
Admin__Usuario            = admin
Admin__Password           = <la contraseña del admin>
Admin__NombreCompleto     = Administrador
Gemini__ApiKey            = <tu API key de Gemini>
Gemini__Model             = gemini-4-hydrogen
Database__AutoMigrate     = true
Cors__AllowedOrigins__0   = https://igym-vercel.app
Cors__AllowedOrigins__1   = https://www.igym-vercel.app
Cors__AllowedOrigins__2   = https://igym-vercel.vercel.app
Cors__AllowedOrigins__3   = http://localhost:4200
```

> Los valores de `Jwt__Key`, `Admin__Password` y `Gemini__ApiKey` ya están en `appsettings.Production.json` (copiados de tus User Secrets). No hace falta volver a escribirlos si usás ese archivo.

### Verificación

Abrí `https://igym.runasp.net/health`. Debe responder:

```json
{ "estado": "ok", "fechaUtc": "..." }
```

En el primer arranque la API aplica las migraciones y crea el usuario admin y el plan de $40.000 automáticamente.

---

## 3. Apuntar el front de Vercel a la API

1. Editar `IGym.Front/src/environments/environment.prod.ts`:
   ```ts
   export const environment = {
     apiUrl: 'https://igym.runasp.net/api',
     hubUrl: 'https://igym.runasp.net/hubs/ingresos',
   };
   ```
2. Desde `IGym.Front`: `npm run build` (usa producción por defecto).
3. Hacer push / redeploy en Vercel. Vercel sirve `dist/IGym.Front/browser`.
4. Probar en el celular con el dominio real del proyecto en Vercel.

Si el dominio de Vercel cambia, actualizá `Cors:AllowedOrigins` en `appsettings.json` (o las variables `Cors__AllowedOrigins__N`) y reiniciá la API.

---

## 4. Seguir probando desde la PC (sin romper el modo local)

El entorno local no se tocó:

- API: `dotnet run --project IGym.Api` (o F5). Usa `Development`, `appsettings.Development.json` y tus **User Secrets** (SQL Server local).
- Front: `npm start` en `IGym.Front` → `http://localhost:4200`, con `environment.ts` apuntando a `http://localhost:5143/api`.
- `appsettings.Production.json` **no se carga** en Development, así que las pruebas locales siguen usando tu base local.

Para forzar una corrida local en modo Production (y probar la config de nube):
```
$env:ASPNETCORE_ENVIRONMENT='Production'; dotnet run --project IGym.Api
```

---

## 5. Checklist

- [ ] API desplegada y `/health` responde.
- [ ] `Jwt__Key` con al menos 32 caracteres en producción.
- [ ] CORS con el dominio exacto de Vercel (sin `*`).
- [ ] `Database__AutoMigrate=true` en el primer arranque; después podés ponerlo en `false`.
- [ ] Login admin, alta de socio, check-in del kiosco, portal de socio y escaneo de máquina (cámara permitida).
- [ ] Si usás Git deploy, recordá que los secretos deben ir como variables de entorno.

## 6. Troubleshooting rápido

| Síntoma | Causa probable |
|---|---|
| Error 500 al iniciar la API | Connection string incorrecta o `Jwt:Key` vacío/corto. |
| El front da `CORS blocked` | El origen exacto (`https://...`, sin barra final) no está en `Cors:AllowedOrigins`. |
| El escaneo no abre la cámara | Verificá que el sitio se sirva por HTTPS y que el header `Permissions-Policy` incluya `camera=(self)` (ya corregido). |
| SignalR no conecta | Asegurate de que el rewrite/IIS permita WebSockets y de que `hubUrl` use `https://`. |
| No se puede entrar con el admin | El seeder solo crea el admin si la tabla de usuarios está vacía; si ya existe, usar la contraseña cargada en User Secrets/producción. |
