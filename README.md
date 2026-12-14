# IGym — API de gestión de gimnasio

API REST en **.NET 9** con arquitectura por capas (Domain / Application / Infrastructure / Api) para administrar socios, membresías, pagos e ingresos.

Por ahora el alcance es:

- Login del administrador con JWT y reseteo de contraseña de socios desde el panel.
- Alta, edición, búsqueda y baja lógica de socios (DNI, nombre, apellido y teléfono).
- Registro de pagos con generación automática de la membresía.
- Una única cuota mensual de **$40.000** por **30 días**.
- Control de ingreso al gimnasio mediante DNI, con un límite de **un ingreso autorizado cada 12 horas**.
- Pantalla de ingreso en `/ingreso` (teclado numérico y cartel de bienvenida), accesible con sesión iniciada y pensada para abrirse en una ventana aparte. La ventana del kiosco comparte la sesión del login principal, así que al abrirla no se piden credenciales del kiosco.
- Actualización en tiempo real del panel con **SignalR** cuando alguien registra un ingreso desde el kiosco.
- Biblioteca de rutinas por grupo muscular con GIFs demostrativos, en la sección **Rutinas** del panel.
- Portal de socios con login propio por DNI y contraseña. El primer pago habilita el acceso con el DNI como contraseña inicial y obliga a cambiarla en el primer ingreso.
- Rutinas personales por socio: carpetas (por día u objetivo) con ejercicios del catálogo, búsqueda por músculo y registro de peso y repeticiones.
- Historial de entrenamiento con filtros por día, mes y año, resumen de volumen, progreso por ejercicio y detección de récords.
- Escaneo de máquinas con la cámara del celular: la IA (Gemini) identifica el equipo y se muestran los ejercicios disponibles.
- Reportes básicos de recaudación y estado general.

El frontend está en `IGym.Front` (Angular 20): panel de administración, portal de socios y kiosco de ingreso, todos con JWT.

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

Panel: `http://localhost:4200`. El login exitoso redirige a `/admin` o a la ruta que se intentó abrir. Desde el menú, **Pantalla de ingreso** abre `/ingreso` en una ventana aparte para poder usar el panel al mismo tiempo: es una pantalla de ingreso con teclado numérico que muestra el DNI y, al autorizar, un cartel de bienvenida con los datos del socio durante 3 segundos. Esa ventana comparte la sesión del login principal (hereda el token), por lo que no se pide el usuario kiosco ni su contraseña; la ruta `/ingreso` requiere sesión iniciada y redirige al login si no hay sesión. El panel se conecta a `http://localhost:5143/hubs/ingresos` por SignalR y refresca el resumen y el historial en cuanto se registra un ingreso desde el kiosco. La API habilita CORS para ese origen; si cambiás el puerto, actualizá `Cors:AllowedOrigins` en `IGym.Api/appsettings.json`, `apiUrl` y `hubUrl` en `IGym.Front/src/environments/environment.ts`.

El **portal de socios** está en `http://localhost:4200/portal` y se ingresa desde `/portal/login` con **DNI y contraseña**. El primer pago registrado por el administrador crea el acceso con el DNI como contraseña inicial; en el primer ingreso el portal obliga a cambiarla. Una vez adentro, el socio ve el estado de su membresía, sus datos y las rutinas con GIFs.

La sección **Rutinas** (`/admin/rutinas`) es un catálogo estático: se elige un grupo muscular (pecho, espalda, hombros, brazos, piernas, core o cardio) y se listan los ejercicios con un GIF demostrativo, búsqueda y filtros por equipamiento y músculo. El catálogo vive en `IGym.Front/public/rutinas/ejercicios.json` y se regenera con `node scripts/generar-rutinas.mjs` desde `IGym.Front`. Las animaciones se sirven desde jsDelivr, así que esa vista necesita conexión a internet; si un GIF no carga, la tarjeta muestra un aviso en su lugar.

> Las demostraciones provienen de [ExerciseGymGifsDB](https://github.com/JahelCuadrado/ExerciseGymGifsDB). Los GIFs pertenecen a sus autores; revisá sus condiciones antes de redistribuir el contenido.

Detalles y estructura del front: `IGym.Front/README.md`.

## Estructura

```text
IGym.Domain/
  Common/          EntidadBase, IAuditable
  Entities/        Socio, Membresia, Pago, Ingreso, PlanMembresia, Usuario, Rutina, RutinaEjercicio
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
  Portal/          Login, perfil y cambio de contraseña del socio
  Routines/        Rutinas personales e historial de cargas (peso y reps)
  Reports/         Resumen general y recaudación

IGym.Infrastructure/
  Persistencia/    GymDbContext, Configuration, Migrations, Seeder
  Identity/        JWT, hash de contraseñas, usuario actual
  Services/        Proveedor de fecha/hora
  DependencyInjection.cs

IGym.Api/
  Controllers/     Endpoints REST
  Hubs/            Hub de SignalR para notificaciones en tiempo real
  Realtime/        DTOs de los eventos en tiempo real
  Middleware/      Manejo global de errores (ProblemDetails)
  Program.cs
```

## Endpoints

Todos los endpoints salvo `POST /api/auth/login`, `POST /api/portal/auth/login` y `GET /health` requieren el header:

```http
Authorization: Bearer {token}
```

Los endpoints del panel aceptan los roles `Administrador` y `Recepcion`; los del portal, solo `Socio`. El endpoint `POST /api/checkins` acepta cualquier usuario autenticado porque la ventana del kiosco comparte la sesión del login principal. El hub de SignalR también está limitado a los roles del panel.

### Autenticación

| Método | Ruta | Descripción |
| --- | --- | --- |
| `POST` | `/api/auth/login` | Login del panel. Devuelve `token`, `expiraUtc` y datos del usuario. |
| `GET` | `/api/auth/me` | Datos del usuario autenticado. |

### Portal de socios

| Método | Ruta | Descripción |
| --- | --- | --- |
| `POST` | `/api/portal/auth/login` | Login del socio con DNI y contraseña. |
| `POST` | `/api/portal/auth/cambiar-password` | Cambia la contraseña del socio autenticado. |
| `GET` | `/api/portal/perfil` | Datos del socio y estado de su membresía. |

### Rutinas del socio

| Método | Ruta | Descripción |
| --- | --- | --- |
| `GET` | `/api/portal/rutinas` | Lista las carpetas (rutinas) del socio con sus ejercicios. |
| `POST` | `/api/portal/rutinas` | Crea una carpeta (`{ nombre }`). |
| `PUT` | `/api/portal/rutinas/{id}` | Renombra la carpeta. |
| `DELETE` | `/api/portal/rutinas/{id}` | Elimina la carpeta y sus ejercicios. |
| `POST` | `/api/portal/rutinas/{id}/ejercicios` | Agrega un ejercicio con peso y reps. |
| `PUT` | `/api/portal/rutinas/{id}/ejercicios/{ejercicioId}` | Actualiza peso y reps. |
| `DELETE` | `/api/portal/rutinas/{id}/ejercicios/{ejercicioId}` | Quita el ejercicio. |
| `GET` | `/api/portal/rutinas/historial?desde=&hasta=&ejercicioId=` | Historial de peso y reps por rango de fechas, con resumen y progreso. |
| `POST` | `/api/portal/rutinas/escanear` | Escanea una máquina (imagen base64) e identifica el equipo con IA (Gemini). Tiene rate limiting por usuario (10 peticiones cada 10 minutos) para proteger la cuota de Gemini. |

### Socios

| Método | Ruta | Descripción |
| --- | --- | --- |
| `POST` | `/api/socios` | Alta de socio. |
| `GET` | `/api/socios?buscar=&soloActivos=&pagina=&tamanoPagina=` | Listado paginado. |
| `GET` | `/api/socios/{id}` | Detalle por Id. |
| `GET` | `/api/socios/dni/{documento}` | Búsqueda por DNI. |
| `PUT` | `/api/socios/{id}` | Editar nombre, apellido, teléfono y email. |
| `PATCH` | `/api/socios/{id}/estado` | Activar/desactivar (baja lógica). |
| `POST` | `/api/socios/{id}/restablecer-password` | Restablece la contraseña del portal al DNI y obliga a cambiarla. |

### Membresías y planes

| Método | Ruta | Descripción |
| --- | --- | --- |
| `GET` | `/api/planes?soloActivos=` | Planes disponibles. |
| `PUT` | `/api/planes/{id}` | Editar nombre, precio, duración y estado del plan. |
| `GET` | `/api/membresias?socioId=&estado=&vigentes=&pagina=&tamanoPagina=` | Membresías. |
| `GET` | `/api/membresias/{id}` | Detalle de membresía. |

### Pagos

| Método | Ruta | Descripción |
| --- | --- | --- |
| `POST` | `/api/pagos` | Registra el pago y genera la membresía. |
| `GET` | `/api/pagos?socioId=&desde=&hasta=&medioPago=&pagina=&tamanoPagina=` | Pagos filtrados. |
| `GET` | `/api/pagos/{id}` | Detalle del pago. |
| `POST` | `/api/pagos/{id}/anular` | Anula el pago. El pago queda marcado como anulado, deja de contar en la recaudación y su membresía asociada se cancela. Solo se puede anular una vez (segunda llamada responde 409). |

### Ingresos (check-in)

| Método | Ruta | Descripción |
| --- | --- | --- |
| `POST` | `/api/checkins` | Registra el ingreso por DNI. Cualquier usuario autenticado puede llamarla: la ventana del kiosco comparte la sesión del login principal. |
| `GET` | `/api/checkins?fecha=&socioId=&soloAutorizados=&pagina=&tamanoPagina=` | Historial de ingresos (roles `Administrador`, `Recepcion`). |

### Reportes

| Método | Ruta | Descripción |
| --- | --- | --- |
| `GET` | `/api/reportes/resumen` | Socios, membresías, ingresos del día y recaudación del mes. |
| `GET` | `/api/reportes/recaudacion?desde=&hasta=` | Recaudación por día y medio de pago (por defecto, mes actual). |

### Tiempo real (SignalR)

| Transporte | Ruta | Descripción |
| --- | --- | --- |
| WebSocket / SSE / Long Polling | `/hubs/ingresos` | Hub autenticado que emite `ingresoRegistrado` cada vez que se procesa un check-in. |

El hub requiere JWT. El cliente Angular lo envía al conectar y escucha el evento `ingresoRegistrado`, que incluye `ingresoId`, `autorizado`, `documentoIngresado`, `socioId`, `socio`, `fechaHoraUtc` y `mensaje`. Si la conexión se corta, el cliente reintenta automáticamente.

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

Cada check-in, autorizado o rechazado, se publica además por SignalR en el evento `ingresoRegistrado`. El panel usa ese evento para refrescar el resumen y el historial sin que el administrador tenga que recargar la página.

### 5. Primer ingreso del socio al portal

Después del primer pago, el socio ya puede entrar a `/portal/login` con su DNI y la misma contraseña inicial (el DNI):

```http
POST /api/portal/auth/login
Content-Type: application/json

{
  "documento": "30111222",
  "password": "30111222"
}
```

La respuesta incluye `usuario.debeCambiarPassword: true`. El front lo redirige a `/portal/cambiar-password`, donde debe elegir una contraseña de al menos 8 caracteres, distinta del DNI y de la actual:

```http
POST /api/portal/auth/cambiar-password
Authorization: Bearer {token}
Content-Type: application/json

{
  "passwordActual": "30111222",
  "passwordNueva": "<NUEVA_CONTRASEÑA>"
}
```

Después del cambio, el socio accede a su perfil (`GET /api/portal/perfil`), donde ve su membresía actual, la próxima si pagó por anticipado y el acceso a las rutinas.

### 6. Escaneo de máquinas con IA

El socio puede abrir la cámara desde `/portal/escanear`, capturar una foto del equipo y la API identifica el tipo de equipo con **Google Gemini** (visión). Luego se muestran los ejercicios del catálogo que usan ese equipo, con la opción de agregarlos a una rutina.

Configurar la clave en User Secrets o variable de entorno:

```bash
dotnet user-secrets set "Gemini:ApiKey" "<TU_API_KEY>" --project IGym.Api
# o
setx Gemini__ApiKey "<TU_API_KEY>"
```

El modelo se configura en `Gemini:Model` (el usuario puede elegir el que prefiera). Si ese modelo falla (por alta demanda o porque dejó de existir), el servicio reintenta automáticamente con el modelo de respaldo gratuito `gemini-3.5-flash-lite`. Sin clave configurada, el endpoint devuelve 500 con un mensaje claro.

## Reglas de negocio implementadas

- DNI obligatorio, único, de 7 u 8 dígitos.
- Nombre, apellido y teléfono obligatorios.
- El socio puede desactivarse sin borrar su historial; al cambiar su estado se sincroniza el usuario del portal con `Activo`.
- Un pago siempre genera una membresión con el precio y duración del plan.
- Un pago anticipado crea la membresía siguiente; `Programada` es un estado de presentación mientras `Inicio > hoy`.
- La membresía es válida desde su fecha de inicio hasta su fecha de fin (ambas inclusive).
- La recaudación y el resumen mensual suman los pagos por `FechaPago`, no por el inicio de la membresía.
- El ingreso se autoriza solo si el socio está activo y tiene una membresía vigente **hoy**.
- Se permite un solo ingreso autorizado cada 12 horas por socio; el resto se rechaza con el motivo `IngresoReciente`.
- Los ingresos rechazados también se registran, con su motivo, pero no reinician el intervalo.
- El panel se actualiza en tiempo real por SignalR y reintenta la conexión si se cae.
- La ventana del kiosco se abre desde el panel en `/ingreso` y comparte la sesión del login principal; no se pide el usuario kiosco ni su contraseña.
- El cierre de sesión en cualquier ventana se sincroniza con las demás del mismo navegador.
- El primer pago de un socio crea su usuario del portal con el DNI como contraseña inicial y `DebeCambiarPassword = true`.
- El portal obliga a cambiar la contraseña en el primer ingreso; la nueva debe tener al menos 8 caracteres y no puede ser el DNI.
- El login del panel rechaza a los usuarios con rol `Socio`, y el portal rechaza a los roles administrativos.
- Las fechas se guardan en UTC y los cálculos de "hoy" usan la zona horaria configurada.
- Editar un plan (`PUT /api/planes/{id}`) actualiza nombre, precio, duración y estado.
- Se puede anular un pago (`POST /api/pagos/{id}/anular`); el pago queda marcado como anulado, deja de contar en la recaudación y su membresía asociada se cancela.
- El escaneo de máquinas tiene rate limiting por usuario (10 peticiones cada 10 minutos) para proteger la cuota de Gemini.
- El historial de cargas se registra al cambiar peso o repeticiones (solo cuando los valores iniciales no son cero) y sobrevive a la eliminación de un ejercicio de la rutina.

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

La API también aplica las migraciones pendientes al iniciar. La migración `AccesoPortalSocio` agrega a `Usuarios` el vínculo con el socio (`SocioId`), el flag `DebeCambiarPassword` y el índice único del vínculo. Al arrancar, el seeder crea el acceso al portal de los socios que ya tenían pagos registrados, usando su DNI como contraseña inicial. La migración `RutinasSocio` crea las tablas `Rutinas` y `RutinaEjercicios`, con el índice único de nombre por socio y el índice único de ejercicio por rutina. La migración `AgregarHistorialCargas` crea `RegistrosCarga`, guarda una foto de las cargas existentes y registra automáticamente cada cambio de peso o repeticiones. La migración `AgregarAnulacionPagos` agrega a `Pagos` las columnas de anulación (`Anulado`, `FechaAnulacionUtc`, `MotivoAnulacion`).

## Próximos pasos sugeridos

- Integración con una pasarela de pago y envío de recibos por email.
- Reservas de clases.

## Capturas

### Panel de administración

| Login | Dashboard |
|---|---|
| ![Login administrador](screenshots/01_login_admin.png) | ![Dashboard](screenshots/02_dashboard.png) |

| Socios | Alta/edición de socio |
|---|---|
| ![Socios](screenshots/03_socios.png) | ![Socio profesor](screenshots/03_socios_profesor.png) |

| Membresías | Pagos |
|---|---|
| ![Membresías](screenshots/04_membresias.png) | ![Pagos](screenshots/05_pagos.png) |

| Registrar pago | Ingresos |
|---|---|
| ![Registrar nuevo pago](screenshots/05_registrar_nuevos_pagos.png) | ![Ingresos](screenshots/06_ingresos.png) |

| Rutinas (catálogo) | Rutinas (GIF) |
|---|---|
| ![Rutinas](screenshots/07_rutinas.png) | ![Rutinas con GIF](screenshots/07_rutinas_gif.png) |

| Planes | Reportes |
|---|---|
| ![Planes](screenshots/08_planes.png) | ![Reportes](screenshots/09_reportes.png) |

### Kiosco de ingreso

| Kiosco | Ingreso autorizado |
|---|---|
| ![Kiosco](screenshots/10_kiosco.png) | ![Ingreso aceptado](screenshots/10_kiosko_aceptado.png) |

| Ingreso rechazado | |
|---|---|
| ![Ingreso rechazado](screenshots/10_kiosko_rebote.png) | |

### Portal de socios

| Login portal | Inicio |
|---|---|
| ![Login portal](screenshots/11_login_portal.png) | ![Portal inicio](screenshots/12_portal_inicio.png) |

| Rutinas | Rutina con ejercicios |
|---|---|
| ![Portal rutinas](screenshots/13_portal_rutinas.png) | ![Rutinas agregadas](screenshots/13_portal_rutinas_agregadas.png) |

| Mis rutinas | Escanear máquina |
|---|---|
| ![Mis rutinas](screenshots/14_portal_mis_rutinas.png) | ![Escanear máquina](screenshots/15_portal_escanear.png) |

| Historial de entrenamiento | Cambiar contraseña |
|---|---|
| ![Historial de entrenamiento](screenshots/17_portal_historial.png) | ![Cambiar contraseña](screenshots/16_portal_cambiar_password.png) |
