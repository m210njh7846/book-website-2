using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using whateLogin.domain.entites;

namespace book_vsilla.Models.AddViewModel
{
    public class VillaNumberVM
    {
        public VillaNumber villaNumber { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem>? VillaList { get; set; }
    }
}
