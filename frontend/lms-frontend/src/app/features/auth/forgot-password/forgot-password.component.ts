import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-forgot-password',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, MatFormFieldModule, MatInputModule, MatButtonModule, MatIconModule],
  template: `
    <div class="auth-container">
      <div class="auth-card">
        <div class="auth-header">
          <mat-icon class="auth-logo">lock_reset</mat-icon>
          <h1>Quên mật khẩu</h1>
          <p>Nhập email để nhận link đặt lại mật khẩu</p>
        </div>

        <form [formGroup]="form" (ngSubmit)="submit()" *ngIf="!sent">
          <mat-form-field appearance="outline" class="full-width">
            <mat-label>Email</mat-label>
            <input matInput formControlName="email" type="email" placeholder="email@example.com">
            <mat-icon matPrefix>email</mat-icon>
            <mat-error *ngIf="form.get('email')?.hasError('required')">Email là bắt buộc</mat-error>
            <mat-error *ngIf="form.get('email')?.hasError('email')">Email không hợp lệ</mat-error>
          </mat-form-field>

          <button mat-raised-button color="primary" type="submit" class="full-width submit-btn"
                  [disabled]="form.invalid || loading">
            {{ loading ? 'Đang gửi...' : 'Gửi link đặt lại mật khẩu' }}
          </button>
        </form>

        <div class="success-message" *ngIf="sent">
          <mat-icon class="success-icon">mark_email_read</mat-icon>
          <h3>Email đã được gửi!</h3>
          <p>Kiểm tra hộp thư của bạn và làm theo hướng dẫn để đặt lại mật khẩu.</p>
        </div>

        <div class="auth-footer">
          <a routerLink="/auth/login">← Quay lại đăng nhập</a>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .auth-container { display: flex; justify-content: center; align-items: center; min-height: 100vh; padding: 24px; }
    .auth-card { background: white; border-radius: 16px; padding: 48px; width: 100%; max-width: 440px; box-shadow: 0 4px 24px rgba(0,0,0,.1); }
    .auth-header { text-align: center; margin-bottom: 32px; }
    .auth-logo { font-size: 48px; width: 48px; height: 48px; color: #6366f1; }
    .auth-header h1 { font-size: 24px; font-weight: 700; margin: 8px 0 4px; }
    .auth-header p { color: #6b7280; margin: 0; }
    .full-width { width: 100%; }
    .submit-btn { height: 48px; margin-top: 8px; font-size: 16px; }
    .success-message { text-align: center; padding: 16px; }
    .success-icon { font-size: 64px; width: 64px; height: 64px; color: #22c55e; }
    .success-message h3 { margin: 16px 0 8px; }
    .success-message p { color: #6b7280; }
    .auth-footer { text-align: center; margin-top: 24px; }
    .auth-footer a { color: #6366f1; text-decoration: none; font-size: 14px; }
  `]
})
export class ForgotPasswordComponent {
  private fb = inject(FormBuilder);
  private auth = inject(AuthService);

  form = this.fb.group({ email: ['', [Validators.required, Validators.email]] });
  loading = false;
  sent = false;

  constructor() {}

  submit() {
    if (this.form.invalid) return;
    this.loading = true;
    this.auth.forgotPassword(this.form.value.email!).subscribe({
      next: () => { this.sent = true; this.loading = false; },
      error: () => { this.sent = true; this.loading = false; } // Don't reveal existence
    });
  }
}
