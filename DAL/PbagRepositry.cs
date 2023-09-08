using Dapper;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class PbagRepositry
    {
        public async Task<List<PbagModels>> GetPbag(string pbag)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connnString);
            try
            {
                await conn.OpenAsync();

                string query = @"SELECT 
                                a.cn_number AS CN,
                                a.station_id AS StationId,
                                o.`CITY_NAME` AS Origin,

                                a.dest_city_id AS DestinationId,
                                d.`CITY_NAME` AS Destination,
                                a.weight AS Weight,
                                a.pcs AS Pieces,
                                a.booking_date AS BookingDate,
                                a.activity AS ActivityDate,
                                a.`pbag` AS Pbag
                                FROM lcs_billing.bank_booking a
                                INNER JOIN lcs.city o ON o.`CITY_ID`=a.station_id
                                INNER JOIN lcs.city d ON d.`CITY_ID`=a.dest_city_id

                                WHERE 
                                a.pbag = '" + pbag + "';";

                var rs = await conn.QueryAsync<PbagModels>(query);
                await conn.CloseAsync();

                return rs.ToList();
            }
            catch (Exception ex)
            {
                throw ex;

            }

        }
    }
}
