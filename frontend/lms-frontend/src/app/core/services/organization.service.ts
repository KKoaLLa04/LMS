import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Organization, Department, Classroom, ClassMember, PaginatedResult } from '../models/models';

@Injectable({ providedIn: 'root' })
export class OrganizationService {
  constructor(private api: ApiService) {}

  // Organizations
  getAll(params: { search?: string; page?: number; pageSize?: number } = {}) {
    const query = new URLSearchParams();
    if (params.search) query.set('search', params.search);
    if (params.page) query.set('page', params.page.toString());
    if (params.pageSize) query.set('pageSize', params.pageSize.toString());
    return this.api.get<PaginatedResult<Organization>>(`organizations?${query}`);
  }

  getById(id: string) {
    return this.api.get<Organization>(`organizations/${id}`);
  }

  create(data: { name: string; description?: string; logoUrl?: string }) {
    return this.api.post<Organization>('organizations', data);
  }

  update(id: string, data: { name: string; description?: string; logoUrl?: string; isActive: boolean }) {
    return this.api.put<Organization>(`organizations/${id}`, data);
  }

  delete(id: string) {
    return this.api.delete<boolean>(`organizations/${id}`);
  }

  // Departments
  getDepartments(orgId: string) {
    return this.api.get<Department[]>(`organizations/${orgId}/departments`);
  }

  createDepartment(orgId: string, data: { name: string; description?: string }) {
    return this.api.post<Department>(`organizations/${orgId}/departments`, data);
  }

  updateDepartment(id: string, data: { name: string; description?: string }) {
    return this.api.put<Department>(`organizations/departments/${id}`, data);
  }

  deleteDepartment(id: string) {
    return this.api.delete<boolean>(`organizations/departments/${id}`);
  }

  // Classrooms
  getClassrooms(params: { departmentId?: string; search?: string; page?: number; pageSize?: number } = {}) {
    const query = new URLSearchParams();
    if (params.departmentId) query.set('departmentId', params.departmentId);
    if (params.search) query.set('search', params.search);
    if (params.page) query.set('page', params.page.toString());
    if (params.pageSize) query.set('pageSize', params.pageSize.toString());
    return this.api.get<PaginatedResult<Classroom>>(`classrooms?${query}`);
  }

  getClassroomById(id: string) {
    return this.api.get<Classroom>(`classrooms/${id}`);
  }

  createClassroom(data: { departmentId?: string; name: string; description?: string; code?: string }) {
    return this.api.post<Classroom>('classrooms', data);
  }

  updateClassroom(id: string, data: { name: string; description?: string; code?: string; isActive: boolean }) {
    return this.api.put<Classroom>(`classrooms/${id}`, data);
  }

  deleteClassroom(id: string) {
    return this.api.delete<boolean>(`classrooms/${id}`);
  }

  getClassMembers(classroomId: string) {
    return this.api.get<ClassMember[]>(`classrooms/${classroomId}/members`);
  }

  addClassMember(classroomId: string, userId: string, role: string = 'Member') {
    return this.api.post<ClassMember>(`classrooms/${classroomId}/members`, { userId, role });
  }

  removeClassMember(classroomId: string, userId: string) {
    return this.api.delete<boolean>(`classrooms/${classroomId}/members/${userId}`);
  }

  getMyClassrooms() {
    return this.api.get<Classroom[]>('profile/my-classrooms');
  }
}
