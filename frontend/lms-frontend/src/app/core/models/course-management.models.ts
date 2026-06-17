// =============================================================================
// Course Management — TypeScript interfaces (mirror backend DTOs 1-to-1)
// =============================================================================

export type CourseStatus = 'Draft' | 'Published';
export type CourseLevel  = 'Beginner' | 'Intermediate' | 'Advanced';
export type LessonType   = 'Video' | 'Quiz' | 'Document';
export type ResourceType = 'Video' | 'PDF' | 'Slides' | 'SCORM' | 'xAPI' | 'Image' | 'Article' | 'Other';

// ─── Course tree (read) ───────────────────────────────────────────────────────

export interface CourseStructure {
  id: string;
  title: string;
  description: string;
  thumbnailUrl: string;
  price: number;
  status: CourseStatus;
  level: CourseLevel;
  totalSections: number;
  totalLessons: number;
  sections: SectionStructure[];
}

export interface SectionStructure {
  id: string;
  title: string;
  orderIndex: number;
  lessonCount: number;
  lessons: LessonStructure[];
}

export interface LessonStructure {
  id: string;
  title: string;
  description: string;
  type: LessonType;
  contentType: ResourceType;
  contentUrl: string;
  contentSizeBytes: number;
  durationSeconds: number;
  orderIndex: number;
  isFree: boolean;
  isLocked: boolean;           // computed server-side from prerequisite progress
  prerequisites: Prerequisite[];
  sharedResources: SharedResourceSummary[];
}

export interface Prerequisite {
  prerequisiteId: string;
  prerequisiteLessonId: string;
  prerequisiteLessonTitle: string;
  isCompleted: boolean;
}

export interface SharedResourceSummary {
  id: string;
  name: string;
  fileType: ResourceType;
  fileUrl: string;
}

// ─── Section requests ─────────────────────────────────────────────────────────

export interface CreateSectionRequest {
  courseId: string;
  title: string;
}

export interface UpdateSectionRequest {
  title: string;
}

// ─── Lesson requests ──────────────────────────────────────────────────────────

export interface CreateLessonRequest {
  sectionId: string;
  title: string;
  description: string;
  type: LessonType;
  contentType: ResourceType;
  contentUrl: string;
  contentSizeBytes: number;
  durationSeconds: number;
  isFree: boolean;
}

export interface UpdateLessonRequest {
  title: string;
  description: string;
  type: LessonType;
  contentType: ResourceType;
  contentUrl: string;
  contentSizeBytes: number;
  durationSeconds: number;
  isFree: boolean;
}

// ─── Reorder requests ─────────────────────────────────────────────────────────

export interface ReorderSectionsRequest {
  courseId: string;
  orderedSectionIds: string[];
}

export interface ReorderLessonsRequest {
  sectionId: string;
  orderedLessonIds: string[];
}

// ─── Prerequisites ────────────────────────────────────────────────────────────

export interface SetPrerequisitesRequest {
  prerequisiteLessonIds: string[];
}

export interface LessonUnlocked {
  lessonId: string;
  isUnlocked: boolean;
  unmetPrerequisites: UnmetPrerequisite[];
}

export interface UnmetPrerequisite {
  lessonId: string;
  lessonTitle: string;
}

// ─── Versioning ───────────────────────────────────────────────────────────────

export interface CreateVersionRequest {
  changeNotes: string;
}

export interface CourseVersion {
  id: string;
  courseId: string;
  versionNumber: number;
  changeNotes: string;
  createdByName: string;
  createdAt: string;
}

export interface CourseVersionDetail extends CourseVersion {
  snapshot: CourseStructure;
}

// ─── Shared Resources ─────────────────────────────────────────────────────────

export interface SharedResource {
  id: string;
  name: string;
  description: string;
  fileUrl: string;
  fileType: ResourceType;
  fileSizeBytes: number;
  mimeType: string;
  tags: string;
  uploadedByName: string;
  createdAt: string;
}

export interface CreateSharedResourceRequest {
  name: string;
  description: string;
  fileUrl: string;
  fileType: ResourceType;
  fileSizeBytes: number;
  mimeType: string;
  tags: string;
}

export interface UpdateSharedResourceRequest {
  name: string;
  description: string;
  tags: string;
}

export interface LinkSharedResourcesRequest {
  sharedResourceIds: string[];
}
