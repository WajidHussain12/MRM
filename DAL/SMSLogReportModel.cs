using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class SMSLogReportModel
    {
        public string cn_number { get; set; }
        public string MobileNumber { get; set; }
        public string DispatchDate { get; set; }
        public string DispatchTime { get; set; }
        public string SMS_Type { get; set; }
        public string CLIENT { get; set; }
        public string FIleUploadDateTime { get; set; }
        public string MessageStatus { get; set; }
        public string MessageDateTime { get; set; }
        public string ReferenceNumber { get; set; }
    }
}
