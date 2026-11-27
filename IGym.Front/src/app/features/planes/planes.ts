import { Component, inject, OnInit, signal } from '@angular/core';
import { Plan } from '../../core/models/api.models';
import { CatalogosService } from '../../core/services/catalogos.service';
import { mensajeDeError } from '../../core/utils/errores';
import { moneda } from '../../core/utils/formato';

@Component({
  selector: 'app-planes',
  imports: [],
  templateUrl: './planes.html',
  styleUrl: './planes.css',
})
export class Planes implements OnInit {
  private readonly service = inject(CatalogosService);

  readonly planes = signal<Plan[]>([]);
  readonly cargando = signal(true);
  readonly error = signal<string | null>(null);
  readonly formatoMoneda = moneda;

  ngOnInit(): void {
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
}
