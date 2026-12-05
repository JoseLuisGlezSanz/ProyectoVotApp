import { Component, inject, OnInit, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CandidatosApi } from '../../Servicios/candidatos-api';
import { Candidato } from '../../Modelos/candidato';
import { HttpErrorResponse } from '@angular/common/http';
import { fotoCandidato } from '../../Utils/candidatos';
import { mensajeError } from '../../Utils/errores';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-candidatos-page',
  styleUrl: './candidatos-page.css',
  templateUrl: './candidatos-page.html',
})
export class CandidatosPage implements OnInit {
  private servicioCandidatos = inject(CandidatosApi);
  private fb = inject(NonNullableFormBuilder);

  // Agregar señales para almacenar los datos
  candidatos = signal<Candidato[]>([]);
  actualizando = signal<Candidato | null>(null);
  error = signal('');

  foto = fotoCandidato;

  form = this.fb.group({
    nombreCandidato: ['', [Validators.required, Validators.maxLength(100)]],
    partidoCoalicion: ['', [Validators.required, Validators.maxLength(50)]],
  });

  ngOnInit(): void {
    this.cargarCandidatos();
  }

  guardar(): void {
    if (this.form.invalid)
      return;

    const datosCandidato = this.form.getRawValue();
    const actual = this.actualizando();

    if (actual) {
      const candidato: Candidato = { ...datosCandidato, idCandidato: actual.idCandidato };

      this.servicioCandidatos.actualizar(actual.idCandidato, candidato).subscribe({
        next: () => {
          this.cancelar();
          this.cargarCandidatos();
        },
        error: (e: HttpErrorResponse) => this.error.set(mensajeError(e))
      });
    } else {
      const candidato: Candidato = { ...datosCandidato, idCandidato: 0 };

      this.servicioCandidatos.crear(candidato).subscribe({
        next: () => {
          this.form.reset();
          this.cargarCandidatos();
        },
        error: (e: HttpErrorResponse) => this.error.set(mensajeError(e))
      });
    }
  }

  cargarCandidatos(): void {
    this.servicioCandidatos.listar().subscribe({
      next: datos => {
        this.candidatos.set(datos);
        this.error.set('');
      },
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e))
    });
  }

  actualizar(candidato: Candidato): void {
    this.actualizando.set(candidato);
    this.form.setValue(
      {
        nombreCandidato: candidato.nombreCandidato,
        partidoCoalicion: candidato.partidoCoalicion
      }
    )
  }

  cancelar(): void {
    this.actualizando.set(null);
    this.form.reset();
  }

  eliminar(id: number) {
    this.servicioCandidatos.eliminar(id).subscribe({
      next: () => this.cargarCandidatos(),
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e))
    });
  }
}
