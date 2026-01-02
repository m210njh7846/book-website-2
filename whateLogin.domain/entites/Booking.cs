using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace whateLogin.domain.entites
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } // المعرف الخاص بالمستخدم من Identity
        [ForeignKey("UserId")]
        public virtual IdentityUser? User { get; set; }

        [Required]
        public int VillaId { get; set; } // المعرف الخاص بالفيلا
        [ForeignKey("VillaId")]
        public Villa Villa { get; set; }

        [Required]
        public DateTime CheckInDate { get; set; } // تاريخ الدخول

        [Required]
        public DateTime CheckOutDate { get; set; } // تاريخ الخروج

        public double TotalPrice { get; set; } // السعر الإجمالي

        public DateTime BookingDate { get; set; } = DateTime.Now; // تاريخ إجراء الحجز

        public string Status { get; set; } = "Pending";

    }
}
