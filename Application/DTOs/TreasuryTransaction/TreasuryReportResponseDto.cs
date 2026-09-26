using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.TreasuryTransaction
{
    public class TreasuryReportResponseDto
    {
        public decimal TotalIncome { get; set; }           // إجمالي الإيرادات خلال الفترة المحددة
        public decimal TotalExpense { get; set; }          // إجمالي المصروفات خلال الفترة المحددة
        public decimal NetProfit { get; set; }             // صافي المكسب أو العجز خلال الفترة (الإيرادات - المصروفات)
        public decimal CurrentTreasuryBalance { get; set; }  // الرصيد الحالي المتبقي في الخزينة (لحظياً)
    }
}
