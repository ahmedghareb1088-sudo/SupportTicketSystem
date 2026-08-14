export interface DashboardSummary {
  totalTickets: number;
  openTickets: number;
  inProgressTickets: number;
  resolvedTickets: number;
  closedTickets: number;
  openCriticalTickets: number;
  averageResolutionTimeHours: number;
  totalUsers: number;
  agentWorkload: AgentWorkload[];
  ticketStatistics: TicketStatistics;
  ticketsByStatusChart: ChartData;
}

export interface AgentWorkload {
  agentId: string;
  agentName: string;
  assignedTickets: number;
  openTickets: number;
  inProgressTickets: number;
}

export interface TicketStatistics {
  totalTickets: number;
  unassignedTickets: number;
  assignedTickets: number;
  criticalTickets: number;
  highPriorityTickets: number;
  mediumPriorityTickets: number;
  lowPriorityTickets: number;
}

export interface ChartData {
  labels: string[];
  values: number[];
}