using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class BankReport
    {
        public string booking_id { get; set; }
        public string customer_name { get; set; }
        public string reference_no { get; set; }
        public string address { get; set; }
        public string contact_no { get; set; }
        public string product_name { get; set; }
        //public string activity { get; set; }
        public string user_id { get; set; }
        public string station_id { get; set; }
        public string fileid { get; set; }
        public string odate { get; set; }
        public string cn_number { get; set; }
        public string booking_date { get; set; }
        public string client_id { get; set; }
        public string cour_id { get; set; }
        public string weight { get; set; }
        public string pcs { get; set; }
        public string shipment_type_id { get; set; }
        public string pbag { get; set; }
        public string dest_city_id { get; set; }
        public string bank_date { get; set; }
        public string br_code { get; set; }
        public string br_name { get; set; }
        public string br_address { get; set; }
        public string action { get; set; }
        public string reason { get; set; }
        public string status { get; set; }
        public string reasondate { get; set; }
        public string insurance { get; set; }
        public string costcenter { get; set; }
        
        
        //Related Bulk Pod Report
        public string arvl_date { get; set; }
        public string cour_date { get; set; }
        public string delivery_date { get; set; }
        public string delivery_time { get; set; }
        public string receiver_name { get; set; }
        public string relation { get; set; }
        public string cnic_no { get; set; }
        public string remarks { get; set; }
        public string van { get; set; }
        public string bag_no { get; set; }
        public string arvl_origin { get; set; }
        public string origin { get; set; }
        public string arvl_dest { get; set; }
        public string destination { get; set; }
        public string activity_date { get; set; }
        public string bh_remarks { get; set; }
      
    }

}
