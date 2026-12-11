import { useCallback, useEffect, useState } from "react";
import { incidentService } from "../services/incidentService";
import type { Incident } from "../types/incident";

export function useIncidents() {
  const [incidents, setIncidents] = useState<Incident[]>([]);
  const [loading, setLoading] = useState(true);
  const [refreshing, setRefreshing] = useState(false);
  const [error, setError] = useState("");

  const refresh = useCallback(async () => {
    setRefreshing(true);

    try {
      setError("");

      const response = await incidentService.getIncidents();
      setIncidents(response.items);
    } catch (err) {
      console.error("Failed to fetch incidents:", err);
      setError("Unable to load incidents.");
    } finally {
      setLoading(false);
      setRefreshing(false);
    }
  }, []);

  useEffect(() => {
    void refresh();
  }, [refresh]);

  return {
    incidents,
    loading,
    refreshing,
    error,
    refresh,
  };
}