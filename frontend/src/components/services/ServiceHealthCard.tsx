
import {
  Activity,
  AlertTriangle,
  CircleCheck,
  ShieldAlert,
  Server,
} from "lucide-react";
import type { ServiceHealth } from "../../utils/serviceHealth";

type Props = {
  service: ServiceHealth;
  onClick?: () => void;
};

function ServiceHealthCard({ service, onClick }: Props) {
  const statusConfig = {
    Healthy: {
      icon: CircleCheck,
      label: "Healthy",
    },
    Degraded: {
      icon: AlertTriangle,
      label: "Degraded",
    },
    Major: {
      icon: AlertTriangle,
      label: "Major",
    },
    Critical: {
      icon: ShieldAlert,
      label: "Critical",
    },
  };

  const config = statusConfig[service.status];
  const StatusIcon = config.icon;

  return (
    <div
      className={`service-health-card health-${service.status.toLowerCase()}`}
      onClick={onClick}
    >
      <div className="service-card-top">
        <div className="service-card-title">
          <div className="service-card-icon">
            <Server size={18} />
          </div>
          <h3>{service.name}</h3>
        </div>

        <div className="service-status-badge">
          <StatusIcon size={14} />
          <span>{config.label}</span>
        </div>
      </div>

      <div className="service-card-metrics">
        <div className="service-metric">
          <span className="service-metric-label">Active incidents</span>
          <strong>{service.activeIncidentCount}</strong>
        </div>

        <div className="service-metric">
          <span className="service-metric-label">Event occurrences</span>
          <strong>{service.totalOccurrences}</strong>
        </div>
      </div>

      <div className="service-card-footer">
        {service.highestSeverity !== null ? (
          <div className="service-severity">
            <AlertTriangle size={14} />
            <span>Highest severity: </span>
            <strong>
              {service.highestSeverity === 4
                ? "Critical"
                : service.highestSeverity === 3
                ? "High"
                : service.highestSeverity === 2
                ? "Medium"
                : "Low"}
            </strong>
          </div>
        ) : (
          <div className="service-no-incidents">
            <CircleCheck size={14} />
            <span>No active incidents</span>
          </div>
        )}
      </div>

      <div className="service-card-bottom">
        <Activity size={14} />
        <span>Incident-based monitoring</span>
      </div>
    </div>
  );
}

export default ServiceHealthCard;
