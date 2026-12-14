
import {
  Activity,
  History,
  CalendarClock,
  UserRound,
  X,
} from "lucide-react";

import IncidentActions from "./IncidentActions";
import {
  severityName,
  statusName,
  formatDate,
} from "../../utils/incidentUtils";

import type { Incident, IncidentActivity } from "../../types/incident";

interface IncidentDetailsModalProps {
  incident: Incident;
  activities: IncidentActivity[];
  activityLoading: boolean;
  activityError: string;
  getSlaLabel: (deadline: string) => string;
  onActionComplete: () => Promise<void>;
  onClose: () => void;
}

export default function IncidentDetailsModal({
  incident,
  activities,
  activityLoading,
  activityError,
  getSlaLabel,
  onActionComplete,
  onClose,
}: IncidentDetailsModalProps) {
  return (
    <div className="incident-modal-backdrop" onClick={onClose}>
      <div
        className="incident-modal"
        onClick={(e) => e.stopPropagation()}
      >
        <div className="incident-modal-header">
          <div>
            <div className="eyebrow">INCIDENT DETAILS</div>
            <h2>{incident.title}</h2>
            <span className="incident-modal-id">
              ID: {incident.id}
            </span>
          </div>

          <button
            className="modal-close-button"
            onClick={onClose}
            aria-label="Close incident details"
          >
            <X size={20} />
          </button>
        </div>

        <div className="incident-modal-body">
          <div className="detail-section">
            <h3>Overview</h3>

            <p className="incident-description">
              {incident.description}
            </p>

            <div className="detail-grid">
              <DetailItem
                label="Service"
                value={incident.serviceName}
              />

              <DetailItem
                label="Fingerprint"
                value={incident.fingerprint}
              />

              <DetailItem
                label="Severity"
                value={severityName(incident.severity)}
              />

              <DetailItem
                label="Status"
                value={statusName(incident.status)}
              />

              <DetailItem
                label="Assigned To"
                value={incident.assignedTo || "Unassigned"}
              />

              <DetailItem
                label="Occurrences"
                value={String(incident.occurrenceCount)}
              />

              <DetailItem
                label="Created"
                value={formatDate(incident.createdAtUtc)}
              />

              <DetailItem
                label="Last Updated"
                value={formatDate(incident.updatedAtUtc)}
              />
              <DetailItem
                label="Resolved At"
                value={
                  incident.resolvedAtUtc
                    ? formatDate(incident.resolvedAtUtc)
                    : "Not resolved"
                }
              />
              <DetailItem
                label="First Occurrence"
                value={formatDate(incident.firstOccurredAtUtc)}
              />

              <DetailItem
                label="Last Occurrence"
                value={formatDate(incident.lastOccurredAtUtc)}
              />

              <DetailItem
                label="SLA Deadline"
                value={formatDate(incident.slaDueAtUtc)}
              />

              <DetailItem
                label="SLA Status"
                value={getSlaLabel(incident.slaDueAtUtc)}
              />
            </div>
          </div>

          <div className="detail-section">
            <IncidentActions
              incident={incident}
              onActionComplete={onActionComplete}
            />
          </div>

          <div className="detail-section timeline-section">
            <div className="timeline-heading">
              <History size={19} />
              <h3>Activity Timeline</h3>
            </div>

            {activityLoading ? (
              <div className="timeline-message">
                Loading activity history...
              </div>
            ) : activityError ? (
              <div className="error-message">{activityError}</div>
            ) : activities.length === 0 ? (
              <div className="timeline-message">
                No activity records found for this incident.
              </div>
            ) : (
              <div className="activity-timeline">
                {activities.map((activity) => (
                  <div className="timeline-item" key={activity.id}>
                    <div className="timeline-marker">
                      <Activity size={15} />
                    </div>

                    <div className="timeline-content">
                      <div className="timeline-event-header">
                        <strong>{activity.action}</strong>
                        <span>
                          {formatDate(activity.occurredAtUtc)}
                        </span>
                      </div>

                      <p>{activity.details}</p>

                      <div className="timeline-actor">
                        <UserRound size={13} />
                        {activity.actor}
                      </div>
                    </div>
                  </div>
                ))}
              </div>
            )}
          </div>
        </div>

        <div className="incident-modal-footer">
          <span>
            <CalendarClock size={15} />
            Incident tracking history
          </span>

          <button
            className="refresh-button"
            onClick={onClose}
          >
            Close
          </button>
        </div>
      </div>
    </div>
  );
}

function DetailItem({
  label,
  value,
}: {
  label: string;
  value: string;
}) {
  return (
    <div className="detail-item">
      <span>{label}</span>
      <strong>{value}</strong>
    </div>
  );
}
