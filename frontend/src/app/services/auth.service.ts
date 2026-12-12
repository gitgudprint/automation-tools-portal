import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { environment } from '../../environments/environment';
import { LoginResponse } from '../models';

const STORAGE_KEY = 'automationportal.session';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);

  private session = signal<LoginResponse | null>(this.loadSession());

  readonly username = computed(() => this.session()?.username ?? null);
  readonly role = computed(() => this.session()?.role ?? null);
  readonly isLoggedIn = computed(() => this.session() !== null);

  login(username: string, password: string): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${environment.apiUrl}/auth/login`, { username, password })
      .pipe(tap(res => this.saveSession(res)));
  }

  register(username: string, password: string): Observable<unknown> {
    return this.http.post(`${environment.apiUrl}/auth/register`, { username, password });
  }

  logout(): void {
    localStorage.removeItem(STORAGE_KEY);
    this.session.set(null);
  }

  token(): string | null {
    return this.session()?.accessToken ?? null;
  }

  private saveSession(res: LoginResponse): void {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(res));
    this.session.set(res);
  }

  private loadSession(): LoginResponse | null {
    try {
      const saved = JSON.parse(localStorage.getItem(STORAGE_KEY) ?? 'null') as LoginResponse | null;
      if (saved && new Date(saved.expiresAt) > new Date()) return saved;
    } catch {}
    localStorage.removeItem(STORAGE_KEY);
    return null;
  }
}
