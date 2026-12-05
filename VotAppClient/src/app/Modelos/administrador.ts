import { ListaNominal } from "./lista-nominal";

export interface Administrador {
    idAdministrador: number;
    nombre: string;
    apellidos: string;
    correo: string;
    contraseña: string;
    fechaConsulta: string | null;
    fkidListaNominal: number;
    fkidListaNominalNavigation?: ListaNominal;
}
