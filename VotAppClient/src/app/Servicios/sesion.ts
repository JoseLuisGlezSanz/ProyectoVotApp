import { Service, computed, signal } from '@angular/core';
import { DatosSesion } from '../Modelos/datos-sesion';

@Service()
export class Sesion {
    private claveSesion = 'votapp.sesion';
    private claveTema = 'votapp.tema';

    // Se leen del localStorage al iniciar la app (persisten al cerrar el navegador)
    datos = signal<DatosSesion | null>(this.leerSesion());
    tema = signal<'light' | 'dark'>(localStorage.getItem(this.claveTema) === 'dark' ? 'dark' : 'light');

    rol = computed(() => this.datos()?.rol ?? null);

    constructor() {
        this.aplicarTema();
    }

    private leerSesion(): DatosSesion | null {
        try {
            const texto = localStorage.getItem(this.claveSesion);
            return texto ? JSON.parse(texto) : null;
        } catch {
            return null;
        }
    }

    iniciar(datos: DatosSesion): void {
        localStorage.setItem(this.claveSesion, JSON.stringify(datos));
        this.datos.set(datos);
    }

    cerrar(): void {
        localStorage.removeItem(this.claveSesion);
        this.datos.set(null);
    }

    cambiarTema(): void {
        this.tema.set(this.tema() === 'dark' ? 'light' : 'dark');
        localStorage.setItem(this.claveTema, this.tema());
        this.aplicarTema();
    }

    private aplicarTema(): void {
        document.documentElement.setAttribute('data-bs-theme', this.tema());
    }
}
