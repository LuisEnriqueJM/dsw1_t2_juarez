import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import type { Book, DeactivateBookDto } from '../types';
import { bookService } from '../services/bookService';
import { bookDeactivationService } from '../services/bookDeactivationService';
import DeactivateBookModal from '../components/DeactivateBookModal';
import './BooksPage.css';

function BooksPage() {
  const [books, setBooks] = useState<Book[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [bookToDeactivate, setBookToDeactivate] = useState<Book | null>(null);
  const navigate = useNavigate();

  useEffect(() => {
    loadBooks();
  }, []);

  const loadBooks = async () => {
    try {
      setLoading(true);
      setError(null);
      const data = await bookService.getAllBooks();
      setBooks(data);
    } catch (err) {
      setError('Error al cargar los libros. Verifica que el servidor esté ejecutándose.');
      console.error('Error loading books:', err);
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async (id: number) => {
    if (!window.confirm('¿Está seguro de eliminar este libro?')) {
      return;
    }

    try {
      await bookService.deleteBook(id);
      await loadBooks();
    } catch (err) {
      const errorMessage = (err as { response?: { data?: { message?: string } } }).response?.data?.message ||
        'Error al eliminar el libro. Puede que tenga préstamos activos.';
      alert(errorMessage);
      console.error('Error deleting book:', err);
    }
  };

  const handleDeactivate = async (deactivateDto: DeactivateBookDto) => {
    try {
      const result = await bookDeactivationService.deactivateBook(deactivateDto);

      // Mostrar mensaje de éxito
      let message = `Libro dado de baja exitosamente.`;
      if (result.liquidation) {
        message += `\n\nLiquidación creada:\n- Stock: ${result.liquidation.remainingStock} copias\n- Precio de liquidación: S/ ${result.liquidation.liquidationPrice.toFixed(2)}`;
      }
      alert(message);

      setBookToDeactivate(null);
      await loadBooks();
    } catch (err) {
      throw err; // Re-lanzar para que el modal lo maneje
    }
  };

  if (loading) {
    return <div className="loading">Cargando libros...</div>;
  }

  if (error) {
    return (
      <div className="error-container">
        <p className="error">{error}</p>
        <button onClick={loadBooks}>Reintentar</button>
      </div>
    );
  }

  return (
    <div className="books-page">
      <div className="page-header">
        <h1>Gestión de Libros</h1>
        <button className="btn btn-primary" onClick={() => navigate('/books/new')}>
          Nuevo Libro
        </button>
      </div>

      {books.length === 0 ? (
        <div className="empty-state">
          <p>No hay libros registrados</p>
          <button className="btn btn-primary" onClick={() => navigate('/books/new')}>
            Registrar primer libro
          </button>
        </div>
      ) : (
        <div className="table-container">
          <table className="books-table">
            <thead>
              <tr>
                <th>Título</th>
                <th>Autor</th>
                <th>ISBN</th>
                <th>Stock Disponible</th>
                <th>Acciones</th>
              </tr>
            </thead>
            <tbody>
              {books.map((book) => (
                <tr key={book.id}>
                  <td>{book.title}</td>
                  <td>{book.author}</td>
                  <td>{book.isbn}</td>
                  <td>
                    <span className={book.availableCopies > 0 ? 'stock-available' : 'stock-unavailable'}>
                      {book.availableCopies} / {book.totalCopies}
                    </span>
                  </td>
                  <td className="actions">
                    <button
                      className="btn btn-sm btn-secondary"
                      onClick={() => navigate(`/books/edit/${book.id}`)}
                    >
                      Editar
                    </button>
                    {book.isActive ? (
                      <button
                        className="btn btn-sm btn-warning"
                        onClick={() => setBookToDeactivate(book)}
                      >
                        Dar de Baja
                      </button>
                    ) : (
                      <span className="badge-inactive">Inactivo</span>
                    )}
                    <button
                      className="btn btn-sm btn-danger"
                      onClick={() => handleDelete(book.id)}
                    >
                      Eliminar
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {bookToDeactivate && (
        <DeactivateBookModal
          book={bookToDeactivate}
          onClose={() => setBookToDeactivate(null)}
          onDeactivate={handleDeactivate}
        />
      )}
    </div>
  );
}

export default BooksPage;
