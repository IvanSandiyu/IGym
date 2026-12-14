import { FormsModule, FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { Pago, Plan, Paginado, Socio } from '../../core/models/api.models';
import { CatalogosService } from '../../core/services/catalogos.service';
import { PagosService } from '../../core/services/pagos.service';
import { SociosService } from '../../core/services/socios.service';
import { mensajeDeError } from '../../core/utils/errores';
import { fechaCorta, fechaHora, moneda } from '../../core/utils/formato';

@Component({
  selector: 'app-pagos',
  imports: [ReactiveFormsModule, FormsModule],
  templateUrl: './pagos.html',
  styleUrl: './pagos.css',
})
export class Pagos implements OnInit {
  private readonly service = inject(PagosService);
  private readonly sociosService = inject(SociosService);
  private readonly catalogos = inject(CatalogosService);
  private readonly fb = inject(FormBuilder);

  readonly pagos = signal<Pago[]>([]);
  readonly pagina = signal(1);
  readonly total = signal(0);
  readonly totalPaginas = signal(0);
  readonly socioId = signal<number | null>(null);
  readonly desde = signal('');
  readonly hasta = signal('');
  readonly medioPago = signal('');
  readonly cargando = signal(false);
  readonly error = signal<string | null>(null);
  readonly mensaje = signal<string | null>(null);
  readonly formularioVisible = signal(false);
  readonly guardando = signal(false);
  readonly anulandoId = signal<number | null>(null);
  readonly socios = signal<Socio[]>([]);
  readonly planes = signal<Plan[]>([]);
  readonly ultimoPago = signal<Pago | null>(null);
  readonly busquedaSocio = signal('');
  readonly socioSeleccionado = signal<Socio | null>(null);
  readonly buscandoSocios = signal(false);
  private temporizadorBusqueda?: ReturnType<typeof setTimeout>;
  readonly formatoFecha = fechaCorta;
  readonly formatoFechaHora = fechaHora;
  readonly formatoMoneda = moneda;

  readonly sociosFiltrados = computed<Socio[]>(() => {
    const termino = this.busquedaSocio().trim().toLowerCase();
    const lista = this.socios();

    if (!termino) {
      return lista;
    }

    return lista.filter((socio) =>
      `${socio.documento} ${socio.nombreCompleto}`.toLowerCase().includes(termino),
    );
  });

  readonly form = this.fb.nonNullable.group({
    socioId: [0, [Validators.required, Validators.min(1)]],
    medioPago: ['Efectivo', [Validators.required]],
    planId: [null as number | null],
    observaciones: ['', [Validators.maxLength(500)]],
  });

  ngOnInit(): void {
    this.cargar();
  }

  anular(pago: Pago): void {
    if (pago.anulado || this.anulandoId() !== null) {
      return;
    }

    const confirmado = window.confirm(
      `¿Anular el recibo ${pago.numeroRecibo} por ${this.formatoMoneda(pago.monto, pago.moneda)}?\n\n` +
        'La membresía generada por este pago quedará cancelada y el importe no se contará en la recaudación.',
    );

    if (!confirmado) {
      return;
    }

    const motivo = window.prompt('Motivo de la anulación (opcional):')?.trim() || null;

    this.anulandoId.set(pago.id);
    this.error.set(null);
    this.mensaje.set(null);

    this.service.anular(pago.id, motivo).subscribe({
      next: (actualizado) => {
        this.pagos.update((lista) =>
          lista.map((item) => (item.id === actualizado.id ? actualizado : item)),
        );
        this.mensaje.set(`Recibo ${actualizado.numeroRecibo} anulado correctamente.`);
        this.anulandoId.set(null);
        this.cargar();
      },
      error: (err) => {
        this.error.set(mensajeDeError(err, 'No se pudo anular el pago.'));
        this.anulandoId.set(null);
      },
    });
  }

  cargar(): void {
    this.cargando.set(true);
    this.error.set(null);

    this.service
      .listar({
        socioId: this.socioId() ?? undefined,
        desde: this.desde() || undefined,
        hasta: this.hasta() || undefined,
        medioPago: this.medioPago() || undefined,
        pagina: this.pagina(),
        tamanoPagina: 10,
      })
      .subscribe({
        next: (respuesta: Paginado<Pago>) => {
          this.pagos.set(respuesta.items);
          this.total.set(respuesta.total);
          this.totalPaginas.set(respuesta.totalPaginas);
          this.cargando.set(false);
        },
        error: (err) => {
          this.error.set(mensajeDeError(err, 'No se pudo cargar los pagos.'));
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

  abrirNuevo(): void {
    this.error.set(null);
    this.mensaje.set(null);
    this.ultimoPago.set(null);
    this.busquedaSocio.set('');
    this.socioSeleccionado.set(null);
    this.form.reset({ socioId: 0, medioPago: 'Efectivo', planId: null, observaciones: '' });
    this.formularioVisible.set(true);

    this.cargarSocios('');

    this.catalogos.listarPlanes(true).subscribe({
      next: (datos) => this.planes.set(datos),
      error: (err) => this.error.set(mensajeDeError(err, 'No se pudo cargar la lista de planes.')),
    });
  }

  cargarSocios(termino: string): void {
    this.buscandoSocios.set(true);

    this.sociosService
      .listar({ buscar: termino || undefined, soloActivos: true, tamanoPagina: 20 })
      .subscribe({
        next: (respuesta) => {
          this.socios.set(respuesta.items);
          this.buscandoSocios.set(false);
        },
        error: (err) => {
          this.error.set(mensajeDeError(err, 'No se pudo cargar la lista de socios.'));
          this.buscandoSocios.set(false);
        },
      });
  }

  buscarSocio(valor: string): void {
    this.busquedaSocio.set(valor);

    if (this.temporizadorBusqueda) {
      clearTimeout(this.temporizadorBusqueda);
    }

    this.temporizadorBusqueda = setTimeout(() => {
      this.cargarSocios(valor.trim());
    }, 250);
  }

  seleccionarSocio(socio: Socio): void {
    this.socioSeleccionado.set(socio);
    this.form.controls.socioId.setValue(socio.id);
    this.busquedaSocio.set('');
  }

  limpiarSocio(): void {
    this.socioSeleccionado.set(null);
    this.form.controls.socioId.setValue(0);
    this.busquedaSocio.set('');
    this.cargarSocios('');
  }

  cerrarFormulario(): void {
    if (this.temporizadorBusqueda) {
      clearTimeout(this.temporizadorBusqueda);
    }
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
    const valores = this.form.getRawValue();

    this.service
      .registrar({
        socioId: valores.socioId,
        medioPago: valores.medioPago,
        planId: valores.planId || null,
        observaciones: valores.observaciones || null,
      })
      .subscribe({
        next: (pago) => {
          this.ultimoPago.set(pago);
          this.mensaje.set(`Pago ${pago.numeroRecibo} registrado. Membresía generada correctamente.`);
          this.guardando.set(false);
          this.cargar();
        },
        error: (err) => {
          this.error.set(mensajeDeError(err, 'No se pudo registrar el pago.'));
          this.guardando.set(false);
        },
      });
  }
}
