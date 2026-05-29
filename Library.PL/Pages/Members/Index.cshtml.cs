using AutoMapper;
using Library.BLL.Interfaces;
using Library.BLL.Models;
using Library.DAL.Entities;
using Library.PL.Models.ViewModels;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.PL.Pages.Members
{
    public class IndexModel : PageModel
    {
        private readonly IGenericService<Member, MemberModel> _service;
        private readonly IMapper _mapper;

        public IndexModel(IGenericService<Member, MemberModel> service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        public IList<MemberViewModel> Members { get; set; } = new List<MemberViewModel>();

        public async Task OnGetAsync()
        {
            var members = await _service.GetAllAsync();
            Members = _mapper.Map<IList<MemberViewModel>>(members);
        }
    }
}
