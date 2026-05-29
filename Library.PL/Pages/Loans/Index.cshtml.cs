using AutoMapper;
using Library.BLL.Interfaces;
using Library.BLL.Models;
using Library.DAL.Entities;
using Library.PL.Models.ViewModels;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.PL.Pages.Loans
{
    public class IndexModel : PageModel
    {
        private readonly IGenericService<Loan, LoanModel> _loanService;
        private readonly IGenericService<Book, BookModel> _bookService;
        private readonly IGenericService<Member, MemberModel> _memberService;
        private readonly IMapper _mapper;

        public IndexModel(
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

        public IList<LoanViewModel> Loans { get; set; } = new List<LoanViewModel>();

        public async Task OnGetAsync()
        {
            var loans = await _loanService.GetAllAsync();
            var books = (await _bookService.GetAllAsync()).ToDictionary(b => b.Id);
            var members = (await _memberService.GetAllAsync()).ToDictionary(m => m.Id);

            foreach (var loan in loans)
            {
                if (books.TryGetValue(loan.BookId, out var book))
                {
                    loan.Book = book;
                }
                if (members.TryGetValue(loan.MemberId, out var member))
                {
                    loan.Member = member;
                }
            }

            Loans = _mapper.Map<IList<LoanViewModel>>(loans);
        }
    }
}
