using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class SampleBankBookingModel
    {
        //cn_number, ref_no, booking_date, client_id, cour_id, weight, shipment_type_id, pbag, activity, user_id
        public string ODate { get; set; }
        public string Booking_Date { get; set; }
        public string Cn_Number { get; set; }
        public string Shipper_Origin { get; set; }
        public string Client_Id { get; set; }
        public string Shipper_Name { get; set; }
        public string Shipper_Address { get; set; }
        public string Shipper_Phone { get; set; }

        public string Shipper_Vendor_Id { get; set; }
        public string Shipper_Vendor_Name { get; set; }
        public string Shipper_Vendor_Address { get; set; }
        public string Shipper_Vendor_Phone { get; set; }
        public string CostCenter { get; set; }
        public string Customer_Name { get; set; }
        public string Reference_No { get; set; }
        public string Address { get; set; }
        public string Contact_No { get; set; }
        public string Cell1 { get; set; }
        public string Cell2 { get; set; }
        public string Email { get; set; }
        public string Bank_Date { get; set; }
        public string Br_Code { get; set; }
        public string Br_Name { get; set; }
        public string Br_Address { get; set; }

        public string Product_Name { get; set; }

        public string Cour_Id { get; set; }
        public Int32 Weight { get; set; }

        public int Pcs { get; set; }

        public string BookingType { get; set; }

        public string Shipment_Type { get; set; }

        public decimal Insurance { get; set; }

        public string Destination { get; set; }

        public string Status { get; set; }

        public string Reason { get; set; }

        public string Reason_Date { get; set; }

        public string Remarks { get; set; }

        public string receivername { get; set; }
        public string cnic_no { get; set; }
        public string ActivityDate { get; set; }

        public string Origin { get; set; }


    }
}
