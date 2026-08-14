import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import { Ticket } from '../models/tickets/ticket.model';
import { TicketQueryParameters } from '../models/tickets/ticket-query-parameters.model';
import { PagedResult } from '../models/tickets/paged-result.model';

@Injectable({
  providedIn: 'root'
})
export class TicketService {
  private readonly http = inject(HttpClient);

  private readonly apiUrl = `${environment.apiUrl}/tickets`;

  getTickets(
    parameters: TicketQueryParameters
  ): Observable<PagedResult<Ticket>> {

    let params = new HttpParams()
      .set('page', parameters.page)
      .set('pageSize', parameters.pageSize)
      .set('sortBy', parameters.sortBy)
      .set(
        'sortDescending',
        parameters.sortDescending
      );

    if (parameters.title?.trim()) {
      params = params.set(
        'title',
        parameters.title.trim()
      );
    }

    if (parameters.description?.trim()) {
      params = params.set(
        'description',
        parameters.description.trim()
      );
    }

    if (parameters.status !== undefined) {
      params = params.set(
        'status',
        parameters.status
      );
    }

    if (parameters.priority !== undefined) {
      params = params.set(
        'priority',
        parameters.priority
      );
    }

    if (parameters.assignedAgent) {
      params = params.set(
        'assignedAgent',
        parameters.assignedAgent
      );
    }

    if (parameters.customer) {
      params = params.set(
        'customer',
        parameters.customer
      );
    }

    return this.http.get<PagedResult<Ticket>>(
      this.apiUrl,
      { params }
    );
  }

  getTicketById(
    ticketId: string
  ): Observable<Ticket> {
    return this.http.get<Ticket>(
      `${this.apiUrl}/${ticketId}`
    );
  }
}