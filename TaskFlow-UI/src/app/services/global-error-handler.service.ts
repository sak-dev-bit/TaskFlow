import { ErrorHandler, Injectable, inject } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { Router } from '@angular/router';
import { AuthService } from './auth.service';

@Injectable()
export class GlobalErrorHandler implements ErrorHandler {
  private router = inject(Router);
  private authService = inject(AuthService);

  handleError(error: any): void {
    let errorMessage = 'An unexpected error occurred.';

    if (error instanceof HttpErrorResponse) {
      if (error.error instanceof ErrorEvent) {
        errorMessage = `Client Error: ${error.error.message}`;
      } else {
        switch (error.status) {
          case 0:
            errorMessage = 'Unable to connect to the server. Please check your connection.';
            break;
          case 400:
            errorMessage = error.error?.message || 'Bad Request. Please check your input.';
            break;
          case 401:
            errorMessage = 'Unauthorized. Please login again.';
            this.authService.logout();
            this.router.navigate(['/login']);
            break;
          case 403:
            errorMessage = 'Access denied. You do not have permission to perform this action.';
            break;
          case 404:
            errorMessage = error.error?.message || 'Resource not found.';
            break;
          case 500:
            errorMessage = error.error?.message || 'Server error. Please try again later.';
            break;
          default:
            errorMessage = error.error?.message || `Error ${error.status}: ${error.statusText}`;
        }
      }
    } else if (error instanceof Error) {
      errorMessage = error.message;
    }

    console.error('Global Error Handler:', error);
    
    if (error.status !== 401) {
      alert(errorMessage);
    }
  }
}
