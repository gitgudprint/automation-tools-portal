import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Tool, ToolAccess, ToolRequest } from '../models';

@Injectable({ providedIn: 'root' })
export class ToolService {
  private http = inject(HttpClient);
  private url = `${environment.apiUrl}/tools`;

  getAll(): Observable<Tool[]> {
    return this.http.get<Tool[]>(this.url);
  }

  getById(id: number): Observable<Tool> {
    return this.http.get<Tool>(`${this.url}/${id}`);
  }

  create(data: ToolRequest): Observable<Tool> {
    return this.http.post<Tool>(this.url, data);
  }

  update(id: number, data: ToolRequest): Observable<Tool> {
    return this.http.put<Tool>(`${this.url}/${id}`, data);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }

  getAccess(id: number): Observable<ToolAccess[]> {
    return this.http.get<ToolAccess[]>(`${this.url}/${id}/access`);
  }

  grantAccess(id: number, username: string): Observable<ToolAccess> {
    return this.http.post<ToolAccess>(`${this.url}/${id}/access`, { username });
  }

  revokeAccess(id: number, userId: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}/access/${userId}`);
  }
}
