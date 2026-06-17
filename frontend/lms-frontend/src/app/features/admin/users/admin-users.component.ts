import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatChipsModule } from '@angular/material/chips';
import { MatMenuModule } from '@angular/material/menu';
import { MatTooltipModule } from '@angular/material/tooltip';
import { UserService } from '../../../core/services/user.service';
import { UserListItem, PaginatedResult } from '../../../core/models/models';

@Component({
  selector: 'app-admin-users',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatTableModule, MatButtonModule, MatIconModule,
    MatFormFieldModule, MatInputModule, MatSelectModule, MatChipsModule,
    MatMenuModule, MatTooltipModule
  ],
  template: `
    <div class="page-header">
      <h2>Quản lý người dùng</h2>
      <span class="total-badge">{{ result()?.totalCount ?? 0 }} người dùng</span>
    </div>

    @if (toast) {
      <div [class]="'toast toast-' + toastType">
        <mat-icon>{{ toastType === 'success' ? 'check_circle' : 'error' }}</mat-icon>
        {{ toast }}
      </div>
    }

    <div class="filters">
      <mat-form-field appearance="outline" class="search-field">
        <mat-label>Tìm kiếm</mat-label>
        <input matInput [(ngModel)]="search" (ngModelChange)="onSearch()" placeholder="Tên hoặc email...">
        <mat-icon matPrefix>search</mat-icon>
      </mat-form-field>

      <mat-form-field appearance="outline" class="role-filter">
        <mat-label>Vai trò</mat-label>
        <mat-select [(ngModel)]="roleFilter" (ngModelChange)="load()">
          <mat-option value="">Tất cả</mat-option>
          <mat-option value="Admin">Admin</mat-option>
          <mat-option value="Instructor">Giảng viên</mat-option>
          <mat-option value="Manager">Quản lý</mat-option>
          <mat-option value="Student">Học viên</mat-option>
        </mat-select>
      </mat-form-field>
    </div>

    <div class="table-container mat-elevation-z2">
      <table mat-table [dataSource]="result()?.items ?? []">
        <ng-container matColumnDef="avatar">
          <th mat-header-cell *matHeaderCellDef></th>
          <td mat-cell *matCellDef="let user">
            <img [src]="user.avatarUrl || 'https://ui-avatars.com/api/?name=' + user.fullName"
                 class="user-avatar" [alt]="user.fullName">
          </td>
        </ng-container>

        <ng-container matColumnDef="name">
          <th mat-header-cell *matHeaderCellDef>Người dùng</th>
          <td mat-cell *matCellDef="let user">
            <div class="user-name">{{ user.fullName }}</div>
            <div class="user-email">{{ user.email }}</div>
          </td>
        </ng-container>

        <ng-container matColumnDef="role">
          <th mat-header-cell *matHeaderCellDef>Vai trò</th>
          <td mat-cell *matCellDef="let user">
            <span [class]="'role-badge role-' + user.role.toLowerCase()">{{ getRoleLabel(user.role) }}</span>
          </td>
        </ng-container>

        <ng-container matColumnDef="status">
          <th mat-header-cell *matHeaderCellDef>Trạng thái</th>
          <td mat-cell *matCellDef="let user">
            <div class="status-badges">
              <span [class]="user.isActive ? 'status-badge active' : 'status-badge inactive'">
                {{ user.isActive ? 'Hoạt động' : 'Bị khoá' }}
              </span>
              @if (user.isEmailVerified) {
                <span class="status-badge verified" matTooltip="Email đã xác thực">
                  <mat-icon>verified</mat-icon>
                </span>
              }
            </div>
          </td>
        </ng-container>

        <ng-container matColumnDef="createdAt">
          <th mat-header-cell *matHeaderCellDef>Ngày tham gia</th>
          <td mat-cell *matCellDef="let user">{{ user.createdAt | date:'dd/MM/yyyy' }}</td>
        </ng-container>

        <ng-container matColumnDef="actions">
          <th mat-header-cell *matHeaderCellDef>Thao tác</th>
          <td mat-cell *matCellDef="let user">
            <button mat-icon-button [matMenuTriggerFor]="menu">
              <mat-icon>more_vert</mat-icon>
            </button>
            <mat-menu #menu="matMenu">
              <button mat-menu-item (click)="toggleActive(user)">
                <mat-icon>{{ user.isActive ? 'block' : 'check_circle' }}</mat-icon>
                {{ user.isActive ? 'Khoá tài khoản' : 'Mở khoá' }}
              </button>
              <button mat-menu-item [matMenuTriggerFor]="roleMenu">
                <mat-icon>manage_accounts</mat-icon>
                Đổi vai trò
              </button>
            </mat-menu>
            <mat-menu #roleMenu="matMenu">
              @for (role of roles; track role.value) {
                <button mat-menu-item (click)="changeRole(user, role.value)">{{ role.label }}</button>
              }
            </mat-menu>
          </td>
        </ng-container>

        <tr mat-header-row *matHeaderRowDef="columns"></tr>
        <tr mat-row *matRowDef="let row; columns: columns;" [class.inactive-row]="!row.isActive"></tr>
      </table>

      @if (!result()?.items?.length) {
        <div class="empty-state">
          <mat-icon>people</mat-icon>
          <p>Không tìm thấy người dùng nào</p>
        </div>
      }
    </div>

    <div class="pagination">
      <span class="page-info">
        Trang {{ page }} / {{ totalPages() }} ({{ result()?.totalCount ?? 0 }} kết quả)
      </span>
      <div class="page-buttons">
        <button mat-stroked-button [disabled]="page <= 1" (click)="prevPage()">
          <mat-icon>chevron_left</mat-icon> Trước
        </button>
        <button mat-stroked-button [disabled]="page >= totalPages()" (click)="nextPage()">
          Tiếp <mat-icon>chevron_right</mat-icon>
        </button>
      </div>
    </div>
  `,
  styles: [`
    .page-header { display: flex; align-items: center; gap: 12px; margin-bottom: 20px; }
    .page-header h2 { margin: 0; font-size: 20px; font-weight: 700; }
    .total-badge { background: #ede9fe; color: #6d28d9; padding: 4px 12px; border-radius: 999px; font-size: 13px; font-weight: 600; }
    .toast { display: flex; align-items: center; gap: 10px; padding: 12px 16px; border-radius: 10px; margin-bottom: 16px; font-size: 14px; font-weight: 500; }
    .toast mat-icon { font-size: 20px; width: 20px; height: 20px; }
    .toast-success { background: #dcfce7; color: #15803d; }
    .toast-error { background: #fee2e2; color: #dc2626; }
    .filters { display: flex; gap: 16px; margin-bottom: 16px; }
    .search-field { flex: 1; }
    .role-filter { width: 180px; }
    .table-container { border-radius: 12px; overflow: hidden; }
    table { width: 100%; }
    .user-avatar { width: 40px; height: 40px; border-radius: 50%; object-fit: cover; }
    .user-name { font-weight: 600; font-size: 14px; }
    .user-email { font-size: 12px; color: #6b7280; }
    .role-badge { padding: 3px 10px; border-radius: 999px; font-size: 12px; font-weight: 600; }
    .role-admin { background: #ede9fe; color: #6d28d9; }
    .role-instructor { background: #e0f2fe; color: #0369a1; }
    .role-manager { background: #fef3c7; color: #d97706; }
    .role-student { background: #dcfce7; color: #15803d; }
    .status-badges { display: flex; align-items: center; gap: 6px; }
    .status-badge { padding: 3px 10px; border-radius: 999px; font-size: 12px; font-weight: 600; }
    .status-badge.active { background: #dcfce7; color: #15803d; }
    .status-badge.inactive { background: #fee2e2; color: #dc2626; }
    .status-badge.verified { background: none; padding: 0; }
    .status-badge.verified mat-icon { font-size: 18px; width: 18px; height: 18px; color: #22c55e; }
    .empty-state { text-align: center; padding: 48px; color: #9ca3af; }
    .empty-state mat-icon { font-size: 48px; width: 48px; height: 48px; }
    .inactive-row { opacity: 0.6; }
    .pagination { display: flex; align-items: center; justify-content: space-between; margin-top: 16px; }
    .page-info { font-size: 13px; color: #6b7280; }
    .page-buttons { display: flex; gap: 8px; }
  `]
})
export class AdminUsersComponent implements OnInit {
  result = signal<PaginatedResult<UserListItem> | null>(null);
  search = '';
  roleFilter = '';
  page = 1;
  pageSize = 20;
  toast = '';
  toastType: 'success' | 'error' = 'success';
  private searchTimer: any;

  columns = ['avatar', 'name', 'role', 'status', 'createdAt', 'actions'];
  roles = [
    { value: 'Admin', label: 'Quản trị viên' },
    { value: 'Manager', label: 'Quản lý' },
    { value: 'Instructor', label: 'Giảng viên' },
    { value: 'Student', label: 'Học viên' }
  ];

  constructor(private userService: UserService) {}

  ngOnInit() { this.load(); }

  load() {
    this.userService.getAll({ search: this.search, role: this.roleFilter, page: this.page, pageSize: this.pageSize })
      .subscribe(r => this.result.set(r));
  }

  onSearch() {
    clearTimeout(this.searchTimer);
    this.searchTimer = setTimeout(() => { this.page = 1; this.load(); }, 400);
  }

  prevPage() { if (this.page > 1) { this.page--; this.load(); } }

  nextPage() { if (this.page < this.totalPages()) { this.page++; this.load(); } }

  totalPages(): number {
    const total = this.result()?.totalCount ?? 0;
    return Math.max(1, Math.ceil(total / this.pageSize));
  }

  toggleActive(user: UserListItem) {
    this.userService.toggleActive(user.id).subscribe({
      next: (updated) => {
        this.result.update(r => r ? { ...r, items: r.items.map(u => u.id === updated.id ? updated : u) } : r);
        this.showToast(updated.isActive ? 'Đã mở khoá tài khoản' : 'Đã khoá tài khoản', 'success');
      },
      error: () => this.showToast('Lỗi thao tác', 'error')
    });
  }

  changeRole(user: UserListItem, role: string) {
    this.userService.updateRole(user.id, role).subscribe({
      next: (updated) => {
        this.result.update(r => r ? { ...r, items: r.items.map(u => u.id === updated.id ? updated : u) } : r);
        this.showToast(`Đã đổi vai trò thành ${this.getRoleLabel(role)}`, 'success');
      },
      error: () => this.showToast('Lỗi thao tác', 'error')
    });
  }

  getRoleLabel(role: string): string {
    const map: Record<string, string> = { Admin: 'Admin', Manager: 'Quản lý', Instructor: 'Giảng viên', Student: 'Học viên' };
    return map[role] ?? role;
  }

  private showToast(msg: string, type: 'success' | 'error') {
    this.toast = msg;
    this.toastType = type;
    setTimeout(() => this.toast = '', 3500);
  }
}
