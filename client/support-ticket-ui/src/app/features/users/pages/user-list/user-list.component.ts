import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';

import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTableModule } from '@angular/material/table';
import { MatChipsModule } from '@angular/material/chips';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';

import { UserService } from '../../../../core/services/user.service';
import { User } from '../../../../core/models/auth/user.model';
import { UserRole } from '../../../../core/models/auth/user-role.enum';

@Component({
  selector: 'app-user-list',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatTableModule,
    MatChipsModule,
    MatSelectModule,
    MatFormFieldModule
  ],
  templateUrl: './user-list.component.html',
  styleUrl: './user-list.component.scss'
})
export class UserListComponent implements OnInit {
  private readonly userService = inject(UserService);

  users: User[] = [];

  isLoading = false;
  errorMessage = '';
  updatingUserId: string | null = null;

  readonly displayedColumns = [
    'user',
    'email',
    'role',
    'status',
    'actions'
  ];

  readonly UserRole = UserRole;

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.userService.getAll().subscribe({
      next: users => {
        this.users = users;
        this.isLoading = false;
      },
      error: () => {
        this.errorMessage =
          'Unable to load users.';
        this.isLoading = false;
      }
    });
  }

  getRoleLabel(role: number): string {
    switch (role) {
      case UserRole.Customer:
        return 'Customer';

      case UserRole.SupportAgent:
        return 'Support Agent';

      case UserRole.Administrator:
        return 'Administrator';

      default:
        return 'Unknown';
    }
  }

  toggleActive(user: User): void {
    this.updatingUserId = user.id;
    this.errorMessage = '';

    const request$ = user.isActive
      ? this.userService.deactivate(user.id)
      : this.userService.activate(user.id);

    request$.subscribe({
      next: () => {
        user.isActive = !user.isActive;
        this.updatingUserId = null;
      },
      error: () => {
        this.errorMessage =
          'Unable to update the user status.';
        this.updatingUserId = null;
      }
    });
  }

  changeRole(
    user: User,
    role: UserRole
  ): void {
    if (user.role === role) {
      return;
    }

    this.updatingUserId = user.id;
    this.errorMessage = '';

    this.userService
      .changeRole(user.id, role)
      .subscribe({
        next: () => {
          user.role = role;
          this.updatingUserId = null;
        },
        error: () => {
          this.errorMessage =
            'Unable to change the user role.';
          this.updatingUserId = null;
        }
      });
  }
}