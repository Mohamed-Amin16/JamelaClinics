using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Appointment
{
    public class AppointmentListWithStatsDto
    {

        public int TotalAppointmentsCount { get; set; }      // إجمالي الحجوزات
        public int CompletedAppointmentsCount { get; set; }  // الحجوزات المكتملة (Completed)
        public int PendingAppointmentsCount { get; set; }    // الحجوزات التي لم تكتمل بعد (Confirmed)
        public int CancelledAppointmentsCount { get; set; }  // الحجوزات التي تم إلغاؤها (Cancelled)

        // العدادات المالية (للمدفوع وغير الملغي فقط)
        public int PaidAppointmentsCount { get; set; }
        public int UnpaidAppointmentsCount { get; set; }

        public decimal TotalPaidAmount { get; set; }
        public decimal TotalDoctorEarnings { get; set; }
        public decimal TotalCenterEarnings { get; set; }
        public PagedResult<AppointmentResponseDto> Appointments { get; set; } = new();
    }
}
