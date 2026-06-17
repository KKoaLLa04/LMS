import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { UserDetail, UserListItem, PaginatedResult } from '../models/models';

@Injectable({ providedIn: 'root' })
export class UserService {
  constructor(private api: ApiService) {}

  getAll(params: { search?: string; role?: string; page?: number; pageSize?: number } = {}) {
    const query = new URLSearchParams();
    if (params.search) query.set('search', params.search);
    if (params.role) query.set('role', params.role);
    if (params.page) query.set('page', params.page.toString());
    if (params.pageSize) query.set('pageSize', params.pageSize.toString());
    return this.api.get<PaginatedResult<UserListItem>>(`users?${query}`);
  }

  getById(id: string) {
    return this.api.get<UserDetail>(`users/${id}`);
  }

  updateRole(id: string, role: string) {
    return this.api.put<UserListItem>(`users/${id}/role`, { role });
  }

  toggleActive(id: string) {
    return this.api.put<UserListItem>(`users/${id}/toggle-active`, {});
  }

  getMyProfile() {
    return this.api.get<UserDetail>('profile');
  }

  updateMyProfile(data: { fullName: string; bio?: string; phoneNumber?: string; dateOfBirth?: string; avatarUrl?: string }) {
    return this.api.put<UserDetail>('profile', data);
  }

  changePassword(currentPassword: string, newPassword: string) {
    return this.api.post<{ message: string }>('profile/change-password', { currentPassword, newPassword });
  }

  sendEmailVerification() {
    return this.api.post<{ message: string }>('profile/send-verification', {});
  }

  verifyEmail(otpCode: string) {
    return this.api.post<{ message: string }>('profile/verify-email', { otpCode });
  }
}
