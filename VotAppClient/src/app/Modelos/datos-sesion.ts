export interface DatosSesion {
    rol: 'Votante' | 'Administrador';
    id: string;                 // Clave de elector (votante) o Id (administrador)
    nombre: string;
    idListaNominal: number;
}
