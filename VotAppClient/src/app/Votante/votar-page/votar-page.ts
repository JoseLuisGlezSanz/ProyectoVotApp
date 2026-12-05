import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { CandidatosApi } from '../../Servicios/candidatos-api';
import { VotantesApi } from '../../Servicios/votantes-api';
import { VotosApi } from '../../Servicios/votos-api';
import { Sesion } from '../../Servicios/sesion';
import { Candidato } from '../../Modelos/candidato';
import { Votante } from '../../Modelos/votante';
import { Voto } from '../../Modelos/voto';
import { fotoCandidato } from '../../Utils/candidatos';
import { mensajeError } from '../../Utils/errores';

@Component({
  imports: [RouterLink],
  selector: 'app-votar-page',
  styleUrl: './votar-page.css',
  templateUrl: './votar-page.html',
})
export class VotarPage implements OnInit {
  private servicioCandidatos = inject(CandidatosApi);
  private servicioVotantes = inject(VotantesApi);
  private servicioVotos = inject(VotosApi);
  private sesion = inject(Sesion);

  // Agregar señales para almacenar los datos
  candidatos = signal<Candidato[]>([]);
  votante = signal<Votante | null>(null);
  seleccionado = signal<Candidato | null>(null);
  votoEmitido = signal(false);
  cargando = signal(false);
  error = signal('');

  foto = fotoCandidato;

  ngOnInit(): void {
    this.cargarDatos();
  }

  // Se consulta de nuevo al votante para saber si ya votó
  async cargarDatos(): Promise<void> {
    this.cargando.set(true);
    this.error.set('');

    try {
      const clave = this.sesion.datos()?.id ?? '';
      const [votante, candidatos] = await Promise.all([
        firstValueFrom(this.servicioVotantes.obtenerPorClaveElector(clave)),
        firstValueFrom(this.servicioCandidatos.listar())
      ]);
      this.votante.set(votante);
      this.candidatos.set(candidatos);
    } catch (e) {
      this.error.set(mensajeError(e as HttpErrorResponse));
    } finally {
      this.cargando.set(false);
    }
  }

  puedeVotar(): boolean {
    const votante = this.votante();
    return !!votante && votante.estadoCredencial && !votante.estatusVotacion && !this.votoEmitido();
  }

  seleccionar(candidato: Candidato): void {
    this.seleccionado.set(candidato);
  }

  cancelar(): void {
    this.seleccionado.set(null);
  }

  async confirmar(): Promise<void> {
    const candidato = this.seleccionado();
    const votante = this.votante();
    if (!candidato || !votante)
      return;

    // La API pone la fecha y la lista nominal del votante
    const voto: Voto = {
      idVoto: 0,
      fechaHoraEmision: '0001-01-01T00:00:00',
      fkidListaNominal: votante.fkidListaNominal,
      fkidCandidato: candidato.idCandidato
    };

    this.cargando.set(true);
    this.error.set('');

    try {
      await firstValueFrom(this.servicioVotos.emitir(votante.claveElector.trim(), voto));
      this.votoEmitido.set(true);
      this.seleccionado.set(null);
    } catch (e) {
      this.error.set(mensajeError(e as HttpErrorResponse));
      this.seleccionado.set(null);
    } finally {
      this.cargando.set(false);
    }
  }
}
