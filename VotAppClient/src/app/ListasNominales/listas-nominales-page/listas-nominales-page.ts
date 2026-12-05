import { AfterViewInit, Component, computed, inject, OnDestroy, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { ListasNominalesApi } from '../../Servicios/listas-nominales-api';
import { ListaNominal } from '../../Modelos/lista-nominal';
import { ESTADOS, Estado } from '../../Utils/estados';
import { mensajeError } from '../../Utils/errores';

// Leaflet se carga desde el index.html
declare const L: any;

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-listas-nominales-page',
  styleUrl: './listas-nominales-page.css',
  templateUrl: './listas-nominales-page.html',
})
export class ListasNominalesPage implements AfterViewInit, OnDestroy {
  private servicioListas = inject(ListasNominalesApi);
  private router = inject(Router);
  private fb = inject(NonNullableFormBuilder);

  private mapa: any = null;
  private capa: any = null;

  // Agregar señales para almacenar los datos
  listas = signal<ListaNominal[]>([]);
  actualizando = signal<ListaNominal | null>(null);
  error = signal('');

  // Estados que todavía no tienen lista nominal registrada
  estadosDisponibles = computed(() => {
    const registrados = new Set(this.listas().map(l => l.idListaNominal));
    return ESTADOS.filter(e => !registrados.has(e.id));
  });

  form = this.fb.group({
    idListaNominal: [0, [Validators.required, Validators.min(1)]],
    activa: [true],
  });

  ngAfterViewInit(): void {
    // El mapa inicia en el estado de Puebla
    this.mapa = L.map('mapa').setView([19.0414, -98.2063], 8);

    L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
      maxZoom: 19,
      attribution: '&copy; <a href="http://www.openstreetmap.org/copyright">OpenStreetMap</a>'
    }).addTo(this.mapa);

    this.capa = L.layerGroup().addTo(this.mapa);
    this.cargarListas();
  }

  // Votantes y votos de cada lista nominal (dos consultas con promesas)
  async cargarListas(): Promise<void> {
    try {
      const [conVotantes, conVotos] = await Promise.all([
        firstValueFrom(this.servicioListas.listarConVotantes()),
        firstValueFrom(this.servicioListas.listarConVotos())
      ]);

      this.listas.set(conVotantes.map(l => ({
        ...l,
        votos: conVotos.find(v => v.idListaNominal === l.idListaNominal)?.votos ?? []
      })));
      this.error.set('');
      this.dibujarMarcadores();
    } catch (e) {
      this.error.set(mensajeError(e as HttpErrorResponse));
    }
  }

  // Un círculo por cada lista nominal registrada (verde = activa, rojo = inactiva)
  private dibujarMarcadores(): void {
    this.capa.clearLayers();

    for (const lista of this.listas()) {
      const estado = ESTADOS.find(e => e.id === lista.idListaNominal);
      if (!estado)
        continue;

      const color = lista.activa ? '#198754' : '#dc3545';
      const totalVotantes = lista.votantes?.length ?? 0;
      const totalVotos = lista.votos?.length ?? 0;

      L.circleMarker([estado.latitud, estado.longitud], {
        radius: 9 + Math.min(totalVotantes, 25),
        color: color,
        fillColor: color,
        fillOpacity: 0.55
      })
        .bindTooltip(`<b>${lista.nombreEstado}</b><br>Votantes: ${totalVotantes}<br>Votos: ${totalVotos}`)
        .on('click', () => this.verLista(lista.idListaNominal))
        .addTo(this.capa);
    }
  }

  verPuebla(): void {
    this.mapa.setView([19.0414, -98.2063], 8);
  }

  verMexico(): void {
    this.mapa.setView([23.6, -102.5], 5);
  }

  verLista(id: number): void {
    this.router.navigate(['/admin/lista', id]);
  }

  // Al actualizar se muestran todos los estados porque el seleccionado ya está registrado
  opcionesEstado(): Estado[] {
    return this.actualizando() ? ESTADOS : this.estadosDisponibles();
  }

  guardar(): void {
    if (this.form.invalid)
      return;

    const datos = this.form.getRawValue();
    const estado = ESTADOS.find(e => e.id === datos.idListaNominal);
    if (!estado)
      return;

    const listaNominal: ListaNominal = {
      idListaNominal: estado.id,
      nombreEstado: estado.nombre,
      activa: datos.activa
    };

    const actual = this.actualizando();

    if (actual) {
      // Se conserva el nombre con el que ya estaba registrada
      listaNominal.nombreEstado = actual.nombreEstado;
      this.servicioListas.actualizar(actual.idListaNominal, listaNominal).subscribe({
        next: () => {
          this.cancelar();
          this.cargarListas();
        },
        error: (e: HttpErrorResponse) => this.error.set(mensajeError(e))
      });
    } else {
      this.servicioListas.crear(listaNominal).subscribe({
        next: () => {
          this.form.reset();
          this.cargarListas();
        },
        error: (e: HttpErrorResponse) => this.error.set(mensajeError(e))
      });
    }
  }

  actualizar(lista: ListaNominal): void {
    this.actualizando.set(lista);
    this.form.setValue({ idListaNominal: lista.idListaNominal, activa: lista.activa });
    this.form.controls.idListaNominal.disable();
  }

  cancelar(): void {
    this.actualizando.set(null);
    this.form.controls.idListaNominal.enable();
    this.form.reset();
  }

  eliminar(id: number) {
    this.servicioListas.eliminar(id).subscribe({
      next: () => this.cargarListas(),
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e))
    });
  }

  ngOnDestroy(): void {
    this.mapa?.remove();
  }
}
