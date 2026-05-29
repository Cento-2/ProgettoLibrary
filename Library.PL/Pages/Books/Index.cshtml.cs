using AutoMapper;
using Library.BLL.Interfaces;
using Library.BLL.Models;
using Library.DAL.Entities;
using Library.PL.Models.ViewModels;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.PL.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly IGenericService<Book, BookModel> _service;
        private readonly IMapper _mapper;

        public IndexModel(IGenericService<Book, BookModel> service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        public IList<BookViewModel> Books { get; set; } = new List<BookViewModel>();

        public async Task OnGetAsync()
        {
            var books = await _service.GetAllAsync();
            Books = _mapper.Map<IList<BookViewModel>>(books);
        }
    }
}
