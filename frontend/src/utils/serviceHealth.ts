
import { IncidentSeverity, IncidentStatus } from "../types/incident";
import type { Incident } from "../types/incident";
export type ServiceHealthStatus = "Healthy" | "Degraded" | "Major" | "Critical";

export interface ServiceHealth {
  name: string;
  status: ServiceHealthStatus;
  activeIncidentCount: number;
  totalOccurrences: number;
  highestSeverity: IncidentSeverity | null;
  incidents: Incident[];
}

const serviceDefinitions = [
  {
    name: "Payment",
    keywords: ["payment"],
  },
  {
    name: "Checkout",
    keywords: ["checkout"],
  },
  {
    name: "Inventory",
    keywords: ["inventory"],
  },
  {
    name: "Database",
    keywords: ["database", "db"],
  },
];

function matchesService(incidentServiceName: string, keywords: string[]) {
  const normalizedName = incidentServiceName.toLowerCase();

  return keywords.some((keyword) => normalizedName.includes(keyword));
}

function getHealthStatus(
  incidents: Incident[]
): ServiceHealthStatus {
  if (incidents.length === 0) {
    return "Healthy";
  }

  const highestSeverity = Math.max(
    ...incidents.map((incident) => incident.severity)
  );

  switch (highestSeverity) {
    case IncidentSeverity.Critical:
      return "Critical";

    case IncidentSeverity.High:
      return "Major";

    default:
      return "Degraded";
  }
}

export function getServiceHealth(
  allIncidents: Incident[]
): ServiceHealth[] {
  return serviceDefinitions.map((service) => {
    const activeIncidents = allIncidents.filter(
      (incident) =>
        incident.status !== IncidentStatus.Resolved &&
        matchesService(incident.serviceName, service.keywords)
    );

    const highestSeverity =
      activeIncidents.length > 0
        ? Math.max(
            ...activeIncidents.map((incident) => incident.severity)
          ) as IncidentSeverity
        : null;

    return {
      name: service.name,
      status: getHealthStatus(activeIncidents),
      activeIncidentCount: activeIncidents.length,
      totalOccurrences: activeIncidents.reduce(
        (total, incident) => total + incident.occurrenceCount,
        0
      ),
      highestSeverity,
      incidents: activeIncidents,
    };
  });
}
