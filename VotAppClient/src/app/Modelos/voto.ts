import { Candidato } from "./candidato";
import { ListaNominal } from "./lista-nominal";

export interface Voto {
    idVoto: number;
    fechaHoraEmision: string;
    fkidListaNominal: number;
    fkidCandidato: number;
    fkidCandidatoNavigation?: Candidato;
    fkidListaNominalNavigation?: ListaNominal;
}
