import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export default function Header() {
  const { isLoggedIn, logout } = useAuth();
  return (
    <header className="app-header">
      <Link to="/" className="app-title-link">
        <h1 className="app-title">Support Tickets</h1>
      </Link>
      <div className="header-actions">
        {isLoggedIn ? (
          <>
            <span className="admin-badge">Admin</span>
            <button className="btn btn-ghost btn-sm" onClick={logout}>Logout</button>
          </>
        ) : (
          <Link to="/login" className="btn btn-ghost btn-sm">Admin Login</Link>
        )}
      </div>
    </header>
  );
}
