import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import { TasksService } from '../../services/tasks.service';
import { AuthService } from '../../services/auth.service';
import { TaskItem, TaskStatus } from '../../models/task';

@Component({
  selector: 'app-tasks',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './tasks.component.html',
})
export class TasksComponent implements OnInit {
  tasks: TaskItem[] = [];

  // filtros/paginação
  statusFilter: TaskStatus | '' = '';
  page = 1;
  pageSize = 10;

  goAdmin() {
  this.router.navigateByUrl('/admin');
  }

  // criar
  newTitle = '';
  newDescription = '';
  newStatus: TaskStatus = 'Pending';

  // editar
  editingId: string | null = null;
  editTitle = '';
  editDescription = '';
  editStatus: TaskStatus = 'Pending';

  loading = false;
  error: string | null = null;

  constructor(
    private tasksSvc: TasksService,
    public auth: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    if (!this.auth.isLoggedIn) {
      this.router.navigateByUrl('/login');
      return;
    }
    this.load();
  }

  logout() {
    this.auth.logout();
    this.router.navigateByUrl('/login');
  }

  load() {
    this.loading = true;
    this.error = null;

    const status = this.statusFilter === '' ? null : (this.statusFilter as TaskStatus);

    this.tasksSvc.getTasks(this.page, this.pageSize, status).subscribe({
      next: (items) => (this.tasks = items),
      error: (err) => {
        // se token inválido/expirado
        if (err?.status === 401) {
          this.auth.logout();
          this.router.navigateByUrl('/login');
          return;
        }
        this.error = err?.error?.message ?? 'Erro ao carregar tarefas.';
      },
      complete: () => (this.loading = false),
    });
  }

  // RBAC UI
  canEdit(t: TaskItem): boolean {
    const role = this.auth.role;
    const uid = this.auth.userId;
    if (role === 'admin') return true;
    if (role === 'manager') return true;
    return role === 'member' && !!uid && t.createdByUserId === uid;
  }

  canDelete(t: TaskItem): boolean {
    const role = this.auth.role;
    const uid = this.auth.userId;
    if (role === 'admin') return true;
    return (role === 'manager' || role === 'member') && !!uid && t.createdByUserId === uid;
  }

  // criar
  create() {
    this.error = null;

    const title = this.newTitle.trim();
    if (!title) {
      this.error = 'Título é obrigatório.';
      return;
    }

    this.loading = true;

    this.tasksSvc
      .createTask({
        title,
        description: this.newDescription?.trim() || null,
        status: this.newStatus,
      })
      .subscribe({
        next: () => {
          this.newTitle = '';
          this.newDescription = '';
          this.newStatus = 'Pending';
          this.load();
        },
        error: (err) => {
          this.error = err?.error?.message ?? 'Erro ao criar tarefa.';
          this.loading = false;
        },
      });
  }

  // editar
  startEdit(t: TaskItem) {
    this.editingId = t.id;
    this.editTitle = t.title;
    this.editDescription = t.description ?? '';
    this.editStatus = t.status;
  }

  cancelEdit() {
    this.editingId = null;
    this.editTitle = '';
    this.editDescription = '';
    this.editStatus = 'Pending';
  }

  saveEdit() {
    if (!this.editingId) return;

    const title = this.editTitle.trim();
    if (!title) {
      this.error = 'Título é obrigatório.';
      return;
    }

    this.loading = true;
    this.error = null;

    this.tasksSvc
      .updateTask(this.editingId, {
        title,
        description: this.editDescription?.trim() || null,
        status: this.editStatus,
      })
      .subscribe({
        next: () => {
          this.cancelEdit();
          this.load();
        },
        error: (err) => {
          if (err?.status === 403) {
            this.error = 'Sem permissões para editar esta tarefa.';
          } else {
            this.error = err?.error?.message ?? 'Erro ao editar tarefa.';
          }
          this.loading = false;
        },
      });
  }

  // apagar
  remove(t: TaskItem) {
    if (!confirm('Eliminar esta tarefa?')) return;

    this.loading = true;
    this.error = null;

    this.tasksSvc.deleteTask(t.id).subscribe({
      next: () => this.load(),
      error: (err) => {
        if (err?.status === 403) {
          this.error = 'Sem permissões para eliminar esta tarefa.';
        } else {
          this.error = err?.error?.message ?? 'Erro ao eliminar tarefa.';
        }
        this.loading = false;
      },
    });
  }

  prevPage() {
    if (this.page <= 1) return;
    this.page--;
    this.load();
  }

  nextPage() {
    this.page++;
    this.load();
  }
}
