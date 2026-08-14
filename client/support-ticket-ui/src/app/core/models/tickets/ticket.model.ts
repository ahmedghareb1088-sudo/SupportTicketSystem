export interface Ticket {
  id: string;
  title: string;
  description: string;
  status: number;
  priority: number;
  createdByUserId: string;
  assignedToUserId: string | null;
  resolvedAtUtc: string | null;
  closedAtUtc: string | null;
  createdAtUtc: string;
  updatedAtUtc: string | null;
}