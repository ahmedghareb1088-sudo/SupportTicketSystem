import {
  Component,
  inject,
  OnDestroy,
  OnInit
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { MatTooltipModule } from '@angular/material/tooltip';

import { TicketService } from '../../../../core/services/ticket.service';
import { Ticket } from '../../../../core/models/tickets/ticket.model';
import { TicketQueryParameters } from '../../../../core/models/tickets/ticket-query-parameters.model';
import { TicketStatus } from '../../../../core/models/tickets/ticket-status.enum';
import { TicketPriority } from '../../../../core/models/tickets/ticket-priority.enum';
import { TicketSignalRService } from '../../../../core/services/ticket-signalr.service';

@Component({
  selector: 'app-ticket-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterLink,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatTooltipModule
  ],
  templateUrl: './ticket-list.component.html',
  styleUrl: './ticket-list.component.scss'
})
export class TicketListComponent implements OnInit, OnDestroy {
  private readonly ticketService = inject(TicketService);
  private readonly ticketSignalRService = inject(TicketSignalRService);

  private removeTicketAssignedHandler: (() => void) | null = null;
private removeTicketUnassignedHandler: (() => void) | null = null;
  readonly TicketStatus = TicketStatus;
  readonly TicketPriority = TicketPriority;

  tickets: Ticket[] = [];

  currentPage = 1;
  pageSize = 20;
  totalCount = 0;
  totalPages = 0;

  searchText = '';

  selectedStatus: number | null = null;
  selectedPriority: number | null = null;

  sortBy = 'createdAt';
  sortDescending = true;

  isLoading = false;
  errorMessage = '';

 async ngOnInit(): Promise<void> {
  this.removeTicketAssignedHandler =
    this.ticketSignalRService.onTicketAssigned(
      notification => {
        console.info(
          'Ticket assignment received:',
          notification
        );

        this.loadTickets();
      }
    );
this.removeTicketUnassignedHandler =
  this.ticketSignalRService.onTicketUnassigned(
    notification => {
      console.info(
        'Ticket unassignment received:',
        notification
      );

      this.loadTickets();
    }
  );
  try {
    await this.ticketSignalRService.connect();
  } catch (error) {
    console.error(
      'Unable to connect to ticket SignalR.',
      error
    );
  }

  this.loadTickets();
}

  loadTickets(): void {
    this.isLoading = true;
    this.errorMessage = '';

    const parameters: TicketQueryParameters = {
      page: this.currentPage,
      pageSize: this.pageSize,
      title: this.searchText.trim() || undefined,
      status: this.selectedStatus ?? undefined,
      priority: this.selectedPriority ?? undefined,
      sortBy: this.sortBy,
      sortDescending: this.sortDescending
    };

    this.ticketService.getTickets(parameters).subscribe({
      next: result => {
        this.tickets = result.items;
        this.currentPage = result.page;
        this.pageSize = result.pageSize;
        this.totalCount = result.totalCount;
        this.totalPages = result.totalPages;
        this.isLoading = false;
      },
      error: error => {
        console.error('Failed to load tickets.', error);

        this.errorMessage =
          'Unable to load tickets. Please try again.';

        this.isLoading = false;
      }
    });
  }

  search(): void {
    this.currentPage = 1;
    this.loadTickets();
  }

  clearFilters(): void {
    this.searchText = '';
    this.selectedStatus = null;
    this.selectedPriority = null;
    this.currentPage = 1;

    this.loadTickets();
  }

  onStatusChange(): void {
    this.currentPage = 1;
    this.loadTickets();
  }

  onPriorityChange(): void {
    this.currentPage = 1;
    this.loadTickets();
  }

  changeSort(column: string): void {
    if (this.sortBy === column) {
      this.sortDescending = !this.sortDescending;
    } else {
      this.sortBy = column;
      this.sortDescending = true;
    }

    this.loadTickets();
  }

  goToPage(page: number): void {
    if (
      page < 1 ||
      page > this.totalPages ||
      page === this.currentPage ||
      this.isLoading
    ) {
      return;
    }

    this.currentPage = page;
    this.loadTickets();
  }

  get pages(): number[] {
    const pages: number[] = [];

    const start = Math.max(1, this.currentPage - 2);
    const end = Math.min(
      this.totalPages,
      this.currentPage + 2
    );

    for (let page = start; page <= end; page++) {
      pages.push(page);
    }

    return pages;
  }

  get firstItemIndex(): number {
    if (this.totalCount === 0) {
      return 0;
    }

    return (this.currentPage - 1) * this.pageSize + 1;
  }

  get lastItemIndex(): number {
    return Math.min(
      this.currentPage * this.pageSize,
      this.totalCount
    );
  }

  getStatusLabel(status: number): string {
    switch (status) {
      case TicketStatus.Open:
        return 'Open';

      case TicketStatus.InProgress:
        return 'In Progress';

      case TicketStatus.Resolved:
        return 'Resolved';

      case TicketStatus.Closed:
        return 'Closed';

      default:
        return 'Unknown';
    }
  }

  getPriorityLabel(priority: number): string {
    switch (priority) {
      case TicketPriority.Low:
        return 'Low';

      case TicketPriority.Medium:
        return 'Medium';

      case TicketPriority.High:
        return 'High';

      case TicketPriority.Critical:
        return 'Critical';

      default:
        return 'Unknown';
    }
  }

  getStatusClass(status: number): string {
    switch (status) {
      case TicketStatus.Open:
        return 'status-open';

      case TicketStatus.InProgress:
        return 'status-progress';

      case TicketStatus.Resolved:
        return 'status-resolved';

      case TicketStatus.Closed:
        return 'status-closed';

      default:
        return '';
    }
  }

  getPriorityClass(priority: number): string {
    switch (priority) {
      case TicketPriority.Low:
        return 'priority-low';

      case TicketPriority.Medium:
        return 'priority-medium';

      case TicketPriority.High:
        return 'priority-high';

      case TicketPriority.Critical:
        return 'priority-critical';

      default:
        return '';
    }
  }
ngOnDestroy(): void {
  if (this.removeTicketAssignedHandler) {
    this.removeTicketAssignedHandler();
    this.removeTicketAssignedHandler = null;
  }

if (this.removeTicketUnassignedHandler) {
  this.removeTicketUnassignedHandler();
  this.removeTicketUnassignedHandler = null;
}
}
}