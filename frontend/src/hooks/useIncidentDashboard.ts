
import { useMemo, useState } from "react";

import { useIncidents } from "./useIncidents";
import { useIncidentRealtime } from "./useIncidentRealtime";
import { incidentService } from "../services/incidentService";

import { severityName, statusName } from "../utils/incidentUtils";

import { IncidentStatus } from "../types/incident";
import type { Incident, IncidentActivity } from "../types/incident";

export function useIncidentDashboard() {
  const [selectedSeverity, setSelectedSeverity] = useState("All");
  const [selectedStatus, setSelectedStatus] = useState("All");
  const [search, setSearch] = useState("");

  const [selectedIncident, setSelectedIncident] = useState<Incident | null>(null);
  const [activities, setActivities] = useState<IncidentActivity[]>([]);
  const [activityLoading, setActivityLoading] = useState(false);
  const [activityError, setActivityError] = useState("");

  const {
    incidents,
    loading,
    error,
    refresh: loadIncidents,
  } = useIncidents();

  const connectionState = useIncidentRealtime(loadIncidents);

  const filteredIncidents = useMemo(() => {
    return incidents.filter((incident) => {
      const matchesSeverity =
        selectedSeverity === "All" ||
        severityName(incident.severity) === selectedSeverity;

      const matchesStatus =
        selectedStatus === "All" ||
        statusName(incident.status) === selectedStatus;

      const searchText =
        `${incident.title} ${incident.serviceName} ${incident.assignedTo ?? ""}`
          .toLowerCase();

      const matchesSearch = searchText.includes(search.toLowerCase());

      return matchesSeverity && matchesStatus && matchesSearch;
    });
  }, [incidents, selectedSeverity, selectedStatus, search]);

  const openCount = incidents.filter(
    (incident) => incident.status !== IncidentStatus.Resolved
  ).length;

  const getSlaLabel = (deadline: string) => {
    const remaining = new Date(deadline).getTime() - Date.now();

    if (remaining <= 0) return "SLA breached";

    const minutes = Math.floor(remaining / 60000);

    if (minutes < 60) return `${minutes}m remaining`;

    const hours = Math.floor(minutes / 60);
    return `${hours}h ${minutes % 60}m remaining`;
  };

  const openIncidentDetails = async (incident: Incident) => {
    setSelectedIncident(incident);
    setActivities([]);
    setActivityError("");
    setActivityLoading(true);

    try {
      const result = await incidentService.getActivities(incident.id);
      setActivities(result);
    } catch (err) {
      console.error("Unable to load incident activities:", err);
      setActivityError("Unable to load the activity timeline.");
    } finally {
      setActivityLoading(false);
    }
  };

  const closeIncidentDetails = () => {
    setSelectedIncident(null);
    setActivities([]);
    setActivityError("");
  };

  const refreshSelectedIncident = async () => {
    if (!selectedIncident) return;

    const incidentId = selectedIncident.id;

    const [updatedIncident, updatedActivities] = await Promise.all([
      incidentService.getIncident(incidentId),
      incidentService.getActivities(incidentId),
    ]);

    setSelectedIncident(updatedIncident);
    setActivities(updatedActivities);

    await loadIncidents();
  };

  return {
    incidents,
    loading,
    error,
    loadIncidents,
    connectionState,

    selectedSeverity,
    setSelectedSeverity,
    selectedStatus,
    setSelectedStatus,
    search,
    setSearch,

    filteredIncidents,
    openCount,
    getSlaLabel,

    selectedIncident,
    activities,
    activityLoading,
    activityError,
    openIncidentDetails,
    closeIncidentDetails,
    refreshSelectedIncident,
  };
}
