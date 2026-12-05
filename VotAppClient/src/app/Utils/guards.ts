import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { Sesion } from '../Servicios/sesion';

// Solo entra el Administrador
export const guardAdmin: CanActivateFn = () => {
    const sesion = inject(Sesion);
    const router = inject(Router);
    return sesion.rol() === 'Administrador' ? true : router.createUrlTree(['/login']);
};

// Solo entra el Votante
export const guardVotante: CanActivateFn = () => {
    const sesion = inject(Sesion);
    const router = inject(Router);
    return sesion.rol() === 'Votante' ? true : router.createUrlTree(['/login']);
};
