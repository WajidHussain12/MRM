using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DAL
{
    public class Booking
    {
      

        //CN_NUMBER, book_type_code, Book_date, Book_Time, cour_id, cour_name, name_to, add_To, ph_To, mobile_To, name_from, add_From, ph_From,
        public string Ser { get; set; }
        public string  CN_NUMBER { get; set; }
        public string Start_CN { get; set; }
        public string End_CN { get; set; }
        public string Book_Type_Code { get; set; }
        public string Book_Date { get; set; }     //string date
        public DateTime? Books_DateTime { get; set; }  // original date
        public DateTime? Books_Time { get; set; }  // original date
        public string Book_Time { get; set; }
        public string Cour_Id { get; set; }
        public string Cour_Name { get; set; }
        public string Express_Name { get; set; }
        public string Name_To { get; set; }
        public string Add_To { get; set; }
        public string Ph_To { get; set; }
        public string Mobile_To { get; set; }
        public string Name_from { get; set; }
        public string Add_From { get; set; }
        public string Ph_From { get; set; }
        public string Mobile_From { get; set; }
        public string Item { get; set; }
        //amount, client_id, shipment_type_id, area_id, dest_city_id, user_id, station_id, sync, status
        public double? Dec_Value { get; set; }
        public double? Insurance_Value { get; set; }
        public double? Hight { get; set; }
        public double? Width { get; set; }
        public double? Length { get; set; }
        public double? Dim_Weight { get; set; }
        public double? Weight { get; set; }
        public string Pcs { get; set; }
        //public double Rate { get; set; }
        //public double Extras { get; set; }
        //public double Amount { get; set; }
        public string Rate { get; set; }
        public string Extras { get; set; }
        public string Amount { get; set; }

        public string  Client_Id { get; set; }
        public string Client_Name { get; set; }
        public string  Shipment_Type_Id { get; set; }
        public string ShipmentType { get; set; }
        public string  Area_Id { get; set; }
        public string Dest_City_Id { get; set; }
        public string DestinationCity { get; set; }
        public string Station_Id { get; set; }
        public string Station { get; set; }
        public string ArrivalCity { get; set; }
        public string expressId { get; set; }
        public string User_Id { get; set; }
        public byte  Sync { get; set; }
        public bool Is_Deleted { get; set; }
        public string Status { get; set; }
        public string Lut { get; set; }
        public string Activity { get; set; }

        public string Consignee { get; set; }
        public string User_Employee_No { get; set; }
        public string User_Name { get; set; }
        public int Total_Rows { get; set; }
        public string Count_CN { get; set; }
        public int Pending_CN { get; set; }

        public string Issue_Date { get; set; }
    }
}