import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

import { AuthService } from '../../../../core/services/auth.service';
import { DashboardService } from '../../../../core/services/dashboard.service';
import { UserRole } from '../../../../core/models/auth/user-role.enum';

import { DashboardSummary } from '../../../../core/models/dashboard/dashboard-summary.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
imports: [
  CommonModule,
  MatCardModule,
  MatIconModule,
  MatProgressSpinnerModule
],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly dashboardService = inject(DashboardService);

  readonly UserRole = UserRole;

  currentUser = this.authService.getCurrentUser();

  dashboard: DashboardSummary | null = null;

  isLoading = true;

  errorMessage = '';

  get roleTitle(): string {
    switch (this.currentUser?.role) {
      case UserRole.Administrator:
        return 'Administrator Dashboard';

      case UserRole.SupportAgent:
        return 'Support Agent Dashboard';

      case UserRole.Customer:
        return 'Customer Dashboard';

      default:
        return 'Dashboard';
    }
  }

  get welcomeMessage(): string {
    const name = this.currentUser?.firstName ?? 'User';

    return `Welcome back, ${name}`;
  }

  get isAdministrator(): boolean {
    return this.currentUser?.role === UserRole.Administrator;
  }

  get isSupportAgent(): boolean {
    return this.currentUser?.role === UserRole.SupportAgent;
  }

  get isCustomer(): boolean {
    return this.currentUser?.role === UserRole.Customer;
  }

  ngOnInit(): void {
    if (this.isCustomer) {
      this.isLoading = false;
      return;
    }

    this.loadDashboard();
  }

  private loadDashboard(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.dashboardService.getSummary().subscribe({
      next: summary => {
        this.dashboard = summary;
        this.isLoading = false;
      },

      error: error => {
        console.error('Failed to load dashboard.', error);

        this.errorMessage =
          'Unable to load dashboard data. Please try again.';

        this.isLoading = false;
      }
    });
  }
}