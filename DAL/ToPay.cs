using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ToPay
    {
        public string CN_Number { get; set; }

        public string Srno { get; set; }
        public string Req_Id { get; set; }
        public string Req_FromCity { get; set; }
        public string Req_Client_Id { get; set; }
        public string Req_Client { get; set; }
        public string Req_ToCity { get; set; }
        public string PickUp_Address { get; set; }
        public string Delivery_Address { get; set; }
        public string Shipment_Type_Id { get; set; }
        public string Shipment_Type { get; set; }
        public string Req_Status { get; set; }
        public string Activity_Date { get; set; }
        public string Activity_Time { get; set; }
        public string Pickup_Email { get; set; }
        public int No_of_Consgmnt { get; set; }
        public int Weight { get; set; }
        public int Pieces { get; set; }
        public string No_Of_Pieces { get; set; }
        public string Remarks { get; set; }
        public string User_Id { get; set; }
        public string Zone { get; set; }
        public string From_Cityid { get; set; }
        public string To_Cityid { get; set; }
        public string Station_Id { get; set; }
        public string Station { get; set; }
        public string From_City { get; set; }
        public string To_City { get; set; }
        public string Dest_City_Id { get; set; }
        public string Destination { get; set; }
        public string Client_Id { get; set; }
        public string Client_Name { get; set; }
        public string User_Type { get; set; }
        public string User_Name { get; set; }
        public string Billing_Pcs { get; set; }
        public string Billing_Wgt { get; set; }
        public string Billing_City { get; set; }
        public string Billing_Type { get; set; }
        public string Billing_Date { get; set; }
        public string Billing_Time { get; set; }
        public string Billed_Shipment_Type { get; set; }
        public string Billed_Amount { get; set; }
        public string Pickup_Cityid { get; set; }
        public string Pickup_City { get; set; }
        public string Extra_Charges { get; set; }
        public string Lut { get; set; }
        public string City_Id { get; set; }
        public string City_Name { get; set; }
        public string Barcode { get; set; }
        public string Reason_id { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public string User_Email { get; set; }
        public string Create_Date { get; set; }
        public string Create_Time { get; set; }
        public string Create_By { get; set; }
        public string Modify_Date { get; set; }
        public string Modify_By { get; set; }

        //for report
        public string Request_Shipment { get; set; }
        public string Request_Remarks { get; set; }
        public string Request_Username { get; set; }
        public string From_Email { get; set; }
        public string Request_Date { get; set; }
        public string Request_Time { get; set; }

        public string Post_Shipment { get; set; }
        public string Post_Remarks { get; set; }
        public string Post_Username { get; set; }
        public string To_Email { get; set; }
        public string Post_Date { get; set; }
        public string Post_Time { get; set; }

    }

    public class ToPayRequest
    {
        public int Req_Id { get; set; }
        public string Client { get; set; }
        public int Client_Id { get; set; }
        public string Date { get; set; }
        public string From_City { get; set; }
        public string To_City { get; set; }
        public string Reason { get; set; }
        public string Req_FromCity { get; set; }
        public string Req_ToCity { get; set; }
        public string shipment_type { get; set; }
        public int Status { get; set; }
    }

    public class EmailLog
    {
        public string log_id { get; set; }
        public string from_city { get; set; }
        public string to_city { get; set; }
        public string client { get; set; }
        public string email_msg { get; set; }
        public string error_msg { get; set; }
        public string created_by { get; set; }
        public string activity { get; set; }
    }

    //public class TopayRequest
    //{
    //    public string Req_Id { get; set; }
    //    public string Barcode { get; set; }
    //    public string Req_FromCity { get; set; }
    //    public string From_City { get; set; }
    //    public string Req_Client { get; set; }
    //    public string Client { get; set; }
    //    public string Req_ToCity { get; set; }
    //    public string To_City { get; set; }
    //    public string PickUp_Address { get; set; }
    //    public string Delivery_Address { get; set; }
    //    public string Shipment_Type_Id { get; set; }
    //    public string Shipment_Type { get; set; }
    //    public string Req_Status { get; set; }
    //    public string Activity_Date { get; set; }
    //    public string Date { get; set; }
    //    public string Activity_Time { get; set; }
    //    public string Pickup_Email { get; set; }
    //    public string Remarks { get; set; }
    //    public string Reason { get; set; }
    //    public string User_Id { get; set; }
    //    public string Lut { get; set; }
    //}

    //public class TopayPost
    //{
    //    public string CN_Number { get; set; }
    //    public string Barcode { get; set; }
    //    public string Billing_Type { get; set; }
    //    public int Pieces { get; set; }
    //    public int Weight { get; set; }
    //    public string Billing_Date { get; set; }
    //    public string Billing_Time { get; set; }
    //    public string Req_Client { get; set; }
    //    public string Client_Id { get; set; }
    //    public string Shipment_Type_Id { get; set; }
    //    public string Station_Id { get; set; }
    //    public string Dest_City_Id { get; set; }
    //    public string To_City { get; set; }
    //    public string Activity_Date { get; set; }
    //    public string Activity_Time { get; set; }
    //    public string Remarks { get; set; }
    //    public string Req_Id { get; set; }
    //    public string Pickup_City { get; set; }
    //    public string PickupCity { get; set; }
    //    public string Extra_Charges { get; set; }
    //    public string User_Id { get; set; }
    //    public string Lut { get; set; }
    //}
}
