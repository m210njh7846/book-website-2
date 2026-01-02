using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace whateLogin.domain.entites
{
    public class VillaNumber
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Villa_Number { get; set; }

        [ForeignKey("villa")] // يجب أن يطابق اسم الخاصية بالأسفل
        public int VillaID { get; set; }

        // أضف علامة الاستفهام (?) ليكون nullable 
        // هذا يمنع ModelState من المطالبة بكائن فيلا كامل عند الإرسال
        public Villa? villa { get; set; }

        public string? SpecialDelete { get; set; } // تأكد من الاسم هل هو Details أم Delete
    }
}
