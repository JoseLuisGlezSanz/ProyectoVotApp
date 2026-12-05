import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { VotosApi } from '../../Servicios/votos-api';
import { CandidatosApi } from '../../Servicios/candidatos-api';
import { ListasNominalesApi } from '../../Servicios/listas-nominales-api';
import { Voto } from '../../Modelos/voto';
import { Candidato } from '../../Modelos/candidato';
import { ListaNominal } from '../../Modelos/lista-nominal';
import { HttpErrorResponse } from '@angular/common/http';
import { mensajeError } from '../../Utils/errores';

@Component({
  imports: [ReactiveFormsModule, DatePipe],
  selector: 'app-votos-page',
  styleUrl: './votos-page.css',
  templateUrl: './votos-page.html',
})
export class VotosPage implements OnInit {
  private servicioVotos = inject(VotosApi);
  private servicioCandidatos = inject(CandidatosApi);
  private servicioListas = inject(ListasNominalesApi);
  private fb = inject(NonNullableFormBuilder);

  // Agregar señales para almacenar los datos
  votos = signal<Voto[]>([]);
  candidatos = signal<Candidato[]>([]);
  listas = signal<ListaNominal[]>([]);
  filtroLista = signal(0);
  mensaje = signal('');
  error = signal('');

  // Votos que se muestran según la lista nominal elegida en el filtro
  votosFiltrados = computed(() => {
    const idLista = this.filtroLista();
    if (idLista === 0)
      return this.votos();
    return this.votos().filter(v => v.fkidListaNominal === idLista);
  });

  form = this.fb.group({
    fkidCandidato: [0, [Validators.required, Validators.min(1)]],
    fkidListaNominal: [0, [Validators.required, Validators.min(1)]],
  });

  ngOnInit(): void {
    this.servicioCandidatos.listar().subscribe({
      next: datos => this.candidatos.set(datos),
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e)),
    });
    this.servicioListas.listar().subscribe({
      next: datos => this.listas.set(datos),
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e)),
    });
    this.cargarVotos();
  }

  // La API no permite editar ni eliminar votos (integridad electoral), solo consultar y registrar
  guardar(): void {
    if (this.form.invalid)
      return;

    const voto: Voto = {
      idVoto: 0,
      fechaHoraEmision: '0001-01-01T00:00:00',
      ...this.form.getRawValue()
    };

    this.servicioVotos.crear(voto).subscribe({
      next: () => {
        this.form.reset();
        this.mensaje.set('Voto registrado correctamente.');
        this.cargarVotos();
      },
      error: (e: HttpErrorResponse) => {
        this.mensaje.set('');
        this.error.set(mensajeError(e));
      }
    });
  }

  cargarVotos(): void {
    this.servicioVotos.listar().subscribe({
      next: datos => {
        this.votos.set(datos);
        this.error.set('');
      },
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e))
    });
  }

  cambiarFiltro(valor: string): void {
    this.filtroLista.set(Number(valor));
  }
}
