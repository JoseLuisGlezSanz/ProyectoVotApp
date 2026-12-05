export interface ResultadoCandidato {
    idCandidato: number;
    nombreCandidato: string;
    partidoCoalicion: string;
    totalVotos: number;
    porcentaje: number;
}

// Resultados de todo el país
export interface ResultadosGenerales {
    totalVotosEmitidos: number;
    candidatos: ResultadoCandidato[];
}

// Resultados de un estado (lista nominal)
export interface ResultadosEstado extends ResultadosGenerales {
    estado: string;
}
