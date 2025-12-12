import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import type { Book, CreateLoanDto } from '../types';
import { bookService } from '../services/bookService';
import { loanService } from '../services/loanService';
import './LoanFormPage.css';

function LoanFormPage() {
  const navigate = useNavigate();
  const [books, setBooks] = useState<Book[]>([]);
  const [formData, setFormData] = useState<CreateLoanDto>({
    bookId: 0,
    borrowerName: '',
    borrowerEmail: '',
    borrowerPhone: '',
    loanDate: new Date().toISOString().split('T')[0],
    loanDurationDays: 14,
  });

  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [selectedBook, setSelectedBook] = useState<Book | null>(null);
  const [stockWarning, setStockWarning] = useState<string | null>(null);

  useEffect(() => {
    loadBooks();
  }, []);

  const loadBooks = async () => {
    try {
      const data = await bookService.getAllBooks();
      setBooks(data);
    } catch (err) {
      setError('Error al cargar los libros');
      console.error('Error loading books:', err);
    }
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>) => {
    const { name, value } = e.target;

    if (name === 'bookId') {
      const bookId = parseInt(value);
      setFormData((prev) => ({ ...prev, [name]: bookId }));
      const book = books.find((b) => b.id === bookId);
      setSelectedBook(book || null);

      // Verificar stock y mostrar advertencia
      if (book && book.availableCopies === 0) {
        setStockWarning('⚠️ Este libro no tiene stock disponible. No se puede crear el préstamo.');
      } else {
        setStockWarning(null);
      }
    } else if (name === 'loanDurationDays') {
      setFormData((prev) => ({ ...prev, [name]: parseInt(value) || 14 }));
    } else {
      setFormData((prev) => ({ ...prev, [name]: value }));
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);

    if (!formData.bookId) {
      setError('Por favor seleccione un libro');
      return;
    }

    // Validar que el libro tenga stock disponible
    if (selectedBook && selectedBook.availableCopies === 0) {
      setError('No se puede crear el préstamo. El libro seleccionado no tiene stock disponible.');
      return;
    }

    if (!formData.borrowerName || !formData.borrowerEmail) {
      setError('Por favor complete los campos obligatorios');
      return;
    }

    if (formData.loanDurationDays < 1 || formData.loanDurationDays > 90) {
      setError('La duración del préstamo debe estar entre 1 y 90 días');
      return;
    }

    try {
      setLoading(true);
      await loanService.createLoan(formData);
      navigate('/loans');
    } catch (err) {
      let errorMessage = 'Error al crear el préstamo';
      const error = err as { response?: { status?: number; data?: { message?: string } } };

      if (error.response?.status === 400) {
        errorMessage = 'El libro seleccionado no tiene stock disponible';
      } else if (error.response?.data?.message) {
        errorMessage = error.response.data.message;
      }

      setError(errorMessage);
      console.error('Error creating loan:', err);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="loan-form-page">
      <div className="form-header">
        <h1>Nuevo Préstamo</h1>
        <button className="btn btn-secondary" onClick={() => navigate('/loans')}>
          Volver
        </button>
      </div>

      {error && <div className="error-message">{error}</div>}
      {stockWarning && <div className="warning-message">{stockWarning}</div>}

      {books.length === 0 ? (
        <div className="empty-state">
          <p>No hay libros disponibles para préstamo</p>
          <button className="btn btn-primary" onClick={() => navigate('/books')}>
            Ver libros
          </button>
        </div>
      ) : (
        <form onSubmit={handleSubmit} className="loan-form">
          <div className="form-group">
            <label htmlFor="bookId">Libro *</label>
            <select
              id="bookId"
              name="bookId"
              value={formData.bookId}
              onChange={handleChange}
              required
            >
              <option value="">Seleccione un libro</option>
              {books.map((book) => (
                <option key={book.id} value={book.id}>
                  {book.title} - {book.author} (Stock: {book.availableCopies})
                </option>
              ))}
            </select>
          </div>

          {selectedBook && (
            <div className="book-info">
              <h3>Información del libro</h3>
              <p><strong>Título:</strong> {selectedBook.title}</p>
              <p><strong>Autor:</strong> {selectedBook.author}</p>
              <p><strong>ISBN:</strong> {selectedBook.isbn}</p>
              <p><strong>Stock disponible:</strong> {selectedBook.availableCopies} / {selectedBook.totalCopies}</p>
            </div>
          )}

          <div className="form-group">
            <label htmlFor="borrowerName">Nombre del Estudiante *</label>
            <input
              type="text"
              id="borrowerName"
              name="borrowerName"
              value={formData.borrowerName}
              onChange={handleChange}
              required
              maxLength={200}
            />
          </div>

          <div className="form-group">
            <label htmlFor="borrowerEmail">Email del Estudiante *</label>
            <input
              type="email"
              id="borrowerEmail"
              name="borrowerEmail"
              value={formData.borrowerEmail}
              onChange={handleChange}
              required
              maxLength={200}
            />
          </div>

          <div className="form-group">
            <label htmlFor="borrowerPhone">Teléfono del Estudiante</label>
            <input
              type="tel"
              id="borrowerPhone"
              name="borrowerPhone"
              value={formData.borrowerPhone}
              onChange={handleChange}
              maxLength={20}
            />
          </div>

          <div className="form-group">
            <label htmlFor="loanDate">Fecha de Préstamo *</label>
            <input
              type="date"
              id="loanDate"
              name="loanDate"
              value={formData.loanDate}
              onChange={handleChange}
              required
            />
          </div>

          <div className="form-group">
            <label htmlFor="loanDurationDays">Duración del Préstamo (días) *</label>
            <input
              type="number"
              id="loanDurationDays"
              name="loanDurationDays"
              value={formData.loanDurationDays}
              onChange={handleChange}
              required
              min="1"
              max="90"
            />
          </div>

          <div className="form-actions">
            <button type="submit" className="btn btn-primary" disabled={loading}>
              {loading ? 'Creando...' : 'Crear Préstamo'}
            </button>
            <button
              type="button"
              className="btn btn-secondary"
              onClick={() => navigate('/loans')}
              disabled={loading}
            >
              Cancelar
            </button>
          </div>
        </form>
      )}
    </div>
  );
}

export default LoanFormPage;
