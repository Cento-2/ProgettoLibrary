using AutoMapper;
using Library.BLL.Interfaces;
using Library.BLL.Models;
using Library.DAL.Entities;
using Library.PL.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.PL.Pages.Members
{
    public class EditModel : PageModel
    {
        private readonly IGenericService<Member, MemberModel> _service;
        private readonly IMapper _mapper;

        public EditModel(IGenericService<Member, MemberModel> service, IMapper mapper)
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
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var model = _mapper.Map<MemberModel>(Member);
            await _service.UpdateAsync(Member.Id, model);

            return RedirectToPage("./Index");
        }
    }
}
