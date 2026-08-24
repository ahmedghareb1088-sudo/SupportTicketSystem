import {
  Component,
  inject,
  OnInit
} from '@angular/core';
import {
  Router,
  RouterLink,
  RouterLinkActive,
  RouterOutlet
} from '@angular/router';
import { TicketSignalRService } from '../../../core/services/ticket-signalr.service';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatDividerModule } from '@angular/material/divider';

import { AuthService } from '../../../core/services/auth.service';
import { UserRole } from '../../../core/models/auth/user-role.enum';

@Component({
  selector: 'app-app-layout',
  standalone: true,
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    MatToolbarModule,
    MatSidenavModule,
    MatListModule,
    MatIconModule,
    MatButtonModule,
    MatDividerModule
  ],
  templateUrl: './app-layout.component.html',
  styleUrl: './app-layout.component.scss'
})
export class AppLayoutComponent implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly ticketSignalRService =
    inject(TicketSignalRService);

  readonly UserRole = UserRole;

  get currentUser() {
    return this.authService.getCurrentUser();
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

  get roleDisplayName(): string {
    switch (this.currentUser?.role) {
      case UserRole.Administrator:
        return 'Administrator';

      case UserRole.SupportAgent:
        return 'Support Agent';

      case UserRole.Customer:
        return 'Customer';

      default:
        return 'User';
    }
  }

  get ticketNavigationLabel(): string {
    switch (this.currentUser?.role) {
      case UserRole.SupportAgent:
        return 'Assigned Tickets';

      case UserRole.Customer:
        return 'My Tickets';

      default:
        return 'Tickets';
    }
  }
  async ngOnInit(): Promise<void> {
    try {
      await this.ticketSignalRService.connect();

      console.info(
        'Application-level Ticket SignalR connected.'
      );
    } catch (error) {
      console.error(
        'Unable to connect to Ticket SignalR.',
        error
      );
    }
  }
  logout(): void {
    this.authService.logout().subscribe({
      next: () => {
        this.router.navigate(['/login']);
      },
      error: () => {
        this.authService.clearAuthentication();
        this.router.navigate(['/login']);
      }
    });
  }
}