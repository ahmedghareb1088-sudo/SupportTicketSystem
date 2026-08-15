import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { User } from '../models/auth/user.model';
import { UserRole } from '../models/auth/user-role.enum';

@Injectable({
  providedIn: 'root'
})
export class UserService {
  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiUrl}/users`;

  getAll(): Observable<User[]> {
    return this.http.get<User[]>(
      this.apiUrl
    );
  }

  getById(userId: string): Observable<User> {
    return this.http.get<User>(
      `${this.apiUrl}/${userId}`
    );
  }

  activate(userId: string): Observable<void> {
    return this.http.put<void>(
      `${this.apiUrl}/${userId}/activate`,
      {}
    );
  }

  deactivate(userId: string): Observable<void> {
    return this.http.put<void>(
      `${this.apiUrl}/${userId}/deactivate`,
      {}
    );
  }

  changeRole(
    userId: string,
    role: UserRole
  ): Observable<void> {
    return this.http.put<void>(
      `${this.apiUrl}/${userId}/role`,
      { role }
    );
  }
}