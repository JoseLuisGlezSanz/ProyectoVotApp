import { Component, inject, OnInit, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AdministradoresApi } from '../../Servicios/administradores-api';
import { ListasNominalesApi } from '../../Servicios/listas-nominales-api';
import { Administrador } from '../../Modelos/administrador';
import { ListaNominal } from '../../Modelos/lista-nominal';
import { HttpErrorResponse } from '@angular/common/http';
import { mensajeError } from '../../Utils/errores';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-administradores-page',
  styleUrl: './administradores-page.css',
  templateUrl: './administradores-page.html',
})
export class AdministradoresPage implements OnInit {
  private servicioAdministradores = inject(AdministradoresApi);
  private servicioListas = inject(ListasNominalesApi);
  private fb = inject(NonNullableFormBuilder);

  // Agregar señales para almacenar los datos
  administradores = signal<Administrador[]>([]);
  listas = signal<ListaNominal[]>([]);
  actualizando = signal<Administrador | null>(null);
  error = signal('');

  form = this.fb.group({
    nombre: ['', [Validators.required, Validators.maxLength(50)]],
    apellidos: ['', [Validators.required, Validators.maxLength(80)]],
    correo: ['', [Validators.required, Validators.email, Validators.maxLength(100)]],
    contrasena: ['', [Validators.required, Validators.maxLength(255)]],
    fkidListaNominal: [0, [Validators.required, Validators.min(1)]],
  });

  ngOnInit(): void {
    this.servicioListas.listar().subscribe({
      next: datos => this.listas.set(datos),
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e)),
    });
    this.cargarAdministradores();
  }

  nombreEstado(idLista: number): string {
    return this.listas().find(l => l.idListaNominal === idLista)?.nombreEstado ?? `Lista ${idLista}`;
  }

  guardar(): void {
    if (this.form.invalid)
      return;

    const datos = this.form.getRawValue();
    const actual = this.actualizando();

    const administrador: Administrador = {
      idAdministrador: 0,
      nombre: datos.nombre,
      apellidos: datos.apellidos,
      correo: datos.correo,
      contraseña: datos.contrasena,
      fechaConsulta: null,
      fkidListaNominal: datos.fkidListaNominal
    };

    if (actual) {
      administrador.idAdministrador = actual.idAdministrador;
      administrador.fechaConsulta = actual.fechaConsulta;

      this.servicioAdministradores.actualizar(actual.idAdministrador, administrador).subscribe({
        next: () => {
          this.cancelar();
          this.cargarAdministradores();
        },
        error: (e: HttpErrorResponse) => this.error.set(mensajeError(e))
      });
    } else {
      this.servicioAdministradores.crear(administrador).subscribe({
        next: () => {
          this.form.reset();
          this.cargarAdministradores();
        },
        error: (e: HttpErrorResponse) => this.error.set(mensajeError(e))
      });
    }
  }

  cargarAdministradores(): void {
    this.servicioAdministradores.listar().subscribe({
      next: datos => {
        this.administradores.set(datos);
        this.error.set('');
      },
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e))
    });
  }

  actualizar(administrador: Administrador): void {
    this.actualizando.set(administrador);
    this.form.setValue(
      {
        nombre: administrador.nombre,
        apellidos: administrador.apellidos,
        correo: administrador.correo,
        contrasena: administrador.contraseña,
        fkidListaNominal: administrador.fkidListaNominal
      }
    )
  }

  cancelar(): void {
    this.actualizando.set(null);
    this.form.reset();
  }

  eliminar(id: number) {
    this.servicioAdministradores.eliminar(id).subscribe({
      next: () => this.cargarAdministradores(),
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e))
    });
  }
}
