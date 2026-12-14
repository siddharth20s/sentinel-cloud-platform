
import { useState, useEffect } from "react";
import {
  CheckCircle2,
  ClipboardCheck,
  RotateCcw,
  UserPlus,
  Zap,
} from "lucide-react";

import { useAuth } from "../../auth/useAuth";
import { incidentService } from "../../services/incidentService";
import type { AssignableUser } from "../../services/incidentService";
import { IncidentStatus } from "../../types/incident";
import type { Incident } from "../../types/incident";

interface IncidentActionsProps {
  incident: Incident;
  onActionComplete: () => Promise<void>;
}

export default function IncidentActions({
  incident,
  onActionComplete,
}: IncidentActionsProps) {
  const { user } = useAuth();
  const canWrite = user?.role === "Admin" || user?.role === "Engineer";

  const [users, setUsers] = useState<AssignableUser[]>([]);
  const [assignee, setAssignee] = useState(incident.assignedTo ?? "");
  const [loadingUsers, setLoadingUsers] = useState(false);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [previousIncidentId, setPreviousIncidentId] = useState(incident.id);
  const [previousAssignedTo, setPreviousAssignedTo] = useState(incident.assignedTo);

  if (
  previousIncidentId !== incident.id ||
  previousAssignedTo !== incident.assignedTo
) {
  setPreviousIncidentId(incident.id);
  setPreviousAssignedTo(incident.assignedTo);
  setAssignee(incident.assignedTo ?? "");
}

  useEffect(() => {
    if (!canWrite) return;

    const loadUsers = async () => {
      try {
        setLoadingUsers(true);
        const result = await incidentService.getUsers();
        setUsers(result);
      } catch (err) {
        console.error("Failed to load users:", err);
        setError("Unable to load assignable users.");
      } finally {
        setLoadingUsers(false);
      }
    };

    void loadUsers();
  }, [canWrite]);



  const execute = async (action: () => Promise<void>) => {
    try {
      setBusy(true);
      setError("");
      await action();
      await onActionComplete();
    } catch (err) {
      console.error(err);
      setError("Action failed. Please try again.");
    } finally {
      setBusy(false);
    }
  };

  const handleAssign = async (
    e: import("react").FormEvent<HTMLFormElement>
  ) => {
    e.preventDefault();

    if (!assignee) {
      setError("Please select an assignee.");
      return;
    }

    await execute(() => incidentService.assign(incident.id, assignee));
  };

  return (
    <div className="incident-actions">
      <h3>Incident Actions</h3>

      {!canWrite ? (
        <p className="action-message">
          You have read-only access. Contact an administrator or engineer
          to modify this incident.
        </p>
      ) : (
        <>
          <div className="action-buttons">
            {incident.status === IncidentStatus.Open && (
              <button
                className="action-button acknowledge"
                disabled={busy}
                onClick={() =>
                  execute(() => incidentService.acknowledge(incident.id))
                }
              >
                <ClipboardCheck size={16} />
                Acknowledge
              </button>
            )}

            {incident.status === IncidentStatus.Acknowledged && (
              <button
                className="action-button investigate"
                disabled={busy}
                onClick={() =>
                  execute(() => incidentService.investigate(incident.id))
                }
              >
                <Zap size={16} />
                Start Investigation
              </button>
            )}

            {incident.status === IncidentStatus.Investigating && (
              <button
                className="action-button resolve"
                disabled={busy}
                onClick={() =>
                  execute(() => incidentService.resolve(incident.id))
                }
              >
                <CheckCircle2 size={16} />
                Resolve Incident
              </button>
            )}

            {incident.status === IncidentStatus.Resolved && (
              <button
                className="action-button reopen"
                disabled={busy}
                onClick={() =>
                  execute(() => incidentService.reopen(incident.id))
                }
              >
                <RotateCcw size={16} />
                Reopen Incident
              </button>
            )}
          </div>

          <form className="assignment-form" onSubmit={handleAssign}>
            <label htmlFor="incident-assignee">Assign incident</label>


            <div className="assignment-input-row">
              <input
                type="text"
                list="assignable-users"
                value={assignee}
                onChange={(e) => setAssignee(e.target.value)}
                placeholder="Search engineer by username..."
                disabled={busy || loadingUsers}
              />

              <datalist id="assignable-users">
                {users.map((item) => (
                  <option
                    key={item.id}
                    value={item.username}
                  >
                    {item.role}
                  </option>
                ))}
              </datalist>

              <button
                type="submit"
                className="action-button assign"
                disabled={
                  busy ||
                  loadingUsers ||
                  !users.some((u) => u.username === assignee)
                }
              >
                <UserPlus size={16} />
                Assign
              </button>
            </div>

          </form>
        </>
      )}

      {busy && <div className="action-message">Processing action...</div>}
      {error && <div className="action-error">{error}</div>}
    </div>
  );
}
