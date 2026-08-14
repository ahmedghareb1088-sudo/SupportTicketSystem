import { Routes } from '@angular/router';

import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';
import { UserRole } from './core/models/auth/user-role.enum';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'dashboard'
  },
  {
    path: 'login',
    loadComponent: () =>
      import('./features/auth/pages/login/login.component')
        .then(m => m.LoginComponent)
  },
  {
    path: 'forbidden',
    loadComponent: () =>
      import('./features/auth/pages/forbidden/forbidden.component')
        .then(m => m.ForbiddenComponent)
  },
  {
    path: '',
    loadComponent: () =>
      import('./layout/pages/app-layout/app-layout.component')
        .then(m => m.AppLayoutComponent),
    canActivate: [authGuard],
    children: [
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./features/dashboard/pages/dashboard/dashboard.component')
            .then(m => m.DashboardComponent)
      },
      {

  path: 'tickets',
  loadComponent: () =>
    import('./features/tickets/pages/ticket-list/ticket-list.component')
      .then(m => m.TicketListComponent)
},
{
  path: 'tickets/:ticketId',
  loadComponent: () =>
    import('./features/tickets/pages/ticket-details/ticket-details.component')
      .then(m => m.TicketDetailsComponent)
},
      {
        path: 'users',
        loadComponent: () =>
          import('./features/users/pages/user-list/user-list.component')
            .then(m => m.UserListComponent),
        canActivate: [roleGuard],
        data: {
          roles: [UserRole.Administrator]
        }
      }
    ]
  },
  {
    path: '**',
    redirectTo: 'dashboard'
  }
];
