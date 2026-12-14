import { AlertTriangle } from "lucide-react";
import { useState, useEffect } from "react";
import type { Incident } from "../../types/incident";
import { severityName, statusName, formatDate } from "../../utils/incidentUtils";

interface IncidentTableProps {
  incidents: Incident[];
  loading: boolean;
  error: string;
  getSlaLabel: (deadline: string) => string;
  onIncidentClick: (incident: Incident) => void;
}

export default function IncidentTable({
  incidents,
  loading,
  error,
  getSlaLabel,
  onIncidentClick,
}: IncidentTableProps) {

  const [now, setNow] = useState(() => Date.now());

  useEffect(() => {
    const timer = window.setInterval(() => {
      setNow(Date.now());
    }, 60_000);

    return () => window.clearInterval(timer);
  }, []);

  return (
    <>
      {error && <div className="error-message">{error}</div>}

      {loading ? (
        <div className="empty-state">Loading incidents...</div>
      ) : incidents.length === 0 ? (
        <div className="empty-state">
          <AlertTriangle size={25} />
          <p>No incidents match your filters.</p>
        </div>
      ) : (
        <div className="table-wrapper">
          <table>
            <thead>
              <tr>
                <th>INCIDENT</th>
                <th>SERVICE</th>
                <th>SEVERITY</th>
                <th>STATUS</th>
                <th>ASSIGNED TO</th>
                <th>OCCURRENCES</th>
                <th>SLA</th>
                <th>CREATED</th>
                <th>RESOLVED AT</th>
              </tr>
            </thead>

            <tbody>
              {incidents.map((incident) => (
                <tr
                  key={incident.id}
                  className="clickable-incident-row"
                  onClick={() => onIncidentClick(incident)}
                  title="View incident details"
                >
                  <td>
                    <div className="incident-title">{incident.title}</div>
                    <div className="incident-id">
                      {incident.id.slice(0, 8)}
                    </div>
                  </td>

                  <td>
                    <span className="service-name">
                      {incident.serviceName}
                    </span>
                  </td>

                  <td>
                    <span
                      className={`severity severity-${severityName(
                        incident.severity
                      ).toLowerCase()}`}
                    >
                      {severityName(incident.severity)}
                    </span>
                  </td>

                  <td>
                    <span
                      className={`status status-${statusName(
                        incident.status
                      ).toLowerCase()}`}
                    >
                      {statusName(incident.status)}
                    </span>
                  </td>

                  <td>
                    {incident.assignedTo || (
                      <span className="unassigned">Unassigned</span>
                    )}
                  </td>

                  <td>
                    <span className="occurrence-count">
                      {incident.occurrenceCount}
                    </span>
                  </td>

                  <td>
                    <span
                      className={
                        now !== null && new Date(incident.slaDueAtUtc).getTime() < now
                          ? "sla-breached"
                          : "sla-normal"
                      }
                    >
                      {getSlaLabel(incident.slaDueAtUtc)}
                    </span>
                  </td>

                  <td className="date-cell">
                    {formatDate(incident.createdAtUtc)}
                  </td>

                  <td className="date-cell">
                    {incident.resolvedAtUtc
                      ? formatDate(incident.resolvedAtUtc)
                      : "â€”"}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </>
  );
}
