
import axios from "axios";
import type {
  Incident,
  IncidentActivity,
  IncidentListResponse,
} from "../types/incident";

export interface IngestEventRequest {
  title: string;
  description: string;
  serviceName: string;
  fingerprint: string;
  severity: number;
  occurredAtUtc: string;
}

export interface IngestEventResult {
  incidentId: string;
  isNewIncident: boolean;
  occurrenceCount: number;
  message: string;
}

export interface AssignableUser {
  id: string;
  username: string;
  role: string;
}

const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL,
  headers: {
    "Content-Type": "application/json",
  },
});

// Attach JWT to every API request.
api.interceptors.request.use((config) => {
  const storedSession = sessionStorage.getItem("opspulse-auth");

  if (storedSession) {
    try {
      const session = JSON.parse(storedSession);
      if (session.accessToken) {
        config.headers.Authorization = `Bearer ${session.accessToken}`;
      }
    } catch {
      sessionStorage.removeItem("opspulse-auth");
    }
  }

  return config;
});

export const incidentService = {
  async getIncidents(): Promise<IncidentListResponse> {
    const response = await api.get<IncidentListResponse>("/incidents");
    return response.data;
  },

  async getIncident(id: string): Promise<Incident> {
    const response = await api.get<Incident>(`/incidents/${id}`);
    return response.data;
  },

  async getActivities(id: string): Promise<IncidentActivity[]> {
    const response = await api.get<IncidentActivity[]>(
      `/incidents/${id}/activities`
    );
    return response.data;
  },

  async getUsers(): Promise<AssignableUser[]> {
    const response = await api.get<AssignableUser[]>("/users");
    return response.data;
  },

  async acknowledge(id: string): Promise<void> {
    await api.post(`/incidents/${id}/acknowledge`);
  },

  async investigate(id: string): Promise<void> {
    await api.post(`/incidents/${id}/investigate`);
  },

  async resolve(id: string): Promise<void> {
    await api.post(`/incidents/${id}/resolve`);
  },

  async reopen(id: string): Promise<void> {
    await api.post(`/incidents/${id}/reopen`);
  },

  async assign(id: string, assignee: string): Promise<void> {
    await api.put(`/incidents/${id}/assign`, { assignee });
  },

  async ingestEvent(
    event: IngestEventRequest
  ): Promise<IngestEventResult> {
    const response = await api.post<IngestEventResult>(
      "/incidents/events",
      event
    );

    return response.data;
  },
};
