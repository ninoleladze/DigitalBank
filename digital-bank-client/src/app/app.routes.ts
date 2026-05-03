import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { adminGuard } from './core/guards/admin.guard';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    loadComponent: () => import('./features/landing/landing').then(m => m.LandingComponent)
  },
  {
    path: 'login',
    loadComponent: () => import('./features/auth/login/login').then(m => m.LoginComponent)
  },

  {
    path: '',
    loadComponent: () => import('./core/shell/shell').then(m => m.ShellComponent),
    canActivate: [authGuard],
    children: [
      { path: 'dashboard',      loadComponent: () => import('./features/dashboard/dashboard').then(m => m.DashboardComponent) },
      { path: 'accounts',       loadComponent: () => import('./features/accounts/accounts').then(m => m.AccountsComponent) },
      { path: 'transfers',      loadComponent: () => import('./features/transfers/transfers').then(m => m.TransfersComponent) },
      { path: 'cards',          loadComponent: () => import('./features/cards/cards').then(m => m.CardsComponent) },
      { path: 'loans',          loadComponent: () => import('./features/loans/loans').then(m => m.LoansComponent) },
      { path: 'beneficiaries',  loadComponent: () => import('./features/beneficiaries/beneficiaries').then(m => m.BeneficiariesComponent) },
      { path: 'standing-orders',loadComponent: () => import('./features/standing-orders/standing-orders').then(m => m.StandingOrdersComponent) },
      { path: 'support',        loadComponent: () => import('./features/support/support').then(m => m.SupportComponent) },
      { path: 'notifications',  loadComponent: () => import('./features/notifications/notifications').then(m => m.NotificationsComponent) },
      { path: 'settings',       loadComponent: () => import('./features/settings/settings').then(m => m.SettingsComponent) },
      {
        path: 'admin',
        canActivate: [adminGuard],
        children: [
          { path: '',         redirectTo: 'dashboard', pathMatch: 'full' },
          { path: 'dashboard',loadComponent: () => import('./features/admin/admin-dashboard/admin-dashboard').then(m => m.AdminDashboardComponent) },
          { path: 'users',    loadComponent: () => import('./features/admin/admin-users/admin-users').then(m => m.AdminUsersComponent) },
          { path: 'loans',    loadComponent: () => import('./features/admin/admin-loans/admin-loans').then(m => m.AdminLoansComponent) },
          { path: 'support',  loadComponent: () => import('./features/admin/admin-support/admin-support').then(m => m.AdminSupportComponent) },
        ]
      }
    ]
  },

  { path: '**', redirectTo: '/login' }
];
