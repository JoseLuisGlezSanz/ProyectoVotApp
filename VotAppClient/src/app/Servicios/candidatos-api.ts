import { inject, Service } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment.development';
import { Observable } from 'rxjs';
import { Candidato } from '../Modelos/candidato';

@Service()
export class CandidatosApi {

    // Enyectar la dependencia de HTTP
    private http = inject(HttpClient);
    private url = `${environment.apiUrl}/Candidatos`;

    listar() : Observable<Candidato[]> {
        return this.http.get<Candidato[]>(this.url);
    }

    crear(candidato: Candidato) : Observable<Candidato> {
        return this.http.post<Candidato>(this.url, candidato);
    }

    actualizar(id: number, candidato: Candidato) : Observable<void> {
        return this.http.put<void>(`${this.url}?id=${id}`, candidato);
    }

    eliminar(id: number) : Observable<void> {
        return this.http.delete<void>(`${this.url}?id=${id}`);
    }
}
