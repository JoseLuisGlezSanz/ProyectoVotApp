import { ListaNominal } from "./lista-nominal";

export interface Votante {
    claveElector: string;
    nombre: string;
    apellidos: string;
    correo: string;
    fechaNacimiento: string;
    telefono: string;
    estadoCredencial: boolean;
    estatusVotacion: boolean;
    contraseña: string;
    fkidListaNominal: number;
    fkidListaNominalNavigation?: ListaNominal;
}
