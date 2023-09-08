using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class LoveLine
    {
        public string cn_number { get; set; }
        public int product_id { get; set; }
        public string product_code { get; set; }
        public string product_name { get; set; }
        public string category { get; set; }
        public string shipper_name { get; set; }
        public string shipper_address { get; set; }
        public string shipper_contact_no { get; set; }
        public string consignee_name { get; set; }
        public string consignee_address { get; set; }
        public string consignee_contact_no { get; set; }
        public string origin_city_id { get; set; }
        public string origin_city { get; set; }
        public string destination_city_id { get; set; }
        public string destination_city { get; set; }
        public string booking_code { get; set; }
        public string booking_date { get; set; }
        public string delivery_date { get; set; }
        public string status { get; set; }
        public string reason { get; set; }
        public string message { get; set; }
        public string special_instruction { get; set; }
        public string user_id { get; set; }
        public string user_name { get; set; }
        public string activity { get; set; }
        public string lut { get; set; }
        public string type { get; set; }
        public List<Product> products { get; set; }

        }


    public class Product
    {
        public int ser { get; set; }
        public int product_id { get; set; }
        public string cn_number { get; set; }
        public string product_code { get; set; }
        public string product_name { get; set; }
        public int category_id { get; set; }
        public string category { get; set; }
        public string delivery_date { get; set; }
        public string user_id { get; set; }
        public string activity { get; set; }
        public string lut { get; set; }
        public int total_rows { get; set; }
    }


    public class LoveLineEmail
    {
        public string cn_number { get; set; }
        public string product_code { get; set; }
        public string product_name { get; set; }
        public string category { get; set; }
        public string shipper_name { get; set; }
        public string shipper_address { get; set; }
        public string consignee_name { get; set; }
        public string consignee_address { get; set; }
        public string origin_city_id { get; set; }
        public string origin_city { get; set; }
        public string destination_city_id { get; set; }
        public string destination_city { get; set; }
        public string delivery_date { get; set; }
        public string message { get; set; }
        public string type { get; set; }
        public List<Product> products { get; set; }

    }


    public class Category
    {
        public int category_id { get; set; }
        public string category_name { get; set; }
        public string activity { get; set; }
    }


    public class Reasons
    {
        public int R_Code { get; set; }
        public int reason_id { get; set; }
        public string Reason { get; set; }
        public string group { get; set; }
    }
}
