import { inject, Service } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment.development';
import { Observable } from 'rxjs';
import { Votante } from '../Modelos/votante';

@Service()
export class VotantesApi {

    // Enyectar la dependencia de HTTP
    private http = inject(HttpClient);
    private url = `${environment.apiUrl}/Votantes`;

    listar() : Observable<Votante[]> {
        return this.http.get<Votante[]>(`${this.url}/VotantesConListaNominal`);
    }

    obtenerPorClaveElector(claveElector: string) : Observable<Votante> {
        return this.http.get<Votante>(`${this.url}/VotantePorClaveElector?claveElector=${encodeURIComponent(claveElector)}`);
    }

    crear(votante: Votante) : Observable<Votante> {
        return this.http.post<Votante>(this.url, votante);
    }

    actualizar(claveElector: string, votante: Votante) : Observable<void> {
        return this.http.put<void>(`${this.url}?claveElector=${encodeURIComponent(claveElector)}`, votante);
    }

    eliminar(claveElector: string) : Observable<void> {
        return this.http.delete<void>(`${this.url}?claveElector=${encodeURIComponent(claveElector)}`);
    }
}
