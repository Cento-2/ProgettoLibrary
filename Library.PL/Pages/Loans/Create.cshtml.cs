using AutoMapper;
using Library.BLL.Interfaces;
using Library.BLL.Models;
using Library.DAL.Entities;
using Library.PL.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Library.PL.Pages.Loans
{
    public class CreateModel : PageModel
    {
        private readonly IGenericService<Loan, LoanModel> _loanService;
        private readonly IGenericService<Book, BookModel> _bookService;
        private readonly IGenericService<Member, MemberModel> _memberService;
        private readonly IMapper _mapper;

        public CreateModel(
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

        public SelectList BookList { get; set; }
        public SelectList MemberList { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            Loan.LoanDate = DateTime.Now;
            await PopulateSelectListsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await PopulateSelectListsAsync();
                return Page();
            }

            var model = _mapper.Map<LoanModel>(Loan);
            await _loanService.AddAsync(model);

            return RedirectToPage("./Index");
        }

        private async Task PopulateSelectListsAsync()
        {
            var books = await _bookService.GetAllAsync();
            var members = await _memberService.GetAllAsync();

            BookList = new SelectList(books, "Id", "Title");
            MemberList = new SelectList(members, "Id", "FullName");
        }
    }
}
