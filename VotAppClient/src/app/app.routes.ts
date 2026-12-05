import { Routes } from '@angular/router';
import { guardAdmin, guardVotante } from './Utils/guards';
import { LoginPage } from './Login/login-page/login-page';
import { PanelVotantePage } from './Votante/panel-votante-page/panel-votante-page';
import { VotarPage } from './Votante/votar-page/votar-page';
import { InformacionPage } from './Votante/informacion-page/informacion-page';
import { ResultadosPage } from './Votante/resultados-page/resultados-page';
import { ListasNominalesPage } from './ListasNominales/listas-nominales-page/listas-nominales-page';
import { ListaNominalPage } from './ListasNominales/lista-nominal-page/lista-nominal-page';
import { CandidatosPage } from './Candidatos/candidatos-page/candidatos-page';
import { AdministradoresPage } from './Administradores/administradores-page/administradores-page';
import { VotosPage } from './Votos/votos-page/votos-page';
import { NotFound } from './Componentes/not-found/not-found';

export const routes: Routes = [
    {path: '', redirectTo: 'login', pathMatch: 'full'},
    {path: 'login', component: LoginPage},

    // Votante
    {path: 'votante', component: PanelVotantePage, canActivate: [guardVotante]},
    {path: 'votante/votar', component: VotarPage, canActivate: [guardVotante]},
    {path: 'votante/informacion', component: InformacionPage, canActivate: [guardVotante]},
    {path: 'votante/resultados', component: ResultadosPage, canActivate: [guardVotante]},

    // Administrador
    {path: 'admin', component: ListasNominalesPage, canActivate: [guardAdmin]},
    {path: 'admin/lista/:id', component: ListaNominalPage, canActivate: [guardAdmin]},
    {path: 'admin/candidatos', component: CandidatosPage, canActivate: [guardAdmin]},
    {path: 'admin/administradores', component: AdministradoresPage, canActivate: [guardAdmin]},
    {path: 'admin/votos', component: VotosPage, canActivate: [guardAdmin]},

    {path: '**', component: NotFound}
];
