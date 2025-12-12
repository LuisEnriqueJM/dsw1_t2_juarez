import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import type{ CreateBookDto } from '../types';
import { bookService } from '../services/bookService';
import './BookFormPage.css';

function BookFormPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const isEditMode = !!id;

  const [formData, setFormData] = useState<CreateBookDto>({
    title: '',
    author: '',
    isbn: '',
    publishedDate: '',
    totalCopies: 1,
    description: '',
    publisher: '',
  });

  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (isEditMode && id) {
      loadBook(parseInt(id));
    }
  }, [id, isEditMode]);

  const loadBook = async (bookId: number) => {
    try {
      setLoading(true);
      const book = await bookService.getBookById(bookId);
      setFormData({
        title: book.title,
        author: book.author,
        isbn: book.isbn,
        publishedDate: book.publishedDate.split('T')[0],
        totalCopies: book.totalCopies,
        description: book.description,
        publisher: book.publisher,
      });
    } catch (err) {
      setError('Error al cargar el libro');
      console.error('Error loading book:', err);
    } finally {
      setLoading(false);
    }
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) => {
    const { name, value } = e.target;
    setFormData((prev) => ({
      ...prev,
      [name]: name === 'totalCopies' ? parseInt(value) || 0 : value,
    }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);

    if (!formData.title || !formData.author || !formData.isbn) {
      setError('Por favor complete los campos obligatorios');
      return;
    }

    if (formData.totalCopies < 1) {
      setError('El número de copias debe ser al menos 1');
      return;
    }

    try {
      setLoading(true);
      if (isEditMode && id) {
        await bookService.updateBook(parseInt(id), formData);
      } else {
        await bookService.createBook(formData);
      }
      navigate('/books');
    } catch (err) {
      const errorMessage = (err as { response?: { data?: { message?: string } } }).response?.data?.message ||
        `Error al ${isEditMode ? 'actualizar' : 'crear'} el libro`;
      setError(errorMessage);
      console.error('Error saving book:', err);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="book-form-page">
      <div className="form-header">
        <h1>{isEditMode ? 'Editar Libro' : 'Nuevo Libro'}</h1>
        <button className="btn btn-secondary" onClick={() => navigate('/books')}>
          Volver
        </button>
      </div>

      {error && <div className="error-message">{error}</div>}

      <form onSubmit={handleSubmit} className="book-form">
        <div className="form-group">
          <label htmlFor="title">Título *</label>
          <input
            type="text"
            id="title"
            name="title"
            value={formData.title}
            onChange={handleChange}
            required
            maxLength={200}
          />
        </div>

        <div className="form-group">
          <label htmlFor="author">Autor *</label>
          <input
            type="text"
            id="author"
            name="author"
            value={formData.author}
            onChange={handleChange}
            required
            maxLength={200}
          />
        </div>

        <div className="form-group">
          <label htmlFor="isbn">ISBN *</label>
          <input
            type="text"
            id="isbn"
            name="isbn"
            value={formData.isbn}
            onChange={handleChange}
            required
            maxLength={20}
          />
        </div>

        <div className="form-group">
          <label htmlFor="publisher">Editorial</label>
          <input
            type="text"
            id="publisher"
            name="publisher"
            value={formData.publisher}
            onChange={handleChange}
            maxLength={200}
          />
        </div>

        <div className="form-group">
          <label htmlFor="publishedDate">Fecha de Publicación</label>
          <input
            type="date"
            id="publishedDate"
            name="publishedDate"
            value={formData.publishedDate}
            onChange={handleChange}
          />
        </div>

        <div className="form-group">
          <label htmlFor="totalCopies">Número de Copias *</label>
          <input
            type="number"
            id="totalCopies"
            name="totalCopies"
            value={formData.totalCopies}
            onChange={handleChange}
            required
            min="1"
          />
        </div>

        <div className="form-group">
          <label htmlFor="description">Descripción</label>
          <textarea
            id="description"
            name="description"
            value={formData.description}
            onChange={handleChange}
            rows={4}
            maxLength={1000}
          />
        </div>

        <div className="form-actions">
          <button type="submit" className="btn btn-primary" disabled={loading}>
            {loading ? 'Guardando...' : isEditMode ? 'Actualizar' : 'Crear'}
          </button>
          <button
            type="button"
            className="btn btn-secondary"
            onClick={() => navigate('/books')}
            disabled={loading}
          >
            Cancelar
          </button>
        </div>
      </form>
    </div>
  );
}

export default BookFormPage;
