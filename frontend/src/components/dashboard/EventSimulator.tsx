import { useRef, useState } from "react";
import {
  Activity,
  Play,
  Loader2,
  CheckCircle2,
  AlertCircle,
  Square,
} from "lucide-react";

import {
  incidentService,
  type IngestEventResult,
  type IngestEventRequest,
} from "../../services/incidentService";

type ScenarioEvent = {
  title: string;
  description: string;
  severity: number;
};

type Scenario = {
  id: string;
  name: string;
  description: string;
  fingerprint: string;
  events: ScenarioEvent[];
};

type ExecutionResult = {
  id: number;
  title: string;
  status: "success" | "failed" | "stopped";
  result?: IngestEventResult;
  error?: string;
};

const scenarios: Scenario[] = [
  {
    id: "payment-failure",
    name: "Payment Processing Failure",
    description: "Repeated failures in the payment processing service.",
    fingerprint: "payment-processing-failure",
    events: [
      {
        title: "Payment processing failures detected",
        description: "Payment requests are failing due to an upstream processing error.",
        severity: 4,
      },
      {
        title: "Payment processing failures detected",
        description: "Payment failures continue across multiple requests.",
        severity: 4,
      },
      {
        title: "Payment processing failures detected",
        description: "The payment processing error continues to affect transactions.",
        severity: 4,
      },
      {
        title: "Payment processing failures detected",
        description: "Additional payment failures detected.",
        severity: 4,
      },
      {
        title: "Payment processing failures detected",
        description: "Payment service remains affected.",
        severity: 4,
      },
    ],
  },
  {
    id: "checkout-latency",
    name: "Checkout Latency Spike",
    description: "Repeated latency alerts from the checkout service.",
    fingerprint: "checkout-latency-spike",
    events: [
      {
        title: "Checkout response latency exceeded threshold",
        description: "Checkout response times have exceeded the acceptable latency threshold.",
        severity: 3,
      },
      {
        title: "Checkout response latency exceeded threshold",
        description: "Checkout latency continues to remain above the threshold.",
        severity: 3,
      },
      {
        title: "Checkout response latency exceeded threshold",
        description: "Additional latency measurements exceed the threshold.",
        severity: 3,
      },
      {
        title: "Checkout response latency exceeded threshold",
        description: "Checkout performance degradation persists.",
        severity: 3,
      },
      {
        title: "Checkout response latency exceeded threshold",
        description: "Repeated checkout latency event received.",
        severity: 3,
      },
    ],
  },
  {
    id: "database-failure",
    name: "Database Connection Failure",
    description: "Repeated connection pool exhaustion events.",
    fingerprint: "database-connection-pool-exhausted",
    events: [
      {
        title: "Database connection pool exhausted",
        description: "The service is unable to obtain connections from the database connection pool.",
        severity: 4,
      },
      {
        title: "Database connection pool exhausted",
        description: "Database connection acquisition is still failing.",
        severity: 4,
      },
      {
        title: "Database connection pool exhausted",
        description: "Additional database connection failures detected.",
        severity: 4,
      },
      {
        title: "Database connection pool exhausted",
        description: "The database connection pool remains unavailable.",
        severity: 4,
      },
      {
        title: "Database connection pool exhausted",
        description: "Repeated connection pool exhaustion detected.",
        severity: 4,
      },
    ],
  },
];

const services = ["Payment", "Checkout", "Inventory", "Database"];

const severityLabels: Record<number, string> = {
  1: "Low",
  2: "Medium",
  3: "High",
  4: "Critical",
};

function EventSimulator() {
  const [selectedScenario, setSelectedScenario] = useState(scenarios[0].id);
  const [serviceName, setServiceName] = useState("Payment");

  const [loading, setLoading] = useState(false);
  const [stopping, setStopping] = useState(false);

  const [singleResult, setSingleResult] =
    useState<IngestEventResult | null>(null);

  const [executionResults, setExecutionResults] =
    useState<ExecutionResult[]>([]);

  const [error, setError] = useState("");

  const stopRequested = useRef(false);

  const scenario =
    scenarios.find((item) => item.id === selectedScenario) ??
    scenarios[0];

  const clearResults = () => {
    setSingleResult(null);
    setExecutionResults([]);
    setError("");
  };

  const handleScenarioChange = (scenarioId: string) => {
    setSelectedScenario(scenarioId);
    clearResults();
  };

  const sendEvent = async (
    eventDetails: ScenarioEvent,
    fingerprint: string,
    eventService: string
  ): Promise<IngestEventResult> => {
    const event: IngestEventRequest = {
      title: eventDetails.title,
      description: eventDetails.description,
      serviceName: eventService,
      fingerprint: `${eventService.toLowerCase()}-${fingerprint}`,
      severity: eventDetails.severity,
      occurredAtUtc: new Date().toISOString(),
    };

    return await incidentService.ingestEvent(event);
  };

  const simulateSingleEvent = async () => {
    setLoading(true);
    clearResults();

    try {
      const response = await sendEvent(
        scenario.events[0],
        scenario.fingerprint,
        serviceName
      );

      setSingleResult(response);
    } catch (err) {
      console.error("Event simulation failed:", err);
      setError(
        "Failed to send event. Check whether the OpsPulse API is running."
      );
    } finally {
      setLoading(false);
    }
  };

  const runScenario = async () => {
    setLoading(true);
    setStopping(false);
    stopRequested.current = false;
    clearResults();

    for (let i = 0; i < scenario.events.length; i++) {
      if (stopRequested.current) {
        break;
      }

      const currentEvent = scenario.events[i];

      try {
        const response = await sendEvent(
          currentEvent,
          scenario.fingerprint,
          serviceName
        );

        setExecutionResults((previous) => [
          ...previous,
          {
            id: i + 1,
            title: currentEvent.title,
            status: "success",
            result: response,
          },
        ]);
      } catch (err) {
        console.error(`Scenario event ${i + 1} failed:`, err);

        setExecutionResults((previous) => [
          ...previous,
          {
            id: i + 1,
            title: currentEvent.title,
            status: "failed",
            error: "API request failed",
          },
        ]);

        break;
      }

      if (i < scenario.events.length - 1 && !stopRequested.current) {
        await new Promise((resolve) => setTimeout(resolve, 1000));
      }
    }

    setLoading(false);
    setStopping(false);
  };

  const stopScenario = () => {
    stopRequested.current = true;
    setStopping(true);
  };

  const successfulEvents = executionResults.filter(
    (item) => item.status === "success"
  ).length;

  return (
    <section className="simulator-panel">
      <div className="simulator-header">
        <div className="simulator-heading-icon">
          <Activity size={20} />
        </div>

        <div>
          <h2>Event Playground</h2>
          <p>
            Execute simulated service events and observe incident
            correlation.
          </p>
        </div>
      </div>

      <div className="simulator-controls">
        <div className="simulator-field">
          <label htmlFor="scenario">Scenario</label>

          <select
            id="scenario"
            value={selectedScenario}
            disabled={loading}
            onChange={(e) => handleScenarioChange(e.target.value)}
          >
            {scenarios.map((item) => (
              <option key={item.id} value={item.id}>
                {item.name}
              </option>
            ))}
          </select>
        </div>

        <div className="simulator-field">
          <label htmlFor="service">Service</label>

          <select
            id="service"
            value={serviceName}
            disabled={loading}
            onChange={(e) => {
              setServiceName(e.target.value);
              clearResults();
            }}
          >
            {services.map((service) => (
              <option key={service} value={service}>
                {service}
              </option>
            ))}
          </select>
        </div>
      </div>

      <div className="scenario-description">
        <strong>{scenario.name}</strong>
        <p>{scenario.description}</p>
        <span>
          {scenario.events.length} events · 1-second interval ·{" "}
          {severityLabels[scenario.events[0].severity]}
        </span>
      </div>

      <div className="simulator-actions">
        <button
          className="simulate-button"
          onClick={runScenario}
          disabled={loading}
        >
          {loading ? (
            <>
              <Loader2 size={17} className="simulator-spinner" />
              Running Scenario...
            </>
          ) : (
            <>
              <Play size={17} />
              Run Scenario
            </>
          )}
        </button>

        <button
          className="simulate-button secondary-simulate-button"
          onClick={simulateSingleEvent}
          disabled={loading}
        >
          <Activity size={17} />
          Send Single Event
        </button>

        {loading && (
          <button
            className="simulate-button stop-scenario-button"
            onClick={stopScenario}
          >
            <Square size={16} />
            {stopping ? "Stopping..." : "Stop"}
          </button>
        )}
      </div>

      {loading && (
        <div className="scenario-progress">
          <Loader2 size={16} className="simulator-spinner" />
          <span>
            Sending {successfulEvents + 1} of {scenario.events.length} events...
          </span>
        </div>
      )}

      {executionResults.length > 0 && (
        <div className="scenario-results">
          <div className="scenario-results-header">
            <h3>Execution Results</h3>
            <span>
              {successfulEvents}/{scenario.events.length} completed
            </span>
          </div>

          {executionResults.map((item) => (
            <div
              key={item.id}
              className={`scenario-event-result ${
                item.status === "success"
                  ? "result-new"
                  : "result-error"
              }`}
            >
              {item.status === "success" ? (
                <CheckCircle2 size={18} />
              ) : (
                <AlertCircle size={18} />
              )}

              <div className="scenario-event-content">
                <strong>
                  Event {item.id}: {item.title}
                </strong>

                {item.result && (
                  <>
                    <p>
                      {item.result.isNewIncident
                        ? "New incident created"
                        : "Correlated with existing incident"}
                    </p>

                    <span>
                      Occurrence count: {item.result.occurrenceCount}
                    </span>

                    <span className="simulator-incident-id">
                      Incident ID: {item.result.incidentId}
                    </span>
                  </>
                )}

                {item.error && <p>{item.error}</p>}
              </div>
            </div>
          ))}

          {!loading && successfulEvents > 0 && (
            <div className="scenario-completion">
              <CheckCircle2 size={18} />
              Scenario execution finished: {successfulEvents} event(s) sent.
            </div>
          )}
        </div>
      )}

      {singleResult && (
        <div
          className={`simulator-result ${
            singleResult.isNewIncident
              ? "result-new"
              : "result-correlated"
          }`}
        >
          <CheckCircle2 size={19} />

          <div className="simulator-result-content">
            <strong>
              {singleResult.isNewIncident
                ? "New incident created"
                : "Event correlated"}
            </strong>

            <p>{singleResult.message}</p>

            <span>
              Occurrence count: {singleResult.occurrenceCount}
            </span>

            <span className="simulator-incident-id">
              Incident ID: {singleResult.incidentId}
            </span>
          </div>
        </div>
      )}

      {error && (
        <div className="simulator-result result-error">
          <AlertCircle size={19} />

          <div className="simulator-result-content">
            <strong>Simulation failed</strong>
            <p>{error}</p>
          </div>
        </div>
      )}
    </section>
  );
}

export default EventSimulator;
