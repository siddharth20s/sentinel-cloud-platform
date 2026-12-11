import {
  AlertCircle,
  ShieldAlert,
  Zap,
  CheckCircle2,
} from "lucide-react";

import StatCard from "./StatCard";
import {
  IncidentSeverity,
  IncidentStatus,
} from "../../types/incident";

import type { Incident } from "../../types/incident";

interface DashboardStatsProps {
  incidents: Incident[];
}

export default function DashboardStats({ incidents }: DashboardStatsProps) {
  const openCount = incidents.filter(
    (incident) => incident.status !== IncidentStatus.Resolved
  ).length;

  const criticalCount = incidents.filter(
    (incident) =>
      incident.severity === IncidentSeverity.Critical &&
      incident.status !== IncidentStatus.Resolved
  ).length;

  const investigatingCount = incidents.filter(
    (incident) => incident.status === IncidentStatus.Investigating
  ).length;

  const resolvedCount = incidents.filter(
    (incident) => incident.status === IncidentStatus.Resolved
  ).length;

  return (
    <section className="stats-grid">
      <StatCard
        title="Active Incidents"
        value={openCount}
        icon={<AlertCircle />}
        color="blue"
        description="Unresolved incidents"
      />

      <StatCard
        title="Critical Incidents"
        value={criticalCount}
        icon={<ShieldAlert />}
        color="red"
        description="Require immediate attention"
      />

      <StatCard
        title="Investigating"
        value={investigatingCount}
        icon={<Zap />}
        color="orange"
        description="Currently being investigated"
      />

      <StatCard
        title="Resolved"
        value={resolvedCount}
        icon={<CheckCircle2 />}
        color="green"
        description="Successfully resolved"
      />
    </section>
  );
}
