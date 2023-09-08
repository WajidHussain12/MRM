using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class Summary
    {
        public string Station { get; set; }
        public string Station_Id { get; set; }
        public string ExpressName { get; set; }
        public string ExpressId { get; set; }
        //public DateTime Book_DateTime { get; set; }
        public string Bk_Date { get; set; }
        public string Book_Time { get; set; }
        public string Pieces { get; set; }
        public string Weight { get; set; }
        public string Amount { get; set; }
        public decimal Total_Amount { get; set; }
        public decimal Total_Weight { get; set; }
        public decimal Total_Packets { get; set; }
        public decimal Grand_Total { get; set; }
        public List<string> Cities { get; set; }

        public string Start_Booking_Date { get; set; }
        public string Last_Booking_Date { get; set; }
        public string Last_Modify_Date { get; set; }
        public string Remarks { get; set; }
        public string Location_Code { get; set; }
    }
}
