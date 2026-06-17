import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  CourseStructure,
  SectionStructure,
  LessonStructure,
  CreateSectionRequest,
  UpdateSectionRequest,
  CreateLessonRequest,
  UpdateLessonRequest,
  ReorderSectionsRequest,
  ReorderLessonsRequest,
  SetPrerequisitesRequest,
  LessonUnlocked,
  CreateVersionRequest,
  CourseVersion,
  CourseVersionDetail,
  SharedResource,
  CreateSharedResourceRequest,
  UpdateSharedResourceRequest,
  LinkSharedResourcesRequest,
} from '../models/course-management.models';

@Injectable({ providedIn: 'root' })
export class CourseManagementService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/course-management`;

  // ─── Course Structure ──────────────────────────────────────────────────────

  getCourseStructure(courseId: string): Observable<CourseStructure> {
    return this.http.get<CourseStructure>(`${this.base}/courses/${courseId}/structure`);
  }

  // ─── Sections ─────────────────────────────────────────────────────────────

  createSection(courseId: string, req: CreateSectionRequest): Observable<SectionStructure> {
    return this.http.post<SectionStructure>(`${this.base}/courses/${courseId}/sections`, req);
  }

  updateSection(sectionId: string, req: UpdateSectionRequest): Observable<SectionStructure> {
    return this.http.put<SectionStructure>(`${this.base}/sections/${sectionId}`, req);
  }

  deleteSection(sectionId: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/sections/${sectionId}`);
  }

  reorderSections(courseId: string, req: ReorderSectionsRequest): Observable<void> {
    return this.http.put<void>(`${this.base}/courses/${courseId}/sections/reorder`, req);
  }

  // ─── Lessons ──────────────────────────────────────────────────────────────

  createLesson(sectionId: string, req: CreateLessonRequest): Observable<LessonStructure> {
    return this.http.post<LessonStructure>(`${this.base}/sections/${sectionId}/lessons`, req);
  }

  updateLesson(lessonId: string, req: UpdateLessonRequest): Observable<LessonStructure> {
    return this.http.put<LessonStructure>(`${this.base}/lessons/${lessonId}`, req);
  }

  deleteLesson(lessonId: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/lessons/${lessonId}`);
  }

  reorderLessons(sectionId: string, req: ReorderLessonsRequest): Observable<void> {
    return this.http.put<void>(`${this.base}/sections/${sectionId}/lessons/reorder`, req);
  }

  // ─── Prerequisites ─────────────────────────────────────────────────────────

  setPrerequisites(lessonId: string, req: SetPrerequisitesRequest): Observable<void> {
    return this.http.put<void>(`${this.base}/lessons/${lessonId}/prerequisites`, req);
  }

  checkUnlockStatus(lessonId: string): Observable<LessonUnlocked> {
    return this.http.get<LessonUnlocked>(`${this.base}/lessons/${lessonId}/unlock-status`);
  }

  // ─── Versioning ────────────────────────────────────────────────────────────

  getCourseVersions(courseId: string): Observable<CourseVersion[]> {
    return this.http.get<CourseVersion[]>(`${this.base}/courses/${courseId}/versions`);
  }

  getCourseVersionDetail(versionId: string): Observable<CourseVersionDetail> {
    return this.http.get<CourseVersionDetail>(`${this.base}/versions/${versionId}`);
  }

  createVersion(courseId: string, req: CreateVersionRequest): Observable<CourseVersion> {
    return this.http.post<CourseVersion>(`${this.base}/courses/${courseId}/versions`, req);
  }

  rollbackVersion(versionId: string): Observable<CourseVersion> {
    return this.http.post<CourseVersion>(`${this.base}/versions/${versionId}/rollback`, {});
  }

  // ─── Shared Resources ──────────────────────────────────────────────────────

  getSharedResources(
    search?: string,
    fileType?: string,
    page = 1,
    pageSize = 20
  ): Observable<SharedResource[]> {
    let params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize);
    if (search)   params = params.set('search', search);
    if (fileType) params = params.set('fileType', fileType);

    return this.http.get<SharedResource[]>(`${this.base}/shared-resources`, { params });
  }

  createSharedResource(req: CreateSharedResourceRequest): Observable<SharedResource> {
    return this.http.post<SharedResource>(`${this.base}/shared-resources`, req);
  }

  updateSharedResource(resourceId: string, req: UpdateSharedResourceRequest): Observable<SharedResource> {
    return this.http.put<SharedResource>(`${this.base}/shared-resources/${resourceId}`, req);
  }

  deleteSharedResource(resourceId: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/shared-resources/${resourceId}`);
  }

  linkSharedResourcesToLesson(lessonId: string, req: LinkSharedResourcesRequest): Observable<void> {
    return this.http.put<void>(`${this.base}/lessons/${lessonId}/shared-resources`, req);
  }
}
