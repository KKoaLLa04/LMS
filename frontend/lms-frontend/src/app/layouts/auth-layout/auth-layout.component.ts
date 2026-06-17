import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-auth-layout',
  standalone: true,
  imports: [RouterOutlet, MatIconModule],
  styleUrl: './auth-layout.component.scss',
  template: `
    <div class="auth-wrapper">

      <!-- ── Left branding panel ─────────────────────────────────────── -->
      <div class="auth-left">
        <!-- Floating ambient orbs -->
        <div class="orb orb-1"></div>
        <div class="orb orb-2"></div>

        <div class="brand-content">
          <!-- Logo -->
          <div class="brand-logo">
            <div class="brand-icon-wrap">
              <mat-icon style="font-size:28px;width:28px;height:28px;color:white">school</mat-icon>
            </div>
            <span class="brand-name-text">LearnHub</span>
          </div>

          <h2 class="brand-tagline">Học bất cứ đâu,<br>Tiến xa hơn mỗi ngày</h2>
          <p class="brand-sub">Nền tảng học tập trực tuyến hiện đại, giúp bạn tiếp cận hàng ngàn khoá học chất lượng từ các giảng viên hàng đầu.</p>

          <div class="features">
            <div class="feature-item" style="animation-delay:0ms">
              <div class="feature-icon">
                <mat-icon style="color:white;font-size:20px;width:20px;height:20px">menu_book</mat-icon>
              </div>
              <div class="feature-text">
                <strong>1,000+ khoá học</strong>
                <span>Đa dạng chủ đề, cập nhật liên tục</span>
              </div>
            </div>

            <div class="feature-item" style="animation-delay:80ms">
              <div class="feature-icon">
                <mat-icon style="color:white;font-size:20px;width:20px;height:20px">trending_up</mat-icon>
              </div>
              <div class="feature-text">
                <strong>Học theo tiến độ cá nhân</strong>
                <span>Tự do sắp xếp lịch học của bạn</span>
              </div>
            </div>

            <div class="feature-item" style="animation-delay:160ms">
              <div class="feature-icon">
                <mat-icon style="color:white;font-size:20px;width:20px;height:20px">workspace_premium</mat-icon>
              </div>
              <div class="feature-text">
                <strong>Chứng chỉ được công nhận</strong>
                <span>Nâng cao giá trị hồ sơ của bạn</span>
              </div>
            </div>

            <div class="feature-item" style="animation-delay:240ms">
              <div class="feature-icon">
                <mat-icon style="color:white;font-size:20px;width:20px;height:20px">devices</mat-icon>
              </div>
              <div class="feature-text">
                <strong>Học trên mọi thiết bị</strong>
                <span>Desktop, tablet, smartphone</span>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- ── Right form panel ────────────────────────────────────────── -->
      <div class="auth-right">
        <router-outlet />
      </div>

    </div>
  `
})
export class AuthLayoutComponent {}
