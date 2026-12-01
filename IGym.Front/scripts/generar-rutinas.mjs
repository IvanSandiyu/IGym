// Genera el catálogo de ejercicios que consume la sección Rutinas.
//
// Fuente: https://github.com/JahelCuadrado/ExerciseGymGifsDB (API estática en
// español servida por jsDelivr). Los GIFs pertenecen a sus autores; ver el
// aviso en el README antes de redistribuir el contenido.
//
// Uso:
//   node scripts/generar-rutinas.mjs
//
// El resultado se escribe en public/rutinas/ejercicios.json y queda versionado,
// así que la app funciona sin volver a descargar nada.

import { mkdir, writeFile } from 'node:fs/promises';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const BASE =
  'https://cdn.jsdelivr.net/gh/JahelCuadrado/ExerciseGymGifsDB@v1.1.0/api/es/bodyparts';

const GRUPOS = [
  { id: 'chest', nombre: 'Pecho', descripcion: 'Empujes y aperturas', icono: '◆' },
  { id: 'back', nombre: 'Espalda', descripcion: 'Jalones y remos', icono: '▤' },
  { id: 'shoulders', nombre: 'Hombros', descripcion: 'Deltoides y trapecios', icono: '▲' },
  { id: 'arms', nombre: 'Brazos', descripcion: 'Bíceps, tríceps y antebrazo', icono: '⌁' },
  { id: 'legs', nombre: 'Piernas', descripcion: 'Cuádriceps, glúteos y pantorrilla', icono: '▼' },
  { id: 'core', nombre: 'Core', descripcion: 'Abdomen y zona media', icono: '◈' },
  { id: 'cardio', nombre: 'Cardio', descripcion: 'Resistencia y quema', icono: '♥' },
];

const EQUIPOS = {
  bodyweight: 'Peso corporal',
  dumbbell: 'Mancuernas',
  cable: 'Polea',
  barbell: 'Barra',
  lever: 'Máquina',
  band: 'Banda elástica',
  smith: 'Smith',
  kettlebell: 'Kettlebell',
  'ez-bar': 'Barra Z',
  sled: 'Trineo',
  machine: 'Máquina',
  other: 'Otro',
};

const MUSCULOS = {
  abs: 'Abdomen',
  pectorals: 'Pectoral',
  biceps: 'Bíceps',
  glutes: 'Glúteos',
  delts: 'Deltoides',
  triceps: 'Tríceps',
  'upper-back': 'Espalda alta',
  lats: 'Dorsales',
  calves: 'Pantorrilla',
  quads: 'Cuádriceps',
  forearms: 'Antebrazo',
  cardio: 'Cardio',
  hamstrings: 'Isquiotibiales',
  spine: 'Columna',
  traps: 'Trapecios',
  adductors: 'Aductores',
  'serratus-anterior': 'Serrato anterior',
  abductors: 'Abductores',
  'levator-scapulae': 'Elevador de la escápula',
};

const CATEGORIAS = {
  strength: 'Fuerza',
  stretching: 'Estiramiento',
  cardio: 'Cardio',
  plyometrics: 'Pliometría',
};

const normalizar = (texto) =>
  (texto ?? '')
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')
    .trim()
    .toLowerCase();

// Prefiere la variante sin género (si existe) y, si no, la primera.
function puntajeVariante(ejercicio) {
  const slug = ejercicio.slug ?? '';
  if (/-female$/.test(slug)) return 2;
  if (/-male$/.test(slug)) return 1;
  return 0;
}

async function descargarGrupo(grupo) {
  const respuesta = await fetch(`${BASE}/${grupo.id}.json`);
  if (!respuesta.ok) {
    throw new Error(`No se pudo descargar ${grupo.id}: HTTP ${respuesta.status}`);
  }
  const datos = await respuesta.json();
  return datos.exercises ?? [];
}

async function main() {
  const ejercicios = [];

  for (const grupo of GRUPOS) {
    const crudos = await descargarGrupo(grupo);
    const elegidos = new Map();

    for (const crudo of crudos) {
      const clave = normalizar(crudo.name);
      const actual = elegidos.get(clave);

      if (!actual || puntajeVariante(crudo) < puntajeVariante(actual)) {
        elegidos.set(clave, crudo);
      }
    }

    for (const crudo of elegidos.values()) {
      ejercicios.push({
        id: crudo.id,
        nombre: crudo.name.trim(),
        grupo: grupo.id,
        musculo: crudo.muscle,
        musculoNombre: MUSCULOS[crudo.muscle] ?? crudo.muscle,
        equipo: crudo.equipment,
        equipoNombre: EQUIPOS[crudo.equipment] ?? crudo.equipment,
        categoria: crudo.category,
        categoriaNombre: CATEGORIAS[crudo.category] ?? crudo.category,
        gifUrl: crudo.gifUrl,
      });
    }

    console.log(`${grupo.id}: ${crudos.length} → ${elegidos.size} ejercicios`);
  }

  ejercicios.sort(
    (a, b) => a.grupo.localeCompare(b.grupo, 'es') || a.nombre.localeCompare(b.nombre, 'es'),
  );

  const catalogo = {
    version: 1,
    fuente: 'https://github.com/JahelCuadrado/ExerciseGymGifsDB',
    generado: new Date().toISOString().slice(0, 10),
    grupos: GRUPOS,
    ejercicios,
  };

  const destino = join(dirname(fileURLToPath(import.meta.url)), '..', 'public', 'rutinas');
  await mkdir(destino, { recursive: true });
  const archivo = join(destino, 'ejercicios.json');
  await writeFile(archivo, JSON.stringify(catalogo), 'utf8');

  console.log(`\nTotal: ${ejercicios.length} ejercicios`);
  console.log(`Archivo: ${archivo}`);
}

main().catch((error) => {
  console.error(error);
  process.exitCode = 1;
});
