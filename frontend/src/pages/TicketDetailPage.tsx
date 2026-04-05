import { useState, useEffect } from 'react';
import { useParams, useNavigate, Link } from 'react-router-dom';
import { getTicketById, updateTicket } from '../services/api';
import StatusBadge from '../components/StatusBadge';
import { useAuth } from '../context/AuthContext';
import type { Ticket, TicketStatus } from '../types';

const STATUSES: TicketStatus[] = ['New', 'In Progress', 'Resolved', 'Closed'];

export default function TicketDetailPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const { isLoggedIn } = useAuth();

  const [ticket, setTicket] = useState<Ticket | null>(null);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');

  const [status, setStatus] = useState<TicketStatus>('New');
  const [resolution, setResolution] = useState('');

  useEffect(() => {
    loadTicketInfo();
  }, [id]);

  async function loadTicketInfo() {
    try {
      const data = await getTicketById(id!);
      setTicket(data);
      setStatus(data.status);
      setResolution(data.resolution ?? '');
    } catch {
      setError('Ticket not found.');
    } finally {
      setLoading(false);
    }
  }

  async function handleSave() {
    setSaving(true);
    setError('');
    setSuccess('');
    try {
      const updated = await updateTicket(id!, { status, resolution: resolution || null });
      setTicket(updated);
      setStatus(updated.status);
      setResolution(updated.resolution ?? '');
      setSuccess('Ticket updated successfully.');
    } catch (e) {
      const msg = e instanceof Error ? e.message : '';
      setError(msg === 'Unauthorized' ? 'Session expired — please log in again.' : 'Failed to save changes.');
    } finally {
      setSaving(false);
    }
  }

  if (loading) return <div className="loading">Loading ticket...</div>;

  if (!ticket) return (
    <div className="page">
      <button className="btn btn-ghost back-btn" onClick={() => navigate('/')}>← Back</button>
      <p className="error-msg">{error ?? "Unknown error occurred"}</p>
    </div>
  );

  return (
    <div className="page">
      <button className="btn btn-ghost back-btn" onClick={() => navigate('/')}>← Back to Tickets</button>

      <div className="detail-card">
        <div className="detail-header">
          <div>
            <h1>Ticket #{ticket!.id.slice(0, 8)}...</h1>
            <p className="detail-meta">
              Created {new Date(ticket!.createdAt).toLocaleString()} &nbsp;·&nbsp;
              Updated {new Date(ticket!.updatedAt).toLocaleString()}
            </p>
          </div>
          <StatusBadge status={ticket!.status} />
        </div>

        <section className="detail-section">
          <h2>Customer Details</h2>
          <div className="detail-row">
            <span className="detail-label">Name</span>
            <span>{ticket!.name}</span>
          </div>
          <div className="detail-row">
            <span className="detail-label">Email</span>
            <span>{ticket!.email}</span>
          </div>
        </section>

        <section className="detail-section">
          <h2>Issue</h2>
          <p className="detail-text">{ticket!.description}</p>
        </section>

        {ticket!.summary && (
          <section className="detail-section summary-section">
            <h2>AI Summary</h2>
            <p className="detail-text">{ticket!.summary}</p>
          </section>
        )}

        {ticket!.resolution && !isLoggedIn && (
          <section className="detail-section">
            <h2>Resolution</h2>
            <p className="detail-text">{ticket!.resolution}</p>
          </section>
        )}

        {isLoggedIn ? (
          <>
            <section className="detail-section">
              <h2>Manage Ticket</h2>
              <div className="form-group">
                <label htmlFor="status">Status</label>
                <select
                  id="status"
                  className="status-select"
                  value={status}
                  onChange={e => setStatus(e.target.value as TicketStatus)}
                >
                  {STATUSES.map(s => (
                    <option key={s} value={s}>{s}</option>
                  ))}
                </select>
              </div>
              <div className="form-group">
                <label htmlFor="resolution">Resolution</label>
                <textarea
                  id="resolution"
                  value={resolution}
                  onChange={e => setResolution(e.target.value)}
                  placeholder="Add resolution details here..."
                  rows={4}
                />
              </div>
            </section>

            {error && <p className="error-msg" style={{ padding: '0 2rem' }}>{error}</p>}
            {success && <p className="success-msg" style={{ padding: '0 2rem' }}>{success}</p>}

            <div className="detail-footer">
              <button className="btn btn-primary" onClick={handleSave} disabled={saving}>
                {saving ? 'Saving...' : 'Save Changes'}
              </button>
            </div>
          </>
        ) : (
          <div className="login-prompt">
            <p>You must be logged in as an admin to edit this ticket.</p>
            <Link to="/login" className="btn btn-primary">Sign In</Link>
          </div>
        )}
      </div>
    </div>
  );
}
