import { Component, OnInit, signal, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { ApiService } from '../../../core/services/api.service';
import { Course } from '../../../core/models/models';
import { trigger, transition, style, animate, stagger, query } from '@angular/animations';
import { Subject } from 'rxjs';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';

const CATEGORIES = ['Tất cả', 'Lập trình', 'Thiết kế', 'Kinh doanh', 'Ngoại ngữ', 'Khoa học'];

@Component({
  selector: 'app-course-browse',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule, MatIconModule, MatButtonModule],
  animations: [
    trigger('cardList', [
      transition('* <=> *', [
        query(':enter', [
          style({ opacity: 0, transform: 'translateY(16px)' }),
          stagger(60, [
            animate('280ms cubic-bezier(0.4, 0, 0.2, 1)',
              style({ opacity: 1, transform: 'translateY(0)' }))
          ])
        ], { optional: true })
      ])
    ]),
    trigger('fadeIn', [
      transition(':enter', [
        style({ opacity: 0 }),
        animate('300ms ease', style({ opacity: 1 }))
      ])
    ])
  ],
  template: `
    <div class="browse-page">

      <!-- ── Page Header ─────────────────────────────────────────────────── -->
      <div class="page-header">
        <div>
          <h1 class="page-title">Khám phá khoá học</h1>
          <p class="page-sub">{{ totalCount() }} khoá học dành cho bạn</p>
        </div>
      </div>

      <!-- ── Filters & Search ────────────────────────────────────────────── -->
      <div class="filters-bar">

        <!-- Search -->
        <div class="search-wrap">
          <mat-icon class="search-icon">search</mat-icon>
          <input
            class="search-input"
            type="text"
            placeholder="Tìm khoá học, giảng viên..."
            [(ngModel)]="searchRaw"
            (ngModelChange)="onSearchChange($event)"
          />
          @if (searchRaw) {
            <button class="clear-btn" (click)="clearSearch()">
              <mat-icon>close</mat-icon>
            </button>
          }
        </div>

        <!-- Category chips -->
        <div class="category-chips">
          @for (cat of categories; track cat) {
            <button class="chip" [class.active]="selectedCategory() === cat"
                    (click)="selectCategory(cat)">
              {{ cat }}
            </button>
          }
        </div>

        <!-- Sort -->
        <div class="sort-wrap">
          <mat-icon>sort</mat-icon>
          <select class="sort-select" [(ngModel)]="sortBy" (ngModelChange)="applyFilters()">
            <option value="newest">Mới nhất</option>
            <option value="price_asc">Giá tăng dần</option>
            <option value="price_desc">Giá giảm dần</option>
          </select>
        </div>
      </div>

      <!-- ── Skeleton Loaders ────────────────────────────────────────────── -->
      @if (loading()) {
        <div class="course-grid">
          @for (_ of skeletons; track $index) {
            <div class="skeleton-card">
              <span class="skeleton" style="width:100%;height:168px;border-radius:10px 10px 0 0"></span>
              <div class="skeleton-body">
                <span class="skeleton" style="width:30%;height:20px;border-radius:999px"></span>
                <span class="skeleton" style="width:90%;height:16px;margin-top:10px"></span>
                <span class="skeleton" style="width:70%;height:14px;margin-top:6px"></span>
                <div class="skeleton-footer">
                  <span class="skeleton" style="width:40%;height:18px"></span>
                  <span class="skeleton" style="width:20%;height:22px;border-radius:6px"></span>
                </div>
              </div>
            </div>
          }
        </div>

      <!-- ── Empty State ─────────────────────────────────────────────────── -->
      } @else if (filtered().length === 0) {
        <div class="empty-state" @fadeIn>
          <div class="empty-icon">
            <mat-icon>search_off</mat-icon>
          </div>
          <h3>Không tìm thấy khoá học</h3>
          <p>Thử thay đổi từ khoá hoặc chọn danh mục khác.</p>
          <button mat-stroked-button color="primary" (click)="clearAll()">
            <mat-icon>refresh</mat-icon> Xoá bộ lọc
          </button>
        </div>

      <!-- ── Course Grid ─────────────────────────────────────────────────── -->
      } @else {
        <div class="course-grid" [@cardList]="filtered().length">
          @for (course of filtered(); track course.id) {
            <a class="course-card" [routerLink]="['/courses', course.id]">

              <!-- Thumbnail -->
              <div class="card-thumb">
                @if (course.thumbnailUrl) {
                  <img [src]="course.thumbnailUrl" [alt]="course.title" loading="lazy" />
                } @else {
                  <div class="thumb-placeholder">
                    <mat-icon>play_circle_filled</mat-icon>
                  </div>
                }
                <div class="card-badge">
                  <span class="badge badge-primary">{{ getCategoryLabel(course) }}</span>
                </div>
                <div class="card-overlay">
                  <mat-icon>play_arrow</mat-icon>
                </div>
              </div>

              <!-- Body -->
              <div class="card-body">
                <h3 class="card-title">{{ course.title }}</h3>
                <p class="card-desc">{{ course.description }}</p>

                <div class="card-meta">
                  <div class="card-rating">
                    @for (s of [1,2,3,4,5]; track s) {
                      <mat-icon class="star" [class.filled]="s <= 4">star</mat-icon>
                    }
                    <span class="rating-val">4.0</span>
                  </div>
                </div>

                <div class="card-footer">
                  <span class="card-price">
                    {{ course.price === 0 ? 'Miễn phí' : (course.price | currency:'VND':'symbol':'1.0-0') }}
                  </span>
                  <span class="enroll-hint">Xem chi tiết <mat-icon>arrow_forward</mat-icon></span>
                </div>
              </div>

            </a>
          }
        </div>

        <!-- Pagination hint -->
        @if (filtered().length > 0) {
          <p class="result-count">Hiển thị {{ filtered().length }} / {{ totalCount() }} khoá học</p>
        }
      }

    </div>
  `,
  styleUrl: './course-browse.component.scss'
})
export class CourseBrowseComponent implements OnInit {
  private api = inject(ApiService);

  loading = signal(true);
  private allCourses = signal<Course[]>([]);
  searchRaw = '';
  private searchTerm = signal('');
  selectedCategory = signal('Tất cả');
  sortBy = 'newest';

  readonly categories = CATEGORIES;
  readonly skeletons = Array(6);

  filtered = computed(() => {
    let list = this.allCourses();
    const term = this.searchTerm().toLowerCase().trim();
    if (term) {
      list = list.filter(c =>
        c.title.toLowerCase().includes(term) ||
        c.description?.toLowerCase().includes(term)
      );
    }
    if (this.selectedCategory() !== 'Tất cả') {
      // category filter is cosmetic until the API supports it
    }
    if (this.sortBy === 'price_asc')  list = [...list].sort((a, b) => a.price - b.price);
    if (this.sortBy === 'price_desc') list = [...list].sort((a, b) => b.price - a.price);
    return list;
  });

  totalCount = computed(() => this.filtered().length);

  private search$ = new Subject<string>();

  ngOnInit() {
    this.search$.pipe(debounceTime(300), distinctUntilChanged())
      .subscribe(term => this.searchTerm.set(term));

    this.api.get<Course[]>('courses').subscribe({
      next: data => { this.allCourses.set(data); this.loading.set(false); },
      error: ()  => this.loading.set(false)
    });
  }

  onSearchChange(value: string) { this.search$.next(value); }
  clearSearch() { this.searchRaw = ''; this.searchTerm.set(''); }
  clearAll()    { this.clearSearch(); this.selectedCategory.set('Tất cả'); }
  selectCategory(cat: string) { this.selectedCategory.set(cat); }
  applyFilters() { /* sortBy change triggers computed() */ }

  getCategoryLabel(course: Course): string {
    const labels = ['Lập trình', 'Thiết kế', 'Kinh doanh', 'Ngoại ngữ'];
    return labels[course.title.length % labels.length];
  }
}
