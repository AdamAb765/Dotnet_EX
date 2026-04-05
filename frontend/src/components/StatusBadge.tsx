import type { TicketStatus } from '../types';

interface Props {
  status: TicketStatus;
}

export default function StatusBadge({ status }: Props) {
  const cls: Record<TicketStatus, string> = {
    'New': 'badge badge-new',
    'In Progress': 'badge badge-progress',
    'Resolved': 'badge badge-resolved',
    'Closed': 'badge badge-closed',
  };

  return <span className={cls[status] ?? 'badge'}>{status}</span>;
}
