import { Component } from '@angular/core';
import { RouterModule } from '@angular/router';
import { MatTabsModule } from '@angular/material/tabs';
import { MatIconModule } from '@angular/material/icon';
import { AdminUsersComponent } from './users/admin-users.component';
import { AdminOrganizationsComponent } from './organizations/admin-organizations.component';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [RouterModule, MatTabsModule, MatIconModule, AdminUsersComponent, AdminOrganizationsComponent],
  template: `
    <div class="admin-container">
      <div class="admin-header">
        <h1>Bảng điều khiển quản trị</h1>
        <p>Quản lý người dùng, tổ chức và lớp học</p>
      </div>

      <mat-tab-group>
        <mat-tab>
          <ng-template mat-tab-label>
            <mat-icon>people</mat-icon>&nbsp;Người dùng
          </ng-template>
          <div class="tab-wrapper">
            <app-admin-users></app-admin-users>
          </div>
        </mat-tab>

        <mat-tab>
          <ng-template mat-tab-label>
            <mat-icon>business</mat-icon>&nbsp;Tổ chức & Lớp học
          </ng-template>
          <div class="tab-wrapper">
            <app-admin-organizations></app-admin-organizations>
          </div>
        </mat-tab>
      </mat-tab-group>
    </div>
  `,
  styles: [`
    .admin-container { padding: 24px; max-width: 1200px; margin: 0 auto; }
    .admin-header { margin-bottom: 24px; }
    .admin-header h1 { font-size: 28px; font-weight: 700; margin: 0 0 4px; background: linear-gradient(135deg, #6366f1, #8b5cf6); -webkit-background-clip: text; -webkit-text-fill-color: transparent; }
    .admin-header p { color: #6b7280; margin: 0; }
    .tab-wrapper { padding-top: 20px; }
    mat-tab-group { border-radius: 12px; }
  `]
})
export class AdminComponent {
  constructor(public auth: AuthService) {}
}
