using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Appointment
{
    public class AppointmentStatisticsResponseDto
    {
        public int TotalAppointments { get; set; }
        public int UnpaidCount { get; set; }
        public int InProgressCount { get; set; }
        public int CompletedCount { get; set; }
        public int CancelledCount { get; set; }

        public decimal TotalNetConsultationFees { get; set; } // المريض دفع كام في الكشف الصافي (بعد الخصم)
        public decimal TotalMaterialsCost { get; set; }       // أدوات الماتريال اخدت كام
        public decimal TotalDoctorEarnings { get; set; }      // الدكتور اخد كام
        public decimal TotalCenterEarnings { get; set; }      // المركز اخد كام
    }
}
