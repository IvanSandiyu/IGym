# IGym Front

Panel de administración en **Angular 20** para la API de IGym. Incluye login con JWT y las vistas de las funciones ya implementadas en el backend.

## Requisitos

- Node.js 22 y npm.
- La API de IGym corriendo en `http://localhost:5143` (ver `../README.md`).

## Ejecutar

```bash
npm install
npm start
```

Abrir `http://localhost:4200`. Al iniciar, si no hay sesión, se muestra el login. Con credenciales válidas se navega automáticamente al panel.

## Configuración

La URL de la API está en `src/environments/environment.ts`:

```ts
export const environment = {
  apiUrl: 'http://localhost:5143/api',
};
```

El backend habilita CORS solo para `http://localhost:4200`. Si cambiás el puerto del front o desplegás en otro dominio, actualizá la política `AngularDev` en `IGym.Api/Program.cs`.

No hay credenciales ni secretos en este proyecto: el token se guarda en `sessionStorage` del navegador y se envía como `Authorization: Bearer <token>` mediante un interceptor.

## Funciones disponibles

| Vista | Ruta | Qué hace |
| --- | --- | --- |
| Panel | `/admin` | Indicadores generales y accesos rápidos. |
| Socios | `/admin/socios` | Alta, edición, búsqueda, activar/desactivar. |
| Membresías | `/admin/membresias` | Consulta con filtros por socio, estado y vigencia. |
| Pagos | `/admin/pagos` | Registro de pagos y consulta con filtros. |
| Ingresos | `/admin/checkins` | Control de ingreso por DNI e historial. |
| Pantalla de ingreso | `/ingreso` | Kiosco solo con teclado numérico (sin botones de salida), cartel de bienvenida de 3 s y bloqueo de 12 h. |
| Planes | `/admin/planes` | Planes de membresía. |
| Reportes | `/admin/reportes` | Recaudación por período, medio de pago y día. |

## Estructura

```text
src/app/
  core/         Modelos, servicios HTTP, guard, interceptor y utilidades
  layout/       Shell del panel (sidebar + topbar)
  features/     Login y una carpeta por vista funcional
  app.routes.ts Rutas lazy bajo /admin y /ingreso, protegidas por authGuard
```

## Comandos

```bash
npm start          # servidor de desarrollo
npm run build      # build de producción en dist/IGym.Front
```
