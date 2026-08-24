import { Injectable, inject } from '@angular/core';
import {
  HubConnection,
  HubConnectionBuilder,
  HubConnectionState
} from '@microsoft/signalr';

import { AuthService } from './auth.service';
import { environment } from '../../../environments/environment';

export interface TicketCommentNotification {
  commentId: string;
  ticketId: string;
  authorId: string;
  authorName: string;
  content: string;
  createdAtUtc: string;
}

export interface TicketAssignedNotification {
  ticketId: string;
  assignedToUserId: string;
}
export interface TicketUnassignedNotification {
  ticketId: string;
  previousAssignedToUserId: string;
}

@Injectable({
  providedIn: 'root'
})
export class TicketSignalRService {
  private readonly authService = inject(AuthService);

  private readonly hubUrl =
    `${environment.apiUrl.replace('/api', '')}/hubs/tickets`;

  private connection: HubConnection | null = null;
 
  private commentAddedHandlers:
    Array<(notification: TicketCommentNotification) => void> = [];
private ticketAssignedHandlers:
  Array<(notification: TicketAssignedNotification) => void> = [];
private ticketUnassignedHandlers:
  Array<(notification: TicketUnassignedNotification) => void> = [];


  async connect(): Promise<void> {
    if (this.connection?.state === HubConnectionState.Connected) {
      return;
    }

    const accessToken = this.authService.getAccessToken();

    if (!accessToken) {
      throw new Error(
        'Cannot connect to SignalR without an access token.'
      );
    }

    this.connection = new HubConnectionBuilder()
      .withUrl(this.hubUrl, {
        accessTokenFactory: () =>
          this.authService.getAccessToken() ?? ''
      })
      .withAutomaticReconnect()
      .build();

    this.connection.on(
      'CommentAdded',
      (notification: TicketCommentNotification) => {
        for (const handler of this.commentAddedHandlers) {
          handler(notification);
        }
      }
    );
this.connection.on(
  'TicketAssigned',
  (notification: TicketAssignedNotification) => {
    for (const handler of this.ticketAssignedHandlers) {
      handler(notification);
    }
  }
);
this.connection.on(
  'TicketUnassigned',
  (notification: TicketUnassignedNotification) => {
    for (const handler of this.ticketUnassignedHandlers) {
      handler(notification);
    }
  }
);
    this.connection.onreconnecting(error => {
      console.warn(
        'SignalR connection lost. Reconnecting...',
        error
      );
    });

    this.connection.onreconnected(connectionId => {
      console.info(
        'SignalR reconnected.',
        connectionId
      );
    });

    this.connection.onclose(error => {
      console.warn(
        'SignalR connection closed.',
        error
      );
    });

    await this.connection.start();

    console.info('SignalR connected.');
  }

  async disconnect(): Promise<void> {
    if (!this.connection) {
      return;
    }

    await this.connection.stop();

    this.connection = null;
  }

  async joinTicket(ticketId: string): Promise<void> {
    await this.ensureConnected();

    await this.connection!.invoke(
      'JoinTicketGroup',
      ticketId
    );
  }

  async leaveTicket(ticketId: string): Promise<void> {
    if (
      !this.connection ||
      this.connection.state !== HubConnectionState.Connected
    ) {
      return;
    }

    await this.connection.invoke(
      'LeaveTicketGroup',
      ticketId
    );
  }

  onCommentAdded(
    handler: (notification: TicketCommentNotification) => void
  ): () => void {
    this.commentAddedHandlers.push(handler);

    return () => {
      const index =
        this.commentAddedHandlers.indexOf(handler);

      if (index >= 0) {
        this.commentAddedHandlers.splice(index, 1);
      }
    };
  }
onTicketAssigned(
  handler: (notification: TicketAssignedNotification) => void
): () => void {
  this.ticketAssignedHandlers.push(handler);

  return () => {
    const index =
      this.ticketAssignedHandlers.indexOf(handler);

    if (index >= 0) {
      this.ticketAssignedHandlers.splice(index, 1);
    }
  };
}
onTicketUnassigned(
  handler: (notification: TicketUnassignedNotification) => void
): () => void {
  this.ticketUnassignedHandlers.push(handler);

  return () => {
    const index =
      this.ticketUnassignedHandlers.indexOf(handler);

    if (index >= 0) {
      this.ticketUnassignedHandlers.splice(index, 1);
    }
  };
}
  private async ensureConnected(): Promise<void> {
    if (
      this.connection?.state === HubConnectionState.Connected
    ) {
      return;
    }

    await this.connect();
  }
}