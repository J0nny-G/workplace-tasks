import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.component.html',
})
export class LoginComponent {
  email = 'admin@example.com';
  password = 'Password123!';
  error: string | null = null;
  loading = false;

  constructor(private auth: AuthService, private router: Router) {}

  submit() {
    this.error = null;
    this.loading = true;

    this.auth.login(this.email, this.password).subscribe({
      next: (res) => {
        console.log('LOGIN OK', res);
        this.auth.setSession(res.token, res.role);
        console.log('LS token', localStorage.getItem('token'));
        console.log('LS role', localStorage.getItem('role'));
        this.router.navigateByUrl('/tasks');
      },
      error: (err) => {
        this.error = err?.error?.message ?? 'Login falhou. Verifica credenciais.';
        this.loading = false;
      },
      complete: () => (this.loading = false),
    });
  }
}
