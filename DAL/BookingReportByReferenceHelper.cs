using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace DAL
{
    public class BookingReportByReferenceHelper
    {
        public async Task<List<BankBooking>> BookingReportByReferenceNo(string AccountNo, string ReferenceNo,string CNNumber)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlConnection conCentral = new MySqlConnection(globalVariables.conStringCentral);
            try
            {
                var query = "";
                if(ReferenceNo != "")
                {
                    query = @"SELECT b.*,co.`CITY_NAME` AS Origin,cd.`CITY_NAME` AS Destination
FROM lcs_billing.bank_booking b
INNER JOIN lcs.city co ON co.`CITY_ID` = b.`station_id`
INNER JOIN lcs.city cd ON cd.`CITY_ID` = b.`dest_city_id`
WHERE  b.cn_number IS NOT NULL AND b.cn_number!=''  
AND  client_id = '" + AccountNo + "'  AND `reference_no` = '" + ReferenceNo + @"';";
                }
                else
                {
                    query = @"SELECT b.*,co.`CITY_NAME` AS Origin,cd.`CITY_NAME` AS Destination
FROM lcs_billing.bank_booking b
LEFT JOIN lcs.city co ON co.`CITY_ID` = b.`station_id`
LEFT JOIN lcs.city cd ON cd.`CITY_ID` = b.`dest_city_id`
WHERE b.client_id = '"+AccountNo+"'  AND b.`cn_number` = '"+CNNumber+"';";
                }
               
                await conn.OpenAsync();
                var rs = await conn.QueryAsync<BankBooking>(query);
                await conn.CloseAsync();
                if (rs.Count() != 0)
                {
                    var booking_info = rs.FirstOrDefault();
                    var querytracking = @"SELECT DISTINCT 
                          t.CN_NUMBER,
                          t.ORDER_DATE,
                          t.ORDER_TIME,
                          t.ARVL_DATE,
                          t.ARVL_TIME,
                          IF(
                            t.STATUS = 'AR',
                              CONCAT('Arrived in ',IF(g.`PROVINCE` = 'I',g.City_Name,IF(t.STATUS IN ('DP','RO','RF'),CONCAT(g.City_Name,' at ',h.`CITY_NAME`,' - Facility Center'),CONCAT(g.City_Name, ' - Facility Center')))),
                            IF(
                              t.status = 'AC',
                              CONCAT('Out for Delivery in ',IF(g.`PROVINCE` = 'I',g.City_Name,IF(t.STATUS= 'RF',CONCAT(g.City_Name, ' - Facility Center',' at ',h.`CITY_NAME`,' - Facility Center'),CONCAT(g.City_Name, ' - Facility Center')))),
                              IF(
                            t.status IN ('PN', 'LD', 'NP'),
                              CONCAT('Pending in ',IF(g.`PROVINCE` = 'I',g.City_Name,IF(t.STATUS IN ('DP','RO','RF'),CONCAT(g.City_Name,' at ',h.`CITY_NAME`,' - Facility Center',' ','(',t.Reason,')'),CONCAT(g.City_Name, ' - Facility Center',' ','<br />&nbsp;(',t.Reason,')')))),
                            IF(
                              t.status = 'RN',
                              CONCAT('Return Marked in ',IF(g.`PROVINCE` = 'I',g.City_Name,IF(t.STATUS IN ('DP','RO','RF'),CONCAT(g.City_Name,' at ',h.`CITY_NAME`,' - Facility Center',' ','(',t.Reason,')'),CONCAT(g.City_Name, ' - Facility Center',' ','<br />&nbsp;(',t.Reason,')')))),
                              IF(
                                t.status = 'DV',
                                  CONCAT('Delivered to ','<br>&nbsp;( ',RECEIVER_NAME,' ',(IF(RELATION IS NULL, '',CONCAT(' - ',RELATION))),' )'),
                                IF(
                                  t.status = 'CB',
                                  'Issued to Courier in',
                                  IF(
                                t.status = 'RC',
                                CONCAT('Shipment Picked in ',IF(f.`PROVINCE` = 'I',f.City_Name,CONCAT(f.City_Name, ' - Facility Center'))),                                                                
                                IF(
                                  t.status = 'DP',
                                  CONCAT('Dispatched to ',IF(g.`PROVINCE` = 'I',g.City_Name,IF(t.STATUS IN ('DP','RO','RF'),CONCAT(g.City_Name,' at ',h.`CITY_NAME`,' - Facility Center'),CONCAT(g.City_Name, ' - Facility Center')))),
                                  IF(
                                    t.status = 'DS',
                                    CONCAT('Returned to shipper to ','<br>&nbsp;( ',RECEIVER_NAME,' ',(IF(RELATION IS NULL, '',CONCAT(' - ',RELATION))),' )'),
                                    IF(
                                      t.status = 'IT',
                                      CONCAT('Transferred In ', t.cour_name),
                                    IF(t.status = 'RF',
                                        CONCAT('Reforwarded to ',IF(g.`PROVINCE` = 'I',g.City_Name,IF(t.STATUS IN ('DP','RO','RF'),CONCAT(g.City_Name,' at ',h.`CITY_NAME`,' - Facility Center'),CONCAT(g.City_Name, ' - Facility Center')))),
                                    IF(t.status = 'RO',
                                        CONCAT('Returned To Origin For ',IF(g.`PROVINCE` = 'I',g.City_Name,IF(t.STATUS IN ('DP','RO','RF'),CONCAT(g.City_Name,' at ',h.`CITY_NAME`,' - Facility Center'),CONCAT(g.City_Name, ' - Facility Center')))),IF(t.status = 'NR', CONCAT('Refused (',t.Reason,')'),t.status)))
                                    )
                                  )
                                )
                                  )
                                )
                              )
                            )
                              )
                           )
                          ) AS STATUS,
                          t.REMARKS,
                          t.USER_ID,
                          i.user_name AS user_name,
                          t.Bh_Remarks,
                          t.COUR_ID,
                          IF(
                            LENGTH(t.cour_id) < 5,
                            h.name,
                            t.cour_name
                          ) AS cour_name,
                          IF(
                            t.STATUS IN ('DV', 'DS'),
                            t.RECEIVER_NAME,
                            ''
                          ) AS RECEIVER_NAME,
                          NULL AS sr,
                          IF(
                            t.status IN ('NP','PN', 'RN', 'LD'),
                            t.Reason,
                            ''
                         ) AS Reason,
                          IF(
                            f.`PROVINCE` = 'I',
                            f.City_Name,
                            CONCAT(f.City_Name, ' - Facility Center')
                          ) AS Origin,
                          IF(g.`PROVINCE` = 'I',g.City_Name,IF(t.STATUS= 'RF',CONCAT(g.City_Name, ' - Facility Center',' at ',h.`CITY_NAME`,' - Facility Center'),CONCAT(g.City_Name, ' - Facility Center'))) AS Destination,
                          IF(h.`PROVINCE` = 'I',h.City_Name,CONCAT(h.City_Name, ' - Facility Center')) AS CurrentDestination,
                          t.pcs,
                          t.weight,
                          t.PBag,
                          IF(CNIC_NO IS NULL, '', cnic_no) AS cnic_no,
                          IF(RELATION IS NULL, '', relation) AS relation,
                          t.station_id,
                          T.status lcsstatus 
                        FROM
                          (
                          
                          
                          SELECT 
                            * 
                          FROM
                            (
                            -- inner query
                            -- arrival query start
                            SELECT 
                              `ACTIVITY_DATE` AS `ORDER_DATE`,
                              `ACTIVITY_TIME` AS `ORDER_TIME`,
                             CN_NUMBER,
                              IF(
                            STATUS = 'AR',
                            `ARVL_DATE`,
                            IF(
                              STATUS = 'AC',
                                `COUR_DATE`,
                             IF(
                                STATUS IN ('DV', 'DS', 'PN', 'RN'),
                                DELIVERY_DATE,
                                ACTIVITY_DATE
                              )
                            )
                              ) AS Arvl_date,
                              IF(
                            STATUS = 'AR',
                            `ARVL_TIME`,
                            IF(
                              STATUS = 'AC',
                              `Cour_Time`,
                              IF(
                                STATUS IN ('DV', 'DS', 'PN', 'RN'),
                                DELIVERY_TIME,
                                ACTIVITY_TIME
                              )
                            )
                              ) AS Arvl_Time,
                              STATUS,
                              Remarks AS REMARKS,
                             USER_ID,
                              Bh_Remarks,
                              courier_id AS COUR_ID,
                              RECEIVER_NAME,
                              NULL AS SR,
                              Reason,
                              cour_Name,
                              Arvl_Origin AS Origin,
                              Arvl_dest AS Destination,
                              pcs,
                              weight,
                              NULL AS PBag,
                              cnic_no,
                              IF(STATUS IN ('DV','DS'), reason, '') AS Relation,
                              arvl_dest AS station_id 
                            FROM
                              arival 
                            WHERE arival.cn_number = '"+ booking_info.Cn_Number + @"'
                            ORDER BY `ACTIVITY_DATE` DESC,
                              `ACTIVITY_TIME` DESC
                              
                              -- arrival query end
                              
                               ) dbc 
                               
                          UNION
                           -- dispatch query start
                          SELECT 
                            `BOOK_DATE` AS `ORDER_DATE`,
                            `BOOK_time` AS `ORDER_TIME`,
                            CN_NUMBER,
                            BOOK_DATE,
                            BOOK_time,
                            STATUS_CODE,
                            REMARKS,
                            USER_ID,
                            IF(byhand = 'Y', 'BH', ''),
                            IF(
                             heavy = 'Y' 
                              AND  STATUS_CODE = 'DP',
                              VAN_NO,
                              COUR_ID),
                            NULL,Mail_no AS SR,NULL AS Reason,Cour_Name,Origon_city_id,dest_city_id,NUMBER_PIECES,weight,PBag,NULL,NULL,station_id 
                          FROM BOOK_DISPATCH 
                          WHERE CN_NUMBER = '"+ booking_info.Cn_Number + @"' 
                          
                          -- dispatch query end
                          
                          UNION 
                          
                          -- arrival operations query start
                        SELECT
                           AO.`arrival_date` AS `ORDER_DATE`,
                           AO.`arrival_time` AS `ORDER_TIME`,
                           AO.`cn_number` AS CN_NUMBER,
                           AO.`arrival_date` AS BOOK_DATE,
                           AO.`arrival_time` AS BOOK_time,
                           'AR' AS STATUS_CODE,
                           `remarks` AS REMARKS,
                           `user_id` AS USER_ID,
                           IF(byhand = 'Y', 'BH', ''),
                           van_no,
                           NULL,
                           NULL AS SR,
                           NULL AS Reason,
                           NULL AS Cour_Name,
                           origin_city_id,
                           station_id AS dest_city_id,
                           pcs AS NUMBER_PIECES,
                           weight,
                           pbag,
                           NULL,
                           NULL,
                           station_id
                        FROM
                          `lcs_operation`.`arrival_operations` AO 
                          WHERE AO.CN_NUMBER = '"+ booking_info.Cn_Number + @"' 
                          
                          -- arrival operations query end
                          
                            UNION
                            
		 -- dispatch operations query start
		 
                        SELECT 
                           dio.`dispatch_date` AS `ORDER_DATE`,
                           dio.`dispatch_time` AS `ORDER_TIME`,
                           dio.`cn_number` AS CN_NUMBER,
                           dio.`dispatch_date` AS BOOK_DATE,
                           dio.`dispatch_time` AS BOOK_time,
                           'DP' AS STATUS_CODE,
                           `remarks` AS REMARKS,
                           `user_id` AS USER_ID,
                           IF(byhand = 'Y', 'BH', ''),
                           van_no,
                           NULL,
                           NULL AS SR,
                           NULL AS Reason,
                           NULL AS Cour_Name,
                           origin_city_id,
                           destination_city_id AS dest_city_id,
                           pcs AS NUMBER_PIECES,
                           weight,
                           pbag,
                           NULL,
                           NULL,
                           station_id
                            FROM
                          `lcs_operation`.`dispatch_operations` dio WHERE dio.CN_NUMBER = '"+ booking_info.Cn_Number + @"' -- HAVING checking IS NOT NULL
                            
                             -- dispatch operations query end
                             
                          ) AS T 
                          LEFT JOIN city f ON (t.origin = f.city_id) 
                          LEFT JOIN city g ON (t.destination = g.city_id)
                          LEFT JOIN city h ON (t.station_id= h.city_id) 
                          LEFT JOIN lcs_operation.van_driver h ON (t.cour_id = h.id)
                          LEFT JOIN lcs_users.users i ON (t.user_id = i.user_id AND t.station_id = i.station_id) 
                          WHERE t.Status NOT IN ('CD', 'IT', 'CB','DL','UP')
                          GROUP BY CONCAT(t.ARVL_DATE,' ',t.ARVL_TIME) , t.STATUS
                        ORDER BY t.arvl_date DESC , t.arvl_time DESC ;";
                    await conCentral.OpenAsync();
                    var rstracking = await conCentral.QueryAsync<CNTrackingModel>(querytracking);
                    await conCentral.CloseAsync();
                    if(rstracking != null)
                    {
                        var latesttracking = rstracking.FirstOrDefault();
                        List<CNTrackingModel> cntrack = new List<CNTrackingModel>();
                        List<BankBooking> cninfo = new List<BankBooking>();
                        cninfo.Add(booking_info);
                        cntrack.Add(latesttracking);
                        var response = (from a in cntrack
                                        join b in cninfo on a.CN_NUMBER equals b.Cn_Number
                                        select new BankBooking
                                        { 
                                           Cn_Number = a.CN_NUMBER,
                                           Client_Id= b.Client_Id,
                                           Client_Name= b.Client_Name,
                                           Client_Address = b.Client_Address,
                                           Origin= b.Origin,
                                           Destination = b.Destination,
                                           Reference_No = b.Reference_No,
                                           Shipper_Name = b.Shipper_Name,
                                           Shipper_Phone = b.Shipper_Phone,
                                           Shipper_Address = b.Shipper_Address,
                                           Customer_Name = b.Customer_Name,
                                           Booking_Date = b.Booking_Date,
                                           Destination_Id = b.Destination_Id,
                                           Weight = a.weight,
                                           Pcs = a.pcs,
                                           Status = a.STATUS
                                        });
                        return response.ToList();
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }
                
               
            }
            catch(Exception ex)
            {
                await conCentral.CloseAsync();
                await conn.CloseAsync();
                return null;
            }
        }
    }
}
