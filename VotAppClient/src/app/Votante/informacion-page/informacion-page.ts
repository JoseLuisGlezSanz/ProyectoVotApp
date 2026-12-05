import { Component, inject, OnInit, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { VotantesApi } from '../../Servicios/votantes-api';
import { ListasNominalesApi } from '../../Servicios/listas-nominales-api';
import { Sesion } from '../../Servicios/sesion';
import { Votante } from '../../Modelos/votante';
import { ListaNominal } from '../../Modelos/lista-nominal';
import { mensajeError } from '../../Utils/errores';

@Component({
  selector: 'app-informacion-page',
  styleUrl: './informacion-page.css',
  templateUrl: './informacion-page.html',
})
export class InformacionPage implements OnInit {
  private servicioVotantes = inject(VotantesApi);
  private servicioListas = inject(ListasNominalesApi);
  private sesion = inject(Sesion);

  // Agregar señales para almacenar los datos
  votante = signal<Votante | null>(null);
  lista = signal<ListaNominal | null>(null);
  cargando = signal(false);
  error = signal('');

  ngOnInit(): void {
    this.cargarDatos();
  }

  async cargarDatos(): Promise<void> {
    this.cargando.set(true);
    this.error.set('');

    try {
      const clave = this.sesion.datos()?.id ?? '';
      const votante = await firstValueFrom(this.servicioVotantes.obtenerPorClaveElector(clave));
      this.votante.set(votante);
      this.lista.set(await firstValueFrom(this.servicioListas.obtenerPorId(votante.fkidListaNominal)));
    } catch (e) {
      this.error.set(mensajeError(e as HttpErrorResponse));
    } finally {
      this.cargando.set(false);
    }
  }

  // De yyyy-MM-dd a dd/MM/yyyy
  fechaCorta(fecha: string): string {
    const [anio, mes, dia] = fecha.split('-');
    return `${dia}/${mes}/${anio}`;
  }
}
