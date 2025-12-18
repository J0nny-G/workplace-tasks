import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';

export type Role = 'admin' | 'manager' | 'member';

export interface UserSummary {
  id: string;
  email: string;
  roles: string[];
}

@Injectable({ providedIn: 'root' })
export class AdminService {
  private base = `${environment.apiUrl}/admin`;

  constructor(private http: HttpClient) {}

  getUsers() {
    return this.http.get<UserSummary[]>(`${this.base}/users`);
  }

  createUser(dto: { email: string; password: string; role: Role }) {
    return this.http.post(`${this.base}/users`, dto);
  }

  setUserRole(userId: string, role: Role) {
    return this.http.put<void>(`${this.base}/users/${userId}/role`, { role });
  }
}
