export function fechaCorta(valor?: string | null): string {
  if (!valor) {
    return '—';
  }
  const partes = valor.slice(0, 10).split('-');
  if (partes.length !== 3) {
    return valor;
  }
  return `${partes[2]}/${partes[1]}/${partes[0]}`;
}

export function fechaHora(valor?: string | null): string {
  if (!valor) {
    return '—';
  }
  return new Date(valor).toLocaleString('es-AR', {
    dateStyle: 'short',
    timeStyle: 'short',
  });
}

export function moneda(valor: number | null | undefined, codigo = 'ARS'): string {
  if (valor === null || valor === undefined) {
    return '—';
  }
  return new Intl.NumberFormat('es-AR', {
    style: 'currency',
    currency: codigo,
    maximumFractionDigits: 2,
  }).format(valor);
}

export function hoyIso(): string {
  const ahora = new Date();
  const offset = ahora.getTimezoneOffset() * 60_000;
  return new Date(ahora.getTime() - offset).toISOString().slice(0, 10);
}
