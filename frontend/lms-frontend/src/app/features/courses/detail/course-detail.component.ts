import { Component, OnInit, signal, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { ApiService } from '../../../core/services/api.service';
import { Course, Lesson } from '../../../core/models/models';
import { trigger, transition, style, animate } from '@angular/animations';

@Component({
  selector: 'app-course-detail',
  standalone: true,
  imports: [CommonModule, RouterLink, MatIconModule, MatButtonModule],
  styleUrl: './course-detail.component.scss',
  animations: [
    trigger('fadeUp', [
      transition(':enter', [
        style({ opacity: 0, transform: 'translateY(14px)' }),
        animate('300ms cubic-bezier(0.4,0,0.2,1)', style({ opacity: 1, transform: 'translateY(0)' }))
      ])
    ])
  ],
  template: `
    <div class="detail-page">

      <!-- ── Skeleton ─────────────────────────────────────────────────────── -->
      @if (loading()) {
        <div class="hero-skeleton">
          <div style="flex:1;display:flex;flex-direction:column;gap:16px">
            <span class="skeleton" style="width:100px;height:22px;border-radius:999px"></span>
            <span class="skeleton" style="width:80%;height:32px"></span>
            <span class="skeleton" style="width:60%;height:20px"></span>
            <span class="skeleton" style="width:100%;height:14px"></span>
            <span class="skeleton" style="width:90%;height:14px"></span>
          </div>
          <div style="width:280px;flex-shrink:0">
            <span class="skeleton" style="width:100%;height:300px;border-radius:12px"></span>
          </div>
        </div>

      <!-- ── Hero ─────────────────────────────────────────────────────────── -->
      } @else if (course()) {
        <div class="hero" @fadeUp>
          <div class="hero-content">
            <!-- Breadcrumb -->
            <div class="hero-breadcrumb">
              <a routerLink="/courses">Khoá học</a>
              <mat-icon style="font-size:16px;width:16px;height:16px">chevron_right</mat-icon>
              <span>{{ course()!.title }}</span>
            </div>

            <span class="hero-category">Khoá học</span>
            <h1 class="hero-title">{{ course()!.title }}</h1>
            <p class="hero-desc">{{ course()!.description }}</p>

            <div class="hero-meta">
              <div class="meta-item">
                <mat-icon style="font-size:18px;width:18px;height:18px">star</mat-icon>
                <span>4.5 (128 đánh giá)</span>
              </div>
              <div class="meta-item">
                <mat-icon style="font-size:18px;width:18px;height:18px">people</mat-icon>
                <span>1,240 học viên</span>
              </div>
              <div class="meta-item">
                <mat-icon style="font-size:18px;width:18px;height:18px">schedule</mat-icon>
                <span>{{ totalDuration() }}</span>
              </div>
              <div class="meta-item">
                <mat-icon style="font-size:18px;width:18px;height:18px">signal_cellular_alt</mat-icon>
                <span>Mọi trình độ</span>
              </div>
            </div>
          </div>

          <!-- Pricing card -->
          <div class="hero-card">
            <div class="hero-thumb">
              @if (course()!.thumbnailUrl) {
                <img [src]="course()!.thumbnailUrl" [alt]="course()!.title" />
              } @else {
                <div class="thumb-play">
                  <mat-icon style="font-size:64px;width:64px;height:64px;color:rgba(255,255,255,0.8)">
                    play_circle_filled
                  </mat-icon>
                </div>
              }
            </div>

            <div class="hero-pricing">
              <div class="price-row">
                @if (course()!.price === 0) {
                  <span class="price-free">Miễn phí</span>
                } @else {
                  <span class="price-main">
                    {{ course()!.price | currency:'VND':'symbol':'1.0-0' }}
                  </span>
                }
              </div>

              <button mat-raised-button color="primary" class="enroll-btn"
                      (click)="enroll()" [disabled]="enrolling()">
                <mat-icon>{{ enrolling() ? 'hourglass_top' : 'school' }}</mat-icon>
                {{ enrolling() ? 'Đang đăng ký...' : 'Đăng ký ngay' }}
              </button>

              <p class="guarantee">
                <mat-icon style="font-size:14px;width:14px;height:14px">verified_user</mat-icon>
                Hoàn tiền trong 30 ngày
              </p>
            </div>
          </div>
        </div>

        <!-- ── Body ─────────────────────────────────────────────────────────── -->
        <div class="body-grid" @fadeUp>

          <!-- Left: what you learn + lessons -->
          <div style="display:flex;flex-direction:column;gap:20px">

            <!-- What you learn -->
            <div class="section-card">
              <h2 class="section-title">
                <mat-icon style="color:var(--primary)">emoji_objects</mat-icon>
                Bạn sẽ học được gì
              </h2>
              <div class="learn-grid">
                @for (item of learningPoints; track item) {
                  <div class="learn-item">
                    <mat-icon style="font-size:18px;width:18px;height:18px;color:var(--success);flex-shrink:0;margin-top:2px">
                      check_circle
                    </mat-icon>
                    {{ item }}
                  </div>
                }
              </div>
            </div>

            <!-- Lessons -->
            @if (lessons().length > 0) {
              <div class="section-card">
                <h2 class="section-title">
                  <mat-icon style="color:var(--primary)">format_list_bulleted</mat-icon>
                  Nội dung khoá học
                  <span style="font-size:13px;font-weight:400;color:var(--text-muted);margin-left:auto">
                    {{ lessons().length }} bài học
                  </span>
                </h2>
                <div class="lesson-list">
                  @for (lesson of lessons(); track lesson.id; let i = $index) {
                    <a class="lesson-row"
                       [routerLink]="['/courses', course()!.id, 'player', lesson.id]">
                      <div class="lesson-num">{{ i + 1 }}</div>
                      <div class="lesson-info">
                        <div class="lesson-name">{{ lesson.title }}</div>
                        <div class="lesson-type">
                          {{ lesson.type === 'Video' ? 'Video' : lesson.type === 'Quiz' ? 'Kiểm tra' : 'Bài đọc' }}
                        </div>
                      </div>
                      <mat-icon style="font-size:16px;width:16px;height:16px;color:var(--text-muted)">
                        {{ lesson.type === 'Video' ? 'play_circle_outline' : lesson.type === 'Quiz' ? 'quiz' : 'article' }}
                      </mat-icon>
                      @if (lesson.durationSeconds) {
                        <span class="lesson-dur">{{ formatDuration(lesson.durationSeconds) }}</span>
                      }
                    </a>
                  }
                </div>
              </div>
            }

          </div>

          <!-- Right: sticky info card -->
          <div class="side-card">
            <h3 class="side-title">Thông tin khoá học</h3>
            <div class="side-stat">
              <mat-icon style="font-size:20px;width:20px;height:20px;color:var(--primary)">schedule</mat-icon>
              <span>Thời lượng: <strong>{{ totalDuration() }}</strong></span>
            </div>
            <div class="side-stat">
              <mat-icon style="font-size:20px;width:20px;height:20px;color:var(--primary)">video_library</mat-icon>
              <span>Số bài: <strong>{{ lessons().length }}</strong></span>
            </div>
            <div class="side-stat">
              <mat-icon style="font-size:20px;width:20px;height:20px;color:var(--primary)">devices</mat-icon>
              <span>Học mọi thiết bị</span>
            </div>
            <div class="side-stat">
              <mat-icon style="font-size:20px;width:20px;height:20px;color:var(--primary)">all_inclusive</mat-icon>
              <span>Truy cập trọn đời</span>
            </div>
            <div class="side-stat">
              <mat-icon style="font-size:20px;width:20px;height:20px;color:var(--primary)">workspace_premium</mat-icon>
              <span>Chứng chỉ hoàn thành</span>
            </div>
          </div>

        </div>
      }

    </div>
  `
})
export class CourseDetailComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private api   = inject(ApiService);

  loading  = signal(true);
  course   = signal<Course | null>(null);
  lessons  = signal<Lesson[]>([]);
  enrolling = signal(false);

  readonly learningPoints = [
    'Nắm vững kiến thức nền tảng',
    'Thực hành qua dự án thực tế',
    'Hiểu rõ quy trình chuyên nghiệp',
    'Xây dựng portfolio ấn tượng',
    'Tư duy giải quyết vấn đề',
    'Kỹ năng làm việc nhóm hiệu quả'
  ];

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id')!;

    this.api.get<Course>(`courses/${id}`).subscribe({
      next: c => {
        this.course.set(c);
        this.loading.set(false);
        this.loadLessons(id);
      },
      error: () => this.loading.set(false)
    });
  }

  private loadLessons(courseId: string) {
    this.api.get<Lesson[]>(`courses/${courseId}/lessons`).subscribe({
      next: ls => this.lessons.set(ls ?? []),
      error: ()  => {}
    });
  }

  enroll() {
    if (!this.course()) return;
    this.enrolling.set(true);
    this.api.post(`enrollments`, { courseId: this.course()!.id }).subscribe({
      next: () => this.enrolling.set(false),
      error: () => this.enrolling.set(false)
    });
  }

  totalDuration(): string {
    const secs = this.lessons().reduce((acc, l) => acc + (l.durationSeconds ?? 0), 0);
    if (!secs) return '—';
    const h = Math.floor(secs / 3600);
    const m = Math.floor((secs % 3600) / 60);
    return h > 0 ? `${h}h ${m}m` : `${m} phút`;
  }

  formatDuration(secs: number): string {
    const m = Math.floor(secs / 60);
    const s = secs % 60;
    return `${m}:${String(s).padStart(2, '0')}`;
  }
}
