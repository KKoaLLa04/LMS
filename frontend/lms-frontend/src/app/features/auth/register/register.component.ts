import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, MatFormFieldModule, MatInputModule, MatButtonModule, MatIconModule],
  template: `
    <div class="auth-card">
      <div class="auth-header">
        <div class="logo-icon"><mat-icon>person_add</mat-icon></div>
        <h1>Tạo tài khoản</h1>
        <p>Bắt đầu hành trình học tập của bạn</p>
      </div>

      <form [formGroup]="form" (ngSubmit)="submit()">
        <mat-form-field appearance="outline" class="full-width">
          <mat-label>Họ và tên</mat-label>
          <input matInput formControlName="fullName" autocomplete="name">
          <mat-icon matPrefix>person</mat-icon>
          <mat-error>Họ và tên là bắt buộc</mat-error>
        </mat-form-field>

        <mat-form-field appearance="outline" class="full-width">
          <mat-label>Email</mat-label>
          <input matInput formControlName="email" type="email" autocomplete="email">
          <mat-icon matPrefix>email</mat-icon>
          <mat-error>Email không hợp lệ</mat-error>
        </mat-form-field>

        <mat-form-field appearance="outline" class="full-width">
          <mat-label>Mật khẩu</mat-label>
          <input matInput formControlName="password" [type]="showPwd ? 'text' : 'password'" autocomplete="new-password">
          <mat-icon matPrefix>lock</mat-icon>
          <button mat-icon-button matSuffix type="button" (click)="showPwd = !showPwd">
            <mat-icon>{{ showPwd ? 'visibility_off' : 'visibility' }}</mat-icon>
          </button>
          <mat-hint>Tối thiểu 8 ký tự</mat-hint>
          <mat-error>Mật khẩu tối thiểu 8 ký tự</mat-error>
        </mat-form-field>

        @if (error) {
          <div class="error-msg">
            <mat-icon>error</mat-icon>{{ error }}
          </div>
        }

        <button mat-raised-button color="primary" type="submit"
                class="full-width submit-btn" [disabled]="form.invalid || loading">
          {{ loading ? 'Đang đăng ký...' : 'Đăng ký' }}
        </button>
      </form>

      <div class="auth-footer">
        <p>Đã có tài khoản? <a routerLink="/auth/login">Đăng nhập</a></p>
      </div>
    </div>
  `,
  styles: [`
    .auth-card { width: 100%; max-width: 440px; }
    .auth-header { text-align: center; margin-bottom: 24px; }
    .logo-icon { display: inline-flex; align-items: center; justify-content: center; width: 64px; height: 64px; border-radius: 16px; background: linear-gradient(135deg, #6366f1, #8b5cf6); margin-bottom: 12px; }
    .logo-icon mat-icon { font-size: 32px; width: 32px; height: 32px; color: white; }
    .auth-header h1 { font-size: 24px; font-weight: 700; margin: 0 0 4px; }
    .auth-header p { color: #6b7280; margin: 0; }
    .full-width { width: 100%; }
    .error-msg { display: flex; align-items: center; gap: 8px; color: #ef4444; font-size: 14px; margin: 8px 0; background: #fef2f2; padding: 10px 14px; border-radius: 8px; }
    .error-msg mat-icon { font-size: 18px; width: 18px; height: 18px; }
    .submit-btn { height: 48px; font-size: 16px !important; margin-top: 8px; }
    .auth-footer { text-align: center; margin-top: 20px; color: #6b7280; font-size: 14px; }
    .auth-footer a { color: #6366f1; text-decoration: none; font-weight: 600; }
  `]
})
export class RegisterComponent {
  private fb = inject(FormBuilder);
  private auth = inject(AuthService);
  private router = inject(Router);

  form = this.fb.group({
    fullName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]]
  });
  loading = false;
  error = '';
  showPwd = false;

  constructor() {}

  submit() {
    if (this.form.invalid) return;
    this.loading = true;
    this.error = '';
    const v = this.form.value;
    this.auth.register(v.fullName!, v.email!, v.password!).subscribe({
      next: () => this.router.navigate(['/dashboard']),
      error: (err) => {
        this.error = err?.error?.message ?? 'Đăng ký thất bại. Email có thể đã được sử dụng.';
        this.loading = false;
      }
    });
  }
}
