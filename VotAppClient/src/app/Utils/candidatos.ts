// La tabla Candidatos no guarda foto, por eso se busca por el nombre del candidato
const FOTOS: { palabra: string; archivo: string }[] = [
    { palabra: 'lopez obrador', archivo: 'Andres_Manuel.jpg' },
    { palabra: 'andres manuel', archivo: 'Andres_Manuel.jpg' },
    { palabra: 'jaime', archivo: 'Jaime_Heliodoro.jpg' },
    { palabra: 'meade', archivo: 'Jose_Antonio.jpg' },
    { palabra: 'anaya', archivo: 'Ricardo_Anaya.jpg' },
];

export function fotoCandidato(nombre: string): string {
    // Se quitan acentos y mayúsculas para comparar
    const limpio = nombre.normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLowerCase();
    const foto = FOTOS.find(f => limpio.includes(f.palabra));
    return `/imagenes/${foto ? foto.archivo : 'persona1.jpg'}`;
}

// Colores que usan las gráficas para cada candidato
export const COLORES = [
    'rgba(13, 110, 253, 0.6)',
    'rgba(220, 53, 69, 0.6)',
    'rgba(25, 135, 84, 0.6)',
    'rgba(255, 193, 7, 0.6)',
    'rgba(111, 66, 193, 0.6)',
    'rgba(13, 202, 240, 0.6)',
];
