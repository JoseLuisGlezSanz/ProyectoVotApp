// Los 32 estados con el Id que usa la tabla ListasNominales y las coordenadas de su capital
export interface Estado {
    id: number;
    nombre: string;
    latitud: number;
    longitud: number;
}

export const ESTADOS: Estado[] = [
    { id: 1, nombre: 'Aguascalientes', latitud: 21.8853, longitud: -102.2916 },
    { id: 2, nombre: 'Baja California', latitud: 32.6245, longitud: -115.4523 },
    { id: 3, nombre: 'Baja California Sur', latitud: 24.1426, longitud: -110.3128 },
    { id: 4, nombre: 'Campeche', latitud: 19.8301, longitud: -90.5349 },
    { id: 5, nombre: 'Coahuila', latitud: 25.4232, longitud: -101.0053 },
    { id: 6, nombre: 'Colima', latitud: 19.2433, longitud: -103.725 },
    { id: 7, nombre: 'Chiapas', latitud: 16.7539, longitud: -93.1152 },
    { id: 8, nombre: 'Chihuahua', latitud: 28.633, longitud: -106.0691 },
    { id: 9, nombre: 'Ciudad de México', latitud: 19.4326, longitud: -99.1332 },
    { id: 10, nombre: 'Durango', latitud: 24.0277, longitud: -104.6532 },
    { id: 11, nombre: 'Guanajuato', latitud: 21.019, longitud: -101.2574 },
    { id: 12, nombre: 'Guerrero', latitud: 17.5506, longitud: -99.5058 },
    { id: 13, nombre: 'Hidalgo', latitud: 20.1011, longitud: -98.7591 },
    { id: 14, nombre: 'Jalisco', latitud: 20.6597, longitud: -103.3496 },
    { id: 15, nombre: 'México', latitud: 19.2826, longitud: -99.6557 },
    { id: 16, nombre: 'Michoacán', latitud: 19.706, longitud: -101.195 },
    { id: 17, nombre: 'Morelos', latitud: 18.9186, longitud: -99.2342 },
    { id: 18, nombre: 'Nayarit', latitud: 21.5042, longitud: -104.8946 },
    { id: 19, nombre: 'Nuevo León', latitud: 25.6866, longitud: -100.3161 },
    { id: 20, nombre: 'Oaxaca', latitud: 17.0732, longitud: -96.7266 },
    { id: 21, nombre: 'Puebla', latitud: 19.0414, longitud: -98.2063 },
    { id: 22, nombre: 'Querétaro', latitud: 20.5888, longitud: -100.3899 },
    { id: 23, nombre: 'Quintana Roo', latitud: 18.5001, longitud: -88.2961 },
    { id: 24, nombre: 'San Luis Potosí', latitud: 22.1565, longitud: -100.9855 },
    { id: 25, nombre: 'Sinaloa', latitud: 24.8091, longitud: -107.394 },
    { id: 26, nombre: 'Sonora', latitud: 29.0729, longitud: -110.9559 },
    { id: 27, nombre: 'Tabasco', latitud: 17.9892, longitud: -92.9475 },
    { id: 28, nombre: 'Tamaulipas', latitud: 23.7369, longitud: -99.1411 },
    { id: 29, nombre: 'Tlaxcala', latitud: 19.3182, longitud: -98.2375 },
    { id: 30, nombre: 'Veracruz', latitud: 19.5438, longitud: -96.9102 },
    { id: 31, nombre: 'Yucatán', latitud: 20.9674, longitud: -89.5926 },
    { id: 32, nombre: 'Zacatecas', latitud: 22.7709, longitud: -102.5832 },
];
