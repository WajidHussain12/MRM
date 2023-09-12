using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
  public class PreBookingModel
    {
        //public string CN_NUMBER { get; set; }
        //public string ReferenceNo { get; set; }
        //public string Clientid { get; set; }
        //public DateTime BookingDate { get; set; }
        //public string Destination { get; set; }

        //public string Consignee { get; set; }

        public int booking_id { get; set; }
        public string customer_name { get; set; }
        public string reference_no { get; set; }
        public string address { get; set; }
        public string contact_no { get; set; }
        public string product_name { get; set; }
        public string user_id { get; set; }
        public string station_id { get; set; }
        public string fileid { get; set; }
        public DateTime odate { get; set; }
        public string cn_number { get; set; }
        public string booking_date { get; set; }
        public string client_id { get; set; }
        public string cour_id { get; set; }
        public string weight { get; set; }
        public string pcs { get; set; }
        public string shipment_type_id { get; set; }
        public string pbag { get; set; }
        public string dest_city_id { get; set; }
        public DateTime bank_date { get; set; }
        public string br_code { get; set; }
        public string br_name { get; set; }
        public string br_address { get; set; }
        public string reason { get; set; }
        public string status { get; set; }
        public string reasondate { get; set; }
        public string insurance { get; set; }
        public string costcenter { get; set; }
        public string booking_type { get; set; }
        public string shipper_vendor_no { get; set; }
        public string shipper_vendor_name { get; set; }
        public string shipper_vendor_phone { get; set; }
        public string shipper_vendor_address { get; set; }
        public string shipper_name { get; set; }
        public string shipper_phone { get; set; }
        public string shipper_address { get; set; }
        public string shipper_origin { get; set; }
        public string cell1 { get; set; }
        public string cell2 { get; set; }
        public string email { get; set; }
        public string remarks { get; set; }
        public string is_deleted { get; set; }

        public List<PreBookingModel> ListPreBooking { get; set; }
    }
}
