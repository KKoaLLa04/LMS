import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatChipsModule } from '@angular/material/chips';
import { MatTabsModule } from '@angular/material/tabs';
import { OrganizationService } from '../../../core/services/organization.service';
import { Organization, Department, Classroom } from '../../../core/models/models';

@Component({
  selector: 'app-admin-organizations',
  standalone: true,
  imports: [
    CommonModule, FormsModule, ReactiveFormsModule, MatCardModule, MatButtonModule,
    MatIconModule, MatFormFieldModule, MatInputModule,
    MatExpansionModule, MatChipsModule, MatTabsModule
  ],
  template: `
    @if (toast) {
      <div [class]="'toast toast-' + toastType">
        <mat-icon>{{ toastType === 'success' ? 'check_circle' : 'error' }}</mat-icon>
        {{ toast }}
      </div>
    }
    <mat-tab-group>
      <!-- Tab: Organizations -->
      <mat-tab label="Tổ chức">
        <div class="tab-content">
          <div class="section-header">
            <h3>Danh sách tổ chức</h3>
            <button mat-raised-button color="primary" (click)="showCreateOrg = !showCreateOrg">
              <mat-icon>add</mat-icon> Thêm tổ chức
            </button>
          </div>

          @if (showCreateOrg) {
            <mat-card class="create-form">
              <mat-card-content>
                <form [formGroup]="orgForm" (ngSubmit)="createOrg()">
                  <mat-form-field appearance="outline" class="full-width">
                    <mat-label>Tên tổ chức</mat-label>
                    <input matInput formControlName="name">
                  </mat-form-field>
                  <mat-form-field appearance="outline" class="full-width">
                    <mat-label>Mô tả</mat-label>
                    <textarea matInput formControlName="description" rows="2"></textarea>
                  </mat-form-field>
                  <div class="form-actions">
                    <button mat-button type="button" (click)="showCreateOrg = false">Huỷ</button>
                    <button mat-raised-button color="primary" type="submit" [disabled]="orgForm.invalid">Tạo</button>
                  </div>
                </form>
              </mat-card-content>
            </mat-card>
          }

          <mat-accordion>
            @for (org of organizations(); track org.id) {
              <mat-expansion-panel (opened)="loadDepartments(org.id)">
                <mat-expansion-panel-header>
                  <mat-panel-title>
                    <mat-icon class="org-icon">business</mat-icon>
                    {{ org.name }}
                  </mat-panel-title>
                  <mat-panel-description>
                    {{ org.departmentCount }} phòng ban
                    <span [class]="org.isActive ? 'status-active' : 'status-inactive'">
                      {{ org.isActive ? '● Hoạt động' : '● Không hoạt động' }}
                    </span>
                  </mat-panel-description>
                </mat-expansion-panel-header>

                <div class="org-detail">
                  @if (org.description) { <p class="org-desc">{{ org.description }}</p> }

                  <div class="dept-header">
                    <h4>Phòng ban</h4>
                    <button mat-stroked-button (click)="showAddDept[org.id] = !showAddDept[org.id]">
                      <mat-icon>add</mat-icon> Thêm phòng ban
                    </button>
                  </div>

                  @if (showAddDept[org.id]) {
                    <div class="inline-form">
                      <mat-form-field appearance="outline" class="inline-input">
                        <mat-label>Tên phòng ban</mat-label>
                        <input matInput [(ngModel)]="newDeptName[org.id]">
                      </mat-form-field>
                      <button mat-raised-button color="primary"
                              (click)="createDept(org.id)"
                              [disabled]="!newDeptName[org.id]">Thêm</button>
                    </div>
                  }

                  <div class="dept-list">
                    @for (dept of departments()[org.id]; track dept.id) {
                      <div class="dept-item">
                        <mat-icon>people</mat-icon>
                        <span class="dept-name">{{ dept.name }}</span>
                        <span class="dept-count">{{ dept.classroomCount }} lớp</span>
                        <button mat-icon-button color="warn" (click)="deleteDept(dept.id, org.id)" matTooltip="Xoá">
                          <mat-icon>delete</mat-icon>
                        </button>
                      </div>
                    }
                    @if (!departments()[org.id]?.length) {
                      <p class="empty-text">Chưa có phòng ban</p>
                    }
                  </div>
                </div>
              </mat-expansion-panel>
            }
          </mat-accordion>

          @if (!organizations().length) {
            <div class="empty-state">
              <mat-icon>business</mat-icon>
              <p>Chưa có tổ chức nào</p>
            </div>
          }
        </div>
      </mat-tab>

      <!-- Tab: Classrooms -->
      <mat-tab label="Lớp học">
        <div class="tab-content">
          <div class="section-header">
            <h3>Danh sách lớp học</h3>
            <button mat-raised-button color="primary" (click)="showCreateClass = !showCreateClass">
              <mat-icon>add</mat-icon> Thêm lớp học
            </button>
          </div>

          @if (showCreateClass) {
            <mat-card class="create-form">
              <mat-card-content>
                <form [formGroup]="classForm" (ngSubmit)="createClassroom()">
                  <div class="form-row">
                    <mat-form-field appearance="outline" class="flex1">
                      <mat-label>Tên lớp học</mat-label>
                      <input matInput formControlName="name">
                    </mat-form-field>
                    <mat-form-field appearance="outline" class="small">
                      <mat-label>Mã lớp</mat-label>
                      <input matInput formControlName="code">
                    </mat-form-field>
                  </div>
                  <mat-form-field appearance="outline" class="full-width">
                    <mat-label>Mô tả</mat-label>
                    <textarea matInput formControlName="description" rows="2"></textarea>
                  </mat-form-field>
                  <div class="form-actions">
                    <button mat-button type="button" (click)="showCreateClass = false">Huỷ</button>
                    <button mat-raised-button color="primary" type="submit" [disabled]="classForm.invalid">Tạo</button>
                  </div>
                </form>
              </mat-card-content>
            </mat-card>
          }

          <div class="classroom-grid">
            @for (cls of classrooms(); track cls.id) {
              <mat-card class="classroom-card">
                <mat-card-header>
                  <mat-icon mat-card-avatar>class</mat-icon>
                  <mat-card-title>{{ cls.name }}</mat-card-title>
                  <mat-card-subtitle>{{ cls.code ?? 'Không có mã' }} • {{ cls.memberCount }} thành viên</mat-card-subtitle>
                </mat-card-header>
                @if (cls.description) {
                  <mat-card-content>
                    <p>{{ cls.description }}</p>
                  </mat-card-content>
                }
                <mat-card-actions>
                  <button mat-button color="warn" (click)="deleteClassroom(cls.id)">
                    <mat-icon>delete</mat-icon> Xoá
                  </button>
                </mat-card-actions>
              </mat-card>
            }
            @if (!classrooms().length) {
              <div class="empty-state">
                <mat-icon>class</mat-icon>
                <p>Chưa có lớp học nào</p>
              </div>
            }
          </div>
        </div>
      </mat-tab>
    </mat-tab-group>
  `,
  styles: [`
    .toast { display: flex; align-items: center; gap: 10px; padding: 12px 16px; border-radius: 10px; margin-bottom: 16px; font-size: 14px; font-weight: 500; }
    .toast mat-icon { font-size: 20px; width: 20px; height: 20px; }
    .toast-success { background: #dcfce7; color: #15803d; }
    .toast-error { background: #fee2e2; color: #dc2626; }
    .tab-content { padding: 24px 0; }
    .section-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
    .section-header h3 { margin: 0; font-size: 18px; font-weight: 600; }
    .create-form { margin-bottom: 20px; border: 2px dashed #e5e7eb; box-shadow: none !important; }
    .full-width { width: 100%; }
    .form-actions { display: flex; justify-content: flex-end; gap: 8px; }
    .org-icon { margin-right: 8px; color: #6366f1; }
    .status-active { color: #22c55e; font-size: 12px; margin-left: 8px; }
    .status-inactive { color: #ef4444; font-size: 12px; margin-left: 8px; }
    .org-detail { padding-top: 12px; }
    .org-desc { color: #6b7280; margin-bottom: 16px; }
    .dept-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 12px; }
    .dept-header h4 { margin: 0; font-size: 15px; font-weight: 600; }
    .inline-form { display: flex; gap: 12px; align-items: center; margin-bottom: 12px; }
    .inline-input { flex: 1; }
    .dept-list { display: flex; flex-direction: column; gap: 8px; }
    .dept-item { display: flex; align-items: center; gap: 10px; padding: 10px 14px; background: #f9fafb; border-radius: 8px; }
    .dept-item mat-icon { color: #6b7280; }
    .dept-name { flex: 1; font-weight: 500; }
    .dept-count { font-size: 12px; color: #9ca3af; }
    .empty-text { color: #9ca3af; font-size: 14px; }
    .empty-state { text-align: center; padding: 48px; color: #9ca3af; }
    .empty-state mat-icon { font-size: 48px; width: 48px; height: 48px; display: block; margin: 0 auto 12px; }
    .form-row { display: flex; gap: 16px; }
    .flex1 { flex: 1; }
    .small { width: 140px; }
    .classroom-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(280px, 1fr)); gap: 16px; margin-top: 12px; }
    .classroom-card { border-radius: 12px !important; }
  `]
})
export class AdminOrganizationsComponent implements OnInit {
  organizations = signal<Organization[]>([]);
  departments = signal<Record<string, Department[]>>({});
  classrooms = signal<Classroom[]>([]);

  showCreateOrg = false;
  showCreateClass = false;
  showAddDept: Record<string, boolean> = {};
  newDeptName: Record<string, string> = {};
  toast = '';
  toastType: 'success' | 'error' = 'success';

  private fb = inject(FormBuilder);
  private orgService = inject(OrganizationService);

  orgForm = this.fb.group({ name: ['', Validators.required], description: [''] });
  classForm = this.fb.group({ name: ['', Validators.required], description: [''], code: [''] });

  constructor() {}

  ngOnInit() {
    this.loadOrganizations();
    this.loadClassrooms();
  }

  loadOrganizations() {
    this.orgService.getAll({ pageSize: 100 }).subscribe(r => this.organizations.set(r.items as Organization[]));
  }

  loadClassrooms() {
    this.orgService.getClassrooms({ pageSize: 100 }).subscribe(r => this.classrooms.set(r.items as Classroom[]));
  }

  loadDepartments(orgId: string) {
    if (this.departments()[orgId]) return;
    this.orgService.getDepartments(orgId).subscribe(depts =>
      this.departments.update(d => ({ ...d, [orgId]: depts }))
    );
  }

  createOrg() {
    const v = this.orgForm.value;
    this.orgService.create({ name: v.name!, description: v.description ?? undefined }).subscribe({
      next: (org) => {
        this.organizations.update(orgs => [org, ...orgs]);
        this.orgForm.reset();
        this.showCreateOrg = false;
        this.showToast('Đã tạo tổ chức!');
      }
    });
  }

  createDept(orgId: string) {
    const name = this.newDeptName[orgId];
    if (!name) return;
    this.orgService.createDepartment(orgId, { name }).subscribe({
      next: (dept) => {
        this.departments.update(d => ({ ...d, [orgId]: [dept, ...(d[orgId] ?? [])] }));
        this.newDeptName[orgId] = '';
        this.showAddDept[orgId] = false;
        this.organizations.update(orgs => orgs.map(o => o.id === orgId ? { ...o, departmentCount: o.departmentCount + 1 } : o));
        this.showToast('Đã thêm phòng ban!');
      }
    });
  }

  deleteDept(deptId: string, orgId: string) {
    this.orgService.deleteDepartment(deptId).subscribe({
      next: () => {
        this.departments.update(d => ({ ...d, [orgId]: d[orgId]?.filter(x => x.id !== deptId) ?? [] }));
        this.showToast('Đã xoá phòng ban');
      }
    });
  }

  createClassroom() {
    const v = this.classForm.value;
    this.orgService.createClassroom({ name: v.name!, description: v.description ?? undefined, code: v.code ?? undefined }).subscribe({
      next: (cls) => {
        this.classrooms.update(list => [cls, ...list]);
        this.classForm.reset();
        this.showCreateClass = false;
        this.showToast('Đã tạo lớp học!');
      }
    });
  }

  deleteClassroom(id: string) {
    this.orgService.deleteClassroom(id).subscribe({
      next: () => {
        this.classrooms.update(list => list.filter(c => c.id !== id));
        this.showToast('Đã xoá lớp học');
      }
    });
  }

  private showToast(msg: string, type: 'success' | 'error' = 'success') {
    this.toast = msg;
    this.toastType = type;
    setTimeout(() => this.toast = '', 3500);
  }
}
