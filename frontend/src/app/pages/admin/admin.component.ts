import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import { AuthService } from '../../services/auth.service';
import { AdminService, Role, UserSummary } from '../../services/admin.service';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin.component.html',
})
export class AdminComponent implements OnInit {
  users: UserSummary[] = [];
  loading = false;
  error: string | null = null;

  // create user form
  email = '';
  password = '';
  role: Role = 'member';

  roles: Role[] = ['admin', 'manager', 'member'];

  constructor(
    public auth: AuthService,
    private adminSvc: AdminService,
    private router: Router
  ) {}

  ngOnInit(): void {
    if (!this.auth.isLoggedIn) {
      this.router.navigateByUrl('/login');
      return;
    }
    if (this.auth.role !== 'admin') {
      this.router.navigateByUrl('/tasks');
      return;
    }
    this.load();
  }

  load() {
    this.loading = true;
    this.error = null;

    this.adminSvc.getUsers().subscribe({
      next: (res) => (this.users = res),
      error: (err: any) => {
        if (err?.status === 401) {
          this.auth.logout();
          this.router.navigateByUrl('/login');
          return;
        }
        if (err?.status === 403) {
          this.error = 'Sem permissões (apenas admin).';
          return;
        }
        this.error = err?.error?.message ?? 'Erro ao carregar utilizadores.';
      },
      complete: () => (this.loading = false),
    });
  }

  create() {
    this.error = null;
    const e = this.email.trim();
    if (!e) { this.error = 'Email é obrigatório.'; return; }
    if (!this.password) { this.error = 'Password é obrigatória.'; return; }

    this.loading = true;

    this.adminSvc.createUser({ email: e, password: this.password, role: this.role }).subscribe({
      next: () => {
        this.email = '';
        this.password = '';
        this.role = 'member';
        this.load();
      },
      error: (err: any) => {
        this.error = err?.error?.message ?? 'Erro ao criar utilizador.';
        this.loading = false;
      }
    });
  }

  // muda role (1 role por user)
  changeRole(u: UserSummary, newRole: Role) {
    this.loading = true;
    this.error = null;

    this.adminSvc.setUserRole(u.id, newRole).subscribe({
      next: () => this.load(),
      error: (err: any) => {
        this.error = err?.error?.message ?? 'Erro ao atualizar role.';
        this.loading = false;
      }
    });
  }
}
