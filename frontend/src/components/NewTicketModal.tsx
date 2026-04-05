import { useState } from 'react';
import { createTicket } from '../services/api';
import type { Ticket, CreateTicketDTO } from '../types';

interface Props {
  onClose: () => void;
  onCreated: (ticket: Ticket) => void;
}

export default function NewTicketModal({ onClose, onCreated }: Props) {
  const [form, setForm] = useState<CreateTicketDTO>({ name: '', email: '', description: '' });
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  function handleChange(e: { target: { name: string; value: string } }) {
    setForm(prev => ({ ...prev, [e.target.name]: e.target.value }));
  }

  async function handleSubmit() {
    setError('');
    if (!form.name.trim() || !form.email.trim() || !form.description.trim()) {
      setError('All fields are required.');
      return;
    }
    setLoading(true);
    try {
      const ticket = await createTicket(form);
      onCreated(ticket);
    } catch {
      setError('Failed to create ticket. Please try again.');
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal" onClick={e => e.stopPropagation()}>
        <div className="modal-header">
          <h2>New Support Ticket</h2>
          <button className="close-btn" onClick={onClose}>✕</button>
        </div>
        <form onSubmit={e => { e.preventDefault(); handleSubmit(); }}>
          <div className="form-group">
            <label htmlFor="name">Full Name</label>
            <input
              id="name"
              name="name"
              type="text"
              value={form.name}
              onChange={handleChange}
              placeholder="John Doe"
              autoFocus
            />
          </div>
          <div className="form-group">
            <label htmlFor="email">Email Address</label>
            <input
              id="email"
              name="email"
              type="email"
              value={form.email}
              onChange={handleChange}
              placeholder="john@example.com"
            />
          </div>
          <div className="form-group">
            <label htmlFor="description">Issue Description</label>
            <textarea
              id="description"
              name="description"
              value={form.description}
              onChange={handleChange}
              placeholder="Describe your issue..."
              rows={4}
            />
          </div>
          {error && <p className="error-msg">{error}</p>}
          <div className="modal-footer">
            <button type="button" className="btn btn-secondary" onClick={onClose}>Cancel</button>
            <button type="submit" className="btn btn-primary" disabled={loading}>
              {loading ? 'Submitting...' : 'Submit Ticket'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
