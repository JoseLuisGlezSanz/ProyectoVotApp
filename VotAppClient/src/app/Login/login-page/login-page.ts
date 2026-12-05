import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { VotantesApi } from '../../Servicios/votantes-api';
import { AdministradoresApi } from '../../Servicios/administradores-api';
import { Sesion } from '../../Servicios/sesion';
import { mensajeError } from '../../Utils/errores';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-login-page',
  styleUrl: './login-page.css',
  templateUrl: './login-page.html',
})
export class LoginPage {
  private servicioVotantes = inject(VotantesApi);
  private servicioAdministradores = inject(AdministradoresApi);
  private sesion = inject(Sesion);
  private router = inject(Router);
  private fb = inject(NonNullableFormBuilder);

  // Agregar señales para almacenar los datos
  verContrasena = signal(false);
  cargando = signal(false);
  error = signal('');

  form = this.fb.group({
    rol: ['', [Validators.required]],
    usuario: ['', [Validators.required]],
    contrasena: ['', [Validators.required]],
  });

  constructor() {
    // Si ya hay una sesión guardada en el localStorage se entra directo al panel
    if (this.sesion.rol() === 'Administrador')
      this.router.navigate(['/admin']);
    else if (this.sesion.rol() === 'Votante')
      this.router.navigate(['/votante']);
  }

  etiquetaUsuario(): string {
    return this.form.controls.rol.value === 'Administrador' ? 'ID Administrador' : 'Clave de Elector';
  }

  mostrarCredencial(): boolean {
    return this.form.controls.rol.value !== 'Administrador';
  }

  // Inicio de sesión con promesas (async/await) y manejo de errores
  async iniciarSesion(): Promise<void> {
    if (this.form.invalid)
      return;

    this.error.set('');
    this.cargando.set(true);
    const { rol, usuario, contrasena } = this.form.getRawValue();

    try {
      if (rol === 'Votante') {
        const votante = await firstValueFrom(this.servicioVotantes.obtenerPorClaveElector(usuario.trim()));

        if (votante.contraseña !== contrasena) {
          this.error.set('Clave de elector o contraseña incorrectas.');
          return;
        }

        this.sesion.iniciar({
          rol: 'Votante',
          id: votante.claveElector.trim(),
          nombre: `${votante.nombre} ${votante.apellidos}`,
          idListaNominal: votante.fkidListaNominal
        });
        await this.router.navigate(['/votante']);
      } else {
        const id = Number(usuario);
        if (!Number.isInteger(id) || id <= 0) {
          this.error.set('El ID del administrador debe ser un número.');
          return;
        }

        const administrador = await firstValueFrom(this.servicioAdministradores.obtenerPorId(id));

        if (administrador.contraseña !== contrasena) {
          this.error.set('ID de administrador o contraseña incorrectos.');
          return;
        }

        this.sesion.iniciar({
          rol: 'Administrador',
          id: String(administrador.idAdministrador),
          nombre: `${administrador.nombre} ${administrador.apellidos}`,
          idListaNominal: administrador.fkidListaNominal
        });
        await this.router.navigate(['/admin']);
      }
    } catch (e) {
      const err = e as HttpErrorResponse;
      // Si no se encuentra el usuario no se dice cuál dato falló
      this.error.set(err.status === 404 ? 'Usuario o contraseña incorrectos.' : mensajeError(err));
    } finally {
      this.cargando.set(false);
    }
  }
}
