import { Component, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../core/services/auth.service';

@Component({
  selector: 'app-portal-layout',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './portal-layout.html',
  styleUrl: './portal-layout.css',
})
export class PortalLayout {
  readonly auth = inject(AuthService);
  readonly menuAbierto = signal(false);

  cerrarSesion(): void {
    this.menuAbierto.set(false);
    this.auth.logout();
  }
}
