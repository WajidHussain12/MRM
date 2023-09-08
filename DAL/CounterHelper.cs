using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class CounterHelper
    {

        public Counter BookingCounter(string date)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT SUM(b.amount) AS Total_Amount,COUNT(CN_NUMBER) AS Total_Booking FROM lcs.booking_info b where status = 'RC' and book_date = '"+date+"' ";

                MySqlDataReader dr = command.ExecuteReader();

                //Counter lst = new Counter();
                Counter c = new Counter();
                while (dr.Read())
                {
                    
                    c.Total_Amount = Convert.ToInt64(dr["Total_Amount"].ToString());
                    c.Total_Booking = Convert.ToInt64(dr["Total_Booking"].ToString());
                    //lst.Add(c);
                }

                conn.Close();

                return c;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

    }
}
