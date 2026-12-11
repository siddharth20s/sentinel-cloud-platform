
import { Server, Activity } from "lucide-react";

import type { Incident } from "../../types/incident";
import { getServiceHealth } from "../../utils/serviceHealth";
import ServiceHealthCard from "./ServiceHealthCard";

type Props = {
  incidents: Incident[];
};

function ServicesPage({ incidents }: Props) {
  const services = getServiceHealth(incidents);

  const healthyCount = services.filter(
    (service) => service.status === "Healthy"
  ).length;

  const affectedCount = services.filter(
    (service) => service.status !== "Healthy"
  ).length;

  return (
    <>
      <div className="page-heading">
        <div>
          <div className="eyebrow">SERVICE MONITORING</div>
          <h1>Service Health</h1>
          <p>
            Health status derived from active incidents across monitored services.
          </p>
        </div>

        <div className="updated-label">
          <Activity size={15} />
          Incident-based health
        </div>
      </div>

      <div className="services-summary">
        <div className="services-summary-card">
          <div className="services-summary-icon">
            <Server size={19} />
          </div>
          <div>
            <span>Monitored services</span>
            <strong>{services.length}</strong>
          </div>
        </div>

        <div className="services-summary-card">
          <div className="services-summary-icon healthy-summary-icon">
            <Activity size={19} />
          </div>
          <div>
            <span>Healthy</span>
            <strong>{healthyCount}</strong>
          </div>
        </div>

        <div className="services-summary-card">
          <div className="services-summary-icon affected-summary-icon">
            <Activity size={19} />
          </div>
          <div>
            <span>Affected</span>
            <strong>{affectedCount}</strong>
          </div>
        </div>
      </div>

      <section className="services-grid">
        {services.map((service) => (
          <ServiceHealthCard
            key={service.name}
            service={service}
          />
        ))}
      </section>

      <div className="services-disclaimer">
        <Activity size={16} />
        <p>
          Service health is calculated from active incidents in OpsPulse.
          This page does not currently use live infrastructure health checks
          or telemetry.
        </p>
      </div>
    </>
  );
}

export default ServicesPage;
