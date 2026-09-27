using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.DoctorWalletTransaction
{
    public class DoctorWalletFilterDto : PaginationParams
    {
        public string? DoctorId { get; set; }

        public WalletReportPeriod? Period { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }

        public WalletTransactionType? Type { get; set; }
    }
}
