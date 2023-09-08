using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace DAL
{
    public class ReportHelper
    {
        public List<Summary> getExpressSaleReport(string start_dt, string end_dt)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            int Result = 0;
            try
            {

                conn.Open();

                command.CommandText = @"SELECT *
FROM
  (SELECT sub.book_date,sub.total_weight,sub.total_amount,sub.total_pieces,sub.express_id,sub.express_name,sub.station_id,sub.Station
   FROM
     (SELECT b.book_date,
             Sum(b.weight) AS total_weight,
             Sum(b.amount) AS total_amount,
             Sum(b.pcs) AS total_pieces,
             b.station_id,
             c.city_name AS Station,
             b.express_id,
             b.express_name
      FROM lcs.booking_info b
      INNER JOIN leopards.city c ON b.station_id = c.city_id
      WHERE  is_deleted =0 and  status = 'RC' AND b.book_date between '" + start_dt + "' and '" + end_dt + "' GROUP BY b.station_id,b.express_id,b.book_date " +
  "  ORDER BY b.book_date DESC,b.express_id, b.station_id ASC) sub " +
  " ORDER BY sub.station_id ASC, sub.express_id,sub.book_date DESC) AS cc";

                MySqlDataReader dr = command.ExecuteReader();

                List<Summary> lstBooking = new List<Summary>();
                //, book_type_code, , Book_Time, cour_id, cour_name, name_to, add_To, ph_To, mobile_To, name_from, add_From, ph_From, mobile_From, Item, dec_value, insurance_value, Hight, width, length, dim_Weight, weight, rate, extras, amount, client_id, shipment_type_id, area_id, dest_city_id, user_id, station_id, sync, status
                while (dr.Read())
                {
                    Summary bk = new Summary();
                    DateTime dt = Convert.ToDateTime(dr["book_date"].ToString());
                    bk.Bk_Date = dt.ToString("dd-MM-yyyy");
                    bk.Total_Weight = Convert.ToDecimal(dr["total_weight"].ToString());
                    bk.Total_Amount = Convert.ToDecimal(dr["total_amount"].ToString());
                    bk.Total_Packets = Convert.ToDecimal(dr["total_pieces"].ToString());
                    bk.ExpressId = dr["express_id"].ToString();
                    bk.ExpressName = dr["express_name"].ToString();
                    bk.Station_Id = dr["station_id"].ToString();
                    bk.Station = dr["station"].ToString();

                    lstBooking.Add(bk);
                }
                conn.Close();

                return lstBooking;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public List<Summary> getCitySaleReport(string start_dt, string end_dt)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            int Result = 0;
            try
            {

                conn.Open();

                command.CommandText = @"SELECT *
FROM
  (SELECT sub.book_date,sub.total_weight,sub.total_amount,sub.total_pieces,sub.station_id,sub.Station
   FROM
     (SELECT b.book_date,
             Sum(b.weight) AS total_weight,
             Sum(b.amount) AS total_amount,
             Sum(b.pcs) AS total_pieces,
             b.station_id,
             c.city_name AS Station
      FROM lcs.booking_info b
      INNER JOIN leopards.city c ON b.station_id = c.city_id
      WHERE  is_deleted =0 and  status = 'RC' AND b.book_date between '" + start_dt + "' and '" + end_dt + "' GROUP BY b.station_id,b.book_date " +
   " ORDER BY b.book_date DESC, b.station_id ASC) sub "+
 " ORDER BY sub.station_id ASC, sub.book_date DESC) AS cc";

                MySqlDataReader dr = command.ExecuteReader();

                List<Summary> lstBooking = new List<Summary>();
                //, book_type_code, , Book_Time, cour_id, cour_name, name_to, add_To, ph_To, mobile_To, name_from, add_From, ph_From, mobile_From, Item, dec_value, insurance_value, Hight, width, length, dim_Weight, weight, rate, extras, amount, client_id, shipment_type_id, area_id, dest_city_id, user_id, station_id, sync, status
                while (dr.Read())
                {
                    Summary bk = new Summary();
                    DateTime dt = Convert.ToDateTime(dr["book_date"].ToString());
                    bk.Bk_Date = dt.ToString("dd-MM-yyyy");
                    bk.Total_Weight = Convert.ToDecimal(dr["total_weight"].ToString());
                    bk.Total_Amount = Convert.ToDecimal(dr["total_amount"].ToString());
                    bk.Total_Packets = Convert.ToDecimal(dr["total_pieces"].ToString());
                    bk.Station_Id = dr["station_id"].ToString();
                    bk.Station = dr["station"].ToString();

                    lstBooking.Add(bk);
                }
                conn.Close();

                return lstBooking;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public List<Summary> getFranchiseSaleReport(string start_dt, string end_dt)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            int Result = 0;
            try
            {

                conn.Open();

                command.CommandText = @"SELECT *
FROM
  (SELECT sub.book_date,sub.total_weight,sub.total_amount,sub.total_pieces,sub.express_id,sub.express_name,sub.station_id,sub.Station
   FROM
     (SELECT b.book_date,
             Sum(b.weight) AS total_weight,
             Sum(b.amount) AS total_amount,
             Sum(b.pcs) AS total_pieces,
             b.station_id,
             c.city_name AS Station,
             b.express_id,
             b.express_name
      FROM lcs.booking_info b
      INNER JOIN leopards.city c ON b.station_id = c.city_id
      INNER JOIN leopards.expresscenter ec ON b.express_id = ec.expressCenter_id
      WHERE  ec.expressType_id = 3 and b.is_deleted =0 and b.status = 'RC' and (b.book_date between '" + start_dt + "' and '" + end_dt + "') GROUP BY b.station_id,b.express_id,b.book_date " +
  "  ORDER BY b.book_date DESC,b.express_id, b.station_id ASC) sub " +
  " ORDER BY sub.station_id ASC, sub.express_id,sub.book_date DESC) AS cc";

                MySqlDataReader dr = command.ExecuteReader();

                List<Summary> lstBooking = new List<Summary>();
                //, book_type_code, , Book_Time, cour_id, cour_name, name_to, add_To, ph_To, mobile_To, name_from, add_From, ph_From, mobile_From, Item, dec_value, insurance_value, Hight, width, length, dim_Weight, weight, rate, extras, amount, client_id, shipment_type_id, area_id, dest_city_id, user_id, station_id, sync, status
                while (dr.Read())
                {
                    Summary bk = new Summary();
                    DateTime dt = Convert.ToDateTime(dr["book_date"].ToString());
                    bk.Bk_Date = dt.ToString("dd-MM-yyyy");
                    bk.Total_Weight = Convert.ToDecimal(dr["total_weight"].ToString());
                    bk.Total_Amount = Convert.ToDecimal(dr["total_amount"].ToString());
                    bk.Total_Packets = Convert.ToDecimal(dr["total_pieces"].ToString());
                    bk.ExpressId = dr["express_id"].ToString();
                    bk.ExpressName = dr["express_name"].ToString();
                    bk.Station_Id = dr["station_id"].ToString();
                    bk.Station = dr["station"].ToString();

                    lstBooking.Add(bk);
                }
                conn.Close();

                return lstBooking;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public List<SMSLogReportModel> getSMSLogReport(string from, string to,string type)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.ConStrMisLinux);
            MySqlConnection connCentralNavigator = new MySqlConnection(globalVariables.ConStrCentralServerNavigator);
            try
            {
                var query = "";
                if(type != "RETURN")
                {
                    query = @"SELECT c.`cn_number`, c.`mobile_no` MobileNumber, bd.`BOOK_DATE` DispatchDate , bd.`BOOK_TIME` DispatchTime , c.`sms_type` SMS_Type ,c.`client_id` CLIENT ,
c.`activity` FIleUploadDateTime ,IF(clog.`is_sms_send` = 1,'Success','Unsuccessful') MessageStatus ,clog.`activity` MessageDateTime,
c.`ref_no` ReferenceNumber
FROM lcs_billing.`clientbulksms` c
LEFT JOIN lcs_db.`book_dispatch` bd ON c.`cn_number` = bd.`CN_NUMBER` AND bd.`STATUS_CODE`='DP'
LEFT JOIN lcs_billing.`clientbulksms_log` clog ON c.`id` = clog.`id`
WHERE DATE(c.`activity`) BETWEEN '" + from + "' AND '" + to + "' AND c.`sms_type` = '" + type + "';";
                }
                else
                {
                    query = @"SELECT c.`cn_number`,  
       c.`mobile_no` MobileNumber, 
       a.`ARVL_DATE` ArrivalDate , 
       a.`ARVL_TIME` ArrivalTime , 
       c.`sms_type` SMS_Type ,
       c.`client_id` CLIENT ,
       c.`activity` FIleUploadDateTime ,
       IF (clog.`is_sms_send` = 1 , 'Success','Unsuccessful') MessageStatus ,clog.`activity` MessageDateTime,
       c.`ref_no` ReferenceNumber
FROM lcs_billing.`clientbulksms` c
	LEFT JOIN lcs_db.`arival` a ON c.`cn_number` = a.`CN_NUMBER` AND a.`STATUS` ='DS'
	LEFT JOIN lcs_billing.`clientbulksms_log` clog ON c.`id` = clog.`id`
WHERE DATE(c.`activity`) BETWEEN '" + from + "' AND '" + to + "' AND c.`sms_type` = '" + type + "';";
                }
                 conn.OpenAsync();
                var rs =  conn.QueryAsync<SMSLogReportModel>(query);
                 conn.CloseAsync();
                if(rs.Result.Count() == 0)
                {
                    connCentralNavigator.OpenAsync();
                    var rsCentral = connCentralNavigator.QueryAsync<SMSLogReportModel>(query);
                    connCentralNavigator.CloseAsync();
                    return rsCentral.Result.ToList();
                }
                else
                {
                    return rs.Result.ToList();
                }
                
            }
            catch(Exception ex)
            {
                connCentralNavigator.CloseAsync();
                conn.CloseAsync();
                return null;
            }
        }

        public List<BankBooking> getCNBookinginfo(string CNs)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            try
            {
                var query = "SELECT * FROM lcs_billing.`bank_booking` b WHERE b.`cn_number` IN ("+CNs+");";
                conn.OpenAsync();
                var rs = conn.QueryAsync<BankBooking>(query);
                conn.CloseAsync();
                return rs.Result.ToList();
            }
            catch (Exception ex)
            {
                conn.CloseAsync();
                return null;
            }
        }

    }
}
