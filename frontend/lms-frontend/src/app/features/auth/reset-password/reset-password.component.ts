import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, AbstractControl } from '@angular/forms';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-reset-password',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, MatFormFieldModule, MatInputModule, MatButtonModule, MatIconModule],
  template: `
    <div class="auth-container">
      <div class="auth-card">
        <div class="auth-header">
          <mat-icon class="auth-logo">lock_reset</mat-icon>
          <h1>Đặt lại mật khẩu</h1>
        </div>

        <form [formGroup]="form" (ngSubmit)="submit()" *ngIf="!success">
          <mat-form-field appearance="outline" class="full-width">
            <mat-label>Mật khẩu mới</mat-label>
            <input matInput formControlName="newPassword" [type]="showPwd ? 'text' : 'password'">
            <mat-icon matPrefix>lock</mat-icon>
            <button mat-icon-button matSuffix type="button" (click)="showPwd = !showPwd">
              <mat-icon>{{ showPwd ? 'visibility_off' : 'visibility' }}</mat-icon>
            </button>
            <mat-error *ngIf="form.get('newPassword')?.hasError('required')">Mật khẩu là bắt buộc</mat-error>
            <mat-error *ngIf="form.get('newPassword')?.hasError('minlength')">Tối thiểu 8 ký tự</mat-error>
          </mat-form-field>

          <mat-form-field appearance="outline" class="full-width">
            <mat-label>Xác nhận mật khẩu</mat-label>
            <input matInput formControlName="confirmPassword" [type]="showPwd ? 'text' : 'password'">
            <mat-icon matPrefix>lock</mat-icon>
            <mat-error *ngIf="form.get('confirmPassword')?.hasError('mismatch')">Mật khẩu không khớp</mat-error>
          </mat-form-field>

          <div class="error-msg" *ngIf="error">{{ error }}</div>

          <button mat-raised-button color="primary" type="submit" class="full-width submit-btn"
                  [disabled]="form.invalid || loading">
            {{ loading ? 'Đang xử lý...' : 'Đặt lại mật khẩu' }}
          </button>
        </form>

        <div class="success-message" *ngIf="success">
          <mat-icon class="success-icon">check_circle</mat-icon>
          <h3>Mật khẩu đã được đặt lại!</h3>
          <p>Bạn có thể đăng nhập với mật khẩu mới.</p>
          <a mat-raised-button color="primary" routerLink="/auth/login">Đăng nhập ngay</a>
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
    .full-width { width: 100%; }
    .submit-btn { height: 48px; margin-top: 8px; font-size: 16px; }
    .error-msg { color: #ef4444; font-size: 14px; margin: 8px 0; text-align: center; }
    .success-message { text-align: center; padding: 16px; }
    .success-icon { font-size: 64px; width: 64px; height: 64px; color: #22c55e; }
  `]
})
export class ResetPasswordComponent implements OnInit {
  private fb = inject(FormBuilder);
  private auth = inject(AuthService);
  private route = inject(ActivatedRoute);

  form = this.fb.group({
    newPassword: ['', [Validators.required, Validators.minLength(8)]],
    confirmPassword: ['', Validators.required]
  }, { validators: this.passwordMatch });

  loading = false;
  success = false;
  error = '';
  showPwd = false;
  private email = '';
  private token = '';

  constructor() {}

  ngOnInit() {
    this.email = this.route.snapshot.queryParamMap.get('email') ?? '';
    this.token = this.route.snapshot.queryParamMap.get('token') ?? '';
    if (!this.email || !this.token) this.error = 'Link đặt lại mật khẩu không hợp lệ.';
  }

  passwordMatch(control: AbstractControl) {
    const pwd = control.get('newPassword')?.value;
    const confirm = control.get('confirmPassword')?.value;
    if (pwd && confirm && pwd !== confirm) {
      control.get('confirmPassword')?.setErrors({ mismatch: true });
    }
    return null;
  }

  submit() {
    if (this.form.invalid || !this.email || !this.token) return;
    this.loading = true;
    this.error = '';
    this.auth.resetPassword(this.email, this.token, this.form.value.newPassword!).subscribe({
      next: () => { this.success = true; this.loading = false; },
      error: () => { this.error = 'Token không hợp lệ hoặc đã hết hạn.'; this.loading = false; }
    });
  }
}
