import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { MatIconModule } from '@angular/material/icon';
import { AuthService } from '../../../core/services/auth.service';
import { trigger, transition, style, animate } from '@angular/animations';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, MatIconModule],
  styleUrl: './login.component.scss',
  animations: [
    trigger('errorIn', [
      transition(':enter', [
        style({ opacity: 0, transform: 'scale(0.96)' }),
        animate('200ms cubic-bezier(0.34,1.56,0.64,1)', style({ opacity: 1, transform: 'scale(1)' }))
      ]),
      transition(':leave', [
        animate('150ms ease', style({ opacity: 0 }))
      ])
    ])
  ],
  template: `
    <div class="login-wrap">

      <!-- ── Header ────────────────────────────────────────────────────── -->
      <div class="auth-header">
        <div class="logo-icon">
          <mat-icon style="font-size:30px;width:30px;height:30px;color:white">school</mat-icon>
        </div>
        <h1>Chào mừng trở lại!</h1>
        <p>Đăng nhập để tiếp tục hành trình học tập</p>
      </div>

      <!-- ── OAuth Buttons ──────────────────────────────────────────────── -->
      <div class="oauth-section">
        <button class="oauth-btn" type="button" (click)="loginWithOAuth('google')">
          <img src="https://www.google.com/favicon.ico" alt="Google" width="18" height="18">
          Đăng nhập với Google
        </button>
        <button class="oauth-btn" type="button" (click)="loginWithOAuth('microsoft')">
          <img src="https://www.microsoft.com/favicon.ico" alt="Microsoft" width="18" height="18">
          Đăng nhập với Microsoft
        </button>
      </div>

      <div class="or-divider">hoặc dùng email</div>

      <!-- ── Form ──────────────────────────────────────────────────────── -->
      <form [formGroup]="form" (ngSubmit)="submit()" novalidate>
        <div class="form-group">

          <!-- Email field -->
          <div class="field-wrap">
            <label class="field-label" for="email">Email</label>
            <div class="field-input-wrap">
              <mat-icon class="field-icon">email</mat-icon>
              <input
                id="email" class="field-input"
                [class.error]="emailInvalid"
                type="email" placeholder="ban@example.com"
                formControlName="email" autocomplete="email"
              />
            </div>
            @if (emailInvalid) {
              <p class="field-error" @errorIn>Email không hợp lệ</p>
            }
          </div>

          <!-- Password field -->
          <div class="field-wrap">
            <label class="field-label" for="password">Mật khẩu</label>
            <div class="field-input-wrap">
              <mat-icon class="field-icon">lock</mat-icon>
              <input
                id="password" class="field-input"
                [class.error]="pwdInvalid"
                [type]="showPwd ? 'text' : 'password'"
                placeholder="Nhập mật khẩu"
                formControlName="password" autocomplete="current-password"
              />
              <button class="toggle-pwd" type="button" (click)="showPwd = !showPwd"
                      [attr.aria-label]="showPwd ? 'Ẩn mật khẩu' : 'Hiện mật khẩu'">
                <mat-icon style="font-size:18px;width:18px;height:18px">
                  {{ showPwd ? 'visibility_off' : 'visibility' }}
                </mat-icon>
              </button>
            </div>
            @if (pwdInvalid) {
              <p class="field-error" @errorIn>Mật khẩu là bắt buộc</p>
            }
          </div>

        </div>

        <!-- Forgot password -->
        <div class="forgot-row">
          <a routerLink="/auth/forgot-password" class="forgot-link">Quên mật khẩu?</a>
        </div>

        <!-- Error banner -->
        @if (error) {
          <div class="error-banner" @errorIn>
            <mat-icon style="font-size:18px;width:18px;height:18px;flex-shrink:0">error_outline</mat-icon>
            {{ error }}
          </div>
        }

        <!-- Submit -->
        <button class="submit-btn" type="submit" [disabled]="loading">
          @if (loading) {
            <span class="spinner"></span>
            Đang đăng nhập...
          } @else {
            <mat-icon style="font-size:20px;width:20px;height:20px">login</mat-icon>
            Đăng nhập
          }
        </button>
      </form>

      <!-- ── Footer ────────────────────────────────────────────────────── -->
      <div class="auth-footer">
        <p>Chưa có tài khoản? <a routerLink="/auth/register">Đăng ký miễn phí</a></p>
      </div>

      <!-- ── Demo accounts ──────────────────────────────────────────────── -->
      <div class="demo-section">
        <p class="demo-title">Tài khoản demo — nhấn để điền</p>
        <div class="demo-list">
          <div class="demo-item" (click)="fillDemo('admin@lms.com','Admin@123456')">
            <span class="demo-badge admin">Admin</span>
            <span class="demo-email">admin&#64;lms.com</span>
            <span class="demo-hint">Nhấn để điền</span>
          </div>
          <div class="demo-item" (click)="fillDemo('instructor@lms.com','Instructor@123456')">
            <span class="demo-badge instructor">Giảng viên</span>
            <span class="demo-email">instructor&#64;lms.com</span>
            <span class="demo-hint">Nhấn để điền</span>
          </div>
          <div class="demo-item" (click)="fillDemo('student1@lms.com','Student@123456')">
            <span class="demo-badge student">Học viên</span>
            <span class="demo-email">student1&#64;lms.com</span>
            <span class="demo-hint">Nhấn để điền</span>
          </div>
        </div>
      </div>

    </div>
  `
})
export class LoginComponent {
  private fb   = inject(FormBuilder);
  private auth = inject(AuthService);
  private router = inject(Router);

  form = this.fb.group({
    email:    ['', [Validators.required, Validators.email]],
    password: ['', Validators.required]
  });

  loading = false;
  error   = '';
  showPwd = false;

  get emailInvalid(): boolean {
    const c = this.form.get('email')!;
    return c.invalid && c.touched;
  }

  get pwdInvalid(): boolean {
    const c = this.form.get('password')!;
    return c.invalid && c.touched;
  }

  submit() {
    this.form.markAllAsTouched();
    if (this.form.invalid) return;
    this.loading = true;
    this.error   = '';

    this.auth.login(this.form.value.email!, this.form.value.password!).subscribe({
      next:  ()  => this.router.navigate(['/dashboard']),
      error: ()  => {
        this.error   = 'Email hoặc mật khẩu không đúng. Vui lòng thử lại.';
        this.loading = false;
      }
    });
  }

  loginWithOAuth(provider: 'google' | 'microsoft') {
    this.auth.loginWithOAuth(provider);
  }

  fillDemo(email: string, password: string) {
    this.form.patchValue({ email, password });
    this.form.markAllAsTouched();
  }
}
