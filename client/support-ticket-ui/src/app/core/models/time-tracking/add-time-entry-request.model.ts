export interface AddTimeEntryRequest {
  workDate: string;
  durationMinutes: number;
  description: string | null;
}