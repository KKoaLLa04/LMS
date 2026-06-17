export interface User {
  id: string;
  fullName: string;
  email: string;
  role: 'Student' | 'Instructor' | 'Admin' | 'Manager';
  avatarUrl: string;
  isEmailVerified: boolean;
}

export interface UserDetail extends User {
  bio?: string;
  phoneNumber?: string;
  dateOfBirth?: string;
  isActive: boolean;
  createdAt: string;
}

export interface UserListItem {
  id: string;
  fullName: string;
  email: string;
  role: string;
  avatarUrl: string;
  isActive: boolean;
  isEmailVerified: boolean;
  createdAt: string;
}

export interface Course {
  id: string;
  title: string;
  description: string;
  thumbnailUrl: string;
  price: number;
  isPublished: boolean;
  instructorId: string;
}

export interface Lesson {
  id: string;
  title: string;
  type: 'Video' | 'Article' | 'Quiz';
  durationSeconds: number;
  order: number;
}

export interface Enrollment {
  id: string;
  userId: string;
  courseId: string;
  status: 'Active' | 'Completed' | 'Cancelled';
  enrolledAt: string;
}

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
  user: User;
}

export interface PaginatedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface Organization {
  id: string;
  name: string;
  description?: string;
  logoUrl?: string;
  isActive: boolean;
  createdAt: string;
  departmentCount: number;
}

export interface Department {
  id: string;
  organizationId: string;
  organizationName: string;
  name: string;
  description?: string;
  createdAt: string;
  classroomCount: number;
}

export interface Classroom {
  id: string;
  departmentId?: string;
  departmentName?: string;
  name: string;
  description?: string;
  code?: string;
  isActive: boolean;
  createdAt: string;
  memberCount: number;
}

export interface ClassMember {
  id: string;
  classroomId: string;
  userId: string;
  userFullName: string;
  userEmail: string;
  userAvatarUrl: string;
  role: 'Member' | 'Leader';
  joinedAt: string;
}
