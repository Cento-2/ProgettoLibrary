using AutoMapper;
using Library.BLL.Interfaces;
using Library.BLL.Models;
using Library.DAL.Entities;
using Library.PL.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.PL.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly IGenericService<Book, BookModel> _service;
        private readonly IMapper _mapper;

        public CreateModel(IGenericService<Book, BookModel> service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [BindProperty]
        public BookViewModel Book { get; set; } = new BookViewModel();

        public IActionResult OnGet()
        {
            Book.BookDate = DateTime.Now;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var model = _mapper.Map<BookModel>(Book);
            await _service.AddAsync(model);

            return RedirectToPage("./Index");
        }
    }
}
