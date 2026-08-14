export interface Comment {
  id: string;
  ticketId: string;
  authorId: string;
  content: string;
  createdAtUtc: string;
  updatedAtUtc: string | null;
}