import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  imports: [RouterLink],
  selector: 'app-not-found',
  styleUrl: './not-found.css',
  template: `
    <div class="text-center py-5">
      <h1 class="display-1 fw-bold text-primary">404</h1>
      <p class="fs-4 mb-1">Página no encontrada.</p>
      <p class="text-body-secondary mb-4">La dirección que buscas no existe o fue movida.</p>
      <a routerLink="/login">Volver al inicio.</a>
    </div>
  `,
})
export class NotFound {}
