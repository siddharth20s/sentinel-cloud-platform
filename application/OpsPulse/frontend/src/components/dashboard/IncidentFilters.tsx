
interface IncidentFiltersProps {
  search: string;
  selectedSeverity: string;
  selectedStatus: string;
  onSearchChange: (value: string) => void;
  onSeverityChange: (value: string) => void;
  onStatusChange: (value: string) => void;
}

export default function IncidentFilters({
  search,
  selectedSeverity,
  selectedStatus,
  onSearchChange,
  onSeverityChange,
  onStatusChange,
}: IncidentFiltersProps) {
  return (
    <div className="filters">
      <input
        type="text"
        placeholder="Search incidents..."
        value={search}
        onChange={(e) => onSearchChange(e.target.value)}
      />

      <select
        value={selectedSeverity}
        onChange={(e) => onSeverityChange(e.target.value)}
      >
        <option value="All">All Severities</option>
        <option value="Critical">Critical</option>
        <option value="High">High</option>
        <option value="Medium">Medium</option>
        <option value="Low">Low</option>
      </select>

      <select
        value={selectedStatus}
        onChange={(e) => onStatusChange(e.target.value)}
      >
        <option value="All">All Statuses</option>
        <option value="Open">Open</option>
        <option value="Acknowledged">Acknowledged</option>
        <option value="Investigating">Investigating</option>
        <option value="Resolved">Resolved</option>
      </select>
    </div>
  );
}
