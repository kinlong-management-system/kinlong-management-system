// These shapes match the JSON the .NET API sends back.

export interface User {
  id: number;
  fullName: string;
  email: string;
  role: string;
  zone: string;
  department: string;
  isActive: boolean;
}

export interface LoginResponse {
  token: string;
  user: User;
}

export interface Client {
  id: number;
  name: string;
  sector: string;
  city: string;
  zone: string;
  status: string;
  contactName: string;
  notes: string;
  ownerId: number;
  ownerName: string;
  createdAt: string;
}

export interface Meeting {
  id: number;
  title: string;
  clientId: number;
  clientName: string;
  ownerId: number;
  ownerName: string;
  scheduledAt: string;
  location: string;
  meetingType: string;
  notes: string;
  status: string;
}

export interface FollowUpTask {
  id: number;
  title: string;
  description: string;
  clientId: number | null;
  clientName: string;
  assigneeId: number;
  assigneeName: string;
  priority: string;
  status: string;
  dueAt: string | null;
  isOverdue: boolean;
}

export interface Product {
  id: number;
  name: string;
  code: string;
  category: string;
  description: string;
  source: string;
  isVerified: boolean;
}

export interface DashboardKpis {
  totalClients: number;
  meetingsThisMonth: number;
  openTasks: number;
  overdueTasks: number;
  completionRate: number;
}

export interface MonthlyCount { month: string; count: number; }
export interface StatusCount { status: string; count: number; }

export interface Dashboard {
  kpis: DashboardKpis;
  meetingTrend: MonthlyCount[];
  taskStatus: StatusCount[];
  recentMeetings: Meeting[];
  urgentTasks: FollowUpTask[];
}
