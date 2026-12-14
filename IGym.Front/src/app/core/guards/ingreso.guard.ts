import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

/**
 * La ventana del kiosco se abre desde el login principal y comparte su
 * sesión, por lo que cualquier usuario autenticado puede ver la pantalla
 * de ingreso. Solo exige estar logueado.
 */
export const ingresoGuard: CanActivateFn = (_route, state) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (!auth.autenticado()) {
    return router.createUrlTree(['/login'], {
      queryParams: { returnUrl: state.url },
    });
  }

  return true;
};
