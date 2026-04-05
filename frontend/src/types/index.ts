export interface Ticket {
  id: string;
  name: string;
  email: string;
  description: string;
  summary: string | null;
  status: TicketStatus;
  resolution: string | null;
  createdAt: string;
  updatedAt: string;
}

export type TicketStatus = 'New' | 'In Progress' | 'Resolved' | 'Closed';

export interface CreateTicketDTO {
  name: string;
  email: string;
  description: string;
}

export interface UpdateTicketDTO {
  status?: TicketStatus;
  resolution?: string | null;
}

export interface LoginDTO {
  username: string;
  password: string;
}

export interface AuthResponse {
  token: string;
}
