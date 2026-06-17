import { Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { ApiService } from './api.service';
import { StorageService } from './storage.service';
import { AuthResponse, User } from '../models/models';

@Injectable({ providedIn: 'root' })
export class AuthService {
  currentUser = signal<User | null>(null);

  constructor(
    private api: ApiService,
    private storage: StorageService,
    private router: Router
  ) {
    const stored = this.storage.get<User>('user');
    if (stored) this.currentUser.set(stored);
  }

  login(email: string, password: string) {
    return this.api.post<AuthResponse>('auth/login', { email, password }).pipe(
      tap(res => this.setSession(res))
    );
  }

  register(fullName: string, email: string, password: string) {
    return this.api.post<AuthResponse>('auth/register', { fullName, email, password, role: 'Student' }).pipe(
      tap(res => this.setSession(res))
    );
  }

  refreshToken() {
    const refreshToken = this.storage.get<string>('refreshToken');
    if (!refreshToken) throw new Error('No refresh token available');
    return this.api.post<AuthResponse>('auth/refresh-token', { refreshToken }).pipe(
      tap(res => this.setSession(res))
    );
  }

  logout() {
    const refreshToken = this.storage.get<string>('refreshToken');
    if (refreshToken) {
      this.api.post<boolean>('auth/logout', { refreshToken }).subscribe({
        next: () => this.clearSession(),
        error: () => this.clearSession()
      });
      return;
    }
    this.clearSession();
  }

  forgotPassword(email: string) {
    return this.api.post<{ message: string }>('auth/forgot-password', { email });
  }

  resetPassword(email: string, token: string, newPassword: string) {
    return this.api.post<{ message: string }>('auth/reset-password', { email, token, newPassword });
  }

  loginWithOAuth(provider: 'google' | 'microsoft') {
    window.location.href = `http://localhost:5000/api/auth/oauth/${provider}`;
  }

  handleOAuthCallback(accessToken: string, refreshToken: string, expiresAt: string) {
    return this.api.get<User>('auth/me').pipe(
      tap(user => {
        const res: AuthResponse = { accessToken, refreshToken, expiresAt, user };
        this.setSession(res);
      })
    );
  }

  isAuthenticated(): boolean {
    return !!this.storage.get<string>('accessToken');
  }

  hasRole(...roles: string[]): boolean {
    const user = this.currentUser();
    return user ? roles.includes(user.role) : false;
  }

  setSession(res: AuthResponse) {
    this.storage.set('accessToken', res.accessToken);
    this.storage.set('refreshToken', res.refreshToken);
    this.storage.set('user', res.user);
    this.currentUser.set(res.user);
  }

  clearSession() {
    this.storage.remove('accessToken');
    this.storage.remove('refreshToken');
    this.storage.remove('user');
    this.currentUser.set(null);
    this.router.navigate(['/auth/login']);
  }
}
