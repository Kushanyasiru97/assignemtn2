import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { environment } from '../../environments/environment';
import { LoginRequest, LoginResponse } from '../interfaces/interface';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly AUTH_KEY = 'enhanzer_auth';

  constructor(private http: HttpClient) {}

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${environment.apiUrl}/api/auth/login`, request)
      .pipe(
        tap((res) => {
          if (res.success) {
            sessionStorage.setItem(this.AUTH_KEY, JSON.stringify(res));
          }
        })
      );
  }

  logout(): void {
    sessionStorage.removeItem(this.AUTH_KEY);
  }

  isLoggedIn(): boolean {
    const stored = sessionStorage.getItem(this.AUTH_KEY);
    if (!stored) return false;
    try {
      const res: LoginResponse = JSON.parse(stored);
      return res.success === true;
    } catch {
      return false;
    }
  }

  getStoredLoginData(): LoginResponse | null {
    const stored = sessionStorage.getItem(this.AUTH_KEY);
    if (!stored) return null;
    try {
      return JSON.parse(stored) as LoginResponse;
    } catch {
      return null;
    }
  }
}
