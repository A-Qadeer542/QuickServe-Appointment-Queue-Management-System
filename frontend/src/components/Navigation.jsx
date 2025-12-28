import { NavLink } from 'react-router-dom';

const links = [
  { to: '/dashboard', label: "Today's Appointments" },
  { to: '/appointments', label: 'All Appointments' },
  { to: '/services/new', label: 'Create Service' },
  { to: '/appointments/new', label: 'Book Appointment' },
];

function Navigation() {
  return (
    <nav className="sidebar">
      <div className="brand">QuickServe</div>
      <div className="nav-links">
        {links.map((link) => (
          <NavLink
            key={link.to}
            to={link.to}
            className={({ isActive }) => (isActive ? 'nav-link active' : 'nav-link')}
          >
            {link.label}
          </NavLink>
        ))}
      </div>
    </nav>
  );
}

export default Navigation;

