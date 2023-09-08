using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class BulkBookingHelper
    {

        //Bulk AWB print
        public List<BankBooking> getBookingByFileId(string FileId)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();

                command.CommandTimeout = 0;
                command.CommandText = @"select distinct a.*,b.city_name,o.city_name as origin, c.shipment_type,d.user_name 
                from  staging_mrm.bank_booking a
                left join lcs.city b on (a.dest_city_id=b.city_id) 
                left join lcs.city o on (a.station_id=o.city_id) 
                left join  lcs_billing.shipment_codes c on (shipment_type_id=c.shipment_code_id) 
                left join leopardsadmin.users d on (a.user_id=d.user_id and d.user_type=7) 
                where  a.fileid = @fileid order by activity desc";

                command.Parameters.AddWithValue("@fileid", FileId);

                MySqlDataReader dr = command.ExecuteReader();

                List<BankBooking> listbb = new List<BankBooking>();

                while (dr.Read())
                {

                    BankBooking bb = new BankBooking();



                    bb.FileId = Convert.ToInt32(dr["FileId"]);
                    //bb.Sr = dr["Sr"].ToString();
                    bb.Customer_Name = dr["Customer_Name"].ToString();
                    bb.Reference_No = dr["Reference_No"].ToString();
                    bb.Address = dr["Address"].ToString();
                    bb.Contact_No = dr["Contact_No"].ToString();
                    bb.Product_Name = dr["Product_Name"].ToString();
                    bb.Br_Code = dr["br_code"].ToString();
                    bb.Br_Name = dr["br_name"].ToString();
                    bb.Br_Address = dr["br_address"].ToString();
                    bb.Client_Id = dr["Client_Id"].ToString();
                    bb.ODate = string.Format("{0:yyyy-MM-dd}", dr["ODate"]);
                    bb.Pcs = dr["Pcs"] != DBNull.Value ? Convert.ToInt32(dr["Pcs"].ToString()) : 0;
                    bb.Weight = dr["weight"] != DBNull.Value ? Convert.ToInt32(dr["weight"].ToString()) : 0;
                    bb.Shipment_Type_Id = dr["Shipment_Type_Id"].ToString();
                    bb.Shipment_Type = dr["Shipment_Type"].ToString();
                    bb.CostCenter = dr["CostCenter"].ToString();
                    bb.Insurance = dr["insurance"] != DBNull.Value ? Convert.ToInt32(dr["insurance"].ToString()) : 0;
                    bb.Cell1 = dr["Cell1"].ToString();
                    bb.Cell2 = dr["Cell2"].ToString();
                    bb.Email = dr["Email"].ToString();
                    bb.Remarks = dr["Remarks"].ToString();
                    bb.Destination_Id = dr["dest_city_id"].ToString();
                    bb.Destination = dr["city_name"].ToString();
                    bb.Cn_Number = dr["cn_number"].ToString();
                    bb.Pbag = dr["Pbag"].ToString();
                    bb.User_Id = dr["user_id"].ToString();
                    bb.UserName = dr["user_name"].ToString();
                    bb.Station_Id = dr["Station_Id"].ToString();

                    listbb.Add(bb);


                }

                conn.Close();

                return listbb;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }






    }
}
