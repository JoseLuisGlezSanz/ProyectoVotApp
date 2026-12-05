import { inject, Service } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment.development';
import { Observable } from 'rxjs';
import { Voto } from '../Modelos/voto';

@Service()
export class VotosApi {

    // Enyectar la dependencia de HTTP
    private http = inject(HttpClient);
    private url = `${environment.apiUrl}/Votos`;

    listar() : Observable<Voto[]> {
        return this.http.get<Voto[]>(`${this.url}/VotosConDetalles`);
    }

    // Voto directo (lo usa el administrador)
    crear(voto: Voto) : Observable<Voto> {
        return this.http.post<Voto>(this.url, voto);
    }

    // Voto del votante: la API valida credencial, lista activa y que no haya votado antes
    emitir(claveElector: string, voto: Voto) : Observable<Voto> {
        return this.http.post<Voto>(`${this.url}/EmitirVoto?claveElector=${encodeURIComponent(claveElector)}`, voto);
    }
}
