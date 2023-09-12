using Dapper;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
   public class PreBooking
    {

        public async Task<List<PreBookingModel>> GetPreBooking()
        {

            MySqlConnection con = new MySqlConnection(globalVariables.connString);
            try
            {

                await con.OpenAsync();
                string query = @"SELECT cn_number AS cn_number ,reference_no AS reference_no , Client_id AS Client_id , Booking_date AS Booking_date, 
                station_id AS station_id , customer_name AS customer_name FROM lcs_billing.bank_booking_pre";
                var rs = await con.QueryAsync<PreBookingModel>(query);
                await con.CloseAsync();
                return rs.ToList();
            }
            catch
            {
                return null;
            }
        }


        public async Task<PreBookingModel> GetById(string Reference, string Cn)
        {
            MySqlConnection con = new MySqlConnection(globalVariables.connString);
            try
            {

                await con.OpenAsync();
                var PreBookingReturn = con.QueryFirst<PreBookingModel>("SELECT * FROM lcs_billing.bank_booking_pre WHERE reference_no=@reference_no AND cn_number=@cn_number", new { reference_no = Reference, cn_number =Cn });
                await con.CloseAsync();
                return PreBookingReturn;
                
            }
            catch
            {
                return null;
            }

            //var car = con.QueryFirst<Car>("SELECT * FROM cars WHERE id=@id",
            //    new { id = 3 });
            
        }

        public async Task<PreBookingModel> GetById(string Cn)
        {
            MySqlConnection con = new MySqlConnection(globalVariables.connString);
            try
            {

                await con.OpenAsync();
                var PreBookingReturn = con.QueryFirst<PreBookingModel>("SELECT * FROM lcs_billing.bank_booking_pre WHERE  cn_number=@cn_number", new {cn_number = Cn });
                await con.CloseAsync();
                return PreBookingReturn;

            }
            catch
            {
                return null;
            }

            //var car = con.QueryFirst<Car>("SELECT * FROM cars WHERE id=@id",
            //    new { id = 3 });

        }

    }
}
