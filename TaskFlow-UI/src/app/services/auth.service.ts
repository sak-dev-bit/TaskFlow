import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, BehaviorSubject, of } from 'rxjs';
import { tap, catchError } from 'rxjs/operators';
import { environment } from '../../environments/environment';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
  confirmPassword: string;
  firstName?: string;
  lastName?: string;
}

export interface UserProfile {
  id: string;
  email: string;
  firstName?: string;
  lastName?: string;
  role?: string;
  expiresAt: number;
}

export interface AuthResponse {
  expiresIn?: number;
  user?: {
    id: string;
    email: string;
    firstName?: string;
    lastName?: string;
    role?: string;
  };
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly USER_KEY = 'user_profile';
  private readonly API_URL = `${environment.apiUrl}/auth`;
  private authStatusSubject = new BehaviorSubject<boolean>(this.isAuthenticated());
  public authStatus$ = this.authStatusSubject.asObservable();

  constructor(private http: HttpClient) {}

  login(credentials: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.API_URL}/login`, credentials, { withCredentials: true }).pipe(
      tap(response => {
        this.setUserProfile(response);
        this.authStatusSubject.next(true);
      })
    );
  }

  register(userData: RegisterRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.API_URL}/register`, userData, { withCredentials: true }).pipe(
      tap(response => {
        this.setUserProfile(response);
        this.authStatusSubject.next(true);
      })
    );
  }

  logout(): void {
    // Call backend to destroy cookie
    this.http.post(`${this.API_URL}/logout`, {}, { withCredentials: true }).pipe(
      catchError(() => of(null))
    ).subscribe(() => {
      localStorage.removeItem(this.USER_KEY);
      this.authStatusSubject.next(false);
    });
  }

  private setUserProfile(response: AuthResponse): void {
    if (response.user && response.expiresIn) {
      const profile: UserProfile = {
        ...response.user,
        expiresAt: Date.now() + (response.expiresIn * 1000)
      };
      localStorage.setItem(this.USER_KEY, JSON.stringify(profile));
    }
  }

  getUserProfile(): UserProfile | null {
    const data = localStorage.getItem(this.USER_KEY);
    if (!data) return null;
    try {
      return JSON.parse(data);
    } catch {
      return null;
    }
  }

  isAuthenticated(): boolean {
    const user = this.getUserProfile();
    if (!user) return false;
    
    return Date.now() < user.expiresAt;
  }

  getAuthStatus(): boolean {
    return this.isAuthenticated();
  }

  getUserRole(): string | null {
    const user = this.getUserProfile();
    return user ? (user.role || null) : null;
  }

  isAdmin(): boolean {
    const role = this.getUserRole();
    return role === 'Admin' || role === 'Administrator';
  }
}
