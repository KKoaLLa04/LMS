import { Component, signal, HostListener, OnInit, inject } from '@angular/core';
import { RouterOutlet, RouterLink, RouterLinkActive, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatMenuModule } from '@angular/material/menu';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatDividerModule } from '@angular/material/divider';
import { AuthService } from '../../core/services/auth.service';
import {
  trigger, state, style, animate, transition, query
} from '@angular/animations';

interface NavItem {
  path: string;
  icon: string;
  label: string;
  roles?: string[];
}

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [
    CommonModule, RouterOutlet, RouterLink, RouterLinkActive,
    MatIconModule, MatButtonModule, MatMenuModule, MatTooltipModule,
    MatDividerModule
  ],
  animations: [
    trigger('sidebar', [
      state('expanded', style({ width: '240px' })),
      state('collapsed', style({ width: '68px' })),
      transition('expanded <=> collapsed', animate('280ms cubic-bezier(0.4, 0, 0.2, 1)'))
    ]),
    trigger('label', [
      state('expanded', style({ opacity: 1, maxWidth: '160px', marginLeft: '10px' })),
      state('collapsed', style({ opacity: 0, maxWidth: '0px', marginLeft: '0px' })),
      transition('expanded <=> collapsed', animate('220ms cubic-bezier(0.4, 0, 0.2, 1)'))
    ]),
    trigger('toggleBtn', [
      state('expanded', style({ transform: 'rotate(180deg)' })),
      state('collapsed', style({ transform: 'rotate(0deg)' })),
      transition('expanded <=> collapsed', animate('250ms cubic-bezier(0.4, 0, 0.2, 1)'))
    ]),
    trigger('routeAnim', [
      transition('* <=> *', [
        query(':enter', [
          style({ opacity: 0, transform: 'translateY(10px)' }),
          animate('280ms cubic-bezier(0.4, 0, 0.2, 1)', style({ opacity: 1, transform: 'translateY(0)' }))
        ], { optional: true })
      ])
    ]),
    trigger('mobileMenuOverlay', [
      state('open', style({ opacity: 1, pointerEvents: 'auto' })),
      state('closed', style({ opacity: 0, pointerEvents: 'none' })),
      transition('closed => open', animate('200ms ease')),
      transition('open => closed', animate('180ms ease'))
    ])
  ],
  template: `
    <div class="layout">

      <!-- ── Top Navbar ────────────────────────────────────────────── -->
      <nav class="navbar">
        <!-- Brand -->
        <a routerLink="/dashboard" class="brand">
          <div class="brand-icon">
            <mat-icon>school</mat-icon>
          </div>
          <span class="brand-name">LearnHub</span>
        </a>

        <!-- Spacer -->
        <div class="flex-1"></div>

        <!-- Notification + email warning -->
        @if (auth.currentUser() && !auth.currentUser()!.isEmailVerified) {
          <a routerLink="/profile" class="nav-icon-btn verify-warn"
             matTooltip="Email chưa xác thực — nhấn để xác thực ngay" matTooltipPosition="below">
            <mat-icon>warning_amber</mat-icon>
          </a>
        }

        <!-- User menu -->
        <button mat-button [matMenuTriggerFor]="userMenu" class="user-btn">
          <img
            [src]="auth.currentUser()?.avatarUrl || avatarFallback()"
            class="user-avatar" alt="avatar"
            (error)="onAvatarError($event)"
          />
          <div class="user-info-text">
            <span class="user-name">{{ auth.currentUser()?.fullName }}</span>
            <span class="user-role">{{ getRoleLabel(auth.currentUser()?.role) }}</span>
          </div>
          <mat-icon class="chevron">expand_more</mat-icon>
        </button>

        <mat-menu #userMenu="matMenu" class="user-dropdown">
          <div class="menu-profile" (click)="$event.stopPropagation()">
            <img [src]="auth.currentUser()?.avatarUrl || avatarFallback()" class="menu-avatar" alt="">
            <div>
              <strong>{{ auth.currentUser()?.fullName }}</strong>
              <p>{{ auth.currentUser()?.email }}</p>
            </div>
          </div>
          <mat-divider></mat-divider>
          <a mat-menu-item routerLink="/profile">
            <mat-icon>manage_accounts</mat-icon>
            <span>Hồ sơ cá nhân</span>
          </a>
          <mat-divider></mat-divider>
          <button mat-menu-item class="logout-item" (click)="auth.logout()">
            <mat-icon>logout</mat-icon>
            <span>Đăng xuất</span>
          </button>
        </mat-menu>
      </nav>

      <!-- ── Body ──────────────────────────────────────────────────── -->
      <div class="body">

        <!-- ── Sidebar (desktop) ──────────────────────────────────── -->
        <aside class="sidebar"
               [@sidebar]="sidebarState()"
               [class.collapsed]="!sidebarExpanded()">

          <!-- Toggle button -->
          <button class="sidebar-toggle" (click)="toggleSidebar()"
                  [matTooltip]="sidebarExpanded() ? '' : 'Mở rộng'" matTooltipPosition="right">
            <mat-icon [@toggleBtn]="sidebarState()">chevron_left</mat-icon>
          </button>

          <!-- Nav items -->
          <nav class="sidebar-nav">
            <div class="sidebar-section">
              <span class="sidebar-section-label" [@label]="sidebarState()">Menu chính</span>

              @for (item of mainNavItems; track item.path) {
                @if (!item.roles || hasAnyRole(item.roles)) {
                  <a class="sidebar-link"
                     [routerLink]="item.path"
                     routerLinkActive="active"
                     [matTooltip]="sidebarExpanded() ? '' : item.label"
                     matTooltipPosition="right">
                    <mat-icon class="link-icon">{{ item.icon }}</mat-icon>
                    <span class="link-label" [@label]="sidebarState()">{{ item.label }}</span>
                    <span class="active-dot"></span>
                  </a>
                }
              }
            </div>

            @if (auth.hasRole('Admin', 'Instructor', 'Manager')) {
              <div class="sidebar-section">
                <span class="sidebar-section-label" [@label]="sidebarState()">Quản trị</span>
                <a class="sidebar-link admin"
                   routerLink="/admin" routerLinkActive="active"
                   [matTooltip]="sidebarExpanded() ? '' : 'Quản trị'"
                   matTooltipPosition="right">
                  <mat-icon class="link-icon">admin_panel_settings</mat-icon>
                  <span class="link-label" [@label]="sidebarState()">Bảng điều khiển</span>
                  <span class="active-dot"></span>
                </a>
              </div>
            }
          </nav>

          <!-- Sidebar footer: user card -->
          <div class="sidebar-footer">
            <mat-divider></mat-divider>
            <div class="sidebar-user">
              <img [src]="auth.currentUser()?.avatarUrl || avatarFallback()" class="sidebar-avatar" alt="">
              <div class="sidebar-user-info" [@label]="sidebarState()">
                <span class="sidebar-user-name">{{ auth.currentUser()?.fullName }}</span>
                <span class="sidebar-user-role">{{ getRoleLabel(auth.currentUser()?.role) }}</span>
              </div>
            </div>
          </div>
        </aside>

        <!-- ── Main Content ───────────────────────────────────────── -->
        <main class="main-content" id="main-content">
          <div class="content-inner" [@routeAnim]="getRouteState(routerOutlet)">
            <router-outlet #routerOutlet="outlet" />
          </div>
        </main>
      </div>

      <!-- ── Bottom Nav (mobile) ───────────────────────────────────── -->
      <nav class="bottom-nav">
        @for (item of mobileNavItems; track item.path) {
          <a class="bottom-nav-item" [routerLink]="item.path" routerLinkActive="active">
            <mat-icon>{{ item.icon }}</mat-icon>
            <span>{{ item.label }}</span>
          </a>
        }
      </nav>

    </div>
  `,
  styles: [`
    // ─── Layout Shell ────────────────────────────────────────────────────────
    .layout {
      display: flex;
      flex-direction: column;
      min-height: 100vh;
      background: var(--bg);
    }

    .flex-1 { flex: 1; }

    // ─── Navbar ──────────────────────────────────────────────────────────────
    .navbar {
      height: var(--navbar-h);
      display: flex;
      align-items: center;
      padding: 0 20px;
      background: var(--bg-card);
      border-bottom: 1px solid var(--border);
      box-shadow: var(--shadow-xs);
      position: sticky;
      top: 0;
      z-index: 200;
      gap: 12px;
    }

    .brand {
      display: flex;
      align-items: center;
      gap: 10px;
      text-decoration: none;
      flex-shrink: 0;
    }

    .brand-icon {
      width: 36px;
      height: 36px;
      border-radius: 10px;
      background: linear-gradient(135deg, var(--primary), var(--secondary));
      display: flex;
      align-items: center;
      justify-content: center;
      box-shadow: 0 4px 10px var(--primary-glow);

      mat-icon {
        color: white;
        font-size: 20px;
        width: 20px;
        height: 20px;
      }
    }

    .brand-name {
      font-size: 18px;
      font-weight: 800;
      background: linear-gradient(135deg, var(--primary), var(--secondary));
      -webkit-background-clip: text;
      -webkit-text-fill-color: transparent;
      background-clip: text;
    }

    .nav-icon-btn {
      width: 36px;
      height: 36px;
      border-radius: 8px;
      display: flex;
      align-items: center;
      justify-content: center;
      cursor: pointer;
      transition: background var(--duration) var(--ease);
      color: var(--text-secondary);

      &:hover { background: var(--surface-2); }
    }

    .verify-warn {
      color: var(--warning);
      background: var(--warning-muted);
      animation: pulse 2s infinite;
    }

    .user-btn {
      display: flex !important;
      align-items: center;
      gap: 8px;
      border-radius: 10px !important;
      padding: 4px 10px !important;
      height: auto !important;
      transition: background var(--duration) var(--ease);

      &:hover { background: var(--surface-2) !important; }
    }

    .user-avatar {
      width: 32px;
      height: 32px;
      border-radius: 50%;
      object-fit: cover;
      border: 2px solid var(--border);
    }

    .user-info-text {
      display: flex;
      flex-direction: column;
      align-items: flex-start;
      line-height: 1.2;
    }

    .user-name {
      font-size: 13px;
      font-weight: 600;
      color: var(--text-primary);
      max-width: 120px;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
    }

    .user-role {
      font-size: 11px;
      color: var(--text-muted);
    }

    .chevron {
      font-size: 18px !important;
      width: 18px !important;
      height: 18px !important;
      color: var(--text-muted);
    }

    // User dropdown menu
    .menu-profile {
      display: flex;
      align-items: center;
      gap: 12px;
      padding: 14px 16px;
      pointer-events: none;

      .menu-avatar {
        width: 44px;
        height: 44px;
        border-radius: 50%;
        object-fit: cover;
        border: 2px solid var(--border);
      }

      strong {
        display: block;
        font-size: 14px;
        font-weight: 600;
        color: var(--text-primary);
      }
      p {
        font-size: 12px;
        color: var(--text-muted);
        margin: 2px 0 0;
      }
    }

    .logout-item {
      color: var(--error) !important;
      mat-icon { color: var(--error) !important; }
    }

    // ─── Body ────────────────────────────────────────────────────────────────
    .body {
      display: flex;
      flex: 1;
      overflow: hidden;
    }

    // ─── Sidebar ─────────────────────────────────────────────────────────────
    .sidebar {
      width: var(--sidebar-w);
      background: var(--bg-card);
      border-right: 1px solid var(--border);
      display: flex;
      flex-direction: column;
      position: relative;
      overflow: hidden;
      flex-shrink: 0;
      height: calc(100vh - var(--navbar-h));
      position: sticky;
      top: var(--navbar-h);
      align-self: flex-start;
    }

    .sidebar-toggle {
      position: absolute;
      top: 16px;
      right: -14px;
      width: 28px;
      height: 28px;
      border-radius: 50%;
      background: var(--bg-card);
      border: 1px solid var(--border);
      box-shadow: var(--shadow-sm);
      display: flex;
      align-items: center;
      justify-content: center;
      cursor: pointer;
      z-index: 10;
      transition: box-shadow var(--duration) var(--ease), background var(--duration) var(--ease);

      &:hover { background: var(--primary-muted); box-shadow: var(--shadow); }

      mat-icon {
        font-size: 16px;
        width: 16px;
        height: 16px;
        color: var(--text-secondary);
      }
    }

    .sidebar-nav {
      padding: 20px 10px 0;
      flex: 1;
      overflow: hidden;
    }

    .sidebar-section {
      margin-bottom: 8px;
    }

    .sidebar-section-label {
      display: block;
      font-size: 10px;
      font-weight: 700;
      text-transform: uppercase;
      letter-spacing: 0.08em;
      color: var(--text-muted);
      padding: 0 10px;
      margin-bottom: 4px;
      overflow: hidden;
      white-space: nowrap;
    }

    .sidebar-link {
      display: flex;
      align-items: center;
      padding: 10px;
      border-radius: var(--radius-sm);
      cursor: pointer;
      text-decoration: none;
      color: var(--text-secondary);
      margin-bottom: 2px;
      position: relative;
      overflow: hidden;
      transition: background var(--duration) var(--ease), color var(--duration) var(--ease);
      white-space: nowrap;

      &:hover {
        background: var(--surface-2);
        color: var(--text-primary);
      }

      &.active {
        background: var(--primary-muted);
        color: var(--primary);
        font-weight: 600;

        .link-icon { color: var(--primary); }

        .active-dot {
          position: absolute;
          left: 0;
          top: 50%;
          transform: translateY(-50%);
          width: 3px;
          height: 60%;
          background: var(--primary);
          border-radius: 0 3px 3px 0;
          display: block;
        }
      }
    }

    .link-icon {
      font-size: 20px;
      width: 20px;
      height: 20px;
      flex-shrink: 0;
      transition: color var(--duration) var(--ease);
    }

    .link-label {
      font-size: 13.5px;
      font-weight: 500;
      overflow: hidden;
      white-space: nowrap;
    }

    .active-dot { display: none; }

    .admin.active {
      background: rgba(139, 92, 246, 0.12);
      color: var(--secondary);
      .link-icon { color: var(--secondary); }
      .active-dot { background: var(--secondary); }
    }

    // ─── Sidebar Footer ───────────────────────────────────────────────────────
    .sidebar-footer {
      padding: 12px 10px;
    }

    .sidebar-user {
      display: flex;
      align-items: center;
      gap: 10px;
      padding: 10px;
      border-radius: var(--radius-sm);
      margin-top: 8px;
      background: var(--surface-2);
    }

    .sidebar-avatar {
      width: 32px;
      height: 32px;
      border-radius: 50%;
      object-fit: cover;
      flex-shrink: 0;
      border: 2px solid var(--border);
    }

    .sidebar-user-info {
      overflow: hidden;
    }

    .sidebar-user-name {
      display: block;
      font-size: 13px;
      font-weight: 600;
      white-space: nowrap;
      overflow: hidden;
      text-overflow: ellipsis;
      color: var(--text-primary);
    }

    .sidebar-user-role {
      display: block;
      font-size: 11px;
      color: var(--text-muted);
      white-space: nowrap;
    }

    // ─── Main Content ─────────────────────────────────────────────────────────
    .main-content {
      flex: 1;
      overflow-y: auto;
      min-height: calc(100vh - var(--navbar-h));
    }

    .content-inner {
      padding: 28px;
      min-height: 100%;
    }

    // ─── Bottom Nav (mobile) ──────────────────────────────────────────────────
    .bottom-nav {
      display: none;
      position: fixed;
      bottom: 0;
      left: 0;
      right: 0;
      height: 60px;
      background: var(--bg-card);
      border-top: 1px solid var(--border);
      box-shadow: 0 -4px 16px rgba(0,0,0,0.08);
      z-index: 200;
    }

    .bottom-nav-item {
      flex: 1;
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      gap: 2px;
      text-decoration: none;
      color: var(--text-muted);
      font-size: 10px;
      font-weight: 500;
      transition: color var(--duration) var(--ease);
      position: relative;
      overflow: hidden;

      mat-icon { font-size: 22px; width: 22px; height: 22px; }

      &.active {
        color: var(--primary);
        &::before {
          content: '';
          position: absolute;
          top: 0;
          left: 50%;
          transform: translateX(-50%);
          width: 32px;
          height: 3px;
          background: var(--primary);
          border-radius: 0 0 4px 4px;
        }
      }
    }

    // ─── Responsive ───────────────────────────────────────────────────────────
    @media (max-width: 900px) {
      .sidebar { display: none; }
      .bottom-nav { display: flex; }
      .content-inner { padding: 16px 16px 76px; }
      .user-info-text { display: none; }
      .brand-name { display: none; }
    }

    @media (max-width: 480px) {
      .content-inner { padding: 12px 12px 76px; }
    }
  `]
})
export class MainLayoutComponent implements OnInit {
  auth = inject(AuthService);
  private router = inject(Router);

  sidebarExpanded = signal(true);
  sidebarState = () => this.sidebarExpanded() ? 'expanded' : 'collapsed';

  mainNavItems: NavItem[] = [
    { path: '/dashboard', icon: 'space_dashboard', label: 'Dashboard' },
    { path: '/courses',   icon: 'menu_book',        label: 'Khoá học' },
    { path: '/live-class',icon: 'videocam',          label: 'Lớp trực tuyến' },
    { path: '/profile',   icon: 'person',            label: 'Hồ sơ cá nhân' },
  ];

  mobileNavItems: NavItem[] = [
    { path: '/dashboard', icon: 'space_dashboard', label: 'Trang chủ' },
    { path: '/courses',   icon: 'menu_book',        label: 'Khoá học' },
    { path: '/live-class',icon: 'videocam',          label: 'Trực tuyến' },
    { path: '/profile',   icon: 'person',            label: 'Hồ sơ' },
  ];

  ngOnInit() {
    // Auto-collapse sidebar on medium screens
    this.checkViewport();
  }

  @HostListener('window:resize')
  checkViewport() {
    if (window.innerWidth < 1200 && window.innerWidth > 900) {
      this.sidebarExpanded.set(false);
    } else if (window.innerWidth >= 1200) {
      this.sidebarExpanded.set(true);
    }
  }

  toggleSidebar() {
    this.sidebarExpanded.update(v => !v);
  }

  hasAnyRole(roles: string[]): boolean {
    return roles.length > 0 && this.auth.hasRole(roles[0], ...roles.slice(1));
  }

  getRouteState(outlet: RouterOutlet) {
    return outlet?.activatedRouteData?.['animation'] ?? outlet?.isActivated ?? '';
  }

  getRoleLabel(role?: string): string {
    const map: Record<string, string> = {
      Admin: 'Quản trị viên',
      Instructor: 'Giảng viên',
      Manager: 'Quản lý',
      Student: 'Học viên'
    };
    return map[role ?? ''] ?? 'Người dùng';
  }

  avatarFallback(): string {
    const name = this.auth.currentUser()?.fullName ?? 'U';
    return `https://ui-avatars.com/api/?name=${encodeURIComponent(name)}&background=6366f1&color=fff&bold=true`;
  }

  onAvatarError(event: Event) {
    (event.target as HTMLImageElement).src = this.avatarFallback();
  }
}
