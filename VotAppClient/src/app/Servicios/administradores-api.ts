import { inject, Service } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment.development';
import { Observable } from 'rxjs';
import { Administrador } from '../Modelos/administrador';

@Service()
export class AdministradoresApi {

    // Enyectar la dependencia de HTTP
    private http = inject(HttpClient);
    private url = `${environment.apiUrl}/Administradores`;

    listar() : Observable<Administrador[]> {
        return this.http.get<Administrador[]>(this.url);
    }

    obtenerPorId(id: number) : Observable<Administrador> {
        return this.http.get<Administrador>(`${this.url}/AdministradorPorId?id=${id}`);
    }

    crear(administrador: Administrador) : Observable<Administrador> {
        return this.http.post<Administrador>(this.url, administrador);
    }

    actualizar(id: number, administrador: Administrador) : Observable<void> {
        return this.http.put<void>(`${this.url}?id=${id}`, administrador);
    }

    eliminar(id: number) : Observable<void> {
        return this.http.delete<void>(`${this.url}?id=${id}`);
    }
}
