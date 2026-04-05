import { useNavigate } from 'react-router-dom';
import StatusBadge from './StatusBadge';
import type { Ticket } from '../types';

interface Props {
  tickets: Ticket[];
  loading: boolean;
}

export default function TicketTable({ tickets, loading }: Props) {
  const navigate = useNavigate();

  if (loading) return <div className="loading">Loading tickets...</div>;
  if (tickets.length === 0) return <div className="empty-state">No tickets found.</div>;

  return (
    <div className="table-wrapper">
      <table className="tickets-table">
        <thead>
          <tr>
            <th>Customer</th>
            <th>Email</th>
            <th>Description</th>
            <th>AI Summary</th>
            <th>Status</th>
            <th>Created</th>
          </tr>
        </thead>
        <tbody>
          {[...tickets].sort((ticket_1, ticket_2) => new Date(ticket_2.createdAt).getTime() - new Date(ticket_1.createdAt).getTime()).map(ticket => (
            <tr
              key={ticket.id}
              className="ticket-row"
              onClick={() => navigate(`/tickets/${ticket.id}`)}
              title="Click to view details"
            >
              <td>{ticket.name}</td>
              <td>{ticket.email}</td>
              <td className="description-cell">{ticket.description}</td>
              <td className="summary-cell">
                {ticket.summary ? ticket.summary : <span className="no-summary">—</span>}
              </td>
              <td><StatusBadge status={ticket.status} /></td>
              <td>{new Date(ticket.createdAt).toLocaleDateString('en-GB')}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
