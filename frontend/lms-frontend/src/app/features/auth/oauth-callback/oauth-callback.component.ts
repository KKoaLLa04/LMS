import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { AuthService } from '../../../core/services/auth.service';
import { StorageService } from '../../../core/services/storage.service';
import { User } from '../../../core/models/models';

@Component({
  selector: 'app-oauth-callback',
  standalone: true,
  imports: [CommonModule, MatProgressSpinnerModule],
  template: `
    <div style="display:flex;justify-content:center;align-items:center;min-height:100vh;flex-direction:column;gap:16px;">
      <mat-spinner diameter="48"></mat-spinner>
      <p style="color:#6b7280;">{{ message }}</p>
    </div>
  `
})
export class OAuthCallbackComponent implements OnInit {
  message = 'Đang xác thực...';

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private auth: AuthService,
    private storage: StorageService
  ) {}

  ngOnInit() {
    const params = this.route.snapshot.queryParamMap;
    const accessToken = params.get('accessToken');
    const refreshToken = params.get('refreshToken');
    const expiresAt = params.get('expiresAt');
    const error = params.get('error');

    if (error || !accessToken || !refreshToken) {
      this.message = 'Đăng nhập thất bại. Đang chuyển hướng...';
      setTimeout(() => this.router.navigate(['/auth/login']), 2000);
      return;
    }

    // Manually set tokens first so auth interceptor works
    this.storage.set('accessToken', accessToken);
    this.storage.set('refreshToken', refreshToken);

    this.auth.handleOAuthCallback(accessToken, refreshToken, expiresAt!).subscribe({
      next: () => { this.message = 'Thành công! Đang chuyển hướng...'; this.router.navigate(['/dashboard']); },
      error: () => { this.message = 'Lỗi xác thực. Đang chuyển hướng...'; setTimeout(() => this.router.navigate(['/auth/login']), 2000); }
    });
  }
}
