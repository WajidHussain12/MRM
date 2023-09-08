using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace DAL
{
    public class ComplaintRepositry

    {
        
        public async Task<List<ComplaintModels>> GetTicket(string cn_number)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connnnString);
            try
            {
                await conn.OpenAsync();

                string query = @"SELECT t.`Id` AS TicketId,t.`CN`,IST.Name as `IssueTypeName`,tdl.`DocPath`,tdl.`CurrentRemarks`,tdl.`UserId`,tdl.`UpdatedDate`,tst.Name as `CurrentStatusName`,
                        (SELECT NAME FROM lcs_User.`user_users` u WHERE u.`UserId` = tdl.`createdby`) AS Username,
                        u2.Name as `AssignedUser`,
                        t.`IsApi`
                        FROM lcs_cms.`CMS_Ticket` t 
                        INNER JOIN lcs_cms.CMS_TicketDetail tdl ON t.`Id` = tdl.`TicketId`  
                        LEFT JOIN lcs_User.`user_users` u2 ON u2.`UserId` = tdl.`UserId`
                        LEFT JOIN lcs_cms.`CMS_IssueTypes` IST on IST.Id = t.issuetype
                        LEFT JOIN lcs_cms.CMS_TicketStatus TST on TST.Id = tdl.`CurrentStatus`
                        WHERE t.`CN` like '%"+cn_number+"' order by tdl.UpdatedDate Desc";
                var rs = await conn.QueryAsync<ComplaintModels>(query);
                await conn.CloseAsync();

                return rs.ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }




        }
        public async Task<List<ComplaintModels>> Getcomplaints(string cn_number)
        {

            MySqlConnection conn = new MySqlConnection(globalVariables.connnString);

            try
            {
                await conn.OpenAsync();

                string query = @"SELECT bd.cn_number AS cn,'-' AS Receiver,c.`CLNT_NAME` AS Shipper,IFNULL(c.`Cell1`,'-') AS ShipperContact,'-' AS Consignee, c.`ADDRESS` AS ShipperAddress, 
                                        '-' AS ConsigneeAddress,'-' AS ConsigneeContact,bd.`weight`,bd.no_of_peices AS pcs,
                                        c1.city_name AS origin, (SELECT c2.city_name FROM `bank_city` c2 WHERE c2.city_id = bd.`dest_City_id`) AS destination,bd.`billing_date` AS BookingDate, c1.`city_id` AS originId, bd.`dest_City_id` AS destinationId

                                        FROM lcs_billing.`billing_details` bd 
                                        INNER JOIN lcs_billing.client c ON c.clnt_id = bd.`client_id` AND c.`City_id`=bd.`Station_id`
                                        INNER JOIN  lcs_billing.`bank_city` c1 ON bd.`Station_id` = c1.city_id
                                        WHERE cn_number = '" + cn_number + "';";

                var rs = await conn.QueryAsync<ComplaintModels>(query);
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

    

