import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { mensajeDeError } from '../../core/utils/errores';
import { PasswordToggle } from '../../shared/password-toggle/password-toggle';

@Component({
  selector: 'app-portal-login',
  imports: [ReactiveFormsModule, RouterLink, PasswordToggle],
  templateUrl: './portal-login.html',
  styleUrl: './portal-login.css',
})
export class PortalLogin {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  readonly cargando = signal(false);
  readonly error = signal<string | null>(null);
  readonly mostrarPassword = signal(false);

  readonly form = this.fb.nonNullable.group({
    documento: ['', [Validators.required, Validators.pattern(/^\d{7,8}$/)]],
    password: ['', [Validators.required]],
  });

  alternarPassword(): void {
    this.mostrarPassword.update((visible) => !visible);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.cargando.set(true);
    this.error.set(null);

    this.auth.loginSocio(this.form.getRawValue()).subscribe({
      next: (respuesta) => {
        const destino = respuesta.usuario.debeCambiarPassword
          ? '/portal/cambiar-password'
          : this.destinoPostLogin();

        void this.router.navigateByUrl(destino);
      },
      error: (err) => {
        this.error.set(
          mensajeDeError(err, 'No se pudo iniciar sesión. Verificá tus datos e intentá nuevamente.'),
        );
        this.cargando.set(false);
      },
    });
  }

  private destinoPostLogin(): string {
    const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');

    // Solo rutas del portal: evita redirecciones a otro dominio o al panel.
    if (
      returnUrl &&
      returnUrl.startsWith('/portal') &&
      !returnUrl.startsWith('//') &&
      !returnUrl.startsWith('/portal/login')
    ) {
      return returnUrl;
    }

    return '/portal';
  }
}
