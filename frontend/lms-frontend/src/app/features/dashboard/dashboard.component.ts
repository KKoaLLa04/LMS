import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { AuthService } from '../../core/services/auth.service';
import { ApiService } from '../../core/services/api.service';
import { Course, Enrollment } from '../../core/models/models';
import { trigger, transition, style, animate, stagger, query } from '@angular/animations';

interface StatCard {
  icon: string;
  label: string;
  value: string | number;
  sub: string;
  color: string;
  bg: string;
}

interface QuickAction {
  icon: string;
  label: string;
  path: string;
  color: string;
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink, MatIconModule, MatButtonModule],
  animations: [
    trigger('staggerCards', [
      transition(':enter', [
        query('.stat-card', [
          style({ opacity: 0, transform: 'translateY(20px)' }),
          stagger(80, [
            animate('320ms cubic-bezier(0.4, 0, 0.2, 1)',
              style({ opacity: 1, transform: 'translateY(0)' }))
          ])
        ], { optional: true })
      ])
    ]),
    trigger('fadeUp', [
      transition(':enter', [
        style({ opacity: 0, transform: 'translateY(12px)' }),
        animate('280ms 100ms cubic-bezier(0.4, 0, 0.2, 1)',
          style({ opacity: 1, transform: 'translateY(0)' }))
      ])
    ])
  ],
  template: `
    <div class="dashboard">

      <!-- ── Greeting header ──────────────────────────────────────────────── -->
      <header class="dash-header" @fadeUp>
        <div class="greet-text">
          <span class="greet-emoji">{{ greetEmoji }}</span>
          <div>
            <h1>{{ greetMsg }}, <span class="name-highlight">{{ firstName() }}</span>!</h1>
            <p class="greet-sub">Hôm nay bạn muốn học gì? Tiếp tục hành trình của bạn nào.</p>
          </div>
        </div>
        <div class="header-actions">
          <a routerLink="/courses" mat-raised-button color="primary" class="browse-btn">
            <mat-icon>explore</mat-icon> Khám phá khoá học
          </a>
        </div>
      </header>

      <!-- ── Stat Cards ────────────────────────────────────────────────────── -->
      @if (loading()) {
        <div class="stats-grid skeleton-grid">
          @for (_ of [1,2,3,4]; track $index) {
            <div class="stat-card skeleton-card">
              <span class="skeleton" style="width:40px;height:40px;border-radius:12px"></span>
              <div style="flex:1">
                <span class="skeleton" style="width:60%;height:14px;display:block;margin-bottom:8px"></span>
                <span class="skeleton" style="width:40%;height:22px;display:block"></span>
              </div>
            </div>
          }
        </div>
      } @else {
        <div class="stats-grid" @staggerCards>
          @for (card of statCards(); track card.label) {
            <div class="stat-card">
              <div class="stat-icon" [style.background]="card.bg" [style.color]="card.color">
                <mat-icon>{{ card.icon }}</mat-icon>
              </div>
              <div class="stat-body">
                <span class="stat-label">{{ card.label }}</span>
                <span class="stat-value">{{ card.value }}</span>
                <span class="stat-sub">{{ card.sub }}</span>
              </div>
            </div>
          }
        </div>
      }

      <!-- ── Main Grid ─────────────────────────────────────────────────────── -->
      <div class="main-grid">

        <!-- Current Progress -->
        <section class="section-card progress-section" @fadeUp>
          <div class="section-header">
            <h2 class="section-title">
              <mat-icon>trending_up</mat-icon> Đang học
            </h2>
            <a routerLink="/courses" class="see-all">Xem tất cả <mat-icon>chevron_right</mat-icon></a>
          </div>

          @if (loading()) {
            @for (_ of [1,2,3]; track $index) {
              <div class="course-row skeleton-row">
                <span class="skeleton" style="width:52px;height:52px;border-radius:10px;flex-shrink:0"></span>
                <div style="flex:1;display:flex;flex-direction:column;gap:8px">
                  <span class="skeleton" style="width:70%;height:14px;display:block"></span>
                  <span class="skeleton" style="width:100%;height:6px;display:block;border-radius:999px"></span>
                  <span class="skeleton" style="width:30%;height:12px;display:block"></span>
                </div>
              </div>
            }
          } @else if (enrolledCourses().length === 0) {
            <div class="empty-state">
              <mat-icon>school</mat-icon>
              <p>Bạn chưa đăng ký khoá học nào.</p>
              <a routerLink="/courses" mat-stroked-button color="primary">Khám phá ngay</a>
            </div>
          } @else {
            @for (item of enrolledCourses(); track item.id) {
              <a class="course-row" [routerLink]="['/courses', item.id]">
                <div class="course-thumb">
                  @if (item.thumbnailUrl) {
                    <img [src]="item.thumbnailUrl" [alt]="item.title" />
                  } @else {
                    <mat-icon>play_circle_filled</mat-icon>
                  }
                </div>
                <div class="course-info">
                  <span class="course-name">{{ item.title }}</span>
                  <div class="lms-progress">
                    <div class="lms-progress-fill" [style.width]="getProgress(item.id) + '%'"></div>
                  </div>
                  <span class="course-progress-text">{{ getProgress(item.id) }}% hoàn thành</span>
                </div>
                <mat-icon class="row-arrow">chevron_right</mat-icon>
              </a>
            }
          }
        </section>

        <!-- Right column -->
        <div class="right-col">

          <!-- Quick Actions -->
          <section class="section-card" @fadeUp>
            <h2 class="section-title"><mat-icon>bolt</mat-icon> Truy cập nhanh</h2>
            <div class="quick-actions">
              @for (qa of quickActions; track qa.path) {
                <a class="quick-action" [routerLink]="qa.path" [style.--qa-color]="qa.color">
                  <div class="qa-icon"><mat-icon>{{ qa.icon }}</mat-icon></div>
                  <span>{{ qa.label }}</span>
                </a>
              }
            </div>
          </section>

          <!-- Study streak / motivation -->
          <section class="section-card streak-card" @fadeUp>
            <div class="streak-header">
              <div>
                <h2 class="section-title" style="margin-bottom:4px"><mat-icon>local_fire_department</mat-icon> Streak học tập</h2>
                <p class="streak-sub">Giữ đà học mỗi ngày để tiến bộ!</p>
              </div>
              <div class="streak-badge">
                <span class="streak-num">{{ streak }}</span>
                <span class="streak-unit">ngày</span>
              </div>
            </div>
            <div class="streak-dots">
              @for (d of streakDays; track d.label) {
                <div class="streak-dot" [class.filled]="d.done" [class.today]="d.today">
                  <span>{{ d.label }}</span>
                </div>
              }
            </div>
            <p class="streak-tip">
              <mat-icon>lightbulb</mat-icon>
              {{ motivationalTip }}
            </p>
          </section>

        </div>
      </div>

    </div>
  `,
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  auth = inject(AuthService);
  private api = inject(ApiService);

  loading = signal(true);
  enrolledCourses = signal<Course[]>([]);

  firstName = computed(() => {
    const parts = this.auth.currentUser()?.fullName?.split(' ') ?? [];
    return parts[parts.length - 1] ?? '';
  });
  progressMap = signal<Record<string, number>>({});

  readonly streak = 5;
  readonly greetEmoji: string;
  readonly greetMsg: string;
  readonly motivationalTip: string;

  readonly streakDays = [
    { label: 'T2', done: true,  today: false },
    { label: 'T3', done: true,  today: false },
    { label: 'T4', done: true,  today: false },
    { label: 'T5', done: true,  today: false },
    { label: 'T6', done: true,  today: true  },
    { label: 'T7', done: false, today: false },
    { label: 'CN', done: false, today: false },
  ];

  readonly quickActions: QuickAction[] = [
    { icon: 'menu_book',        label: 'Khoá học',     path: '/courses',    color: '#6366f1' },
    { icon: 'videocam',         label: 'Trực tuyến',   path: '/live-class', color: '#0ea5e9' },
    { icon: 'manage_accounts',  label: 'Hồ sơ',        path: '/profile',    color: '#10b981' },
    { icon: 'quiz',             label: 'Bài kiểm tra', path: '/courses',    color: '#f59e0b' },
  ];

  statCards = computed<StatCard[]>(() => [
    {
      icon: 'school',
      label: 'Đang học',
      value: this.enrolledCourses().length,
      sub: 'khoá học đang tiến hành',
      color: '#6366f1',
      bg: 'rgba(99,102,241,0.12)'
    },
    {
      icon: 'check_circle',
      label: 'Hoàn thành',
      value: this.completedCount(),
      sub: 'khoá học đã xong',
      color: '#10b981',
      bg: 'rgba(16,185,129,0.12)'
    },
    {
      icon: 'timer',
      label: 'Giờ học',
      value: '24h',
      sub: 'tổng thời gian học tập',
      color: '#0ea5e9',
      bg: 'rgba(14,165,233,0.12)'
    },
    {
      icon: 'local_fire_department',
      label: 'Streak',
      value: this.streak,
      sub: 'ngày liên tiếp',
      color: '#f59e0b',
      bg: 'rgba(245,158,11,0.12)'
    }
  ]);

  private completedCount = signal(0);

  constructor() {
    const hour = new Date().getHours();
    if (hour < 12) {
      this.greetEmoji = '🌅';
      this.greetMsg = 'Chào buổi sáng';
    } else if (hour < 18) {
      this.greetEmoji = '☀️';
      this.greetMsg = 'Chào buổi chiều';
    } else {
      this.greetEmoji = '🌙';
      this.greetMsg = 'Chào buổi tối';
    }

    const tips = [
      'Học 20 phút mỗi ngày hiệu quả hơn 2 tiếng cuối tuần.',
      'Mỗi ngày học một ít, kiến thức tích lũy từng ngày!',
      'Kiên trì là chìa khóa của mọi thành công.',
      'Hôm nay bạn tiến thêm một bước là đủ rồi!'
    ];
    this.motivationalTip = tips[Math.floor(Math.random() * tips.length)];
  }

  ngOnInit() {
    this.api.get<Course[]>('courses').subscribe({
      next: courses => {
        // Show first 3 as "enrolled" for demo; real impl would call enrollments API
        this.enrolledCourses.set(courses.slice(0, 3));
        this.completedCount.set(Math.floor(courses.length * 0.3));

        // Simulate progress
        const map: Record<string, number> = {};
        courses.slice(0, 3).forEach((c, i) => { map[c.id] = [72, 45, 18][i] ?? 0; });
        this.progressMap.set(map);

        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
      }
    });
  }

  getProgress(courseId: string): number {
    return this.progressMap()[courseId] ?? 0;
  }
}
