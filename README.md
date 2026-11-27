# IGym — API de gestión de gimnasio

API REST en **.NET 9** con arquitectura por capas (Domain / Application / Infrastructure / Api) para administrar socios, membresías, pagos e ingresos.

Por ahora el alcance es:

- Login del administrador con JWT.
- Alta, edición, búsqueda y baja lógica de socios (DNI, nombre, apellido y teléfono).
- Registro de pagos con generación automática de la membresía.
- Una única cuota mensual de **$40.000** por **30 días**.
- Control de ingreso al gimnasio mediante DNI, con un límite de **un ingreso autorizado cada 12 horas**.
- Pantalla de ingreso tipo kiosco en `/ingreso` (teclado numérico y cartel de bienvenida), accesible solo con sesión iniciada.
- Reportes básicos de recaudación y estado general.

El frontend de administración está en `IGym.Front` (Angular 20): login con JWT y panel con las funciones listadas arriba.

---

## Requisitos

- [.NET SDK 9](https://dotnet.microsoft.com/download)
- **SQL Server / SQL Server Express** accesible desde la máquina donde corre la API.

## Puesta en marcha

**Ningún dato sensible se guarda en este repositorio.** La cadena de conexión, la clave JWT y la contraseña del administrador se configuran con [User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets), que se guardan fuera del proyecto (en el perfil del usuario), o bien con variables de entorno.

Configurá los secretos una sola vez en tu máquina:

```bash
# Reemplazá los valores entre <> por los reales de tu entorno
dotnet user-secrets set "ConnectionStrings:GymDb" "Server=<SERVIDOR>\SQLEXPRESS;Database=IGym;User Id=<USUARIO>;Password=<PASSWORD>;TrustServerCertificate=True;Encrypt=False" --project IGym.Api
dotnet user-secrets set "Jwt:Key" "<CLAVE_DE_AL_MENOS_32_CARACTERES>" --project IGym.Api
dotnet user-secrets set "Admin:Password" "<PASSWORD_DEL_ADMINISTRADOR>" --project IGym.Api
```

Alternativa con variables de entorno: `ConnectionStrings__GymDb`, `Jwt__Key` y `Admin__Password`.

Luego iniciá la API:

```bash
dotnet restore
dotnet tool restore
dotnet run --project IGym.Api --launch-profile http
```

No hace falta crear la base a mano: **al iniciar la API se crea la base de datos `IGym` si no existe, se aplican las migraciones pendientes y se cargan los datos iniciales** (usuario administrador `admin` con la clave configurada en secretos, y el plan **Cuota mensual** de $40.000 por 30 días).

La API queda disponible en `http://localhost:5143` y Swagger en:

```text
http://localhost:5143/swagger
```

> En producción usá una cuenta con permisos mínimos (no `sa`), una clave JWT larga y aleatoria, y una contraseña de administrador propia. Nunca subas un `appsettings.Development.json`, un `.env` ni un `secrets.json`: ya están excluidos por `.gitignore`.

## Configuración

Los valores no sensibles están en `IGym.Api/appsettings.json`; los sensibles **no** están en el repositorio:

| Sección | Dónde se configura | Descripción |
| --- | --- | --- |
| `ConnectionStrings:GymDb` | User Secrets / variable de entorno | Cadena de conexión a SQL Server. El valor por defecto de `appsettings.json` solo apunta a una instancia local con Windows Authentication. |
| `Jwt:Key` | User Secrets / variable de entorno | Clave de firma del token (mínimo 32 caracteres). |
| `Jwt:Issuer` / `Jwt:Audience` | `appsettings.json` | Emisor y audiencia del token. |
| `Jwt:ExpiraMinutos` | `appsettings.json` | Duración del token (480 por defecto). |
| `Admin:Usuario` / `Admin:NombreCompleto` | `appsettings.json` | Usuario inicial (`admin`). |
| `Admin:Password` | User Secrets / variable de entorno | Contraseña del administrador inicial. |
| `ZonaHoraria` | `appsettings.json` | Zona horaria usada para calcular "hoy" y los reportes. Por defecto `America/Argentina/Buenos_Aires`. |

Para ver las claves configuradas localmente sin mostrar los valores:

```bash
dotnet user-secrets list --project IGym.Api
```

## Frontend (Angular)

La app de administración vive en `IGym.Front`. Necesita la API corriendo en `http://localhost:5143`:

```bash
cd IGym.Front
npm install
npm start
```

Panel: `http://localhost:4200`. El login exitoso redirige a `/admin`. Desde el menú se abre la pantalla de ingreso en `/ingreso`: un kiosco con teclado numérico que muestra el DNI y, al autorizar, un cartel de bienvenida con los datos del socio durante 3 segundos. Esa ruta también requiere sesión iniciada. La API habilita CORS para ese origen; si cambiás el puerto, actualizá la política `AngularDev` en `IGym.Api/Program.cs` y `apiUrl` en `IGym.Front/src/environments/environment.ts`.

Detalles y estructura del front: `IGym.Front/README.md`.

## Estructura

```text
IGym.Domain/
  Common/          EntidadBase, IAuditable
  Entities/        Socio, Membresia, Pago, Ingreso, PlanMembresia, Usuario
  Enums/           EstadoMembresia, MedioPago, RolUsuario, MotivoRechazoIngreso
  ObjectValue/     Dinero, Email, RangoFechas
  Exceptions/      DomainException, MembresiaVencidaException

IGym.Application/
  Common/          Interfaces, Behaviors, Mapeos, Resultado<T>, Paginado<T>
  Auth/            Login, usuario actual
  Members/         Alta, edición, baja lógica, búsquedas
  Memberships/     Planes y membresías
  Payments/        Registro y consulta de pagos
  Checkins/        Registro y consulta de ingresos
  Reports/         Resumen general y recaudación

IGym.Infrastructure/
  Persistencia/    GymDbContext, Configuration, Migrations, Seeder
  Identity/        JWT, hash de contraseñas, usuario actual
  Services/        Proveedor de fecha/hora
  DependencyInjection.cs

IGym.Api/
  Controllers/     Endpoints REST
  Middleware/      Manejo global de errores (ProblemDetails)
  Program.cs
```

## Endpoints

Todos los endpoints salvo `POST /api/auth/login` y `GET /health` requieren el header:

```http
Authorization: Bearer {token}
```

### Autenticación

| Método | Ruta | Descripción |
| --- | --- | --- |
| `POST` | `/api/auth/login` | Login. Devuelve `token`, `expiraUtc` y datos del usuario. |
| `GET` | `/api/auth/me` | Datos del usuario autenticado. |

### Socios

| Método | Ruta | Descripción |
| --- | --- | --- |
| `POST` | `/api/socios` | Alta de socio. |
| `GET` | `/api/socios?buscar=&soloActivos=&pagina=&tamanoPagina=` | Listado paginado. |
| `GET` | `/api/socios/{id}` | Detalle por Id. |
| `GET` | `/api/socios/dni/{documento}` | Búsqueda por DNI. |
| `PUT` | `/api/socios/{id}` | Editar nombre, apellido, teléfono y email. |
| `PATCH` | `/api/socios/{id}/estado` | Activar/desactivar (baja lógica). |

### Membresías y planes

| Método | Ruta | Descripción |
| --- | --- | --- |
| `GET` | `/api/planes?soloActivos=` | Planes disponibles. |
| `GET` | `/api/membresias?socioId=&estado=&vigentes=&pagina=&tamanoPagina=` | Membresías. |
| `GET` | `/api/membresias/{id}` | Detalle de membresía. |

### Pagos

| Método | Ruta | Descripción |
| --- | --- | --- |
| `POST` | `/api/pagos` | Registra el pago y genera la membresía. |
| `GET` | `/api/pagos?socioId=&desde=&hasta=&medioPago=&pagina=&tamanoPagina=` | Pagos filtrados. |
| `GET` | `/api/pagos/{id}` | Detalle del pago. |

### Ingresos (check-in)

| Método | Ruta | Descripción |
| --- | --- | --- |
| `POST` | `/api/checkins` | Registra el ingreso por DNI. |
| `GET` | `/api/checkins?fecha=&socioId=&soloAutorizados=&pagina=&tamanoPagina=` | Historial de ingresos. |

### Reportes

| Método | Ruta | Descripción |
| --- | --- | --- |
| `GET` | `/api/reportes/resumen` | Socios, membresías, ingresos del día y recaudación del mes. |
| `GET` | `/api/reportes/recaudacion?desde=&hasta=` | Recaudación por día y medio de pago (por defecto, mes actual). |

---

## Flujo de ejemplo

### 1. Login

```http
POST /api/auth/login
Content-Type: application/json

{
  "nombreUsuario": "admin",
  "password": "<PASSWORD_CONFIGURADO_EN_USER_SECRETS>"
}
```

### 2. Alta de socio

```http
POST /api/socios
Authorization: Bearer {token}
Content-Type: application/json

{
  "documento": "30111222",
  "nombre": "Juan",
  "apellido": "Perez",
  "telefono": "+54 9 11 5555-1234"
}
```

### 3. Registrar pago de la cuota

```http
POST /api/pagos
Authorization: Bearer {token}
Content-Type: application/json

{
  "socioId": 1,
  "medioPago": "Efectivo",
  "observaciones": "Cuota mensual"
}
```

`medioPago` acepta `Efectivo` o `Transferencia`. El monto sale del plan ($40.000) y la membresía se genera por 30 días. Si el socio ya tiene una membresía vigente, la nueva comienza al día siguiente de su vencimiento y se muestra como `Programada` hasta esa fecha; luego pasa a `Activa` automáticamente, sin superponer días ni dejar huecos. El pago se contabiliza en la recaudación del mes en que se cobró (base caja), aunque la membresía empiece después.

### 4. Check-in por DNI

```http
POST /api/checkins
Authorization: Bearer {token}
Content-Type: application/json

{
  "documento": "30111222"
}
```

La respuesta siempre es `200 OK` con el resultado del control:

```json
{
  "ingresoId": 1,
  "autorizado": true,
  "mensaje": "Ingreso autorizado.",
  "socio": { "...": "..." },
  "membresia": { "...": "..." },
  "ultimoIngresoUtc": "2026-11-27T10:15:00Z",
  "proximoIngresoUtc": "2026-11-27T22:15:00Z"
}
```

Si no puede ingresar, `autorizado` es `false` y `mensaje` indica el motivo (`No existe un socio con ese DNI.`, `El socio está inactivo.`, `La membresía del socio está vencida.`, `Ya registró un ingreso en las últimas 12 horas.`, etc.). Todos los intentos quedan registrados, pero solo los autorizados cuentan para el intervalo de 12 horas.

## Reglas de negocio implementadas

- DNI obligatorio, único, de 7 u 8 dígitos.
- Nombre, apellido y teléfono obligatorios.
- El socio puede desactivarse sin borrar su historial.
- Un pago siempre genera una membresía con el precio y duración del plan.
- Un pago anticipado crea la membresía siguiente; `Programada` es un estado de presentación mientras `Inicio > hoy`.
- La membresía es válida desde su fecha de inicio hasta su fecha de fin (ambas inclusive).
- La recaudación y el resumen mensual suman los pagos por `FechaPago`, no por el inicio de la membresía.
- El ingreso se autoriza solo si el socio está activo y tiene una membresía vigente **hoy**.
- Se permite un solo ingreso autorizado cada 12 horas por socio; el resto se rechaza con el motivo `IngresoReciente`.
- Los ingresos rechazados también se registran, con su motivo, pero no reinician el intervalo.
- Las fechas se guardan en UTC y los cálculos de "hoy" usan la zona horaria configurada.

## Migraciones

```bash
# Crear una migración
dotnet ef migrations add NombreMigracion \
  --project IGym.Infrastructure \
  --startup-project IGym.Api \
  --output-dir Persistencia/Migrations

# Aplicar migraciones
dotnet ef database update --project IGym.Infrastructure --startup-project IGym.Api
```

La API también aplica las migraciones pendientes al iniciar.

## Próximos pasos sugeridos

- Roles y permisos diferenciados (Administrador / Recepción) en los endpoints.
- Gestión de usuarios del sistema y cambio de contraseña.
- Vencimiento automático de membresías mediante un job en segundo plano.
- Apto médico, reservas de clases y rutinas (las carpetas ya están preparadas).
- Integración con una pasarela de pago y envío de recibos por email.
