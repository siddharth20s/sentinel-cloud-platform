export const IncidentSeverity = {
  Low: 1,
  Medium: 2,
  High: 3,
  Critical: 4,
} as const;

export type IncidentSeverity =
  (typeof IncidentSeverity)[keyof typeof IncidentSeverity];

export const IncidentStatus = {
  Open: 1,
  Acknowledged: 2,
  Investigating: 3,
  Resolved: 4,
} as const;

export type IncidentStatus =
  (typeof IncidentStatus)[keyof typeof IncidentStatus];

export interface Incident {
  id: string;
  title: string;
  description: string;
  serviceName: string;
  fingerprint: string;
  severity: IncidentSeverity;
  status: IncidentStatus;
  assignedTo: string | null;
  createdAtUtc: string;
  updatedAtUtc: string;
  resolvedAtUtc: string | null;
  firstOccurredAtUtc: string;
  lastOccurredAtUtc: string;
  slaDueAtUtc: string;
  occurrenceCount: number;
  rowVersion: string;
}

export interface IncidentListResponse {
  items: Incident[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface IncidentActivity {
  id: string;
  incidentId: string;
  action: string;
  details: string;
  actor: string;
  occurredAtUtc: string;
}