using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.DoctorWalletTransaction
{
    public class DoctorWalletSummaryResultDto
    {
        public string DoctorId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;

        public decimal PeriodDeposits { get; set; }
        public decimal PeriodWithdrawals { get; set; }
        public decimal PeriodNetBalance { get; set; }

        // إجمالي الرصيد الشامل الكلي (بغض النظر عن الفلتر)
        public decimal TotalOverallBalance { get; set; }
    }
}
