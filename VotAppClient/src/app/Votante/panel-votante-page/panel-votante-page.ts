import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Sesion } from '../../Servicios/sesion';

@Component({
  imports: [RouterLink],
  selector: 'app-panel-votante-page',
  styleUrl: './panel-votante-page.css',
  templateUrl: './panel-votante-page.html',
})
export class PanelVotantePage {
  sesion = inject(Sesion);
}
