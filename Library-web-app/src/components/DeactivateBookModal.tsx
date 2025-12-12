import { useState } from 'react';
import type { Book, DeactivateBookDto } from '../types';
import './DeactivateBookModal.css';

interface DeactivateBookModalProps {
  book: Book;
  onClose: () => void;
  onDeactivate: (data: DeactivateBookDto) => Promise<void>;
}

function DeactivateBookModal({ book, onClose, onDeactivate }: DeactivateBookModalProps) {
  const [formData, setFormData] = useState<DeactivateBookDto>({
    bookId: book.id,
    reason: '',
    deactivatedBy: '',
    originalPrice: undefined,
    discountPercentage: undefined,
  });

  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const hasStock = book.availableCopies > 0;

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) => {
    const { name, value } = e.target;

    if (name === 'originalPrice' || name === 'discountPercentage') {
      setFormData((prev) => ({ ...prev, [name]: value ? parseFloat(value) : undefined }));
    } else {
      setFormData((prev) => ({ ...prev, [name]: value }));
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);

    // Validaciones
    if (!formData.reason.trim()) {
      setError('Debe especificar un motivo de baja');
      return;
    }

    if (!formData.deactivatedBy.trim()) {
      setError('Debe especificar quién da de baja el libro');
      return;
    }

    if (hasStock) {
      if (!formData.originalPrice || formData.originalPrice <= 0) {
        setError('Debe especificar un precio original válido para libros con stock');
        return;
      }

      if (!formData.discountPercentage || formData.discountPercentage < 0 || formData.discountPercentage > 100) {
        setError('El porcentaje de descuento debe estar entre 0 y 100');
        return;
      }
    }

    try {
      setLoading(true);
      await onDeactivate(formData);
    } catch (err) {
      const errorMessage = (err as { response?: { data?: { message?: string } } }).response?.data?.message ||
        'Error al dar de baja el libro';
      setError(errorMessage);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal-content" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h2>Dar de Baja Libro</h2>
          <button className="close-button" onClick={onClose}>×</button>
        </div>

        <div className="book-summary">
          <p><strong>Libro:</strong> {book.title}</p>
          <p><strong>Autor:</strong> {book.author}</p>
          <p><strong>ISBN:</strong> {book.isbn}</p>
          <p><strong>Stock disponible:</strong> {book.availableCopies} / {book.totalCopies}</p>
        </div>

        {hasStock && (
          <div className="info-message">
            Este libro tiene stock disponible. Se creará automáticamente un registro de liquidación.
          </div>
        )}

        {error && <div className="error-message">{error}</div>}

        <form onSubmit={handleSubmit}>
          <div className="form-group">
            <label htmlFor="reason">Motivo de Baja *</label>
            <textarea
              id="reason"
              name="reason"
              value={formData.reason}
              onChange={handleChange}
              required
              maxLength={500}
              rows={3}
              placeholder="Describa el motivo por el cual se da de baja este libro"
            />
          </div>

          <div className="form-group">
            <label htmlFor="deactivatedBy">Responsable *</label>
            <input
              type="text"
              id="deactivatedBy"
              name="deactivatedBy"
              value={formData.deactivatedBy}
              onChange={handleChange}
              required
              maxLength={200}
              placeholder="Nombre de quien autoriza la baja"
            />
          </div>

          {hasStock && (
            <>
              <div className="liquidation-section">
                <h3>Información de Liquidación</h3>
                <p className="help-text">
                  Complete la información para la venta de las {book.availableCopies} copias disponibles
                </p>
              </div>

              <div className="form-group">
                <label htmlFor="originalPrice">Precio Original (S/) *</label>
                <input
                  type="number"
                  id="originalPrice"
                  name="originalPrice"
                  value={formData.originalPrice || ''}
                  onChange={handleChange}
                  required={hasStock}
                  min="0.01"
                  step="0.01"
                  placeholder="0.00"
                />
              </div>

              <div className="form-group">
                <label htmlFor="discountPercentage">Descuento (%) *</label>
                <input
                  type="number"
                  id="discountPercentage"
                  name="discountPercentage"
                  value={formData.discountPercentage || ''}
                  onChange={handleChange}
                  required={hasStock}
                  min="0"
                  max="100"
                  step="1"
                  placeholder="0"
                />
              </div>

              {formData.originalPrice && formData.discountPercentage !== undefined && (
                <div className="price-preview">
                  <strong>Precio de Liquidación: </strong>
                  S/ {(formData.originalPrice * (1 - formData.discountPercentage / 100)).toFixed(2)}
                </div>
              )}
            </>
          )}

          <div className="modal-actions">
            <button type="submit" className="btn btn-danger" disabled={loading}>
              {loading ? 'Procesando...' : 'Dar de Baja'}
            </button>
            <button type="button" className="btn btn-secondary" onClick={onClose} disabled={loading}>
              Cancelar
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}

export default DeactivateBookModal;
