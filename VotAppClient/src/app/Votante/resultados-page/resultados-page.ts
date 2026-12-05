import { AfterViewInit, Component, computed, ElementRef, inject, OnDestroy, signal, viewChild } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { ResultadosApi } from '../../Servicios/resultados-api';
import { ListasNominalesApi } from '../../Servicios/listas-nominales-api';
import { ListaNominal } from '../../Modelos/lista-nominal';
import { ResultadoCandidato } from '../../Modelos/resultado';
import { COLORES, fotoCandidato } from '../../Utils/candidatos';
import { mensajeError } from '../../Utils/errores';

// Chart.js se carga desde el index.html
declare const Chart: any;

@Component({
  selector: 'app-resultados-page',
  styleUrl: './resultados-page.css',
  templateUrl: './resultados-page.html',
})
export class ResultadosPage implements AfterViewInit, OnDestroy {
  private servicioResultados = inject(ResultadosApi);
  private servicioListas = inject(ListasNominalesApi);

  canvas = viewChild.required<ElementRef<HTMLCanvasElement>>('grafica');
  private grafica: any = null;
  private intervalo: any = null;

  // Agregar señales para almacenar los datos
  listas = signal<ListaNominal[]>([]);
  candidatos = signal<ResultadoCandidato[]>([]);
  totalVotos = signal(0);
  idEstado = signal(this.leerFiltro());
  actualizado = signal('');
  error = signal('');

  foto = fotoCandidato;

  titulo = computed(() => {
    const lista = this.listas().find(l => l.idListaNominal === this.idEstado());
    return lista ? `Resultados de ${lista.nombreEstado}` : 'Resultados de todo el País';
  });

  // El último filtro elegido se recupera del localStorage
  private leerFiltro(): number {
    try {
      return Number(localStorage.getItem('votapp.filtroEstado') ?? 0) || 0;
    } catch {
      return 0;
    }
  }

  async ngAfterViewInit(): Promise<void> {
    try {
      this.listas.set(await firstValueFrom(this.servicioListas.listar()));
    } catch (e) {
      this.error.set(mensajeError(e as HttpErrorResponse));
    }

    await this.cargarResultados();
    // Se actualiza cada 5 segundos para simular el tiempo real
    this.intervalo = setInterval(() => this.cargarResultados(), 5000);
  }

  // Consumo de la API con promesas (async/await) y manejo de errores
  async cargarResultados(): Promise<void> {
    try {
      const idEstado = this.idEstado();
      const datos = idEstado === 0
        ? await this.servicioResultados.general()
        : await this.servicioResultados.porEstado(idEstado);

      this.candidatos.set(datos.candidatos);
      this.totalVotos.set(datos.totalVotosEmitidos);
      this.actualizado.set(new Date().toLocaleTimeString('es-MX'));
      this.error.set('');
      this.dibujarGrafica();
    } catch (e) {
      this.error.set(mensajeError(e as HttpErrorResponse));
    }
  }

  cambiarEstado(valor: string): void {
    this.idEstado.set(Number(valor));
    localStorage.setItem('votapp.filtroEstado', valor);
    this.cargarResultados();
  }

  private dibujarGrafica(): void {
    const etiquetas = this.candidatos().map(c => c.nombreCandidato);
    const votos = this.candidatos().map(c => c.totalVotos);

    // Si la gráfica ya existe solo se actualizan sus datos
    if (this.grafica) {
      this.grafica.data.labels = etiquetas;
      this.grafica.data.datasets[0].data = votos;
      this.grafica.update();
      return;
    }

    this.grafica = new Chart(this.canvas().nativeElement, {
      type: 'doughnut',
      data: {
        labels: etiquetas,
        datasets: [
          {
            label: 'Votos',
            data: votos,
            backgroundColor: COLORES,
            borderWidth: 1
          }
        ]
      },
      options: {
        responsive: true,
        plugins: {
          legend: { position: 'bottom' }
        }
      }
    });
  }

  ngOnDestroy(): void {
    clearInterval(this.intervalo);
    this.grafica?.destroy();
  }
}
