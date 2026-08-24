import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import { Ticket } from '../models/tickets/ticket.model';
import { Comment } from '../models/tickets/comment.model';
import { TicketActivity } from '../models/tickets/ticket-activity.model';
import { TimeEntry } from '../models/tickets/time-entry.model';
import { TicketTimeTotal } from '../models/tickets/ticket-time-total.model';
import { TicketStatus } from '../models/tickets/ticket-status.enum';
import { TicketPriority } from '../models/tickets/ticket-priority.enum';

@Injectable({
  providedIn: 'root'
})
export class TicketDetailsService {
  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiUrl}/tickets`;

  getTicket(ticketId: string): Observable<Ticket> {
    return this.http.get<Ticket>(
      `${this.apiUrl}/${ticketId}`
    );
  }

  getComments(
    ticketId: string
  ): Observable<Comment[]> {
    return this.http.get<Comment[]>(
      `${environment.apiUrl}/tickets/${ticketId}/comments`
    );
  }

  addComment(
    ticketId: string,
    content: string
  ): Observable<Comment> {
    return this.http.post<Comment>(
      `${environment.apiUrl}/tickets/${ticketId}/comments`,
      {
        content
      }
    );
  }

getActivities(ticketId: string): Observable<TicketActivity[]> {
  return this.http.get<TicketActivity[]>(
    `${this.apiUrl}/${ticketId}/activities`
  );
}

  getTimeEntries(
    ticketId: string
  ): Observable<TimeEntry[]> {
    return this.http.get<TimeEntry[]>(
      `${this.apiUrl}/${ticketId}/time-entries`
    );
  }

  getTotalTime(
    ticketId: string
  ): Observable<TicketTimeTotal> {
    return this.http.get<TicketTimeTotal>(
      `${this.apiUrl}/${ticketId}/time-entries/total`
    );
  }

 changeStatus(
  ticketId: string,
  status: TicketStatus,
  rowVersion: string
): Observable<void> {
  return this.http.put<void>(
    `${this.apiUrl}/${ticketId}/status`,
    {
      status,
      rowVersion
    }
  );
}

  changePriority(
  ticketId: string,
  priority: TicketPriority,
  rowVersion: string
): Observable<void> {
  return this.http.put<void>(
    `${this.apiUrl}/${ticketId}/priority`,
    {
      priority,
      rowVersion
    }
  );
}
 assignTicket(
  ticketId: string,
  userId: string,
  rowVersion: string
): Observable<void> {
  return this.http.put<void>(
    `${this.apiUrl}/${ticketId}/assignment`,
    {
      userId,
      rowVersion
    }
  );
}

  unassignTicket(
    ticketId: string
  ): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/${ticketId}/assignment`
    );
  }

  addTimeEntry(
    ticketId: string,
    workDate: string,
    durationMinutes: number,
    description: string | null
  ): Observable<TimeEntry> {
    return this.http.post<TimeEntry>(
      `${this.apiUrl}/${ticketId}/time-entries`,
      {
        workDate,
        durationMinutes,
        description
      }
    );
  }
}