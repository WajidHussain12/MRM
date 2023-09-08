using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace DAL
{
    public class InternationalBookingHelper
    {
        public async Task<int> InsertInternationalBooking(InternationalShipmentDetailModel internationalShipmentModel, int User)
        {
            MySqlConnection con = new MySqlConnection(globalVariables.connnnString);
            await con.OpenAsync();
            var trans = con.BeginTransaction();
            try
            {
                var querybooking = @"INSERT INTO lcs_cms.bank_booking (customer_name,reference_no,address,contact_no,activity,user_id,station_id,odate,cn_number,
booking_date,client_id,cour_id,weight,pcs,shipment_type_id,dest_city_id,STATUS,insurance,booking_type,shipper_name,shipper_phone,shipper_address,
shipper_origin,cell1,cell2,email,remarks,is_deleted,fileid)
VALUES(  @rcv_company,  @rcv_id,  @rcv_address1,  @rcv_telephone, NOW(), " + User+ @",  @shp_city_code,  @shipment_date,  @cn_number,
@shipment_date,  @ClientID,  0,  @weight,  @pieces,  @product,  @shp_city_code, '',   @InsuredAmount,  'INTERNATIONAL',  
@shp_name,  @shp_mobile,  @shp_address1,  @shp_city,  @shp_telephone,  @shp_mobile, @shp_email, @contents,  0,0);";
                
                var rsbooking = await con.ExecuteAsync(querybooking, internationalShipmentModel);
                if(rsbooking == 1)
                {
                    var query = @"SET @SNO = (SELECT MAX(IFNULL(Sno,0))+1 AS Sno FROM lcs_cms.intl_shipmentdetail);
        INSERT INTO lcs_cms.intl_shipmentdetail(
        Sno,awb_no , cn_number , pieces , weight , vol_weight , contents ,shipment_value , currency_code ,shipment_date , product , rcv_id ,
        rcv_company , rcv_attention ,rcv_country ,rcv_country_code , rcv_address1 , rcv_address2 ,rcv_address3 ,rcv_city ,rcv_zip_code ,
        rcv_city_code ,rcv_state ,rcv_telephone ,rcv_mobile , rcv_email ,shp_company ,shp_name ,shp_country ,shp_country_code , shp_address1 ,
        shp_address2 ,shp_address3 ,shp_zip_code ,shp_city_code ,shp_city ,shp_state , shp_mobile ,shp_telephone , shp_email , is_sync,
        CNIC,ShipService,IsVoid,AmountPkr,InsuredAmount,user_id,activity, custom_value)       
        VALUES  (@SNO, '' ,@cn_number ,@pieces ,@weight ,@vol_weight ,@contents ,@shipment_value ,@currency_code ,@shipment_date ,@product ,
        @rcv_id ,@rcv_company ,@rcv_attention ,@rcv_country ,@rcv_country_code ,@rcv_address1 ,@rcv_address2 ,@rcv_address3 ,@rcv_city ,@rcv_zip_code ,
        @rcv_city_code ,@rcv_state ,@rcv_telephone ,@rcv_mobile ,@rcv_email ,@shp_company ,@shp_name ,@shp_country ,@shp_country_code ,@shp_address1 ,
        @shp_address2 ,@shp_address3 ,@shp_zip_code ,@shp_city_code ,@shp_city,@shp_state ,@shp_mobile ,@shp_telephone ,@shp_email ,0,@CNIC,@ShipService,0,
        @AmountPkr,@InsuredAmount, " + User + ",NOW(), @cust_value);";

                    var rs = await con.ExecuteAsync(query, internationalShipmentModel);
                    if(rs == 1)
                    {
                        trans.Commit();
                    }
                    else
                    {
                        rsbooking = 0;
                        trans.Rollback();
                    }
                }
                await con.CloseAsync();
                return rsbooking;

            }
            catch (Exception ex)
            {
                trans.Rollback();
                await con.CloseAsync();
                return 0;
            }
        }
        public async Task<List<dynamic>> GetClientById(string ClientId, string CityId)
        {
            MySqlConnection con = new MySqlConnection(globalVariables.connString);
            
            try
            {
                var query = @"SELECT * FROM lcs_billing.client_central cc
LEFT JOIN lcs_billing.client c ON c.clnt_id = cc.client_id AND c.city_id = cc.city_id AND c.clnt_status_code = 'ACTIVE'
WHERE c.clnt_status_code = 'ACTIVE'
AND c.CLNT_ID IN (" + ClientId + @") 
AND c.City_id IN (" + CityId + ");";
                await con.OpenAsync();
                var rs = await con.QueryAsync<dynamic>(query);
                await con.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex)
            {
                await con.CloseAsync();
                return null;
            }
        }

        public async Task<List<ShipmentType>> getShipmentType()
        {
            MySqlConnection con = new MySqlConnection(globalVariables.connString);
            
            try
            {
                var query = @"SELECT shipment_code_id,shipment_type FROM lcs_billing.`shipment_codes` WHERE shipment_code_id IN (30,31);";
                await con.OpenAsync();
                var rs = await con.QueryAsync<ShipmentType>(query);
                await con.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex)
            {
                await con.CloseAsync();
                return null;
            }
        }

        public async Task<List<ConsigneeCountry>> getConsigneeCountry()
        {
            MySqlConnection con = new MySqlConnection(globalVariables.connString);
            
            try
            {
                var query = @"SELECT ic.* FROM lcs.city c
INNER JOIN leopards.country_dhl ic ON c.CITY_ID=RIGHT(CONCAT ('0000000',ic.country_id),5)
WHERE c.PROVINCE='I';";
                await con.OpenAsync();
                var rs = await con.QueryAsync<ConsigneeCountry>(query);
                await con.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex)
            {
                await con.CloseAsync();
                return null;
            }
        }
        public async Task<List<ConsigneeCity>> getConsigneeCity(string CountryCode)
        {
            MySqlConnection con = new MySqlConnection(globalVariables.connString);
            
            try
            {
                var query = @"SELECT 
IF(dc.zip_long='',dc.city_name,CONCAT ('[',dc.zip_long ,'] ',dc.city_name)) AS City,DC.* FROM leopards.city_dhl dc 
WHERE dc.country_code='" + CountryCode + "';";
                await con.OpenAsync();
                var rs = await con.QueryAsync<ConsigneeCity>(query);
                await con.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex)
            {
                await con.CloseAsync();
                return null;
            }
        }
        public async Task<List<DropDownSelect>> getInvoiceTypes()
        {
            MySqlConnection con = new MySqlConnection(globalVariables.connnnString);
            try
            {
                
                var query = @"SELECT * FROM lcs_setup.invoicetypes_int WHERE IsActive = 1;";
                await con.OpenAsync();
                var rs = await con.QueryAsync<DropDownSelect>(query);
                await con.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex) {
                await con.CloseAsync();
                return null;
            }
            
        }

        public async Task<int> SaveInvoiceData(List<InvoiceModel> invoiceModel) 
        {
            MySqlConnection con = new MySqlConnection(globalVariables.connnnString);
            await con.OpenAsync();
            var trans = con.BeginTransaction();
            try
            {
                var queryinvoiceitems = "";
                var queryinvoice = @"INSERT INTO lcs_cms.intl_invoice (CN,Custom_Invoice_Type,Invoice_No,Term_Of_Payment,Package_Remarks,Invoice_Date,Named_Destination_Port,Type_Of_Export,IncoTerm,Reason_For_Export,Comments,Currency,activity)
VALUES(  '" + invoiceModel[0].CN+ "',  '" + invoiceModel[0].Custom_Invoice_Type+ "',  '" + invoiceModel[0].Invoice_No+ "',  '" + invoiceModel[0].Term_Of_Payment+ "',  '" + invoiceModel[0].Package_Remarks+ "',  '" + invoiceModel[0].Invoice_Date+ "',  '" + invoiceModel[0].Named_Destination_Port+ "',  '" + invoiceModel[0].Type_Of_Export+ "',  '" + invoiceModel[0].IncoTerm+ "',  '" + invoiceModel[0].Reason_For_Export+ "',  '" + invoiceModel[0].Comments+ "',  '" + invoiceModel[0].Currency+ "',  NOW());";
                var rsinvoice = await con.ExecuteAsync(queryinvoice);
                
                
                
                
                if (rsinvoice == 1)
                {
                    foreach (var items in invoiceModel)
                    {
                        queryinvoiceitems = @"INSERT INTO lcs_cms.intl_invoice_items (CN,SNO,invoice_no,Description,Unit_Type,No_Of_Package,Quantity,Unit_Value,Net_Weight,Gross_Weight,Commodity_Code,Manufacture_Country,State_Of_Origin,Item_SubTotal,activity)
VALUES(  '" + items.CN + "',  " + items.SNO + ",  '" + items.invoice_no_item + "',  '" + items.Description + "',  '" + items.Unit_Type + "',  " + items.No_Of_Package + ",  " + items.Quantity + ",  " + items.Unit_Value + ",  " + items.Net_Weight + ",  " + items.Gross_Weight + ",  '" + items.Commodity_Code + "',  '" + items.Manufacture_Country + "',  '" + items.State_Of_Origin + "',  " + items.Item_SubTotal + ",  NOW());";
                        var rsinvoiceitems = await con.ExecuteAsync(queryinvoiceitems);
                    }
                    
                    trans.Commit();
                }
                else {
                    trans.Rollback();
                }
                
                await con.CloseAsync();
                return rsinvoice;
            }
            catch (Exception ex) {
                trans.Rollback();
                await con.CloseAsync();
                return 0;
            }
            
        }

        public async Task<List<float>> getDollarToPKRRates()
        {
            MySqlConnection con = new MySqlConnection(globalVariables.connString);

            try
            {
                var query = @"SELECT rate FROM `lcs_billing`.`dollar_rates` a
WHERE ratemonth=
(SELECT MAX(ratemonth)  FROM `lcs_billing`.`dollar_rates` a);";
                await con.OpenAsync();
                var rs = await con.QueryAsync<float>(query);
                await con.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex)
            {
                await con.CloseAsync();
                return null;
            }
        }
    }
}
