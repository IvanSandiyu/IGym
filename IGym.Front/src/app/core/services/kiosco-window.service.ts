import { Injectable, inject } from '@angular/core';
import { Router } from '@angular/router';

/**
 * Abre el kiosco de ingreso en una ventana aparte para poder usar el panel
 * de administración al mismo tiempo. La ventana se reutiliza si ya está abierta.
 *
 * La ventana comparte la sesión del login principal: se abre en la pantalla
 * de ingreso y hereda el token, sin pedir credenciales del kiosco.
 */
@Injectable({ providedIn: 'root' })
export class KioscoWindowService {
  private readonly router = inject(Router);
  private ventana: Window | null = null;

  abrir(): boolean {
    if (this.ventana && !this.ventana.closed) {
      this.ventana.focus();
      return true;
    }

    // Se abre directamente en la pantalla de ingreso: la ventana hereda el
    // sessionStorage del panel y comparte su sesión.
    const url = this.router.serializeUrl(this.router.createUrlTree(['/ingreso']));
    const ventana = window.open(
      url,
      'igym-kiosco',
      'popup=yes,width=1280,height=800,left=80,top=60',
    );

    if (!ventana) {
      return false;
    }

    // La ventana ya heredó el sessionStorage; no necesita mantener el opener.
    ventana.opener = null;
    this.ventana = ventana;
    return true;
  }

  cerrar(): void {
    if (this.ventana && !this.ventana.closed) {
      this.ventana.close();
    }

    this.ventana = null;
  }
}
