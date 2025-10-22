import React, { useEffect, useState } from "react";
import axios from "axios";
import "./App.css";

function App() {
  const [activeTab, setActiveTab] = useState("Invited");
  const [invitedLeads, setInvitedLeads] = useState([]);
  const [acceptedLeads, setAcceptedLeads] = useState([]);

  useEffect(() => {
    fetchLeads();
  }, []);

  const api = axios.create({
    baseURL: "https://localhost:7224/api", // troque se sua API estiver em outra porta
  });

  const fetchLeads = async () => {
    try {
      const invited = await api.get("/Leads/invited");
      const accepted = await api.get("/Leads/accepted");
      setInvitedLeads(invited.data);
      setAcceptedLeads(accepted.data);
    } catch (error) {
      console.error("Erro ao buscar leads:", error);
    }
  };

  const handleAccept = async (id) => {
    try {
      await api.post(`/Leads/${id}/accept`);
      fetchLeads();
    } catch (error) {
      console.error("Erro ao aceitar lead:", error);
    }
  };

  const handleDecline = async (id) => {
    try {
      await api.post(`/Leads/${id}/decline`);
      fetchLeads();
    } catch (error) {
      console.error("Erro ao recusar lead:", error);
    }
  };

  const leads = activeTab === "Invited" ? invitedLeads : acceptedLeads;

  return (
    <div className="container">
      <h1 className="title">Lead Manager</h1>

      <div className="tabs">
        <button
          className={activeTab === "Invited" ? "active" : ""}
          onClick={() => setActiveTab("Invited")}
        >
          Invited
        </button>
        <button
          className={activeTab === "Accepted" ? "active" : ""}
          onClick={() => setActiveTab("Accepted")}
        >
          Accepted
        </button>
      </div>

      {leads.length === 0 ? (
        <p className="no-leads">No leads found.</p>
      ) : (
        leads.map((lead) => (
          <div key={lead.id} className="lead-card">
            <div className="lead-header">
              <div className="avatar">
                {lead.firstName?.charAt(0).toUpperCase() || "?"}
              </div>
              <div>
                <h3>
                  {lead.firstName} {lead.lastName}
                </h3>
                <p className="date">
                  {new Date(lead.dateCreated).toLocaleDateString()} @{" "}
                  {new Date(lead.dateCreated).toLocaleTimeString()}
                </p>
              </div>
            </div>

            <div className="lead-details">
              <p>📍 {lead.suburb}</p>
              <p>🏗️ {lead.category}</p>
              <p>💼 Job ID: {lead.jobId}</p>
              <p>💰 ${lead.price.toFixed(2)} Lead Invitation</p>
            </div>

            <div className="lead-contact">
              <p>
                📞{" "}
                <a href={`tel:${lead.phone}`} className="contact-link">
                  {lead.phone}
                </a>
              </p>
              <p>
                📧{" "}
                <a href={`mailto:${lead.email}`} className="contact-link">
                  {lead.email}
                </a>
              </p>
            </div>

            <p className="description">{lead.description}</p>

            {activeTab === "Invited" && (
              <div className="actions">
                <button className="accept" onClick={() => handleAccept(lead.id)}>
                  Accept
                </button>
                <button className="decline" onClick={() => handleDecline(lead.id)}>
                  Decline
                </button>
              </div>
            )}
          </div>
        ))
      )}
    </div>
  );
}

export default App;
