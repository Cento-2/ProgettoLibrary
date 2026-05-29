using AutoMapper;
using Library.BLL.Interfaces;
using Library.BLL.Models;
using Library.DAL.Entities;
using Library.PL.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.PL.Pages.Books
{
    public class DeleteModel : PageModel
    {
        private readonly IGenericService<Book, BookModel> _service;
        private readonly IMapper _mapper;

        public DeleteModel(IGenericService<Book, BookModel> service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [BindProperty]
        public BookViewModel Book { get; set; } = new BookViewModel();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var model = await _service.GetByIdAsync(id);
            if (model == null)
            {
                return NotFound();
            }

            Book = _mapper.Map<BookViewModel>(model);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _service.DeleteAsync(Book.Id);
            return RedirectToPage("./Index");
        }
    }
}
