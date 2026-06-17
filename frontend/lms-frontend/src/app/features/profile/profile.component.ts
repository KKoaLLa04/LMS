import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatTabsModule } from '@angular/material/tabs';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatCardModule } from '@angular/material/card';
import { UserService } from '../../core/services/user.service';
import { AuthService } from '../../core/services/auth.service';
import { UserDetail } from '../../core/models/models';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, FormsModule, MatTabsModule, MatFormFieldModule,
    MatInputModule, MatButtonModule, MatIconModule, MatChipsModule, MatCardModule
  ],
  template: `
    <div class="profile-container">
      <div class="profile-header">
        <div class="avatar-section">
          <img [src]="profile()?.avatarUrl || 'https://ui-avatars.com/api/?name=' + (profile()?.fullName || 'User')"
               class="avatar" alt="avatar">
          <div class="user-info">
            <h2>{{ profile()?.fullName }}</h2>
            <p class="email">{{ profile()?.email }}</p>
            <div class="chips">
              <span [class]="'role-badge role-' + profile()?.role?.toLowerCase()">
                {{ getRoleLabel(profile()?.role) }}
              </span>
              <span [class]="profile()?.isEmailVerified ? 'status-badge verified' : 'status-badge unverified'"
                    (click)="!profile()?.isEmailVerified && sendVerification()">
                <mat-icon>{{ profile()?.isEmailVerified ? 'verified' : 'warning' }}</mat-icon>
                {{ profile()?.isEmailVerified ? 'Email đã xác thực' : 'Email chưa xác thực - Nhấn để xác thực' }}
              </span>
            </div>
          </div>
        </div>
      </div>

      @if (toast) {
        <div [class]="'toast toast-' + toastType">
          <mat-icon>{{ toastType === 'success' ? 'check_circle' : 'error' }}</mat-icon>
          {{ toast }}
        </div>
      }

      <mat-tab-group>
        <mat-tab label="Thông tin cá nhân">
          <div class="tab-content">
            <form [formGroup]="profileForm" (ngSubmit)="saveProfile()">
              <div class="form-row">
                <mat-form-field appearance="outline" class="half-width">
                  <mat-label>Họ và tên</mat-label>
                  <input matInput formControlName="fullName">
                  <mat-icon matPrefix>person</mat-icon>
                </mat-form-field>
                <mat-form-field appearance="outline" class="half-width">
                  <mat-label>Số điện thoại</mat-label>
                  <input matInput formControlName="phoneNumber">
                  <mat-icon matPrefix>phone</mat-icon>
                </mat-form-field>
              </div>
              <mat-form-field appearance="outline" class="full-width">
                <mat-label>Tiểu sử</mat-label>
                <textarea matInput formControlName="bio" rows="4"></textarea>
                <mat-icon matPrefix>info</mat-icon>
              </mat-form-field>
              <mat-form-field appearance="outline" class="full-width">
                <mat-label>URL ảnh đại diện</mat-label>
                <input matInput formControlName="avatarUrl">
                <mat-icon matPrefix>image</mat-icon>
              </mat-form-field>
              <div class="form-actions">
                <button mat-raised-button color="primary" type="submit" [disabled]="profileForm.invalid || savingProfile">
                  {{ savingProfile ? 'Đang lưu...' : 'Lưu thay đổi' }}
                </button>
              </div>
            </form>
          </div>
        </mat-tab>

        @if (!profile()?.isEmailVerified) {
          <mat-tab label="Xác thực email">
            <div class="tab-content">
              <div class="verify-section">
                <mat-icon class="verify-icon">email</mat-icon>
                <h3>Xác thực địa chỉ email</h3>
                <p>Nhận mã OTP 6 chữ số gửi đến <strong>{{ profile()?.email }}</strong></p>
                <button mat-raised-button color="accent" (click)="sendVerification()" [disabled]="sendingOtp" class="send-btn">
                  {{ sendingOtp ? 'Đang gửi...' : 'Gửi mã xác thực' }}
                </button>
                @if (otpSent) {
                  <div class="otp-form">
                    <p class="otp-hint">Nhập mã 6 chữ số từ email:</p>
                    <mat-form-field appearance="outline">
                      <mat-label>Mã OTP</mat-label>
                      <input matInput [(ngModel)]="otpCode" maxlength="6" placeholder="123456">
                    </mat-form-field>
                    <button mat-raised-button color="primary" (click)="verifyEmail()" [disabled]="otpCode.length !== 6 || verifying">
                      {{ verifying ? 'Đang xác thực...' : 'Xác thực' }}
                    </button>
                  </div>
                }
              </div>
            </div>
          </mat-tab>
        }

        <mat-tab label="Đổi mật khẩu">
          <div class="tab-content">
            <form [formGroup]="pwdForm" (ngSubmit)="changePassword()">
              <mat-form-field appearance="outline" class="full-width">
                <mat-label>Mật khẩu hiện tại</mat-label>
                <input matInput formControlName="currentPassword" [type]="showPwd ? 'text' : 'password'">
                <mat-icon matPrefix>lock</mat-icon>
                <button mat-icon-button matSuffix type="button" (click)="showPwd = !showPwd">
                  <mat-icon>{{ showPwd ? 'visibility_off' : 'visibility' }}</mat-icon>
                </button>
              </mat-form-field>
              <mat-form-field appearance="outline" class="full-width">
                <mat-label>Mật khẩu mới</mat-label>
                <input matInput formControlName="newPassword" [type]="showPwd ? 'text' : 'password'">
                <mat-icon matPrefix>lock_reset</mat-icon>
                @if (pwdForm.get('newPassword')?.hasError('minlength')) {
                  <mat-error>Tối thiểu 8 ký tự</mat-error>
                }
              </mat-form-field>
              <mat-form-field appearance="outline" class="full-width">
                <mat-label>Xác nhận mật khẩu mới</mat-label>
                <input matInput formControlName="confirmPassword" [type]="showPwd ? 'text' : 'password'">
                <mat-icon matPrefix>lock</mat-icon>
              </mat-form-field>
              <div class="form-actions">
                <button mat-raised-button color="primary" type="submit" [disabled]="pwdForm.invalid || changingPwd">
                  {{ changingPwd ? 'Đang đổi...' : 'Đổi mật khẩu' }}
                </button>
              </div>
            </form>
          </div>
        </mat-tab>
      </mat-tab-group>
    </div>
  `,
  styles: [`
    .profile-container { max-width: 800px; margin: 0 auto; padding: 24px; }
    .profile-header { background: linear-gradient(135deg, #6366f1 0%, #8b5cf6 100%); border-radius: 16px; padding: 32px; margin-bottom: 24px; }
    .avatar-section { display: flex; align-items: center; gap: 24px; }
    .avatar { width: 96px; height: 96px; border-radius: 50%; border: 4px solid rgba(255,255,255,.5); object-fit: cover; }
    .user-info h2 { color: white; margin: 0 0 4px; font-size: 24px; font-weight: 700; }
    .user-info .email { color: rgba(255,255,255,.8); margin: 0 0 12px; }
    .chips { display: flex; flex-wrap: wrap; gap: 8px; }
    .role-badge { padding: 4px 12px; border-radius: 999px; font-size: 12px; font-weight: 600; background: rgba(255,255,255,.25); color: white; }
    .status-badge { display: inline-flex; align-items: center; gap: 4px; padding: 4px 12px; border-radius: 999px; font-size: 12px; font-weight: 600; }
    .status-badge mat-icon { font-size: 14px; width: 14px; height: 14px; }
    .status-badge.verified { background: rgba(255,255,255,.2); color: white; }
    .status-badge.unverified { background: #fef3c7; color: #d97706; cursor: pointer; }
    .toast { display: flex; align-items: center; gap: 10px; padding: 12px 16px; border-radius: 10px; margin-bottom: 16px; font-size: 14px; font-weight: 500; }
    .toast mat-icon { font-size: 20px; width: 20px; height: 20px; }
    .toast-success { background: #dcfce7; color: #15803d; }
    .toast-error { background: #fee2e2; color: #dc2626; }
    .tab-content { padding: 24px 0; }
    .form-row { display: flex; gap: 16px; }
    .half-width { flex: 1; }
    .full-width { width: 100%; }
    .form-actions { margin-top: 8px; }
    .verify-section { text-align: center; padding: 32px; }
    .verify-icon { font-size: 64px; width: 64px; height: 64px; color: #6366f1; }
    .verify-section h3 { margin: 16px 0 8px; }
    .verify-section p { color: #6b7280; }
    .send-btn { margin-top: 16px; }
    .otp-form { margin-top: 24px; display: flex; flex-direction: column; align-items: center; gap: 16px; }
    .otp-hint { color: #6b7280; margin: 0; }
  `]
})
export class ProfileComponent implements OnInit {
  private fb = inject(FormBuilder);
  private userService = inject(UserService);
  private auth = inject(AuthService);

  profile = signal<UserDetail | null>(null);
  savingProfile = false;
  changingPwd = false;
  sendingOtp = false;
  otpSent = false;
  verifying = false;
  otpCode = '';
  showPwd = false;
  toast = '';
  toastType: 'success' | 'error' = 'success';

  profileForm = this.fb.group({
    fullName: ['', Validators.required],
    bio: [''],
    phoneNumber: [''],
    avatarUrl: ['']
  });

  pwdForm = this.fb.group({
    currentPassword: ['', Validators.required],
    newPassword: ['', [Validators.required, Validators.minLength(8)]],
    confirmPassword: ['', Validators.required]
  });

  constructor() {}

  ngOnInit() { this.loadProfile(); }

  loadProfile() {
    this.userService.getMyProfile().subscribe(p => {
      this.profile.set(p);
      this.profileForm.patchValue({ fullName: p.fullName, bio: p.bio ?? '', phoneNumber: p.phoneNumber ?? '', avatarUrl: p.avatarUrl ?? '' });
    });
  }

  saveProfile() {
    if (this.profileForm.invalid) return;
    this.savingProfile = true;
    const v = this.profileForm.value;
    this.userService.updateMyProfile({ fullName: v.fullName!, bio: v.bio ?? undefined, phoneNumber: v.phoneNumber ?? undefined, avatarUrl: v.avatarUrl ?? undefined })
      .subscribe({
        next: p => {
          this.profile.set(p);
          this.auth.currentUser.update(u => u ? { ...u, fullName: p.fullName, avatarUrl: p.avatarUrl } : u);
          this.showToast('Đã lưu thay đổi!', 'success');
          this.savingProfile = false;
        },
        error: () => { this.showToast('Lỗi khi lưu', 'error'); this.savingProfile = false; }
      });
  }

  sendVerification() {
    this.sendingOtp = true;
    this.userService.sendEmailVerification().subscribe({
      next: () => { this.otpSent = true; this.sendingOtp = false; this.showToast('Mã OTP đã được gửi!', 'success'); },
      error: () => { this.sendingOtp = false; }
    });
  }

  verifyEmail() {
    this.verifying = true;
    this.userService.verifyEmail(this.otpCode).subscribe({
      next: () => {
        this.profile.update(p => p ? { ...p, isEmailVerified: true } : p);
        this.auth.currentUser.update(u => u ? { ...u, isEmailVerified: true } : u);
        this.showToast('Email đã được xác thực!', 'success');
        this.verifying = false;
      },
      error: () => { this.showToast('Mã OTP không đúng hoặc đã hết hạn', 'error'); this.verifying = false; }
    });
  }

  changePassword() {
    const v = this.pwdForm.value;
    if (v.newPassword !== v.confirmPassword) { this.showToast('Mật khẩu xác nhận không khớp', 'error'); return; }
    this.changingPwd = true;
    this.userService.changePassword(v.currentPassword!, v.newPassword!).subscribe({
      next: () => { this.showToast('Đổi mật khẩu thành công!', 'success'); this.pwdForm.reset(); this.changingPwd = false; },
      error: () => { this.showToast('Mật khẩu hiện tại không đúng', 'error'); this.changingPwd = false; }
    });
  }

  getRoleLabel(role?: string): string {
    const labels: Record<string, string> = { Admin: 'Quản trị viên', Instructor: 'Giảng viên', Manager: 'Quản lý', Student: 'Học viên' };
    return labels[role ?? ''] ?? role ?? '';
  }

  private showToast(msg: string, type: 'success' | 'error') {
    this.toast = msg;
    this.toastType = type;
    setTimeout(() => this.toast = '', 3500);
  }
}
