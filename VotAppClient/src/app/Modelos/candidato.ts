import { Voto } from "./voto";

export interface Candidato {
    idCandidato: number;
    nombreCandidato: string;
    partidoCoalicion: string;
    votos?: Voto[];
}
