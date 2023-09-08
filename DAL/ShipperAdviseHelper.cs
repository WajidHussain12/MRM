using Dapper;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ShipperAdviseHelper
    {
        public async Task<List<ShipperAdviseGridModel>> GetShipperAdviseGridByAccountNumber(int AccountNo)
        {
            MySqlConnection con = new MySqlConnection(globalVariables.connnnString);

            try
            {
                var query = @"CALL `lcs_cms`.`sp_getPendingEntries`(" + AccountNo + ");";
                await con.OpenAsync();
                var rs = await con.QueryAsync<ShipperAdviseGridModel>(query);
                await con.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex)
            {
                await con.CloseAsync();
                return null;
            }
        }

        public async Task<int> SaveShipperAdvise(ShipperAdviseUpdateModel ShipperAdviseModel)
        {
            MySqlConnection con = new MySqlConnection(globalVariables.connnnString);

            try
            {
                var query = @"UPDATE `lcs_cms`.`cms_trans_shipperadvice`
SET RequestType = " + ShipperAdviseModel.Action+", CorrectedAddress = '"+ShipperAdviseModel.Address+"', TicketId = "+ ShipperAdviseModel.Ticket+ " WHERE Id = "+ShipperAdviseModel.BookingId+";";
                await con.OpenAsync();
                var rs = await con.ExecuteAsync(query);
                await con.CloseAsync();
                return rs;
            }
            catch (Exception ex)
            {
                await con.CloseAsync();
                return 0;
            }
        }
    }
}
