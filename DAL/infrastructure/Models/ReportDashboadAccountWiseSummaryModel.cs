using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.infrastructure.Models
{
    public class ReportDashboadAccountWiseSummaryModel
    {
        public string BookingDate { get; set; }

        public string Account { get; set; }
        public string ClientName { get; set; }

        public int TotalShipmentBooked { get; set; }

        public string BranchCode { get; set; }
    }
}
