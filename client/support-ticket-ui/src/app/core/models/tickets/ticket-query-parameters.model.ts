export interface TicketQueryParameters {
  page: number;
  pageSize: number;
  title?: string;
  description?: string;
  status?: number;
  priority?: number;
  assignedAgent?: string;
  customer?: string;
  sortBy: string;
  sortDescending: boolean;
}