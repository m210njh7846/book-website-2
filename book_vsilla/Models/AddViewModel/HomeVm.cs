using whateLogin.domain.entites;

namespace book_vsilla.Models.AddViewModel
{
    public class HomeVm
    {
        public IEnumerable<Villa>? VillaList { get; set; }
        public DateOnly CheckInDate { get; set; }
        public DateOnly? CheckOutDate { get; set; }
        public int Nights { get; set; }



    }
}
