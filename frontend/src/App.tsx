
import { useState } from "react";
import ServicesPage from "./components/services/ServicesPage";

import EventSimulator from "./components/dashboard/EventSimulator";
import DashboardStats from "./components/dashboard/DashboardStats";
import IncidentFilters from "./components/dashboard/IncidentFilters";
import IncidentTable from "./components/dashboard/IncidentTable";
import IncidentDetailsModal from "./components/incidents/IncidentDetailsModal";

import { useAuth } from "./auth/AuthContext";
import LoginPage from "./pages/LoginPage";

import {
  Activity,
  Clock3,
  RefreshCw,
  Server,
  FlaskConical,
  LogOut,

} from "lucide-react";

import { useIncidentDashboard } from "./hooks/useIncidentDashboard";

import "./App.css";

type Page = "overview" | "services" | "playground";

function AuthenticatedApp() {
  const [activePage, setActivePage] = useState<Page>("overview");
  const { user, logout } = useAuth();

  const {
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
  } = useIncidentDashboard();

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="brand">
          <div className="brand-icon">
            <Activity size={23} />
          </div>

          <div>
            <h2>OpsPulse</h2>
            <span>OPERATIONS CENTER</span>
          </div>
        </div>

        <div className="nav-section">WORKSPACE</div>

        <div
          className={`nav-item ${activePage === "overview" ? "active" : ""}`}
          onClick={() => setActivePage("overview")}
        >
          <Activity size={18} />
          <span>Incidents</span>
          <span className="nav-count">{openCount}</span>
        </div>

        <div
          className={`nav-item ${activePage === "services" ? "active" : ""}`}
          onClick={() => setActivePage("services")}
        >
          <Server size={18} />
          <span>Services</span>
        </div>

        <div className="nav-item">
          <Clock3 size={18} />
          <span>Activity timeline</span>
        </div>

        <div className="nav-section">DEVELOPMENT</div>

        <div
          className={`nav-item ${
            activePage === "playground" ? "active" : ""
          }`}
          onClick={() => setActivePage("playground")}
        >
          <FlaskConical size={18} />
          <span>Event Playground</span>
        </div>

        <div className="sidebar-bottom">

          <div className="user-profile">
            <div className="avatar">
              {user?.username.charAt(0).toUpperCase()}
            </div>

            <div>
              <strong>{user?.username.toUpperCase()}</strong>
              <small>{user?.role}</small>
            </div>

            <button
              className="logout-button"
              onClick={logout}
              title="Sign out"
              aria-label="Sign out"
            >
              <LogOut size={18} />
            </button>
          </div>
        </div>
      </aside>

      <main className="main-content">
        <header className="topbar">
          <div>
            <span className="breadcrumb">Workspace / </span>
            <strong>
              {activePage === "overview"
                ? "Incident Management"
                : activePage === "services"
                  ? "Service Health"
                  : "Event Playground"}
            </strong>
          </div>

          <div className="topbar-right">
            <span className={`live-indicator ${connectionState.toLowerCase()}`}>
              {/* <span className="status-dot"></span> */}
              {connectionState === "Connected"
                ? "LIVE MONITORING with SignalR"
                : connectionState.toUpperCase()}
            </span>

            {activePage === "overview" && (
              <button
                className="refresh-button"
                onClick={loadIncidents}
                title="Refresh incidents"
              >
                <RefreshCw size={17} />
                Refresh
              </button>
            )}
          </div>
        </header>

        <section className="page-content">
          {activePage === "overview" ? ( 
            <>
              <div className="page-heading">
                <div>
                  <div className="eyebrow">OPERATIONS OVERVIEW</div>
                  <h1>Incident Dashboard</h1>
                  <p>
                    Monitor, investigate and manage service disruptions.
                  </p>
                </div>

                <div className="updated-label">
                  <span className="status-dot"></span>
                  Data from OpsPulse API
                </div>
              </div>

              <DashboardStats incidents={incidents} />

              <section className="incident-panel">
                <div className="panel-heading">
                  <div>
                    <h2>All Incidents</h2>
                    <p>
                      {filteredIncidents.length} incidents displayed
                    </p>
                  </div>

                  <IncidentFilters
                    search={search}
                    selectedSeverity={selectedSeverity}
                    selectedStatus={selectedStatus}
                    onSearchChange={setSearch}
                    onSeverityChange={setSelectedSeverity}
                    onStatusChange={setSelectedStatus}
                  />
                </div>

                <IncidentTable
                  incidents={filteredIncidents}
                  loading={loading}
                  error={error}
                  getSlaLabel={getSlaLabel}
                  onIncidentClick={openIncidentDetails}
                />
              </section>

              {selectedIncident && (
                <IncidentDetailsModal
                  incident={selectedIncident}
                  activities={activities}
                  activityLoading={activityLoading}
                  activityError={activityError}
                  getSlaLabel={getSlaLabel}
                  onActionComplete={refreshSelectedIncident}
                  onClose={closeIncidentDetails}
                />
              )}
            </>
          ) : activePage === "services" ? (
             <ServicesPage incidents={incidents} />
          ) : (
            <>
              <div className="page-heading">
                <div>
                  <div className="eyebrow">DEVELOPMENT TOOLS</div>
                  <h1>Event Playground</h1>
                  <p>
                    Generate simulated service events and observe
                    incident creation, correlation and real-time updates.
                  </p>
                </div>
              </div>

              <EventSimulator />
            </>
          )}

          <footer className="dashboard-footer">
            <span>OpsPulse Incident Management Platform</span>
            <span>
              {activePage === "overview"
                ? "Real-time operations visibility"
                : activePage === "services"
                  ? "Service health visibility"
                  : "Event simulation environment"}
            </span>
          </footer>
        </section>
      </main>
    </div>
  );
}

function App() {
  const { isAuthenticated } = useAuth();

  if (!isAuthenticated) {
    return <LoginPage />;
  }

  return <AuthenticatedApp />;
}

export default App;