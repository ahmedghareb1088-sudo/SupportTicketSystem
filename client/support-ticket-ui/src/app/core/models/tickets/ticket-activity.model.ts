export interface TicketActivity {
  id: string;
  ticketId: string;
  performedByUserId: string;
  type: number;
  description: string | null;
  createdAtUtc: string;
}