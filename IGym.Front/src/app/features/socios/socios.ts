import { FormsModule } from '@angular/forms';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Socio } from '../../core/models/api.models';
import { SociosService } from '../../core/services/socios.service';
import { mensajeDeError } from '../../core/utils/errores';
import { fechaCorta, moneda } from '../../core/utils/formato';

@Component({
  selector: 'app-socios',
  imports: [ReactiveFormsModule, FormsModule],
  templateUrl: './socios.html',
  styleUrl: './socios.css',
})
export class Socios implements OnInit {
  private readonly service = inject(SociosService);
  private readonly fb = inject(FormBuilder);

  readonly socios = signal<Socio[]>([]);
  readonly pagina = signal(1);
  readonly total = signal(0);
  readonly totalPaginas = signal(0);
  readonly busqueda = signal('');
  readonly soloActivos = signal(false);
  readonly cargando = signal(false);
  readonly error = signal<string | null>(null);
  readonly mensaje = signal<string | null>(null);
  readonly editando = signal<Socio | null>(null);
  readonly formularioVisible = signal(false);
  readonly guardando = signal(false);
  readonly restableciendo = signal<number | null>(null);
  readonly formatoFecha = fechaCorta;
  readonly formatoMoneda = moneda;

  readonly form = this.fb.nonNullable.group({
    documento: ['', [Validators.required, Validators.pattern(/^\d{7,8}$/)]],
    nombre: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
    apellido: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
    telefono: [
      '',
      [Validators.required, Validators.maxLength(30), Validators.pattern(/^(?=(?:\D*\d){6,})[0-9+()\-\s]{1,30}$/)],
    ],
    email: ['', [Validators.email, Validators.maxLength(200)]],
    esProfesor: [false],
  });

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.cargando.set(true);
    this.error.set(null);

    this.service
      .listar({
        buscar: this.busqueda(),
        soloActivos: this.soloActivos(),
        pagina: this.pagina(),
        tamanoPagina: 10,
      })
      .subscribe({
        next: (respuesta) => {
          this.socios.set(respuesta.items);
          this.total.set(respuesta.total);
          this.totalPaginas.set(respuesta.totalPaginas);
          this.cargando.set(false);
        },
        error: (err) => {
          this.error.set(mensajeDeError(err, 'No se pudo cargar la lista de socios.'));
          this.cargando.set(false);
        },
      });
  }

  aplicarFiltros(): void {
    this.pagina.set(1);
    this.cargar();
  }

  cambiarPagina(nueva: number): void {
    if (nueva < 1 || nueva > Math.max(1, this.totalPaginas())) {
      return;
    }
    this.pagina.set(nueva);
    this.cargar();
  }

  abrirNuevo(): void {
    this.editando.set(null);
    this.form.reset({ documento: '', nombre: '', apellido: '', telefono: '', email: '', esProfesor: false });
    this.form.controls.documento.enable();
    this.formularioVisible.set(true);
    this.error.set(null);
    this.mensaje.set(null);
  }

  abrirEditar(socio: Socio): void {
    this.editando.set(socio);
    this.form.reset({
      documento: socio.documento,
      nombre: socio.nombre,
      apellido: socio.apellido,
      telefono: socio.telefono,
      email: socio.email ?? '',
      esProfesor: socio.esProfesor,
    });
    this.form.controls.documento.disable();
    this.formularioVisible.set(true);
    this.error.set(null);
    this.mensaje.set(null);
  }

  cerrarFormulario(): void {
    this.formularioVisible.set(false);
    this.guardando.set(false);
  }

  guardar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.guardando.set(true);
    this.error.set(null);
    const valores = { ...this.form.getRawValue(), email: this.form.getRawValue().email || null };
    const socio = this.editando();

    const peticion = socio
      ? this.service.actualizar(socio.id, {
          nombre: valores.nombre,
          apellido: valores.apellido,
          telefono: valores.telefono,
          email: valores.email,
          esProfesor: valores.esProfesor,
        })
      : this.service.crear({ ...valores, esProfesor: valores.esProfesor });

    peticion.subscribe({
      next: () => {
        this.cerrarFormulario();
        this.mensaje.set(socio ? 'Socio actualizado correctamente.' : 'Socio creado correctamente.');
        this.cargar();
      },
      error: (err) => {
        this.error.set(mensajeDeError(err, 'No se pudo guardar el socio.'));
        this.guardando.set(false);
      },
    });
  }

  cambiarEstado(socio: Socio): void {
    const accion = socio.activo ? 'desactivar' : 'activar';
    if (!confirm(`¿Desea ${accion} al socio ${socio.nombreCompleto}?`)) {
      return;
    }

    this.service.cambiarEstado(socio.id, !socio.activo).subscribe({
      next: () => {
        this.mensaje.set(`Socio ${accion}do correctamente.`);
        this.cargar();
      },
      error: (err) => this.error.set(mensajeDeError(err, 'No se pudo cambiar el estado.')),
    });
  }

  cambiarProfesor(socio: Socio): void {
    const accion = socio.esProfesor ? 'quitar el rol de profesor a' : 'marcar como profesor a';
    if (!confirm(`¿Desea ${accion} ${socio.nombreCompleto}?`)) {
      return;
    }

    this.service.cambiarProfesor(socio.id, !socio.esProfesor).subscribe({
      next: () => {
        this.mensaje.set('Profesor actualizado correctamente.');
        this.cargar();
      },
      error: (err) => this.error.set(mensajeDeError(err, 'No se pudo actualizar el profesor.')),
    });
  }

  restablecerPassword(socio: Socio): void {
    const confirmado = confirm(
      `¿Restablecer la contraseña de ${socio.nombreCompleto}?\n\n` +
        `La nueva contraseña será su DNI (${socio.documento}) y deberá cambiarla ` +
        `la próxima vez que ingrese al portal.`,
    );

    if (!confirmado) {
      return;
    }

    this.restableciendo.set(socio.id);
    this.error.set(null);
    this.mensaje.set(null);

    this.service.restablecerPassword(socio.id).subscribe({
      next: () => {
        this.restableciendo.set(null);
        this.mensaje.set(
          `Contraseña restablecida. ${socio.nombreCompleto} debe ingresar con su DNI ` +
            `y cambiarla al iniciar sesión.`,
        );
      },
      error: (err) => {
        this.restableciendo.set(null);
        this.error.set(mensajeDeError(err, 'No se pudo restablecer la contraseña.'));
      },
    });
  }

  haySiguiente(): boolean {
    return this.pagina() < Math.max(1, this.totalPaginas());
  }

  max(a: number, b: number): number {
    return Math.max(a, b);
  }

  invalidado(campo: string): boolean {
    const control = this.form.get(campo);
    return !!control && control.invalid && control.touched;
  }
}
