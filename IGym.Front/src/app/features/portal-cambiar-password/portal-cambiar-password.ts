import { Component, OnDestroy, inject, signal } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { PortalService } from '../../core/services/portal.service';
import { mensajeDeError } from '../../core/utils/errores';
import { PasswordToggle } from '../../shared/password-toggle/password-toggle';

function coinciden(grupo: AbstractControl): ValidationErrors | null {
  const nueva = grupo.get('passwordNueva')?.value;
  const repetir = grupo.get('repetir')?.value;

  if (!nueva || !repetir) {
    return null;
  }

  return nueva === repetir ? null : { noCoinciden: true };
}

@Component({
  selector: 'app-portal-cambiar-password',
  imports: [ReactiveFormsModule, RouterLink, PasswordToggle],
  templateUrl: './portal-cambiar-password.html',
  styleUrl: './portal-cambiar-password.css',
})
export class PortalCambiarPassword implements OnDestroy {
  private readonly fb = inject(FormBuilder);
  private readonly portal = inject(PortalService);
  private readonly router = inject(Router);

  readonly auth = inject(AuthService);
  readonly guardando = signal(false);
  readonly error = signal<string | null>(null);
  readonly exito = signal<string | null>(null);
  readonly mostrarActual = signal(false);
  readonly mostrarNueva = signal(false);
  readonly mostrarRepetir = signal(false);

  private temporizador?: ReturnType<typeof setTimeout>;

  readonly form = this.fb.nonNullable.group(
    {
      passwordActual: ['', [Validators.required]],
      passwordNueva: [
        '',
        [Validators.required, Validators.minLength(8), Validators.maxLength(100)],
      ],
      repetir: ['', [Validators.required]],
    },
    { validators: coinciden },
  );

  alternarActual(): void {
    this.mostrarActual.update((visible) => !visible);
  }

  alternarNueva(): void {
    this.mostrarNueva.update((visible) => !visible);
  }

  alternarRepetir(): void {
    this.mostrarRepetir.update((visible) => !visible);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.guardando.set(true);
    this.error.set(null);
    this.exito.set(null);

    const valores = this.form.getRawValue();

    this.portal
      .cambiarPassword({
        passwordActual: valores.passwordActual,
        passwordNueva: valores.passwordNueva,
      })
      .subscribe({
        next: () => {
          this.auth.marcarPasswordCambiada();
          this.exito.set('Contraseña actualizada. Volviendo a tu cuenta…');
          this.guardando.set(false);
          this.temporizador = setTimeout(() => void this.router.navigate(['/portal']), 1200);
        },
        error: (err) => {
          this.error.set(mensajeDeError(err, 'No se pudo cambiar la contraseña.'));
          this.guardando.set(false);
        },
      });
  }

  ngOnDestroy(): void {
    if (this.temporizador) {
      clearTimeout(this.temporizador);
    }
  }
}
