# IGym Front

Aplicación en **Angular 20** para la API de IGym. Incluye el panel de administración, el portal de socios y el kiosco de ingreso, todos con login JWT.

## Requisitos

- Node.js 22 y npm.
- La API de IGym corriendo en `http://localhost:5143` (ver `../README.md`).

## Ejecutar

```bash
npm install
npm start
```

Abrir `http://localhost:4200`. El panel de administración está en `/admin` (login en `/login`) y el portal de socios en `/portal` (login en `/portal/login`).

## Configuración

Las URLs de la API y del hub están en `src/environments/environment.ts`:

```ts
export const environment = {
  apiUrl: 'http://localhost:5143/api',
  hubUrl: 'http://localhost:5143/hubs/ingresos',
};
```

El backend habilita CORS para `http://localhost:4200` en desarrollo y para el dominio de Vercel en producción. Si cambiás el puerto del front o desplegás en otro dominio, actualizá `Cors:AllowedOrigins` en `IGym.Api/appsettings.json`.

No hay credenciales ni secretos en este proyecto: el token se guarda en `sessionStorage` del navegador y se envía como `Authorization: Bearer <token>` mediante un interceptor. La conexión de SignalR usa el mismo token.

## Tiempo real

El panel mantiene una conexión SignalR con `/hubs/ingresos`. Cuando el kiosco registra un ingreso, el evento `ingresoRegistrado` refresca el historial de `/admin/checkins` y los indicadores del panel. La interfaz muestra un indicador **En vivo** y, si la conexión se corta, reintenta automáticamente.

El kiosco se abre en una ventana aparte desde el menú o desde el botón **Abrir kiosco en ventana nueva**. La ventana se abre en `/ingreso` y comparte la sesión del panel (`sessionStorage`), por lo que no se pide el usuario kiosco ni su contraseña. Al cerrar sesión en el panel, la ventana del kiosco también queda sin sesión.

## Portal de socios

El portal está en `/portal` y su login en `/portal/login`. Se ingresa con **DNI y contraseña**. Cuando el administrador registra el primer pago de un socio, la API crea el acceso con el DNI como contraseña inicial. En el primer ingreso, `socioGuard` redirige a `/portal/cambiar-password` hasta que el socio elija una contraseña nueva.

El portal muestra el estado de la membresía (activa, vencida o programada), los datos del socio y el acceso a las rutinas. El panel y el portal comparten el token en `sessionStorage`, pero cada uno valida el rol: el panel acepta `Administrador`/`Recepcion` y el portal solo `Socio`.

En **Mis rutinas** (`/portal/mis-rutinas`) el socio crea carpetas (por ejemplo, "Lunes"), las renombra o elimina, y agrega ejercicios desde el catálogo buscando por grupo y músculo. Cada ejercicio guarda el peso y las repeticiones que levantó, editables en línea.

## Rutinas

La vista `/admin/rutinas` muestra un catálogo de ejercicios agrupados por parte del cuerpo. Al entrar se elige un grupo (pecho, espalda, hombros, brazos, piernas, core o cardio) y se listan los ejercicios con un GIF demostrativo, búsqueda por nombre/músculo/equipamiento, filtros y paginación.

El catálogo es un archivo estático en `public/rutinas/ejercicios.json`, así que no necesita la API. Para regenerarlo desde la fuente original:

```bash
node scripts/generar-rutinas.mjs
```

Las animaciones se cargan desde jsDelivr; si un GIF no está disponible, la tarjeta muestra un aviso. Datos y GIFs: [ExerciseGymGifsDB](https://github.com/JahelCuadrado/ExerciseGymGifsDB).

## Funciones disponibles

| Vista | Ruta | Qué hace |
| --- | --- | --- |
| Panel | `/admin` | Indicadores generales y accesos rápidos. |
| Socios | `/admin/socios` | Alta, edición, búsqueda, activar/desactivar. |
| Membresías | `/admin/membresias` | Consulta con filtros por socio, estado y vigencia. |
| Pagos | `/admin/pagos` | Registro de pagos y consulta con filtros. |
| Ingresos | `/admin/checkins` | Control de ingreso por DNI e historial. |
| Rutinas | `/admin/rutinas` | Catálogo de ejercicios por grupo muscular con GIFs, búsqueda y filtros. |
| Pantalla de ingreso | `/ingreso` | Solo con teclado numérico (sin botones de salida), cartel de bienvenida de 3 s y bloqueo de 12 h. Se abre en una ventana aparte y comparte la sesión del login principal. |
| Planes | `/admin/planes` | Planes de membresía. |
| Reportes | `/admin/reportes` | Recaudación por período, medio de pago y día. |
| Login de socios | `/portal/login` | Ingreso con DNI y contraseña. |
| Portal del socio | `/portal` | Membresía, datos personales y accesos rápidos. |
| Rutinas del socio | `/portal/rutinas` | El mismo catálogo de rutinas, dentro del portal. |
| Mis rutinas | `/portal/mis-rutinas` | Carpetas por día con ejercicios, peso y repeticiones. |
| Escanear máquina | `/portal/escanear` | Captura una foto del equipo y muestra los ejercicios disponibles. |
| Cambio de contraseña | `/portal/cambiar-password` | Obligatorio en el primer ingreso. |

## Estructura

```text
src/app/
  core/         Modelos, servicios HTTP, SignalR, guards, interceptor y utilidades
  layout/       Shells del panel y del portal
  features/     Login, portal, kiosco y una carpeta por vista funcional
  app.routes.ts Rutas lazy bajo /admin, /portal y /ingreso, protegidas por rol
```

## Comandos

```bash
npm start                       # servidor de desarrollo
npm run build                   # build de producción en dist/IGym.Front
node scripts/generar-rutinas.mjs # regenera public/rutinas/ejercicios.json
```
