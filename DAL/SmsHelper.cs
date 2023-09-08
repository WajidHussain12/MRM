using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class SmsHelper
    {

        public bool SaveSmsData(List<SMS> model)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();  //new MySqlCommand("insertUser", con)
            MySqlTransaction tran = null;

            int Result = 0;
            try
            {
                command.CommandTimeout = 0;
                conn.Open();
                tran = conn.BeginTransaction();
                //command.CommandType = CommandType.StoredProcedure;
                foreach (var bk in model)
                {
                    command.Transaction = tran;
                     command.CommandText = "insert into lcs_billing.sms (CN_Number, Name_From, Mobile_From, Name_To, Mobile_To, Station_Id, User_Id) " +
                    " values('" + bk.ConsignemtNo.ToUpper() + "','" + bk.ShipperName + "', '" + bk.ShipperPhone + "', '" + bk.ConsigneeName + "', '" + bk.ConsigneePhone + "','" + bk.Station_Id + "','" + bk.User_Id + "') " +
                    " ON DUPLICATE KEY UPDATE Name_From = '" + bk.ShipperName + "', Mobile_From = '" + bk.ShipperPhone + "', Name_To = '" + bk.ConsigneeName + "', Mobile_To ='" + bk.ConsigneePhone + "', Station_Id = '" + bk.Station_Id + "', User_Id = '" + bk.User_Id + "'";

                     Result = command.ExecuteNonQuery();
                
                }
            
                if (Result > 0)
                {
                    tran.Commit();
                    conn.Close();
                    conn.Dispose();
                    MySqlConnection.ClearPool(conn);
                    return true;
                }
                else
                {
                    tran.Rollback();
                    conn.Close();
                    conn.Dispose();
                    MySqlConnection.ClearPool(conn);
                    return false;
                }
            }
            catch (Exception ex)
            {
                tran.Rollback();
                conn.Close();
                conn.Dispose();
                throw ex;
            }

        }

    }
}
