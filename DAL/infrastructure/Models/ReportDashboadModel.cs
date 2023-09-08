using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ReportDashboadModel
    {
        public string provincename { get; set; }
        public string InvioceNo { get; set; }
        public string Invoice_City { get; set; }
        public string BranchCode { get; set; }
        public string Client_Id { get; set; }

        public string ClientName { get; set; }

        //public string BranchName { get; set; }

        public string BookingDate { get; set; }

        public string ConsignmentNo { get; set; }

        public string Destination { get; set; }

        //public string Rate { get; set; }

        //public string Weight { get; set; }

        //public string AmountInclGst { get; set; }

        //public string GST { get; set; }
        //public string AmountExclGst { get; set; }

        public string ServiceType { get; set; }

        public string Invoice_Month { get; set; }

        public string FromDate { get; set; }

        public string ToDate { get; set; }
       

    }
}
