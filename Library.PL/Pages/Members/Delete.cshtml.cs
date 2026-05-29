using AutoMapper;
using Library.BLL.Interfaces;
using Library.BLL.Models;
using Library.DAL.Entities;
using Library.PL.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.PL.Pages.Members
{
    public class DeleteModel : PageModel
    {
        private readonly IGenericService<Member, MemberModel> _service;
        private readonly IMapper _mapper;

        public DeleteModel(IGenericService<Member, MemberModel> service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [BindProperty]
        public MemberViewModel Member { get; set; } = new MemberViewModel();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var model = await _service.GetByIdAsync(id);
            if (model == null)
            {
                return NotFound();
            }

            Member = _mapper.Map<MemberViewModel>(model);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _service.DeleteAsync(Member.Id);
            return RedirectToPage("./Index");
        }
    }
}
