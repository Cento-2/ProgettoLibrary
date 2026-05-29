using AutoMapper;
using Library.BLL.Interfaces;
using Library.BLL.Models;
using Library.DAL.Entities;
using Library.PL.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.PL.Pages.Loans
{
    public class DeleteModel : PageModel
    {
        private readonly IGenericService<Loan, LoanModel> _loanService;
        private readonly IGenericService<Book, BookModel> _bookService;
        private readonly IGenericService<Member, MemberModel> _memberService;
        private readonly IMapper _mapper;

        public DeleteModel(
            IGenericService<Loan, LoanModel> loanService,
            IGenericService<Book, BookModel> bookService,
            IGenericService<Member, MemberModel> memberService,
            IMapper mapper)
        {
            _loanService = loanService;
            _bookService = bookService;
            _memberService = memberService;
            _mapper = mapper;
        }

        [BindProperty]
        public LoanViewModel Loan { get; set; } = new LoanViewModel();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var model = await _loanService.GetByIdAsync(id);
            if (model == null)
            {
                return NotFound();
            }

            model.Book = await _bookService.GetByIdAsync(model.BookId);
            model.Member = await _memberService.GetByIdAsync(model.MemberId);

            Loan = _mapper.Map<LoanViewModel>(model);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _loanService.DeleteAsync(Loan.Id);
            return RedirectToPage("./Index");
        }
    }
}
