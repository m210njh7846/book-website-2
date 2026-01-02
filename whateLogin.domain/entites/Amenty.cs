using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace whateLogin.domain.entites
{
    public class Amenty
    {
        [Key]
        public int Id { get; set; }
        public required String Name { get; set; }
        public string? Descrption { get; set; } // تأكد من الاسم هل هو Details أم Delete


        [ForeignKey("villa")] // يجب أن يطابق اسم الخاصية بالأسفل
        public int VillaID { get; set; }

        // أضف علامة الاستفهام (?) ليكون nullable 
        // هذا يمنع ModelState من المطالبة بكائن فيلا كامل عند الإرسال
        public Villa? villa { get; set; }

    }
}
