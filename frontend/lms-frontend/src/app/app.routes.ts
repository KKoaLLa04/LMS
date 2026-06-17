import { Routes } from '@angular/router';
import { authGuard, guestGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },

  // Auth routes (guest only)
  {
    path: 'auth',
    loadComponent: () => import('./layouts/auth-layout/auth-layout.component').then(m => m.AuthLayoutComponent),
    canActivate: [guestGuard],
    children: [
      { path: 'login', loadComponent: () => import('./features/auth/login/login.component').then(m => m.LoginComponent) },
      { path: 'register', loadComponent: () => import('./features/auth/register/register.component').then(m => m.RegisterComponent) },
      { path: 'forgot-password', loadComponent: () => import('./features/auth/forgot-password/forgot-password.component').then(m => m.ForgotPasswordComponent) },
      { path: 'reset-password', loadComponent: () => import('./features/auth/reset-password/reset-password.component').then(m => m.ResetPasswordComponent) },
      { path: '', redirectTo: 'login', pathMatch: 'full' }
    ]
  },

  // OAuth callback (no guard, sets session)
  {
    path: 'auth/callback',
    loadComponent: () => import('./features/auth/oauth-callback/oauth-callback.component').then(m => m.OAuthCallbackComponent)
  },

  // Protected routes
  {
    path: '',
    loadComponent: () => import('./layouts/main-layout/main-layout.component').then(m => m.MainLayoutComponent),
    // canActivate: [authGuard],
    children: [
      { path: 'dashboard', loadComponent: () => import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent) },
      { path: 'profile', loadComponent: () => import('./features/profile/profile.component').then(m => m.ProfileComponent) },
      { path: 'courses', loadComponent: () => import('./features/courses/browse/course-browse.component').then(m => m.CourseBrowseComponent) },
      { path: 'courses/:id', loadComponent: () => import('./features/courses/detail/course-detail.component').then(m => m.CourseDetailComponent) },
      { path: 'courses/:id/player/:lessonId', loadComponent: () => import('./features/courses/player/course-player.component').then(m => m.CoursePlayerComponent) },
      { path: 'live-class', loadComponent: () => import('./features/live-class/live-class.component').then(m => m.LiveClassComponent) },
      {
        path: 'admin',
        loadComponent: () => import('./features/admin/admin.component').then(m => m.AdminComponent),
        canActivate: [roleGuard(['Admin', 'Instructor', 'Manager'])]
      },
      {
        path: 'admin/courses/:courseId/builder',
        loadComponent: () => import('./features/admin/course-builder/course-builder.component')
          .then(m => m.CourseBuilderComponent),
        canActivate: [roleGuard(['Admin', 'Instructor'])]
      }
    ]
  },

  { path: '**', redirectTo: 'dashboard' }
];
