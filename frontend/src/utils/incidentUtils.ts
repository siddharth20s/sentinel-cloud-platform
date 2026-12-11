import {
  IncidentSeverity,
  IncidentStatus,
} from "../types/incident";

export function severityName(severity: IncidentSeverity) {
  return Object.keys(IncidentSeverity).find(
    key =>
      IncidentSeverity[key as keyof typeof IncidentSeverity] === severity
  ) ?? "Unknown";
}

export function statusName(status: IncidentStatus) {
  return Object.keys(IncidentStatus).find(
    key =>
      IncidentStatus[key as keyof typeof IncidentStatus] === status
  ) ?? "Unknown";
}

export function formatDate(date: string) {
  return new Date(date).toLocaleString("en-IN", {
    day: "2-digit",
    month: "short",
    hour: "2-digit",
    minute: "2-digit",
  });
}
