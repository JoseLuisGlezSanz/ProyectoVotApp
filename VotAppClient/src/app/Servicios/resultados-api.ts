import { inject, Service } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { environment } from '../../environments/environment.development';
import { ResultadosEstado, ResultadosGenerales } from '../Modelos/resultado';

@Service()
export class ResultadosApi {

    // Enyectar la dependencia de HTTP
    private http = inject(HttpClient);
    private url = `${environment.apiUrl}/Candidatos`;

    // Estos métodos regresan Promesas (para usarlas con async/await)
    general() : Promise<ResultadosGenerales> {
        return firstValueFrom(this.http.get<ResultadosGenerales>(`${this.url}/Resultados`));
    }

    porEstado(idListaNominal: number) : Promise<ResultadosEstado> {
        return firstValueFrom(this.http.get<ResultadosEstado>(`${this.url}/ResultadosPorEstado?idListaNominal=${idListaNominal}`));
    }
}
