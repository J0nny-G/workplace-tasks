import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { TaskItem, TaskStatus } from '../models/task';

@Injectable({ providedIn: 'root' })
export class TasksService {
  private base = `${environment.apiUrl}/tasks`;

  constructor(private http: HttpClient) {}

  getTasks(page = 1, pageSize = 10, status?: TaskStatus | null) {
    let params = new HttpParams().set('page', page).set('pageSize', pageSize);
    if (status) params = params.set('status', status);
    return this.http.get<TaskItem[]>(this.base, { params });
  }

  createTask(dto: { title: string; description?: string | null; status: TaskStatus }) {
    return this.http.post<TaskItem>(this.base, dto);
  }

  updateTask(id: string, dto: { title?: string | null; description?: string | null; status?: TaskStatus | null }) {
    return this.http.put<void>(`${this.base}/${id}`, dto);
  }

  deleteTask(id: string) {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}
