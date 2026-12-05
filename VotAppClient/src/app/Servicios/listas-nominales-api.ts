import { inject, Service } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment.development';
import { Observable } from 'rxjs';
import { ListaNominal } from '../Modelos/lista-nominal';

@Service()
export class ListasNominalesApi {

    // Enyectar la dependencia de HTTP
    private http = inject(HttpClient);
    private url = `${environment.apiUrl}/ListasNominales`;

    listar() : Observable<ListaNominal[]> {
        return this.http.get<ListaNominal[]>(this.url);
    }

    listarConVotantes() : Observable<ListaNominal[]> {
        return this.http.get<ListaNominal[]>(`${this.url}/ListasNominalesConVotantes`);
    }

    listarConVotos() : Observable<ListaNominal[]> {
        return this.http.get<ListaNominal[]>(`${this.url}/ListasNominalesConVotos`);
    }

    obtenerPorId(id: number) : Observable<ListaNominal> {
        return this.http.get<ListaNominal>(`${this.url}/ListaNominalPorId?id=${id}`);
    }

    crear(listaNominal: ListaNominal) : Observable<ListaNominal> {
        return this.http.post<ListaNominal>(this.url, listaNominal);
    }

    actualizar(id: number, listaNominal: ListaNominal) : Observable<void> {
        return this.http.put<void>(`${this.url}?id=${id}`, listaNominal);
    }

    eliminar(id: number) : Observable<void> {
        return this.http.delete<void>(`${this.url}?id=${id}`);
    }
}
