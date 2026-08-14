export interface TimeEntry {
  id: string;
  ticketId: string;
  userId: string;
  workDate: string;
  durationMinutes: number;
  description: string | null;
  createdAtUtc: string;
  updatedAtUtc: string | null;
}