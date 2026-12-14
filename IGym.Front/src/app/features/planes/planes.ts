import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Plan } from '../../core/models/api.models';
import { CatalogosService } from '../../core/services/catalogos.service';
import { mensajeDeError } from '../../core/utils/errores';
import { moneda } from '../../core/utils/formato';

@Component({
  selector: 'app-planes',
  imports: [ReactiveFormsModule],
  templateUrl: './planes.html',
  styleUrl: './planes.css',
})
export class Planes implements OnInit {
  private readonly service = inject(CatalogosService);
  private readonly fb = inject(FormBuilder);

  readonly planes = signal<Plan[]>([]);
  readonly cargando = signal(true);
  readonly error = signal<string | null>(null);
  readonly mensaje = signal<string | null>(null);
  readonly editando = signal<Plan | null>(null);
  readonly guardando = signal(false);
  readonly formatoMoneda = moneda;

  readonly form = this.fb.nonNullable.group({
    nombre: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(100)]],
    precio: [0, [Validators.required, Validators.min(0.01)]],
    duracionDias: [30, [Validators.required, Validators.min(1), Validators.max(366)]],
    activo: [true],
  });

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.cargando.set(true);
    this.error.set(null);

    this.service.listarPlanes(false).subscribe({
      next: (datos) => {
        this.planes.set(datos);
        this.cargando.set(false);
      },
      error: (err) => {
        this.error.set(mensajeDeError(err, 'No se pudo cargar los planes.'));
        this.cargando.set(false);
      },
    });
  }

  editar(plan: Plan): void {
    this.error.set(null);
    this.mensaje.set(null);
    this.editando.set(plan);
    this.form.reset({
      nombre: plan.nombre,
      precio: plan.precio,
      duracionDias: plan.duracionDias,
      activo: plan.activo,
    });
  }

  cerrar(): void {
    this.editando.set(null);
    this.guardando.set(false);
  }

  guardar(): void {
    const plan = this.editando();
    if (!plan || this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.guardando.set(true);
    this.error.set(null);

    this.service.actualizarPlan(plan.id, this.form.getRawValue()).subscribe({
      next: (actualizado) => {
        this.planes.update((lista) =>
          lista.map((item) => (item.id === actualizado.id ? actualizado : item)),
        );
        this.mensaje.set(`Plan ${actualizado.nombre} actualizado.`);
        this.guardando.set(false);
        this.editando.set(null);
      },
      error: (err) => {
        this.error.set(mensajeDeError(err, 'No se pudo actualizar el plan.'));
        this.guardando.set(false);
      },
    });
  }
}
