import { AfterViewInit, Component, computed, ElementRef, inject, OnDestroy, signal, viewChild } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { ListasNominalesApi } from '../../Servicios/listas-nominales-api';
import { VotantesApi } from '../../Servicios/votantes-api';
import { ResultadosApi } from '../../Servicios/resultados-api';
import { ListaNominal } from '../../Modelos/lista-nominal';
import { Votante } from '../../Modelos/votante';
import { ResultadosEstado } from '../../Modelos/resultado';
import { COLORES } from '../../Utils/candidatos';
import { mensajeError } from '../../Utils/errores';

// Chart.js se carga desde el index.html
declare const Chart: any;

@Component({
  imports: [ReactiveFormsModule, RouterLink],
  selector: 'app-lista-nominal-page',
  styleUrl: './lista-nominal-page.css',
  templateUrl: './lista-nominal-page.html',
})
export class ListaNominalPage implements AfterViewInit, OnDestroy {
  private servicioListas = inject(ListasNominalesApi);
  private servicioVotantes = inject(VotantesApi);
  private servicioResultados = inject(ResultadosApi);
  private route = inject(ActivatedRoute);
  private fb = inject(NonNullableFormBuilder);

  canvas = viewChild.required<ElementRef<HTMLCanvasElement>>('grafica');
  private grafica: any = null;

  // Id de la lista nominal que viene en la ruta: /admin/lista/:id
  idLista = Number(this.route.snapshot.paramMap.get('id'));

  // Agregar señales para almacenar los datos
  lista = signal<ListaNominal | null>(null);
  votantes = signal<Votante[]>([]);
  resultados = signal<ResultadosEstado | null>(null);
  actualizando = signal<Votante | null>(null);
  mostrarFormulario = signal(false);
  busqueda = signal('');
  error = signal('');

  votantesFiltrados = computed(() => {
    const texto = this.busqueda().trim().toLowerCase();
    if (texto === '')
      return this.votantes();
    return this.votantes().filter(v => v.claveElector.trim().toLowerCase().includes(texto));
  });

  totalHanVotado = computed(() => this.votantes().filter(v => v.estatusVotacion).length);

  form = this.fb.group({
    claveElector: ['', [Validators.required, Validators.maxLength(18)]],
    nombre: ['', [Validators.required, Validators.maxLength(50)]],
    apellidos: ['', [Validators.required, Validators.maxLength(80)]],
    correo: ['', [Validators.required, Validators.email, Validators.maxLength(100)]],
    fechaNacimiento: ['', [Validators.required]],
    telefono: ['', [Validators.required, Validators.maxLength(15)]],
    contrasena: ['', [Validators.required, Validators.maxLength(255)]],
    estadoCredencial: [true],
    estatusVotacion: [false],
  });

  async ngAfterViewInit(): Promise<void> {
    try {
      this.lista.set(await firstValueFrom(this.servicioListas.obtenerPorId(this.idLista)));
    } catch (e) {
      this.error.set(mensajeError(e as HttpErrorResponse));
      return;
    }
    this.cargarVotantes();
    this.cargarGrafica();
  }

  // Los votantes de la lista nominal (la API los devuelve todos y aquí se filtran)
  cargarVotantes(): void {
    this.servicioVotantes.listar().subscribe({
      next: datos => {
        this.votantes.set(datos.filter(v => v.fkidListaNominal === this.idLista));
        this.error.set('');
      },
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e))
    });
  }

  // Gráfica de votos de la lista nominal (promesa con async/await)
  async cargarGrafica(): Promise<void> {
    try {
      const datos = await this.servicioResultados.porEstado(this.idLista);
      this.resultados.set(datos);

      // Si ya existe una gráfica se destruye antes de crear la nueva
      this.grafica?.destroy();
      this.grafica = new Chart(this.canvas().nativeElement, {
        type: 'bar',
        data: {
          labels: datos.candidatos.map(c => c.nombreCandidato),
          datasets: [
            {
              label: 'Votos',
              data: datos.candidatos.map(c => c.totalVotos),
              backgroundColor: COLORES,
              borderWidth: 1
            }
          ]
        },
        options: {
          responsive: true,
          plugins: {
            legend: { display: false }
          },
          scales: {
            y: {
              beginAtZero: true,
              ticks: { precision: 0 }
            }
          }
        }
      });
    } catch (e) {
      this.error.set(mensajeError(e as HttpErrorResponse));
    }
  }

  buscar(valor: string): void {
    this.busqueda.set(valor);
  }

  abrirFormulario(): void {
    this.cancelar();
    this.mostrarFormulario.set(true);
  }

  guardar(): void {
    if (this.form.invalid)
      return;

    const datos = this.form.getRawValue();
    const actual = this.actualizando();

    const votante: Votante = {
      claveElector: datos.claveElector,
      nombre: datos.nombre,
      apellidos: datos.apellidos,
      correo: datos.correo,
      fechaNacimiento: datos.fechaNacimiento,
      telefono: datos.telefono,
      estadoCredencial: datos.estadoCredencial,
      estatusVotacion: datos.estatusVotacion,
      contraseña: datos.contrasena,
      fkidListaNominal: this.idLista
    };

    if (actual) {
      // La clave de elector no cambia, se manda tal como la regresó la API
      votante.claveElector = actual.claveElector;
      this.servicioVotantes.actualizar(actual.claveElector, votante).subscribe({
        next: () => {
          this.cancelar();
          this.cargarVotantes();
          this.cargarGrafica();
        },
        error: (e: HttpErrorResponse) => this.error.set(mensajeError(e))
      });
    } else {
      this.servicioVotantes.crear(votante).subscribe({
        next: () => {
          this.cancelar();
          this.cargarVotantes();
        },
        error: (e: HttpErrorResponse) => this.error.set(mensajeError(e))
      });
    }
  }

  actualizar(votante: Votante): void {
    this.actualizando.set(votante);
    this.mostrarFormulario.set(true);
    this.form.setValue({
      claveElector: votante.claveElector,
      nombre: votante.nombre,
      apellidos: votante.apellidos,
      correo: votante.correo,
      fechaNacimiento: votante.fechaNacimiento,
      telefono: votante.telefono,
      contrasena: votante.contraseña,
      estadoCredencial: votante.estadoCredencial,
      estatusVotacion: votante.estatusVotacion
    });
    this.form.controls.claveElector.disable();
  }

  cancelar(): void {
    this.actualizando.set(null);
    this.mostrarFormulario.set(false);
    this.form.controls.claveElector.enable();
    this.form.reset();
  }

  eliminar(claveElector: string) {
    this.servicioVotantes.eliminar(claveElector).subscribe({
      next: () => this.cargarVotantes(),
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e))
    });
  }

  ngOnDestroy(): void {
    this.grafica?.destroy();
  }
}
