using AutoMapper;
using Library.Application.DTOs;
using Library.Domain.Entities;
using Library.Domain.Ports.Out;

namespace Library.Application.Services;

public class BookService : IBookService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public BookService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
    {
        var books = await _unitOfWork.BookRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<BookDto>>(books);
    }

    public async Task<BookDto?> GetBookByIdAsync(int id)
    {
        var book = await _unitOfWork.BookRepository.GetByIdAsync(id);
        return book == null ? null : _mapper.Map<BookDto>(book);
    }

    public async Task<BookDto?> GetBookByISBNAsync(string isbn)
    {
        var book = await _unitOfWork.BookRepository.GetByISBNAsync(isbn);
        return book == null ? null : _mapper.Map<BookDto>(book);
    }

    public async Task<IEnumerable<BookDto>> GetAvailableBooksAsync()
    {
        var books = await _unitOfWork.BookRepository.GetAvailableBooksAsync();
        return _mapper.Map<IEnumerable<BookDto>>(books);
    }

    public async Task<IEnumerable<BookDto>> SearchBooksAsync(string searchTerm)
    {
        var books = await _unitOfWork.BookRepository.SearchByTitleOrAuthorAsync(searchTerm);
        return _mapper.Map<IEnumerable<BookDto>>(books);
    }

    public async Task<BookDto> CreateBookAsync(CreateBookDto createBookDto)
    {
        // Validar que el ISBN no exista
        var existingBook = await _unitOfWork.BookRepository.GetByISBNAsync(createBookDto.ISBN);
        if (existingBook != null)
        {
            throw new InvalidOperationException($"Un libro con el ISBN {createBookDto.ISBN} ya existe.");
        }

        // Validar que TotalCopies sea mayor a 0
        if (createBookDto.TotalCopies <= 0)
        {
            throw new ArgumentException("El n\u00famero total de copias debe ser mayor a 0.");
        }

        var book = _mapper.Map<Book>(createBookDto);
        book.AvailableCopies = book.TotalCopies; // Inicialmente todas las copias est\u00e1n disponibles

        var createdBook = await _unitOfWork.BookRepository.AddAsync(book);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<BookDto>(createdBook);
    }

    public async Task<BookDto> UpdateBookAsync(int id, CreateBookDto updateBookDto)
    {
        var book = await _unitOfWork.BookRepository.GetByIdAsync(id);
        if (book == null)
        {
            throw new KeyNotFoundException($"Libro con ID {id} no encontrado.");
        }

        // Validar que el ISBN no est\u00e9 siendo usado por otro libro
        if (book.ISBN != updateBookDto.ISBN)
        {
            var existingBook = await _unitOfWork.BookRepository.GetByISBNAsync(updateBookDto.ISBN);
            if (existingBook != null)
            {
                throw new InvalidOperationException($"Un libro con el ISBN {updateBookDto.ISBN} ya existe.");
            }
        }

        // Actualizar propiedades
        book.Title = updateBookDto.Title;
        book.Author = updateBookDto.Author;
        book.ISBN = updateBookDto.ISBN;
        book.PublishedDate = updateBookDto.PublishedDate;
        book.Description = updateBookDto.Description;
        book.Publisher = updateBookDto.Publisher;

        // Ajustar copias disponibles si cambia el total
        if (book.TotalCopies != updateBookDto.TotalCopies)
        {
            var difference = updateBookDto.TotalCopies - book.TotalCopies;
            book.AvailableCopies += difference;
            book.TotalCopies = updateBookDto.TotalCopies;

            if (book.AvailableCopies < 0)
            {
                throw new InvalidOperationException("No se puede reducir el total de copias por debajo del n\u00famero de copias prestadas.");
            }
        }

        await _unitOfWork.BookRepository.UpdateAsync(book);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<BookDto>(book);
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        // Verificar si el libro tiene pr\u00e9stamos activos
        var activeLoans = await _unitOfWork.LoanRepository.GetActiveLoansByBookIdAsync(id);
        if (activeLoans.Any())
        {
            throw new InvalidOperationException("No se puede eliminar un libro con pr\u00e9stamos activos.");
        }

        await _unitOfWork.BookRepository.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
}
