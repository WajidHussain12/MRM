using DAL.infrastructure.Interface;
using DAL.infrastructure.Models;
using Dapper;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle;
using DocumentFormat.OpenXml.Spreadsheet;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.infrastructure.Repositories
{
    public class ReportRepository : IReport
    {

        private readonly MySqlConnection _con;

        public ReportRepository() 
        {
            _con = new MySqlConnection(ConfigurationManager.ConnectionStrings["ReportMISConnectionString"].ConnectionString);
        }

        public async Task<List<ReportDashboadModel>> GetDashboardReport(string fromDate, string ToDate, string CentralId)
        {
            try
            {
                await _con.OpenAsync();
                var query = "CALL `lcs_billing`.`sp_get_mrm_report_dashboad_1`('" + fromDate + "','" + ToDate + "','" + CentralId + "'); ";
                var rs = await _con.QueryAsync<ReportDashboadModel>(query, commandTimeout: int.MaxValue);
                await _con.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                _con.Close();
            }
        }


        public async Task<List<ReportDashboadSummaryModel>> GetDashboardReportSummary(string fromDate, string ToDate, string CentralId)
        {
            try
            {
                await _con.OpenAsync();
                var query = "CALL `lcs_billing`.`sp_get_mrm_report_dashboad_3`('" + fromDate + "','" + ToDate + "','" + CentralId + "'); ";
                var rs = await _con.QueryAsync<ReportDashboadSummaryModel>(query, commandTimeout: int.MaxValue);
                await _con.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                _con.Close();
            }
        }

        public async Task<List<ReportDashboadModel>> GetDashboardReportAccount(string fromDate, string ToDate, string AccountId, string CityId)
        {
            try
            {
                CityId = Convert.ToString(CityId).PadLeft(5, '0');
                await _con.OpenAsync();
                var query = "CALL `lcs_billing`.`sp_get_mrm_report_dashboad_2`('" + fromDate + "','" + ToDate + "','" + AccountId + "','" + CityId + "');";
                var rs = await _con.QueryAsync<ReportDashboadModel>(query, commandTimeout: int.MaxValue);
                await _con.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                _con.Close();
            }
        }


        public async Task<List<ReportDashboadModel>> GetDashboardReportAccount(string fromDate, string toDate, List<string> accountId, string cityId)
        {
            try
            {

                cityId = Convert.ToString(cityId).PadLeft(5, '0');
                await _con.OpenAsync();
                string _query = @"SELECT 
                cc.`client_id` AS client_id,
                cc.`city_id` AS city_id,
                o.`province` AS provincename,    
                b.Invoice_no AS InvioceNo,  
                o.`CITY_NAME` AS Invoice_City,
                c.`CLNT_ID` AS Client_Id,
                CONCAT( c.CLNT_NAME , ""-"" , c.clnt_branch ) AS ClientName,
                c.clnt_branch AS BranchCode,
                info.`bank_date` AS BookingDate, 
                b.cn_number AS  ConsignmentNo, 
                d.`CITY_NAME` AS Destination,         
                b.`weight` AS Weight,
                s.`shipment_type` AS ServiceType,
                CONCAT(b.`bmonth`,'-',b.`byear`) AS Invoice_Month,
                @fromDate AS FromDate,
                @toDate AS ToDate
                FROM lcs_billing_download.billing_details b 
                INNER JOIN lcs_billing.client c  ON (b.client_id= c.clnt_id AND b.Station_id = c.city_id )
                INNER JOIN lcs_billing.client_central cc  ON (cc.client_id = c.CLNT_ID AND cc.City_id = c.City_id)
                LEFT OUTER JOIN lcs_billing.bank_booking info ON info.`cn_number` = b.`cn_number`
                LEFT JOIN `oms_leopards`.`city` o ON (b.station_id=o.city_id) 
                LEFT JOIN `oms_leopards`.city d ON (b.dest_city_id=d.city_id) 
                INNER JOIN lcs_billing.shipment_codes s ON (b.shipment_type_id=s.shipment_code_id)
                WHERE b.cn_number IS NOT NULL AND b.cn_number!='' AND b.is_deleted = 0 
                AND billing_date BETWEEN @fromDate AND @toDate
                AND  cc.`client_id` IN @accountId 
                AND  cc.`city_id`=@cityId ;";
                var rs = await _con.QueryAsync<ReportDashboadModel>(_query, new { @fromDate = fromDate, @toDate = toDate, @accountId = accountId, @cityId = cityId }, commandTimeout: int.MaxValue);
                await _con.CloseAsync();
                return rs.ToList();
            }
            catch (MySqlException ex)
            {
                _con.Close();
                throw ex;
            }
        }

        public async Task<List<ReportDashboadAccountWiseSummaryModel>> ReportDashboadAccountWiseSummary(string fromDate, string ToDate, string AccountId, string CityId)
        {
            try
            {
                CityId = Convert.ToString(CityId).PadLeft(5, '0');
                await _con.OpenAsync();
                var query = "CALL `lcs_billing`.`sp_get_mrm_report_dashboad_4`('" + fromDate + "','" + ToDate + "','" + AccountId + "','" + CityId + "');";
                var rs = await _con.QueryAsync<ReportDashboadAccountWiseSummaryModel>(query, commandTimeout: int.MaxValue);
                await _con.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                _con.Close();
            }
        }

        public async Task<List<ReportDashboadSummaryModel>> GetDashboardAccountReportSummary(string fromDate, string ToDate, string AccountId, string CityId)
        {
            try
            {
                CityId = Convert.ToString(CityId).PadLeft(5, '0');
                await _con.OpenAsync();
                var query = "CALL `lcs_billing`.`sp_get_mrm_report_dashboad_4`('" + fromDate + "','" + ToDate + "','" + AccountId + "','" + CityId + "');";
                var rs = await _con.QueryAsync<ReportDashboadSummaryModel>(query, commandTimeout: int.MaxValue);
                await _con.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                _con.Close();
            }
        }

        public async Task<List<BookingCountModel>> GetDashboardAccountCount(string fromDate, string ToDate, string AccountId, string CityId)
        {
            try
            {
                CityId = Convert.ToString(CityId).PadLeft(5, '0');
                await _con.OpenAsync();
                var query = "CALL `lcs_billing`.`sp_get_mrm_report_dashboad_5`('" + fromDate + "','" + ToDate + "','" + AccountId + "','" + CityId + "');";
                var rs = await _con.QueryAsync<BookingCountModel>(query, commandTimeout: int.MaxValue);
                await _con.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                _con.Close();
            }
        }

        public async Task<List<BookingCountModel>> GetDashboardCentralCount(string fromDate, string CentralId)
        {
            try
            {
                await _con.OpenAsync();
                var query = "CALL `lcs_billing`.`sp_get_mrm_report_dashboad_6`('" + fromDate + "','" + CentralId + "');";
                var rs = await _con.QueryAsync<BookingCountModel>(query, commandTimeout: int.MaxValue);
                await _con.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                _con.Close();
            }
        }

        public async Task<List<BookingGraphModel>> BookingGraph(string fromDate, string CentralId)
        {
            try
            {
                await _con.OpenAsync();
                var query = "CALL `lcs_billing`.`sp_get_mrm_report_dashboad_7`('" + fromDate + "','" + CentralId + "');";
                var rs = await _con.QueryAsync<BookingGraphModel>(query, commandTimeout: int.MaxValue);
                await _con.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                _con.Close();
            }
        }

        public async Task<List<DeliveryStatusWiseModel>> CentralWiseDeliveryStatus(string fromDate, string ToDate, string CentralId)
        {
            try
            {
                await _con.OpenAsync();
                var query = "CALL `lcs_billing`.`sp_get_mrm_report_dashboad_8`('" + fromDate + "','" + ToDate + "','" + CentralId + "'); ";
                var rs = await _con.QueryAsync<DeliveryStatusWiseModel>(query, commandTimeout: int.MaxValue);
                await _con.CloseAsync();
                return rs.Distinct().ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                _con.Close();
            }
        }

        public async Task<List<DeliveryStatusWiseModel>> AccountWiseDeliveryStatus(string fromDate, string ToDate, string AccountId, string CityId)
        {
            try
            {
                CityId = Convert.ToString(CityId).PadLeft(5, '0');
                await _con.OpenAsync();
                var query = "CALL `lcs_billing`.`sp_get_mrm_report_dashboad_9`('" + fromDate + "','" + ToDate + "','" + AccountId + "','" + CityId + "');";
                var rs = await _con.QueryAsync<DeliveryStatusWiseModel>(query,commandTimeout:int.MaxValue);
                await _con.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                _con.Close();
            }
        }


        public async Task<List<DeliveryStatusWiseModel>> AccountWiseDeliveryStatus(string fromDate, string toDate, List<string> accountId, string cityId)
        {
            try
            {
                cityId = Convert.ToString(cityId).PadLeft(5, '0');
                await _con.OpenAsync();
                string _query = @"DROP TEMPORARY TABLE IF EXISTS Temp1;
                CREATE TEMPORARY TABLE Temp1 
                AS
                SELECT c.CN_NUMBER,MAX(CONCAT(c.ACTIVITY_DATE,' ',c.ACTIVITY_TIME)) AS maxDate,xb.billing_date
                FROM lcs_db.arival c
                INNER JOIN 
                (
                 SELECT    
                  b.* 
                   FROM lcs_billing_download.billing_details b 
                   INNER JOIN lcs_billing.client c  ON (b.client_id= c.clnt_id AND b.Station_id = c.city_id )
                   INNER JOIN lcs_billing.client_central cc  ON (cc.client_id = c.CLNT_ID AND cc.City_id = c.City_id)
                   LEFT OUTER JOIN lcs_billing.bank_booking info ON info.`cn_number` = b.`cn_number`
                   LEFT JOIN oms_leopards.`city` o ON (b.station_id=o.city_id)               
                   LEFT JOIN oms_leopards.city d ON (b.dest_city_id=d.city_id) 
                   WHERE b.cn_number IS NOT NULL AND b.cn_number!='' AND b.is_deleted = 0 
                   AND billing_date BETWEEN @fromDate AND @toDate
                   AND cc.`client_id` IN @accountId AND  cc.`city_id`= @cityId) AS xb ON xb.cn_number=c.CN_NUMBER
                   GROUP BY c.CN_NUMBER; 
                   
                SELECT t.billing_date AS BookingDate,a.CN_NUMBER AS ConsignmentNo,a.STATUS,CONCAT(a.COUR_DATE,' ',a.Cour_Time) AS courier_Date, CONCAT(a.ACTIVITY_DATE,' ',a.ACTIVITY_TIME) AS Activity_Date
                FROM lcs_db.arival a
                INNER JOIN Temp1 t ON t.CN_NUMBER=a.CN_NUMBER AND t.maxDate=CONCAT(a.ACTIVITY_DATE,' ',a.ACTIVITY_TIME);";

                var rs = await _con.QueryAsync<DeliveryStatusWiseModel>(_query, new { @fromDate = fromDate, @toDate = toDate, @accountId = accountId, @cityId = cityId }, commandTimeout: int.MaxValue);
                await _con.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                _con.Close();
            }
        }

        public async Task<List<BookingGraphModel>> BookingGraphDateRange(string fromDate, string ToDate, string CentralId)
        {
            try
            {
                await _con.OpenAsync();
                var query = "CALL `lcs_billing`.`sp_get_mrm_report_dashboad_10`('" + fromDate + "','" + ToDate + "','" + CentralId + "');";
                var rs = await _con.QueryAsync<BookingGraphModel>(query, commandTimeout: int.MaxValue);
                await _con.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                _con.Close();
            }
        }

        public async Task<List<BookingCountModel>> GetDashboardFromDateandTodate(string fromDate, string ToDate, string CentralId)
        {
            try
            {
                await _con.OpenAsync();
                var query = "CALL `lcs_billing`.`sp_get_mrm_report_dashboad_11`('" + fromDate + "','" + ToDate + "','" + CentralId + "');";
                var rs = await _con.QueryAsync<BookingCountModel>(query, commandTimeout: int.MaxValue);
                await _con.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                _con.Close();
            }
        }

        public async Task<List<BookingGraphModel>> BookingGraphAccountWise(string fromDate, string ToDate, string AccountId, string CityId)
        {
            try
            {
                await _con.OpenAsync();
                var query = "CALL `lcs_billing`.`sp_get_mrm_report_dashboad_12`('" + fromDate + "','" + ToDate + "','" + AccountId+ "','" + CityId + "');";
                var rs = await _con.QueryAsync<BookingGraphModel>(query, commandTimeout: int.MaxValue);
                await _con.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                _con.Close();
            }
        }


        public async Task<List<ReportDashboadAccountWiseSummaryModel>> ReportDashboadMultipleAccountWiseSummary(string fromDate, string toDate, List<string> accountId, string cityId)
        {
            try
            {

                cityId = Convert.ToString(cityId).PadLeft(5, '0');
                await _con.OpenAsync();
                string _query = @"SELECT 
                COUNT(DISTINCT c.`CLNT_ID`) AS Account,
                billing_date AS BookingDate,
                -- c.`CLNT_ID` AS Account,
                CONCAT( c.CLNT_NAME) AS ClientName,
                -- c.clnt_name AS Client_Name,    
                COUNT(*) AS TotalShipmentBooked
                FROM lcs_billing_download.billing_details b 
                INNER JOIN lcs_billing.client c  ON (b.client_id= c.clnt_id AND b.Station_id = c.city_id )
                INNER JOIN lcs_billing.client_central cc  ON (cc.client_id = c.CLNT_ID AND cc.City_id = c.City_id)
                LEFT OUTER JOIN lcs_billing.bank_booking info ON info.`cn_number` = b.`cn_number`
                LEFT JOIN `oms_leopards`.`city` o ON (b.station_id=o.city_id) 
                LEFT JOIN `oms_leopards`.city d ON (b.dest_city_id=d.city_id) 
                INNER JOIN lcs_billing.shipment_codes s ON (b.shipment_type_id=s.shipment_code_id)
                WHERE b.cn_number IS NOT NULL AND b.cn_number!='' AND b.is_deleted = 0 
                AND billing_date BETWEEN @fromDate AND @toDate
                AND cc.`client_id` IN @accountId
                 AND  cc.`city_id`= @cityId
                GROUP BY billing_date ORDER BY billing_date ASC;";

                var rs = await _con.QueryAsync<ReportDashboadAccountWiseSummaryModel>(_query, new { @fromDate = fromDate, @toDate= toDate, @accountId= accountId, @cityId= cityId }, commandTimeout: int.MaxValue);
                await _con.CloseAsync();
                return rs.ToList();
            }
            catch (MySqlException ex)
            {
                _con.Close();
                throw ex;
            }
        }


        public async Task<List<BookingGraphModel>> BookingGraphAccountWise(string fromDate, string toDate, List<string> accountId, string cityId)
        {
            try
            {

                cityId = Convert.ToString(cityId).PadLeft(5, '0');
                await _con.OpenAsync();
                string _query = @"SELECT 
                o.`province` AS Province,   
                b.`billing_date` AS BookingDate,
                b.cn_number AS  ConsignmentNo
                FROM lcs_billing_download.billing_details b 
                INNER JOIN lcs_billing.client c  ON (b.client_id= c.clnt_id AND b.Station_id = c.city_id )
                INNER JOIN lcs_billing.client_central cc  ON (cc.client_id = c.CLNT_ID AND cc.City_id = c.City_id)
                LEFT OUTER JOIN lcs_billing.bank_booking info ON info.`cn_number` = b.`cn_number`
                LEFT JOIN `oms_leopards`.`city` o ON (b.station_id=o.city_id) 
                LEFT JOIN `oms_leopards`.city d ON (b.dest_city_id=d.city_id) 
                INNER JOIN lcs_billing.shipment_codes s ON (b.shipment_type_id=s.shipment_code_id)
                WHERE b.cn_number IS NOT NULL AND b.cn_number!='' AND b.is_deleted = 0 
                AND billing_date BETWEEN @fromDate  AND @toDate
                AND cc.`client_id` IN @accountId
                -- cc.`client_id`=p_client_id 
                AND  cc.`city_id`=LPAD(@cityId,5,'0');";

                var rs = await _con.QueryAsync<BookingGraphModel>(_query, new { @fromDate = fromDate, @toDate = toDate, @accountId = accountId, @cityId = cityId }, commandTimeout: int.MaxValue);
                await _con.CloseAsync();
                return rs.ToList();
            }
            catch (MySqlException ex)
            {
                _con.Close();
                throw ex;
            }
        }

    }

}
