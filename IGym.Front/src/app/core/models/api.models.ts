export interface Paginado<T> {
  items: T[];
  total: number;
  pagina: number;
  tamanoPagina: number;
  totalPaginas: number;
  hayPaginaSiguiente: boolean;
}

export interface MembresiaResumen {
  id: number;
  planId: number;
  plan: string;
  inicio: string;
  fin: string;
  estado: string;
  vigente: boolean;
  precio: number;
  moneda: string;
}

export interface Socio {
  id: number;
  documento: string;
  nombre: string;
  apellido: string;
  nombreCompleto: string;
  telefono: string;
  email: string | null;
  fechaAlta: string;
  activo: boolean;
  esProfesor: boolean;
  membresiaActual: MembresiaResumen | null;
}

/** Datos que el socio ve en su propio portal. */
export interface SocioPortal {
  id: number;
  documento: string;
  nombre: string;
  apellido: string;
  nombreCompleto: string;
  telefono: string;
  fechaAlta: string;
  activo: boolean;
  membresiaActual: MembresiaResumen | null;
  membresiaProgramada: MembresiaResumen | null;
  debeCambiarPassword: boolean;
}

export interface Plan {
  id: number;
  nombre: string;
  precio: number;
  moneda: string;
  duracionDias: number;
  activo: boolean;
}

export interface Membresia {
  id: number;
  socioId: number;
  socio: string;
  documento: string;
  planId: number;
  plan: string;
  inicio: string;
  fin: string;
  estado: string;
  vigente: boolean;
  precioPagado: number;
  moneda: string;
  fechaCreacion: string;
}

export interface Pago {
  id: number;
  numeroRecibo: string;
  socioId: number;
  socio: string;
  documento: string;
  monto: number;
  moneda: string;
  medioPago: string;
  fechaPago: string;
  observaciones: string | null;
  membresia: MembresiaResumen | null;
  anulado: boolean;
  fechaAnulacionUtc: string | null;
  motivoAnulacion: string | null;
}

export interface Ingreso {
  id: number;
  fechaHora: string;
  autorizado: boolean;
  motivoRechazo: string | null;
  documentoIngresado: string;
  socioId: number | null;
  socio: string | null;
  membresiaId: number | null;
}

export interface ResultadoIngreso {
  ingresoId: number;
  autorizado: boolean;
  mensaje: string;
  socio: Socio | null;
  membresia: MembresiaResumen | null;
  ultimoIngresoUtc: string | null;
  proximoIngresoUtc: string | null;
}

/** Evento que llega por SignalR cuando se procesa un ingreso en el kiosco. */
export interface IngresoEvento {
  ingresoId: number;
  autorizado: boolean;
  documentoIngresado: string;
  socioId: number | null;
  socio: string | null;
  fechaHoraUtc: string;
  mensaje: string;
}

export interface ResumenGeneral {
  sociosTotal: number;
  sociosActivos: number;
  sociosSinMembresia: number;
  membresiasActivas: number;
  membresiasVencidas: number;
  ingresosHoy: number;
  ingresosRechazadosHoy: number;
  recaudacionMes: number;
  pagosMes: number;
  moneda: string;
}

export interface RecaudacionPorDia {
  fecha: string;
  cantidadPagos: number;
  total: number;
}

export interface RecaudacionPorMedio {
  medioPago: string;
  cantidadPagos: number;
  total: number;
}

export interface Recaudacion {
  desde: string;
  hasta: string;
  total: number;
  cantidadPagos: number;
  moneda: string;
  porDia: RecaudacionPorDia[];
  porMedio: RecaudacionPorMedio[];
}

/** Catálogo de rutinas: grupos musculares y ejercicios con su GIF demostrativo. */
export interface GrupoRutina {
  id: string;
  nombre: string;
  descripcion: string;
  icono: string;
}

export interface EjercicioRutina {
  id: string;
  nombre: string;
  grupo: string;
  musculo: string;
  musculoNombre: string;
  equipo: string;
  equipoNombre: string;
  categoria: string;
  categoriaNombre: string;
  gifUrl: string;
}

export interface CatalogoRutinas {
  version: number;
  fuente: string;
  generado: string;
  grupos: GrupoRutina[];
  ejercicios: EjercicioRutina[];
}

/** Rutina personal del socio, organizada como una carpeta. */
export interface RutinaEjercicio {
  id: number;
  ejercicioId: string;
  nombre: string;
  grupo: string;
  musculo: string;
  equipo: string;
  gifUrl: string;
  peso: number;
  repeticiones: number;
}

export interface Rutina {
  id: number;
  nombre: string;
  totalEjercicios: number;
  ejercicios: RutinaEjercicio[];
}

export interface CrearRutinaRequest {
  nombre: string;
}

export interface AgregarEjercicioRequest {
  ejercicioId: string;
  nombre: string;
  grupo: string;
  musculo: string;
  equipo: string;
  gifUrl: string;
  peso: number;
  repeticiones: number;
}

export interface ActualizarEjercicioRequest {
  peso: number;
  repeticiones: number;
}

/** Registro histórico de peso y repeticiones de un ejercicio. */
export interface RegistroCargaHistorial {
  id: number;
  ejercicioId: string;
  nombre: string;
  grupo: string;
  musculo: string;
  equipo: string;
  rutinaNombre: string;
  peso: number;
  repeticiones: number;
  volumen: number;
  fecha: string;
  fechaLocal: string;
}

export interface ResumenHistorial {
  totalRegistros: number;
  pesoMaximo: number;
  volumenTotal: number;
  repeticionesTotales: number;
  diasEntrenados: number;
  ejercicioFavorito: string | null;
}

export interface EjercicioHistorial {
  ejercicioId: string;
  nombre: string;
}

export interface HistorialCargas {
  registros: RegistroCargaHistorial[];
  resumen: ResumenHistorial;
  ejercicios: EjercicioHistorial[];
}

export interface HistorialCargasFiltros {
  desde?: string;
  hasta?: string;
  ejercicioId?: string;
}

export interface EscanearMaquinaResponse {
  equipo: string;
  equipoNombre: string;
  descripcion: string | null;
}
