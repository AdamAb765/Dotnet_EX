# Smart Customer Support System

Full-stack ticket management system built with **ASP.NET Core Minimal API** + **React (Vite)**.

## Project Structure

```
matrix-assignment/
├── backend/TicketSystem.API/   # .NET 10 Minimal API
└── frontend/                   # React 19 + Vite
```

## Running the App

### Backend

```bash
cd backend/TicketSystem.API
dotnet run --launch-profile http
```

API runs at **http://localhost:5005**
Swagger UI: http://localhost:5005/swagger

### Frontend

```bash
cd frontend
npm install
npm run dev
```

App runs at **http://localhost:5173**

## Features

- **Tickets List** — table with status badge, AI summary column, and filterable by status dropdown or text search
- **New Ticket Modal** — creates a ticket and logs a mock confirmation email
- **Ticket Detail** (`/tickets/:id`) — full ticket info, editable status dropdown, resolution text area, Save Changes button
- **Email Notifications** — mock email service logs to console on: ticket created, status changed, resolution updated
- **5 seed tickets** pre-loaded in `Data/dataset.json`

## API Endpoints

| Method | Path | Description |
|--------|------|-------------|
| GET | `/tickets?status=&search=` | List all tickets (filtered) |
| GET | `/tickets/{id}` | Get single ticket |
| POST | `/tickets` | Create new ticket |
| PATCH | `/tickets/{id}` | Update status / resolution |

## Architecture

```
Backend
├── Entities/Ticket.cs          — domain model
├── DTOs/                       — CreateTicketDto, UpdateTicketDto, TicketResponseDto
├── Services/ITicketService.cs  — read/write dataset.json
├── Services/IEmailService.cs   — mock email logging
└── Program.cs                  — Minimal API route registration + DI

Frontend
├── services/api.js             — fetch wrappers for all endpoints
├── components/
│   ├── TicketTable.jsx         — clickable rows
│   ├── NewTicketModal.jsx      — create ticket form
│   └── StatusBadge.jsx         — colored status pill
└── pages/
    ├── TicketsPage.jsx         — list + filters
    └── TicketDetailPage.jsx    — detail view with edit
```
