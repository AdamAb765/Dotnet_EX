import { useState, useEffect, type ChangeEvent } from 'react';
import { getTickets } from '../services/api';
import TicketTable from '../components/TicketTable';
import NewTicketModal from '../components/NewTicketModal';
import type { Ticket, TicketStatus } from '../types';

const STATUSES: Array<TicketStatus | ''> = ['', 'New', 'In Progress', 'Resolved', 'Closed'];

export default function TicketsPage() {
  const [tickets, setTickets] = useState<Ticket[]>([]);
  const [loading, setLoading] = useState(true);
  const [status, setStatus] = useState<TicketStatus | ''>('');
  const [search, setSearch] = useState('');
  const [searchInput, setSearchInput] = useState('');
  const [showModal, setShowModal] = useState(false);
  const [error, setError] = useState('');

  useEffect(() => {
    fetchTickets();
  }, [status, search]);

  const fetchTickets = async () => {
    setLoading(true);
    setError('');
    try {
      const data = await getTickets(status || undefined, search || undefined);
      setTickets(data);
    } catch {
      setError('Failed to load tickets.');
    } finally {
      setLoading(false);
    }
  };

  function handleSearch(e: ChangeEvent) {
    e.preventDefault();
    setSearch(searchInput);
  }

  function handleTicketCreated(ticket: Ticket) {
    setShowModal(false);
    setTickets(prev => [ticket, ...prev]);
  }

  return (
    <div className="page">
      <div className="page-header">
        <h1>Support Tickets</h1>
        <button className="btn btn-primary" onClick={() => setShowModal(true)}>
          + New Ticket
        </button>
      </div>

      <div className="filters">
        <form onSubmit={handleSearch} className="search-form">
          <input
            type="text"
            value={searchInput}
            onChange={e => setSearchInput(e.target.value)}
            placeholder="Search by name or description..."
            className="search-input"
          />
          <button type="submit" className="btn btn-secondary">Search</button>
          {search && (
            <button
              type="button"
              className="btn btn-danger"
              onClick={() => { setSearch(''); setSearchInput(''); }}
            >
              Clear
            </button>
          )}
        </form>

        <select
          className="status-select"
          value={status}
          onChange={e => setStatus(e.target.value as TicketStatus | '')}
        >
          {STATUSES.map(s => (
            <option key={s} value={s}>{s || 'All Statuses'}</option>
          ))}
        </select>
      </div>

      {error && <p className="error-msg">{error}</p>}

      <TicketTable tickets={tickets} loading={loading} />

      {showModal && (
        <NewTicketModal
          onClose={() => setShowModal(false)}
          onCreated={handleTicketCreated}
        />
      )}
    </div>
  );
}
