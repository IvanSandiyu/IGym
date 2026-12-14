import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const socioGuard: CanActivateFn = (_route, state) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (!auth.autenticado()) {
    return router.createUrlTree(['/portal/login'], {
      queryParams: { returnUrl: state.url },
    });
  }

  if (!auth.esSocio()) {
    return router.createUrlTree([auth.esKiosco() ? '/ingreso' : '/admin']);
  }

  // El primer ingreso obliga a reemplazar la contraseña inicial (el DNI).
  if (auth.debeCambiarPassword() && !state.url.startsWith('/portal/cambiar-password')) {
    return router.createUrlTree(['/portal/cambiar-password']);
  }

  return true;
};
