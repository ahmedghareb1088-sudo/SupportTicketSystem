import {
  Component,
  OnDestroy,
  inject
} from '@angular/core';
import { CommonModule } from '@angular/common';

import { ActivatedRoute, Router } from '@angular/router';

import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';

import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';

import { TicketDetailsService } from '../../../../core/services/ticket-details.service';
import { AuthService } from '../../../../core/services/auth.service';
import { UserService } from '../../../../core/services/user.service';
import {
  TicketSignalRService,
  TicketCommentNotification,
  TicketAssignedNotification
} from '../../../../core/services/ticket-signalr.service';
import { User } from '../../../../core/models/auth/user.model';
import { Ticket } from '../../../../core/models/tickets/ticket.model';
import { Comment } from '../../../../core/models/tickets/comment.model';
import { TicketActivity } from '../../../../core/models/tickets/ticket-activity.model';
import { TimeEntry } from '../../../../core/models/tickets/time-entry.model';
import { TicketTimeTotal } from '../../../../core/models/tickets/ticket-time-total.model';

import { UserRole } from '../../../../core/models/auth/user-role.enum';

@Component({
  selector: 'app-ticket-details',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatFormFieldModule,
    MatInputModule,
MatSelectModule,
MatFormFieldModule
  ],
  templateUrl: './ticket-details.component.html',
  styleUrl: './ticket-details.component.scss'
})
export class TicketDetailsComponent implements OnDestroy {

  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);

  private readonly ticketDetailsService =
    inject(TicketDetailsService);

private readonly authService =
  inject(AuthService);

private readonly userService =
  inject(UserService);

private readonly ticketSignalRService =
  inject(TicketSignalRService);

  // ============================================================
  // Ticket
  // ============================================================

  ticket: Ticket | null = null;
agents: User[] = [];

selectedAgentId: string | null = null;

isLoadingAgents = false;

isAssigning = false;

assignmentErrorMessage = '';
  isLoading = true;

  errorMessage = '';


  // ============================================================
  // Comments
  // ============================================================

  comments: Comment[] = [];

  isLoadingComments = false;

  isAddingComment = false;

  commentsErrorMessage = '';

private removeCommentAddedHandler: (() => void) | null = null;
  readonly commentForm = this.fb.nonNullable.group({
    content: [
      '',
      [
        Validators.required,
        Validators.maxLength(2000)
      ]
    ]
  });
private removeTicketAssignedHandler:
  (() => void) | null = null;

  // ============================================================
  // Activities
  // ============================================================

  activities: TicketActivity[] = [];

  isLoadingActivities = false;

  activitiesErrorMessage = '';


  // ============================================================
  // Time Tracking
  // ============================================================

  timeEntries: TimeEntry[] = [];

  ticketTimeTotal: TicketTimeTotal | null = null;

  isLoadingTimeEntries = false;

  isAddingTimeEntry = false;

  timeEntriesErrorMessage = '';

  timeEntryFormErrorMessage = '';


  readonly timeEntryForm = this.fb.nonNullable.group({

    workDate: [
      '',
      Validators.required
    ],

    durationMinutes: [
      30,
      [
        Validators.required,
        Validators.min(1),
        Validators.max(1440)
      ]
    ],

    description: [
      '',
      Validators.maxLength(1000)
    ]

  });


  // ============================================================
  // Lifecycle
  // ============================================================

  ngOnInit(): void {

    this.timeEntryForm.patchValue({
      workDate: this.getToday()
    });


    const ticketId =
      this.route.snapshot.paramMap.get('ticketId');


    if (!ticketId) {

      this.errorMessage =
        'Ticket ID is missing.';

      this.isLoading = false;

      return;
    }


 this.loadTicket(ticketId);

if (this.canAssignTicket) {
  this.loadAgents();
}

this.loadComments(ticketId);

    this.loadActivities(ticketId);

    this.loadTimeTracking(ticketId);
void this.connectToTicketSignalR(ticketId);
  }


  // ============================================================
  // Authorization
  // ============================================================

  get canManageTime(): boolean {

    const user =
      this.authService.getCurrentUser();


    return (
      user?.role === UserRole.SupportAgent ||
      user?.role === UserRole.Administrator
    );
  }
get canAssignTicket(): boolean {

  const user =
    this.authService.getCurrentUser();

  return user?.role === UserRole.Administrator;
}

  // ============================================================
  // Ticket
  // ============================================================

  private loadTicket(ticketId: string): void {

    this.isLoading = true;

    this.errorMessage = '';


    this.ticketDetailsService
      .getTicket(ticketId)
      .subscribe({

        next: ticket => {

          this.ticket = ticket;

          this.isLoading = false;
        },

        error: () => {

          this.errorMessage =
            'Unable to load this ticket.';

          this.isLoading = false;
        }

      });
  }


  // ============================================================
  // Comments
  // ============================================================

  private loadComments(ticketId: string): void {

    this.isLoadingComments = true;

    this.commentsErrorMessage = '';


    this.ticketDetailsService
      .getComments(ticketId)
      .subscribe({

        next: comments => {

          this.comments = comments;

          this.isLoadingComments = false;
        },

        error: () => {

          this.commentsErrorMessage =
            'Unable to load comments.';

          this.isLoadingComments = false;
        }

      });
  }


  addComment(): void {

    if (this.commentForm.invalid) {

      this.commentForm.markAllAsTouched();

      return;
    }


    const ticketId =
      this.route.snapshot.paramMap.get('ticketId');


    if (!ticketId) {
      return;
    }


    const content =
      this.commentForm.controls.content.value.trim();


    if (!content) {

      this.commentForm.controls.content.setErrors({
        required: true
      });

      return;
    }


    this.isAddingComment = true;

    this.commentsErrorMessage = '';


    this.ticketDetailsService
      .addComment(ticketId, content)
      .subscribe({

        next: comment => {

          this.comments = [
            ...this.comments,
            comment
          ];


          this.commentForm.reset();

          this.isAddingComment = false;


          // Refresh activity timeline because
          // adding a comment creates an activity.
          this.loadActivities(ticketId);
        },

        error: () => {

          this.commentsErrorMessage =
            'Unable to add the comment.';

          this.isAddingComment = false;
        }

      });
  }


  // ============================================================
  // Activities
  // ============================================================

  private loadActivities(ticketId: string): void {

    this.isLoadingActivities = true;

    this.activitiesErrorMessage = '';


    this.ticketDetailsService
      .getActivities(ticketId)
      .subscribe({

        next: activities => {

          this.activities = activities;

          this.isLoadingActivities = false;
        },

        error: () => {

          this.activitiesErrorMessage =
            'Unable to load the ticket timeline.';

          this.isLoadingActivities = false;
        }

      });
  }


  getActivityTypeLabel(type: number): string {

    switch (type) {

      case 1:
        return 'Ticket Created';

      case 2:
        return 'Status Changed';

      case 3:
        return 'Priority Changed';

      case 4:
        return 'Ticket Assigned';

      case 5:
        return 'Comment Added';

      case 6:
        return 'Time Logged';

      case 7:
        return 'Ticket Closed';

      default:
        return 'Ticket Activity';
    }
  }


  getActivityIcon(type: number): string {

    switch (type) {

      case 1:
        return 'add_circle';

      case 2:
        return 'sync_alt';

      case 3:
        return 'priority_high';

      case 4:
        return 'person_add';

      case 5:
        return 'chat';

      case 6:
        return 'schedule';

      case 7:
        return 'check_circle';

      default:
        return 'history';
    }
  }

private loadAgents(): void {

  this.isLoadingAgents = true;

  this.userService.getAll()
    .subscribe({

      next: users => {

        this.agents = users.filter(
          user => user.role === UserRole.SupportAgent
        );

        this.isLoadingAgents = false;
      },

      error: () => {

        this.assignmentErrorMessage =
          'Unable to load agents.';

        this.isLoadingAgents = false;
      }

    });
}


assignTicket(): void {
  if (!this.ticket || !this.selectedAgentId) {
    return;
  }

  this.isAssigning = true;
  this.assignmentErrorMessage = '';

  this.ticketDetailsService.assignTicket(
    this.ticket.id,
    this.selectedAgentId,
    this.ticket.rowVersion
  ).subscribe({
    next: () => {
      this.ticketDetailsService
        .getTicket(this.ticket!.id)
        .subscribe({
          next: refreshedTicket => {
            this.ticket = refreshedTicket;

            this.isAssigning = false;
          },
          error: () => {
            this.assignmentErrorMessage =
              'Ticket was assigned, but the latest ticket state could not be loaded.';

            this.isAssigning = false;
          }
        });
    },
    error: error => {
      if (error?.status === 409) {
        this.assignmentErrorMessage =
          'The ticket was modified by another user. Refreshing the latest version...';

        this.ticketDetailsService
          .getTicket(this.ticket!.id)
          .subscribe({
            next: refreshedTicket => {
              this.ticket = refreshedTicket;
              this.isAssigning = false;
            },
            error: () => {
              this.assignmentErrorMessage =
                'The ticket was modified by another user. Please refresh the ticket.';
              this.isAssigning = false;
            }
          });

        return;
      }

      this.assignmentErrorMessage =
        'Unable to assign ticket.';

      this.isAssigning = false;
    }
  });
}
unassignTicket(): void {

  if (!this.ticket) {
    return;
  }

  this.ticketDetailsService
    .unassignTicket(this.ticket.id)
    .subscribe({

      next: () => {
  this.ticketDetailsService
    .getTicket(this.ticket!.id)
    .subscribe({
      next: refreshedTicket => {
        this.ticket = refreshedTicket;
      },
      error: () => {
        this.assignmentErrorMessage =
          'Ticket was unassigned, but the latest ticket state could not be loaded.';
      }
    });
}

    });
}
  // ============================================================
  // Time Tracking
  // ============================================================

  private loadTimeTracking(ticketId: string): void {

    this.isLoadingTimeEntries = true;

    this.timeEntriesErrorMessage = '';


    this.ticketDetailsService
      .getTimeEntries(ticketId)
      .subscribe({

        next: entries => {

          this.timeEntries = entries;

          this.isLoadingTimeEntries = false;
        },

        error: () => {

          this.timeEntriesErrorMessage =
            'Unable to load time entries.';

          this.isLoadingTimeEntries = false;
        }

      });


    this.ticketDetailsService
      .getTotalTime(ticketId)
      .subscribe({

        next: total => {

          this.ticketTimeTotal = total;
        },

        error: () => {

          this.ticketTimeTotal = null;
        }

      });
  }


  addTimeEntry(): void {

    if (!this.canManageTime) {
      return;
    }


    if (this.timeEntryForm.invalid) {

      this.timeEntryForm.markAllAsTouched();

      return;
    }


    const ticketId =
      this.route.snapshot.paramMap.get('ticketId');


    if (!ticketId) {
      return;
    }


    const workDate =
      this.timeEntryForm.controls.workDate.value;


    const durationMinutes =
      this.timeEntryForm.controls.durationMinutes.value;


    const description =
      this.timeEntryForm.controls.description.value.trim()
      || null;


    this.isAddingTimeEntry = true;

    this.timeEntryFormErrorMessage = '';


    this.ticketDetailsService
      .addTimeEntry(
        ticketId,
        workDate,
        durationMinutes,
        description
      )
      .subscribe({

        next: entry => {

          this.timeEntries = [
            ...this.timeEntries,
            entry
          ];


          if (this.ticketTimeTotal) {

            this.ticketTimeTotal = {

              ...this.ticketTimeTotal,

              totalMinutes:
                this.ticketTimeTotal.totalMinutes +
                entry.durationMinutes

            };

          } else {

            this.ticketTimeTotal = {

              ticketId,

              totalMinutes:
                entry.durationMinutes

            };
          }


          this.timeEntryForm.reset({

            workDate: this.getToday(),

            durationMinutes: 30,

            description: ''

          });


          this.isAddingTimeEntry = false;


          // Refresh timeline because
          // logging time creates an activity.
          this.loadActivities(ticketId);
        },

        error: () => {

          this.timeEntryFormErrorMessage =
            'Unable to add the time entry.';

          this.isAddingTimeEntry = false;
        }

      });
  }


  formatMinutes(minutes: number): string {

    const hours =
      Math.floor(minutes / 60);

    const remainingMinutes =
      minutes % 60;


    if (hours === 0) {

      return `${remainingMinutes}m`;
    }


    if (remainingMinutes === 0) {

      return `${hours}h`;
    }


    return `${hours}h ${remainingMinutes}m`;
  }


  private getToday(): string {

    return new Date()
      .toISOString()
      .substring(0, 10);
  }

// ============================================================
// SignalR
// ============================================================

private async connectToTicketSignalR(
  ticketId: string
): Promise<void> {
  try {
    await this.ticketSignalRService.connect();

    this.removeCommentAddedHandler =
      this.ticketSignalRService.onCommentAdded(
        notification => {
          this.handleCommentAdded(notification);
        }
      );
this.removeTicketAssignedHandler =
  this.ticketSignalRService.onTicketAssigned(
    notification => {
      this.handleTicketAssigned(notification);
    }
  );
    await this.ticketSignalRService.joinTicket(ticketId);

    console.info(
      `Joined SignalR ticket group: ${ticketId}`
    );
  } catch (error) {
    console.error(
      'Unable to connect to ticket SignalR.',
      error
    );
  }
}

private handleCommentAdded(
  notification: TicketCommentNotification
): void {
  const currentTicketId =
    this.route.snapshot.paramMap.get('ticketId');

  if (!currentTicketId) {
    return;
  }

  if (notification.ticketId !== currentTicketId) {
    return;
  }

  const alreadyExists =
    this.comments.some(
      comment => comment.id === notification.commentId
    );

  if (alreadyExists) {
    return;
  }

  const comment: Comment = {
    id: notification.commentId,
    ticketId: notification.ticketId,
    authorId: notification.authorId,
    content: notification.content,
    createdAtUtc: notification.createdAtUtc,
    updatedAtUtc: null
  };

  this.comments = [
    ...this.comments,
    comment
  ];
} 
private handleTicketAssigned(
  notification: TicketAssignedNotification
): void {
  const currentTicketId =
    this.route.snapshot.paramMap.get('ticketId');

  if (!currentTicketId) {
    return;
  }

  if (notification.ticketId !== currentTicketId) {
    return;
  }

  this.ticketDetailsService
    .getTicket(currentTicketId)
    .subscribe({
      next: ticket => {
        this.ticket = ticket;
      },
      error: error => {
        console.error(
          'Unable to refresh ticket after assignment notification.',
          error
        );
      }
    });
}
ngOnDestroy(): void {
  const ticketId =
    this.route.snapshot.paramMap.get('ticketId');

  if (ticketId) {
    void this.ticketSignalRService.leaveTicket(ticketId);
  }

  if (this.removeCommentAddedHandler) {
    this.removeCommentAddedHandler();
    this.removeCommentAddedHandler = null;
  }
if (this.removeTicketAssignedHandler) {
  this.removeTicketAssignedHandler();
  this.removeTicketAssignedHandler = null;
}
  
}
  // ============================================================
  // Navigation
  // ============================================================

  goBack(): void {

    this.router.navigate([
      '/tickets'
    ]);
  }
getAssignedAgentName(): string {
  if (!this.ticket?.assignedToUserId) {
    return 'Unknown';
  }

  return this.agents.find(
    x => x.id === this.ticket!.assignedToUserId
  )?.fullName ?? 'Unknown';
}
}