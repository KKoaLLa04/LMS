import {
  Component, OnInit, inject, signal, computed,
  ChangeDetectionStrategy
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { CdkDragDrop, DragDropModule, moveItemInArray } from '@angular/cdk/drag-drop';

import { CourseManagementService } from '../../../core/services/course-management.service';
import {
  CourseStructure, SectionStructure, LessonStructure,
  ResourceType, LessonType, CourseVersion
} from '../../../core/models/course-management.models';

type PanelMode = 'none' | 'addSection' | 'editSection' | 'addLesson' | 'editLesson' | 'prerequisites' | 'versions';

@Component({
  selector: 'app-course-builder',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, ReactiveFormsModule, DragDropModule],
  templateUrl: './course-builder.component.html',
  styleUrl: './course-builder.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CourseBuilderComponent implements OnInit {
  private readonly route   = inject(ActivatedRoute);
  private readonly svc     = inject(CourseManagementService);
  private readonly fb      = inject(FormBuilder);

  // ─── State signals ─────────────────────────────────────────────────────────
  course        = signal<CourseStructure | null>(null);
  loading       = signal(true);
  saving        = signal(false);
  error         = signal<string | null>(null);

  panelMode     = signal<PanelMode>('none');
  activeSectionId = signal<string | null>(null);
  activeLessonId  = signal<string | null>(null);

  versions      = signal<CourseVersion[]>([]);
  versionsLoading = signal(false);

  expandedSections = signal<Set<string>>(new Set());

  // ─── Computed helpers ──────────────────────────────────────────────────────
  activeSection = computed(() =>
    this.course()?.sections.find(s => s.id === this.activeSectionId()) ?? null
  );

  activeLesson = computed(() =>
    this.activeSection()?.lessons.find(l => l.id === this.activeLessonId()) ?? null
  );

  // All lessons flat (for prerequisite picker — excluding the active lesson)
  allLessons = computed<LessonStructure[]>(() =>
    (this.course()?.sections ?? []).flatMap(s => s.lessons)
  );

  availablePrerequisites = computed(() =>
    this.allLessons().filter(l => l.id !== this.activeLessonId())
  );

  // ─── Forms ─────────────────────────────────────────────────────────────────
  sectionForm: FormGroup = this.fb.group({
    title: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(512)]]
  });

  lessonForm: FormGroup = this.fb.group({
    title:            ['', [Validators.required, Validators.minLength(2), Validators.maxLength(512)]],
    description:      ['', Validators.maxLength(2000)],
    type:             ['Video' as LessonType, Validators.required],
    contentType:      ['Video' as ResourceType, Validators.required],
    contentUrl:       ['', Validators.maxLength(1024)],
    contentSizeBytes: [0, Validators.min(0)],
    durationSeconds:  [0, Validators.min(0)],
    isFree:           [false]
  });

  versionForm: FormGroup = this.fb.group({
    changeNotes: ['', Validators.maxLength(2000)]
  });

  // Selected prerequisite IDs (driven by checkboxes)
  selectedPrerequisiteIds = signal<Set<string>>(new Set());

  readonly lessonTypes:   LessonType[]   = ['Video', 'Quiz', 'Document'];
  readonly resourceTypes: ResourceType[] = ['Video', 'PDF', 'Slides', 'SCORM', 'xAPI', 'Article', 'Image', 'Other'];

  // ─── Lifecycle ─────────────────────────────────────────────────────────────

  ngOnInit(): void {
    const courseId = this.route.snapshot.paramMap.get('courseId')!;
    this.loadCourse(courseId);
  }

  private loadCourse(courseId: string): void {
    this.loading.set(true);
    this.error.set(null);
    this.svc.getCourseStructure(courseId).subscribe({
      next: data => { this.course.set(data); this.loading.set(false); },
      error: err  => { this.error.set(err.message); this.loading.set(false); }
    });
  }

  // ─── Section accordion ─────────────────────────────────────────────────────

  toggleSection(sectionId: string): void {
    const set = new Set(this.expandedSections());
    set.has(sectionId) ? set.delete(sectionId) : set.add(sectionId);
    this.expandedSections.set(set);
  }

  isSectionExpanded(sectionId: string): boolean {
    return this.expandedSections().has(sectionId);
  }

  // ─── Panel management ──────────────────────────────────────────────────────

  openAddSection(): void {
    this.sectionForm.reset({ title: '' });
    this.activeSectionId.set(null);
    this.panelMode.set('addSection');
  }

  openEditSection(section: SectionStructure, event: Event): void {
    event.stopPropagation();
    this.activeSectionId.set(section.id);
    this.sectionForm.setValue({ title: section.title });
    this.panelMode.set('editSection');
  }

  openAddLesson(section: SectionStructure, event: Event): void {
    event.stopPropagation();
    this.activeSectionId.set(section.id);
    this.activeLessonId.set(null);
    this.lessonForm.reset({
      title: '', description: '', type: 'Video',
      contentType: 'Video', contentUrl: '',
      contentSizeBytes: 0, durationSeconds: 0, isFree: false
    });
    this.panelMode.set('addLesson');
  }

  openEditLesson(lesson: LessonStructure, event: Event): void {
    event.stopPropagation();
    this.activeLessonId.set(lesson.id);
    this.lessonForm.setValue({
      title:            lesson.title,
      description:      lesson.description,
      type:             lesson.type,
      contentType:      lesson.contentType,
      contentUrl:       lesson.contentUrl,
      contentSizeBytes: lesson.contentSizeBytes,
      durationSeconds:  lesson.durationSeconds,
      isFree:           lesson.isFree
    });
    this.panelMode.set('editLesson');
  }

  openPrerequisites(lesson: LessonStructure, event: Event): void {
    event.stopPropagation();
    this.activeLessonId.set(lesson.id);
    const existingIds = new Set(lesson.prerequisites.map(p => p.prerequisiteLessonId));
    this.selectedPrerequisiteIds.set(existingIds);
    this.panelMode.set('prerequisites');
  }

  closePanel(): void {
    this.panelMode.set('none');
    this.activeSectionId.set(null);
    this.activeLessonId.set(null);
  }

  // ─── Section CRUD ──────────────────────────────────────────────────────────

  saveSection(): void {
    if (this.sectionForm.invalid) return;
    const mode     = this.panelMode();
    const courseId = this.course()!.id;
    this.saving.set(true);

    if (mode === 'addSection') {
      this.svc.createSection(courseId, { courseId, title: this.sectionForm.value.title })
        .subscribe({ next: () => { this.reload(); this.closePanel(); }, error: this.handleError });
    } else {
      this.svc.updateSection(this.activeSectionId()!, { title: this.sectionForm.value.title })
        .subscribe({ next: () => { this.reload(); this.closePanel(); }, error: this.handleError });
    }
  }

  deleteSection(sectionId: string, event: Event): void {
    event.stopPropagation();
    if (!confirm('Delete this module and ALL its lessons? This cannot be undone.')) return;
    this.svc.deleteSection(sectionId)
      .subscribe({ next: () => this.reload(), error: this.handleError });
  }

  // ─── Lesson CRUD ───────────────────────────────────────────────────────────

  saveLesson(): void {
    if (this.lessonForm.invalid) return;
    const v = this.lessonForm.value;
    this.saving.set(true);

    if (this.panelMode() === 'addLesson') {
      this.svc.createLesson(this.activeSectionId()!, {
        sectionId: this.activeSectionId()!,
        ...v
      }).subscribe({ next: () => { this.reload(); this.closePanel(); }, error: this.handleError });
    } else {
      this.svc.updateLesson(this.activeLessonId()!, v)
        .subscribe({ next: () => { this.reload(); this.closePanel(); }, error: this.handleError });
    }
  }

  deleteLesson(sectionId: string, lessonId: string, event: Event): void {
    event.stopPropagation();
    if (!confirm('Delete this lesson?')) return;
    this.activeSectionId.set(sectionId);
    this.svc.deleteLesson(lessonId)
      .subscribe({ next: () => this.reload(), error: this.handleError });
  }

  // ─── Prerequisites ─────────────────────────────────────────────────────────

  togglePrerequisite(lessonId: string): void {
    const set = new Set(this.selectedPrerequisiteIds());
    set.has(lessonId) ? set.delete(lessonId) : set.add(lessonId);
    this.selectedPrerequisiteIds.set(set);
  }

  savePrerequisites(): void {
    this.saving.set(true);
    this.svc.setPrerequisites(this.activeLessonId()!, {
      prerequisiteLessonIds: [...this.selectedPrerequisiteIds()]
    }).subscribe({ next: () => { this.reload(); this.closePanel(); }, error: this.handleError });
  }

  // ─── Reorder via CDK drag-and-drop ────────────────────────────────────────

  dropSection(event: CdkDragDrop<SectionStructure[]>): void {
    const sections = [...(this.course()?.sections ?? [])];
    moveItemInArray(sections, event.previousIndex, event.currentIndex);

    // Optimistic UI update
    this.course.update(c => c ? { ...c, sections } : c);

    this.svc.reorderSections(this.course()!.id, {
      courseId: this.course()!.id,
      orderedSectionIds: sections.map(s => s.id)
    }).subscribe({ error: this.handleError });
  }

  dropLesson(event: CdkDragDrop<LessonStructure[]>, section: SectionStructure): void {
    const lessons = [...section.lessons];
    moveItemInArray(lessons, event.previousIndex, event.currentIndex);

    // Optimistic UI update
    this.course.update(c => {
      if (!c) return c;
      return {
        ...c,
        sections: c.sections.map(s =>
          s.id === section.id ? { ...s, lessons } : s
        )
      };
    });

    this.svc.reorderLessons(section.id, {
      sectionId: section.id,
      orderedLessonIds: lessons.map(l => l.id)
    }).subscribe({ error: this.handleError });
  }

  // ─── Move buttons (fallback without drag-drop) ─────────────────────────────

  moveSectionUp(index: number): void {
    if (index === 0) return;
    this.swapSections(index, index - 1);
  }

  moveSectionDown(index: number): void {
    const sections = this.course()?.sections ?? [];
    if (index >= sections.length - 1) return;
    this.swapSections(index, index + 1);
  }

  private swapSections(a: number, b: number): void {
    const sections = [...(this.course()?.sections ?? [])];
    [sections[a], sections[b]] = [sections[b], sections[a]];
    this.course.update(c => c ? { ...c, sections } : c);
    this.svc.reorderSections(this.course()!.id, {
      courseId: this.course()!.id,
      orderedSectionIds: sections.map(s => s.id)
    }).subscribe({ error: this.handleError });
  }

  moveLessonUp(section: SectionStructure, index: number): void {
    if (index === 0) return;
    this.swapLessons(section, index, index - 1);
  }

  moveLessonDown(section: SectionStructure, index: number): void {
    if (index >= section.lessons.length - 1) return;
    this.swapLessons(section, index, index + 1);
  }

  private swapLessons(section: SectionStructure, a: number, b: number): void {
    const lessons = [...section.lessons];
    [lessons[a], lessons[b]] = [lessons[b], lessons[a]];
    this.course.update(c => {
      if (!c) return c;
      return { ...c, sections: c.sections.map(s => s.id === section.id ? { ...s, lessons } : s) };
    });
    this.svc.reorderLessons(section.id, {
      sectionId: section.id,
      orderedLessonIds: lessons.map(l => l.id)
    }).subscribe({ error: this.handleError });
  }

  // ─── Versioning ────────────────────────────────────────────────────────────

  openVersions(): void {
    this.versionsLoading.set(true);
    this.panelMode.set('versions');
    this.svc.getCourseVersions(this.course()!.id).subscribe({
      next: v => { this.versions.set(v); this.versionsLoading.set(false); },
      error: this.handleError
    });
  }

  saveVersion(): void {
    this.saving.set(true);
    this.svc.createVersion(this.course()!.id, this.versionForm.value)
      .subscribe({
        next: v => {
          this.versions.update(list => [v, ...list]);
          this.versionForm.reset({ changeNotes: '' });
          this.saving.set(false);
        },
        error: this.handleError
      });
  }

  rollback(versionId: string): void {
    if (!confirm('Roll back the course to this version? The current state will be saved first.')) return;
    this.saving.set(true);
    this.svc.rollbackVersion(versionId)
      .subscribe({ next: () => { this.reload(); this.closePanel(); }, error: this.handleError });
  }

  // ─── Utilities ─────────────────────────────────────────────────────────────

  formatFileSize(bytes: number): string {
    if (!bytes) return '—';
    const mb = bytes / (1024 * 1024);
    return mb >= 1 ? `${mb.toFixed(1)} MB` : `${(bytes / 1024).toFixed(0)} KB`;
  }

  formatDuration(seconds: number): string {
    if (!seconds) return '—';
    const m = Math.floor(seconds / 60);
    const s = seconds % 60;
    return m > 0 ? `${m}m ${s}s` : `${s}s`;
  }

  contentTypeIcon(type: ResourceType): string {
    const map: Record<ResourceType, string> = {
      Video: '▶', PDF: '📄', Slides: '📊', SCORM: '📦',
      xAPI: '🔗', Image: '🖼', Article: '📝', Other: '📎'
    };
    return map[type] ?? '📎';
  }

  private reload(): void {
    this.saving.set(false);
    this.loadCourse(this.course()!.id);
  }

  private handleError = (err: { message?: string }) => {
    this.error.set(err.message ?? 'An unexpected error occurred.');
    this.saving.set(false);
  };

  getSectionTitle(lessonId: string): string {
    return this.course()?.sections.find(s => s.lessons.some(l => l.id === lessonId))?.title ?? '';
  }

  trackBySection = (_: number, s: SectionStructure) => s.id;
  trackByLesson  = (_: number, l: LessonStructure)  => l.id;
  trackByVersion = (_: number, v: CourseVersion)     => v.id;
}
