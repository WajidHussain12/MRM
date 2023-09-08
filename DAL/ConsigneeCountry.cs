using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ConsigneeCountry
    {
        public string country_code { get; set; }
        public string country_name { get; set; }
        public int country_id { get; set; }
    }
    public class ConsigneeCity
    {
        public string zip_long { get; set; }
        public string City { get; set; }
    }
    public class DropDownSelect
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class InvoiceModel 
    {
        public string CN { get; set; }
        //public DateTime activity { get; set; }
        //Parent Invoice
        public string Custom_Invoice_Type { get; set; }
        public string Invoice_No { get; set; }
        public string Term_Of_Payment { get; set; }
        public string Package_Remarks { get; set; }
        public string Invoice_Date { get; set; }
        public string Named_Destination_Port { get; set; }
        public string Type_Of_Export { get; set; }
        public string IncoTerm { get; set; }
        public string Reason_For_Export { get; set; }
        public string Comments { get; set; }
        public string Currency { get; set; }
       
        //Child invoice
        public int SNO { get; set; }
        public string invoice_no_item { get; set; }
        public string Description { get; set; }
        public string Unit_Type { get; set; }
        public string No_Of_Package { get; set; }
        public int Quantity { get; set; }
        public float Unit_Value { get; set; }
        public float Net_Weight { get; set; }
        public float Gross_Weight { get; set; }
        public string Commodity_Code { get; set; }
        public string Manufacture_Country { get; set; }
        public string State_Of_Origin { get; set; }
        public float Item_SubTotal { get; set; }
    }
    public class InternationalShipmentModel
    {
        public string awb_no { get; set; }
        public string cn_number { get; set; }
        public int pieces { get; set; }
        public float weight { get; set; }
        public float vol_weight { get; set; }
        public string contents { get; set; }
        public float shipment_value { get; set; }
        public string currency_code { get; set; }
        public string shipment_date { get; set; }
        public string product { get; set; }
        public string rcv_id { get; set; }
        public string rcv_company { get; set; }
        public string rcv_attention { get; set; }
        public string rcv_country { get; set; }
        public string rcv_country_code { get; set; }
        public string rcv_address1 { get; set; }
        public string rcv_address2 { get; set; }
        public string rcv_address3 { get; set; }
        public string rcv_city { get; set; }
        public string rcv_zip_code { get; set; }
        public string rcv_city_code { get; set; }
        public string rcv_state { get; set; }
        public string rcv_telephone { get; set; }
        public string rcv_mobile { get; set; }
        public string rcv_email { get; set; }
        public string shp_company { get; set; }
        public string shp_name { get; set; }
        public string shp_country { get; set; }
        public string shp_country_code { get; set; }
        public string shp_address1 { get; set; }
        public string shp_address2 { get; set; }
        public string shp_address3 { get; set; }
        public string shp_zip_code { get; set; }
        public string shp_city_code { get; set; }
        public string shp_city { get; set; }
        public string shp_state { get; set; }
        public string shp_mobile { get; set; }
        public string shp_telephone { get; set; }
        public string shp_email { get; set; }
        public string CNIC { get; set; }
        public string ShipService { get; set; }
        public float AmountPkr { get; set; }
        public float InsuredAmount { get; set; }
        public string ntn_no { get; set; }
        public float gst_per { get; set; }
        public float gst_amount { get; set; }
        public float disc_amount { get; set; }
        public float cust_value { get; set; }
    }

    public class InternationalShipmentDetailModel
    {
        public string awb_no { get; set; }
        public string cn_number { get; set; }
        public int pieces { get; set; }
        public float weight { get; set; }
        public float vol_weight { get; set; }
        public string contents { get; set; }
        public float shipment_value { get; set; }
        public string currency_code { get; set; }
        public string shipment_date { get; set; }
        public string product { get; set; }
        public string rcv_id { get; set; }
        public string rcv_company { get; set; }
        public string rcv_attention { get; set; }
        public string rcv_country { get; set; }
        public string rcv_country_code { get; set; }
        public string rcv_address1 { get; set; }
        public string rcv_address2 { get; set; }
        public string rcv_address3 { get; set; }
        public string rcv_city { get; set; }
        public string rcv_zip_code { get; set; }
        public string rcv_city_code { get; set; }
        public string rcv_state { get; set; }
        public string rcv_telephone { get; set; }
        public string rcv_mobile { get; set; }
        public string rcv_email { get; set; }
        public string shp_company { get; set; }
        public string shp_name { get; set; }
        public string shp_country { get; set; }
        public string shp_country_code { get; set; }
        public string shp_address1 { get; set; }
        public string shp_address2 { get; set; }
        public string shp_address3 { get; set; }
        public string shp_zip_code { get; set; }
        public string shp_city_code { get; set; }
        public string shp_city { get; set; }
        public string shp_state { get; set; }
        public string shp_mobile { get; set; }
        public string shp_telephone { get; set; }
        public string shp_email { get; set; }
        public string CNIC { get; set; }
        public string ShipService { get; set; }
        public float AmountPkr { get; set; }
        public float InsuredAmount { get; set; }
        public string ntn_no { get; set; }
        public float gst_per { get; set; }
        public float gst_amount { get; set; }
        public float disc_amount { get; set; }
        public float cust_value { get; set; }
        public int ClientID { get; set; }

    }
}
