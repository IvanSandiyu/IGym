# Guía de despliegue (nube) — IGym

Stack: frontend Angular en **Vercel**, backend .NET 9 en **Azure App Service** (o Render/Fly), base de datos en **Azure SQL Database** (tier gratuito). Se mantiene SQL Server, sin migrar a Postgres.

## 1. Base de datos — Azure SQL Database (gratis)

1. Crear cuenta en https://azure.microsoft.com/free (requiere tarjeta, no cobra si te quedás en el tier gratuito).
2. Portal Azure → **Crear recurso → SQL Database**.
   - Servidor: crear nuevo, región cercana, autenticación SQL (usuario/contraseña). Guardar la contraseña.
   - Plan: **"Uso gratuito" / Free tier** (32 GB, 100k vCore-s/mes). Si no aparece, elegir DTU "Basic" (~5 USD/mes) o Serverless.
3. En el servidor SQL, **Firewall → Permitir servicios de Azure** (para que el backend se conecte) y agregar tu IP para administrar.
4. Connection string (SQL auth, sin Trusted_Connection):
   ```
   Server=tcp:<servidor>.database.windows.net,1433;Initial Catalog=IGym;Persist Security Info=False;User ID=<usuario>;Password=<contraseña>;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
   ```

> Alternativa sin nube: si solo querés probar, podés exponer tu SQL Server local con un túnel (ngrok/cloudflare) pero no es recomendable para producción.

## 2. Backend — Azure App Service (gratis)

1. Portal Azure → **Crear recurso → Web App**.
   - Runtime: **.NET 9** (Linux o Windows).
   - Plan: **F1 Free** (1 GB RAM, 60 min CPU/día). Suficiente para 3 usuarios.
2. En la Web App → **Configuración → Variables de entorno (Application settings)**, agregar:
   - `ConnectionStrings__GymDb` = (connection string del paso 1)
   - `Jwt__Key` = (clave de al menos 32 caracteres, generar una nueva para producción)
   - `Jwt__Issuer` = `IGym.Api`
   - `Jwt__Audience` = `IGym.Clientes`
   - `Admin__Usuario` = `admin`
   - `Admin__Password` = (contraseña del admin)
   - `Admin__NombreCompleto` = `Administrador`
   - `ZonaHoraria` = `America/Argentina/Buenos_Aires`
   - `Gemini__ApiKey` = (tu API key de Gemini, si usás escaneo)
   - `Gemini__Model` = `gemini-4-hydrogen`
   - `Database__AutoMigrate` = `true`
   - `Cors__AllowedOrigins__0` = `https://TU-FRONT.vercel.app`
3. Desplegar el backend:
   - Opción A (más simple): desde Visual Studio → click derecho en `IGym.Api` → **Publish → Azure App Service**.
   - Opción B (CLI): `dotnet publish IGym.Api/IGym.Api.csproj -c Release -o ./publish` y luego subir el zip con `az webapp deploy` (requiere Azure CLI).
   - Opción C (Docker): usar el `Dockerfile` de la raíz y publicar la imagen en Azure Container Registry / Docker Hub, luego apuntar la Web App a la imagen.
4. Verificar: `https://TU-API.azurewebsites.net/health` debe devolver `{ "estado": "ok" }`.

> Nota: en el tier gratuito la app "duerme" tras inactividad y el primer request tarda ~10-30 s (cold start). Para un uso diario de 3 personas es aceptable. Si molesta, subir a un plan pago (~10 USD/mes) o usar Render/Railway.

## 3. Frontend — Vercel (gratis)

1. Crear cuenta en https://vercel.com (login con GitHub).
2. Subir el repo a GitHub (si no está) o importar el proyecto.
3. En Vercel → **New Project → importar `IGym.Front`** (root directory = `IGym.Front`).
4. Configurar:
   - Framework Preset: **Angular** (o "Other" con build command `npm run build` y output dir `dist/IGym.Front/browser`).
   - Build Command: `npm run build`
   - Output Directory: `dist/IGym.Front/browser`
5. Antes de desplegar, editar `IGym.Front/src/environments/environment.prod.ts` con la URL real de tu API:
   ```ts
   export const environment = {
     apiUrl: 'https://TU-API.azurewebsites.net/api',
     hubUrl: 'https://TU-API.azurewebsites.net/hubs/ingresos',
   };
   ```
6. Vercel despliega automáticamente en cada push. La URL final será algo como `https://igym-xxx.vercel.app`.
7. Actualizar la variable `Cors__AllowedOrigins__0` del backend con esa URL y reiniciar la Web App.

## 4. Uso en el celular

- Abrir `https://TU-FRONT.vercel.app` en el navegador del celular.
- (Opcional) Instalar como PWA: en Chrome → menú → "Agregar a pantalla de inicio". Queda como app.
- Para APK real (Capacitor) no hace falta si usás PWA; si querés APK, ver sección 5.

## 5. (Opcional) Generar APK con Capacitor

Requiere Android Studio + SDK instalado en tu PC.

```bash
cd IGym.Front
npm install @capacitor/core @capacitor/cli @capacitor/android
npx cap init IGym com.igym.app --web-dir=dist/IGym.Front/browser
npm run build
npx cap add android
npx cap copy
npx cap open android   # abre Android Studio -> Build APK
```

La `apiUrl` debe ser la URL pública (no localhost) para que funcione fuera de tu red.

## 6. Checklist de producción

- [ ] `Jwt__Key` distinto al de desarrollo, ≥ 32 chars.
- [ ] `Admin__Password` fuerte.
- [ ] CORS solo el dominio de Vercel (no `*`).
- [ ] `Database__AutoMigrate=true` solo en el primer deploy; luego podés ponerlo en `false`.
- [ ] HTTPS forzado (App Service lo hace por defecto).
- [ ] Probar login admin, alta de socio, check-in en kiosco, portal de socio y escaneo.

## Notas

- El backend usa `Encrypt=True` y `TrustServerCertificate=False` en producción; asegurate de que la connection string de Azure SQL tenga `Encrypt=True`.
- El seeder crea el usuario admin si no existe; no pisa datos existentes.
- Si migrás a Postgres en el futuro, cambiar `Microsoft.EntityFrameworkCore.SqlServer` por `Npgsql.EntityFrameworkCore.PostgreSQL` y regenerar las migraciones.
