import { NavLink } from 'react-router-dom';
import './Navbar.css';

function Navbar() {
  return (
    <nav className="navbar">
      <div className="navbar-container">
        <div className="navbar-brand">
          <h2>Sistema de Biblioteca</h2>
        </div>
        <ul className="navbar-menu">
          <li>
            <NavLink to="/books" className={({ isActive }) => isActive ? 'active' : ''}>
              Libros
            </NavLink>
          </li>
          <li>
            <NavLink to="/loans" className={({ isActive }) => isActive ? 'active' : ''}>
              Préstamos
            </NavLink>
          </li>
        </ul>
      </div>
    </nav>
  );
}

export default Navbar;
