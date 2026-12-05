import { Administrador } from "./administrador";
import { Votante } from "./votante";
import { Voto } from "./voto";

export interface ListaNominal {
    idListaNominal: number;
    nombreEstado: string;
    activa: boolean;
    administradores?: Administrador[];
    votantes?: Votante[];
    votos?: Voto[];
}
