import { FormsModule } from '@angular/forms';
import { Component, inject, OnInit, signal } from '@angular/core';
import { Membresia } from '../../core/models/api.models';
import { CatalogosService } from '../../core/services/catalogos.service';
import { mensajeDeError } from '../../core/utils/errores';
import { fechaCorta, moneda } from '../../core/utils/formato';

@Component({
  selector: 'app-membresias',
  imports: [FormsModule],
  templateUrl: './membresias.html',
  styleUrl: './membresias.css',
})
export class Membresias implements OnInit {
  private readonly service = inject(CatalogosService);

  readonly membresias = signal<Membresia[]>([]);
  readonly pagina = signal(1);
  readonly total = signal(0);
  readonly totalPaginas = signal(0);
  readonly socioId = signal<number | null>(null);
  readonly estado = signal('');
  readonly vigentes = signal<string>('');
  readonly cargando = signal(false);
  readonly error = signal<string | null>(null);
  readonly formatoFecha = fechaCorta;
  readonly formatoMoneda = moneda;

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.cargando.set(true);
    this.error.set(null);

    const vigentes = this.vigentes();
    this.service
      .listarMembresias({
        socioId: this.socioId() ?? undefined,
        estado: this.estado() || undefined,
        vigentes: vigentes === '' ? undefined : vigentes === 'true',
        pagina: this.pagina(),
        tamanoPagina: 10,
      })
      .subscribe({
        next: (respuesta) => {
          this.membresias.set(respuesta.items);
          this.total.set(respuesta.total);
          this.totalPaginas.set(respuesta.totalPaginas);
          this.cargando.set(false);
        },
        error: (err) => {
          this.error.set(mensajeDeError(err, 'No se pudo cargar las membresías.'));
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

  haySiguiente(): boolean {
    return this.pagina() < Math.max(1, this.totalPaginas());
  }

  max(a: number, b: number): number {
    return Math.max(a, b);
  }

  claseEstado(estado: string): string {
    if (estado === 'Activa' || estado === 'Programada') return 'badge-success';
    if (estado === 'Vencida') return 'badge-danger';
    if (estado === 'Cancelada') return 'badge-neutral';
    return 'badge-warning';
  }
}
