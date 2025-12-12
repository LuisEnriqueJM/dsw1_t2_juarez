import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import type { Loan } from '../types';
import { LoanStatus } from '../types';
import { loanService } from '../services/loanService';
import './LoansPage.css';

function LoansPage() {
  const [loans, setLoans] = useState<Loan[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const navigate = useNavigate();

  useEffect(() => {
    loadLoans();
  }, []);

  const loadLoans = async () => {
    try {
      setLoading(true);
      setError(null);
      const data = await loanService.getAllLoans();
      setLoans(data);
    } catch (err) {
      setError('Error al cargar los préstamos. Verifica que el servidor esté ejecutándose.');
      console.error('Error loading loans:', err);
    } finally {
      setLoading(false);
    }
  };

  const handleReturn = async (id: number) => {
    if (!window.confirm('¿Confirmar devolución de este préstamo?')) {
      return;
    }

    try {
      await loanService.returnLoan(id);
      await loadLoans();
    } catch (err) {
      const errorMessage = (err as { response?: { data?: { message?: string } } }).response?.data?.message || 'Error al procesar la devolución';
      alert(errorMessage);
      console.error('Error returning loan:', err);
    }
  };

  const getStatusText = (status: LoanStatus): string => {
    switch (status) {
      case LoanStatus.Active:
        return 'Activo';
      case LoanStatus.Returned:
        return 'Devuelto';
      case LoanStatus.Overdue:
        return 'Vencido';
      default:
        return 'Desconocido';
    }
  };

  const getStatusClass = (status: LoanStatus): string => {
    switch (status) {
      case LoanStatus.Active:
        return 'status-active';
      case LoanStatus.Returned:
        return 'status-returned';
      case LoanStatus.Overdue:
        return 'status-overdue';
      default:
        return '';
    }
  };

  const formatDate = (dateString: string): string => {
    const date = new Date(dateString);
    return date.toLocaleDateString('es-ES', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
    });
  };

  const activeLoans = loans.filter((loan) => loan.status !== LoanStatus.Returned);

  if (loading) {
    return <div className="loading">Cargando préstamos...</div>;
  }

  if (error) {
    return (
      <div className="error-container">
        <p className="error">{error}</p>
        <button onClick={loadLoans}>Reintentar</button>
      </div>
    );
  }

  return (
    <div className="loans-page">
      <div className="page-header">
        <h1>Gestión de Préstamos</h1>
        <button className="btn btn-primary" onClick={() => navigate('/loans/new')}>
          Nuevo Préstamo
        </button>
      </div>

      {activeLoans.length === 0 ? (
        <div className="empty-state">
          <p>No hay préstamos activos</p>
          <button className="btn btn-primary" onClick={() => navigate('/loans/new')}>
            Registrar primer préstamo
          </button>
        </div>
      ) : (
        <div className="table-container">
          <table className="loans-table">
            <thead>
              <tr>
                <th>Libro</th>
                <th>Estudiante</th>
                <th>Fecha de Préstamo</th>
                <th>Fecha de Vencimiento</th>
                <th>Estado</th>
                <th>Acciones</th>
              </tr>
            </thead>
            <tbody>
              {activeLoans.map((loan) => (
                <tr key={loan.id}>
                  <td>{loan.bookTitle}</td>
                  <td>
                    <div className="borrower-info">
                      <strong>{loan.borrowerName}</strong>
                      <small>{loan.borrowerEmail}</small>
                    </div>
                  </td>
                  <td>{formatDate(loan.loanDate)}</td>
                  <td>{formatDate(loan.dueDate)}</td>
                  <td>
                    <span className={`status-badge ${getStatusClass(loan.status)}`}>
                      {getStatusText(loan.status)}
                    </span>
                  </td>
                  <td className="actions">
                    {loan.status === LoanStatus.Active && (
                      <button
                        className="btn btn-sm btn-success"
                        onClick={() => handleReturn(loan.id)}
                      >
                        Devolver
                      </button>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}

export default LoansPage;
