using Dapper;
using MySql.Data.MySqlClient;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace DAL
{
    public class CardHelper
    {

        public List<City> getAllCities()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                //command.CommandText = "select * from lcs_billing.bank_city  order by City_Name";

                command.CommandText = @"SELECT * FROM lcs.city where province != 'I' order by city_name";

                MySqlDataReader dr = command.ExecuteReader();

                List<City> lstBooking = new List<City>();
                while (dr.Read())
                {
                    City bk = new City();
                    bk.City_Id = Convert.ToInt32(dr["City_Id"].ToString());
                    bk.CityId = dr["City_Id"].ToString();
                    bk.City_Name = dr["City_Name"].ToString();
                    //bk.City_Short_Code = dr["City_Short_Code"].ToString();
                    lstBooking.Add(bk);

                }


                conn.Close();

                return lstBooking;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public List<BankReasons> getAllReasons()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "select * from lcs_billing.bank_reason  order by reason";

                MySqlDataReader dr = command.ExecuteReader();

                List<BankReasons> lstBooking = new List<BankReasons>();
                while (dr.Read())
                {
                    BankReasons bk = new BankReasons();

                    bk.Reason = dr["Reason"].ToString();
                    bk.Status = dr["Status"].ToString();
                    //bk.City_Short_Code = dr["City_Short_Code"].ToString();


                    lstBooking.Add(bk);

                }


                conn.Close();

                return lstBooking;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public List<BankFileInfo> getAllFiles()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "select * from lcs_billing.bank_file  order by activity desc,file_name asc";

                MySqlDataReader dr = command.ExecuteReader();

                List<BankFileInfo> lstBooking = new List<BankFileInfo>();

                BankFileInfo bk1 = new BankFileInfo();
                bk1.File_Name = " SELECT FILE";
                bk1.FileId = 0;
                lstBooking.Add(bk1);
                while (dr.Read())
                {
                    BankFileInfo bk = new BankFileInfo();

                    bk.File_Name = dr["File_Name"].ToString();
                    bk.FileId = Convert.ToInt32(dr["File_Id"]);
                    //bk.City_Short_Code = dr["City_Short_Code"].ToString();
                    lstBooking.Add(bk);

                }


                conn.Close();

                return lstBooking;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public List<ShipmentType> getAllShipmentTypes()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT * FROM lcs_billing.shipment_codes";

                MySqlDataReader dr = command.ExecuteReader();

                List<ShipmentType> lstShipmentTypes = new List<ShipmentType>();
                while (dr.Read())
                {
                    ShipmentType bk = new ShipmentType();

                    bk.shipment_code_id = Convert.ToInt32(dr["shipment_code_id"].ToString());
                    bk.shipment_type = dr["shipment_type"].ToString();
                    bk.code = dr["code"].ToString();
                    bk.geo_area_type = dr["geo_area_type"].ToString();
                    bk.units = dr["units"].ToString();
                    bk.additional_kg_box = Convert.ToBoolean(dr["additional_kg_box"].ToString());
                    bk.local_rates_apply = Convert.ToBoolean(dr["local_rates_apply"].ToString());
                    bk.rate_calculation = dr["rate_calculation"].ToString();
                    bk.min_kg = Convert.ToBoolean(dr["min_kg"].ToString());


                    lstShipmentTypes.Add(bk);

                }

                conn.Close();

                return lstShipmentTypes;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public List<Client> getClients(string cityid)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                ////command.CommandTimeout = int.MaxValue;
                command.CommandText = "SELECT clnt_id,concat(clnt_id,'  ',clnt_name) as clnt_name,address,cell1, city_id FROM lcs_billing.client where city_id = '" + cityid + "' ";
                // command.Parameters.AddWithValue("@city_id", cityid);

                MySqlDataReader dr = command.ExecuteReader();

                List<Client> lstClients = new List<Client>();
                while (dr.Read())
                {
                    Client bk = new Client();

                    bk.Clnt_Id = dr["Clnt_Id"].ToString();
                    bk.Clnt_Name = dr["Clnt_Name"].ToString();
                    if (dr["City_Id"].ToString() != "")
                    {
                        bk.City_Id = Convert.ToInt32(dr["City_Id"].ToString());
                    }
                    bk.CityId = dr["City_Id"].ToString();
                    bk.Address = dr["address"].ToString();
                    bk.Cell1 = dr["cell1"].ToString();


                    lstClients.Add(bk);

                }


                conn.Close();

                return lstClients;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public List<Client> getCentralIds()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandTimeout = int.MaxValue;
                command.CommandText = @"SELECT c.city_name,a.* 
                FROM (select cc.city_id, cc.central_id
                             from lcs_billing.client_central cc
                             left join lcs_billing.`client` c on c.clnt_id = cc.client_id and c.city_id = cc.city_id and c.clnt_status_code = 'ACTIVE'
                             where c.clnt_status_code = 'ACTIVE' group by cc.central_id order by cc.central_id)a
                INNER JOIN lcs.city c on a.city_id = c.city_id
                ORDER BY city_name,central_id";

                MySqlDataReader dr = command.ExecuteReader();

                List<Client> lstClients = new List<Client>();
                while (dr.Read())
                {
                    Client bk = new Client();

                    bk.Central_Id = dr["central_id"].ToString();

                    if (dr["City_Id"].ToString() != "")
                    {
                        bk.City_Id = Convert.ToInt32(dr["City_Id"].ToString());
                    }
                    bk.City_Name = dr["City_Name"].ToString();
                    bk.CityId = dr["City_Id"].ToString();

                    lstClients.Add(bk);

                }


                conn.Close();

                return lstClients;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }



        public List<Client> getCentralClients()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandTimeout = int.MaxValue;
                //command.CommandText = @"SELECT central_id,central_name FROM lcs_billing.client_central_name;";

                command.CommandText = @"SELECT c.city_name,a.* 
                                                                    FROM (select cc.city_id, cc.central_id, c.clnt_id, c.clnt_name,c.clnt_branch AS BankBranch
                                                                                from lcs_billing.client_central cc
                                                                                left join lcs_billing.`client` c on c.clnt_id = cc.client_id and c.city_id = cc.city_id and c.clnt_status_code = 'ACTIVE'
                                                                                where c.clnt_status_code = 'ACTIVE' order by cc.central_id)a
                                                                    INNER JOIN lcs.city c on a.city_id = c.city_id
                                                                    ORDER BY city_name,central_id";

                //// command.Parameters.AddWithValue("@city_id", cityid);

                MySqlDataReader dr = command.ExecuteReader();

                List<Client> lstClients = new List<Client>();
                while (dr.Read())
                {
                    Client bk = new Client();

                    bk.Clnt_Id = dr["clnt_id"].ToString();
                    bk.Central_Id = dr["central_id"].ToString();
                    bk.Central_Name = dr["central_id"].ToString();
                    bk.City_Id = Convert.ToInt32(dr["city_id"].ToString());
                    bk.CityId = dr["city_id"].ToString();
                    bk.City_Name = dr["city_name"].ToString();
                    bk.Clnt_Name = dr["clnt_name"].ToString();
                    bk.BankBranch = dr["BankBranch"].ToString(); 

                    lstClients.Add(bk);

                }


                conn.Close();

                return lstClients;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }




        public List<Client> getClientsByCentralId(int centralid)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandTimeout = int.MaxValue;
                //                command.CommandText = @"SELECT cc.city_id,cc.client_id,c.clnt_name,cc.central_id,n.central_name
                //                FROM lcs_billing.client_central cc
                //                Left join lcs_billing.`client` c on c.clnt_id = cc.client_id and c.city_id = cc.city_id and clnt_status_code = 'ACTIVE'
                //                Left join lcs_billing.client_central_name n on cc.central_id = n.central_id
                //                Where n.central_id = '" + centralid + "'";

                command.CommandText = @"SELECT c.city_name,a.* 
                FROM (select cc.city_id, cc.central_id, c.clnt_id, c.clnt_name,c.clnt_branch as BankBranch
                             from lcs_billing.client_central cc
                             left join lcs_billing.`client` c on c.clnt_id = cc.client_id and c.city_id = cc.city_id and c.clnt_status_code = 'ACTIVE'
                             where c.clnt_status_code = 'ACTIVE' order by cc.central_id)a
                INNER JOIN lcs.city c on a.city_id = c.city_id
                WHERE a.central_id = " + centralid + " ORDER BY city_name,central_id";


                //command.Parameters.AddWithValue("@city_id", cityid);

                MySqlDataReader dr = command.ExecuteReader();

                List<Client> lstClients = new List<Client>();
                while (dr.Read())
                {
                    Client bk = new Client();

                    bk.Clnt_Id = dr["clnt_id"].ToString();
                    bk.Clnt_Name = dr["Clnt_Name"].ToString();
                    if (dr["City_Id"].ToString() != "")
                    {
                        bk.City_Id = Convert.ToInt32(dr["City_Id"].ToString());
                    }
                    bk.City_Name = dr["City_Name"].ToString();
                    bk.CityId = dr["City_Id"].ToString();
                    
                    bk.Central_Id = dr["central_id"].ToString();

                    bk.BankBranch = dr["BankBranch"].ToString();
                    //bk.Central_Name = dr["central_name"].ToString();

                    lstClients.Add(bk);

                }


                conn.Close();

                return lstClients;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }



        public bool getByReference(string Reference)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT * FROM lcs_billing.bank_booking where reference_no = '" + Reference + "'";
                // command.Parameters.AddWithValue("@city_id", cityid);

                MySqlDataReader dr = command.ExecuteReader();

                BankBooking bk = new BankBooking();
                bool Result = false;
                while (dr.Read())
                {

                    Result = true;
                    //bk.Client_Id = dr["Client_Id"].ToString();
                    //bk.Cn_Number = dr["Cn_Number"].ToString();


                }


                conn.Close();

                return Result;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }




        //        public List<BankBooking> getByClientStationOdate(string station_id, string clnt_id, string o_date)
        //        {
        //            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
        //            MySqlCommand command = conn.CreateCommand();

        //            try
        //            {
        //                conn.Open();
        //                command.CommandText = @"select * from
        //                (SELECT * FROM lcs_billing.bank_booking where client_id = @clnt_id and station_id = @station_id and odate = @o_date order by activity desc, fileid desc)a
        //                group by a.reference_no";

        //                command.Parameters.AddWithValue("@station_id", station_id.PadLeft(5,'0'));
        //                command.Parameters.AddWithValue("@clnt_id", clnt_id);
        //                command.Parameters.AddWithValue("@o_date", o_date);

        //                MySqlDataReader dr = command.ExecuteReader();

        //                List<BankBooking> listbb = new List<BankBooking>();

        //                bool Result = false;
        //                while (dr.Read())
        //                {
        //                    BankBooking bb = new BankBooking();

        //                    bb.Booking_Id = dr["Booking_Id"].ToString();
        //                    bb.Address = dr["Address"] == DBNull.Value ? "" : dr["Address"].ToString();
        //                    bb.Contact_No = dr["Contact_No"] == DBNull.Value ? "" : dr["Contact_No"].ToString();
        //                    bb.Customer_Name = dr["Customer_Name"] == DBNull.Value ? "" : dr["Customer_Name"].ToString();
        //                    bb.Product_Name = dr["Product_Name"] == DBNull.Value ? "" : dr["Product_Name"].ToString();
        //                    bb.Reference_No = dr["Reference_No"] == DBNull.Value ? "" : dr["Reference_No"].ToString();
        //                    bb.Station_Id = dr["Station_Id"].ToString();
        //                    bb.FileId = Convert.ToInt32(dr["FileId"]);

        //                    if (dr["cn_number"] != DBNull.Value)
        //                    {

        //                        bb.BookingType = dr["Booking_Type"].ToString();
        //                        bb.Booking_Date = string.Format("{0:yyyy-MM-dd}", dr["Booking_Date"]);
        //                        bb.Client_Id = dr["Client_Id"].ToString();
        //                        bb.Cn_Number = dr["Cn_Number"].ToString();
        //                        bb.Cour_Id = dr["Cour_Id"].ToString();
        //                        bb.Ref_No = dr["Reference_No"].ToString();
        //                        bb.Shipment_Type_Id = dr["Shipment_Type_Id"].ToString();
        //                        bb.Shipment_Type = dr["Shipment_Type"].ToString();
        //                        bb.Weight = Convert.ToInt32(dr["Weight"]);
        //                        //bb.Pbag = dr["Pbag"].ToString();
        //                        bb.Shipment = dr["shipment_type"].ToString();
        //                        bb.Destination = dr["city_name"].ToString();
        //                        bb.Origin = dr["origin"].ToString();
        //                        bb.Destination_Id = dr["dest_city_id"].ToString();
        //                        bb.UserName = dr["user_name"].ToString();
        //                        bb.User_Id = dr["User_Id"].ToString();
        //                        bb.IsUsed = true;
        //                        //bb.Br_Code = dr["Br_Code"] == DBNull.Value ? "" : dr["Br_Code"].ToString();
        //                        //bb.Br_Name = dr["Br_Name"] == DBNull.Value ? "" : dr["Br_Name"].ToString();
        //                        //bb.Br_Address = dr["Br_Address"] == DBNull.Value ? "" : dr["Br_Address"].ToString();
        //                        //bb.Insurance = Convert.ToDecimal(dr["Insurance"]);
        //                        bb.Pcs = Convert.ToInt32(dr["pcs"]);
        //                        //bb.CostCenter = dr["CostCenter"] == DBNull.Value ? "" : dr["CostCenter"].ToString();
        //                        bb.Shipper_Name = dr["Shipper_Name"] == DBNull.Value ? "" : dr["Shipper_Name"].ToString();
        //                        bb.Shipper_Address = dr["Shipper_Address"] == DBNull.Value ? "" : dr["Shipper_Address"].ToString();
        //                        bb.Shipper_Phone = dr["Shipper_Phone"] == DBNull.Value ? "" : dr["Shipper_Phone"].ToString();
        //                        //bb.Shipper_Vendor_Id = dr["Shipper_Vendor_no"] == DBNull.Value ? "" : dr["Shipper_Vendor_no"].ToString();
        //                        //bb.Shipper_Vendor_Name = dr["Shipper_Vendor_Name"] == DBNull.Value ? "" : dr["Shipper_Vendor_Name"].ToString();
        //                        //bb.Shipper_Vendor_Phone = dr["Shipper_Vendor_Phone"] == DBNull.Value ? "" : dr["Shipper_Vendor_Phone"].ToString();
        //                        //bb.Shipper_Vendor_Address = dr["Shipper_Vendor_Address"] == DBNull.Value ? "" : dr["Shipper_Vendor_Address"].ToString();
        //                        bb.Shipper_Origin = dr["Shipper_Origin"] == DBNull.Value ? "" : dr["Shipper_Origin"].ToString();

        //                        //bb.PouchList = getPouchListByCn(dr["Cn_Number"].ToString(), string.Format("{0:yyyy-MM-dd}", dr["Booking_Date"]));

        //                    }

        //                    listbb.Add(bb);

        //                }

        //                conn.Close();

        //                return listbb;

        //            }
        //            catch (Exception ex)
        //            {

        //                throw ex;
        //            }

        //        }






        public bool getByCN(string Cn)
        {
            // MySqlConnection conn = new MySqlConnection("server=113.203.251.178;userid=root;password=lcs123*;database=lcs;Max Pool Size=2000;Connect Timeout=120");
            //MySqlConnection conn = new MySqlConnection(globalVariables.ConStrDotNet);
            MySqlConnection conn = new MySqlConnection(globalVariables.conStringCentral);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT * FROM book_dispatch where cn_number = '" + Cn + "'";
                // command.Parameters.AddWithValue("@city_id", cityid);

                MySqlDataReader dr = command.ExecuteReader();

                BankBooking bk = new BankBooking();
                bool Result = false;
                while (dr.Read())
                {

                    //bk.Client_Id = dr["Client_Id"].ToString();
                    //bk.Cn_Number = dr["Cn_Number"].ToString();
                    //bk.Ref_No = dr["Cn_Number"].ToString();

                    Result = true;

                }


                conn.Close();

                return Result;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }




        public bool checkCNExits(string Cn)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT * FROM lcs_billing.bank_booking where cn_number = '" + Cn + "'";
                // command.Parameters.AddWithValue("@city_id", cityid);

                MySqlDataReader dr = command.ExecuteReader();

                BankBooking bk = new BankBooking();
                bool Result = false;
                while (dr.Read())
                {

                    //bk.Client_Id = dr["Client_Id"].ToString();
                    //bk.Cn_Number = dr["Cn_Number"].ToString();
                    //bk.Ref_No = dr["Cn_Number"].ToString();

                    Result = true;

                }


                conn.Close();

                return Result;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public long SaveFile(string FileName, string City, long fileLength)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();



                command.CommandText = @"replace into lcs_billing.bank_file (file_name,station_id,filelength) 
                values(@file_name, @station_id,@filelength);";

                command.Parameters.AddWithValue("@file_name", FileName);
                command.Parameters.AddWithValue("@station_id", City);
                command.Parameters.AddWithValue("@filelength", fileLength);
                command.ExecuteNonQuery();

                long Result = command.LastInsertedId;
                conn.Close();

                return Result;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        //used for old with data form
        public bool SaveFileData(List<BankBooking> list, string FileName, string City, long fileLength)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            conn.Open();
            MySqlTransaction myTrans = conn.BeginTransaction();

            try
            {



                command.CommandText = @"replace into lcs_billing.bank_file (file_name,station_id,filelength) 
                values(@file_name, @station_id,@filelength);";

                command.Parameters.AddWithValue("@file_name", FileName);
                command.Parameters.AddWithValue("@station_id", City);
                command.Parameters.AddWithValue("@filelength", fileLength);
                command.ExecuteNonQuery();

                long FileId = command.LastInsertedId;
                command.Parameters.Clear();


                foreach (BankBooking bb in list)
                {

                    ////                    command.CommandText = @"insert into lcs_billing.bank_booking (customer_name, reference_no, address, contact_no, product_name,station_id,fileid,user_id,br_code,br_name,br_address,client_id,odate) 
                    ////                    values(@customer_name, @reference_no, @address, @contact_no, @product_name,@station_id,@fileid,@user_id,@br_code,@br_name,@br_address,@client_id,@odate);";

                    command.CommandText = @"insert into lcs_billing.bank_file_detail 
                    (fileid, customer_name, reference_no, address, contact_no, product_name, user_id, station_id, odate, client_id, pcs, dest_city_id,br_code, br_name, br_address, cell1, cell2, email, remarks) 
                    values
                    (@fileid,@customer_name, @reference_no, @address, @contact_no, @product_name,@user_id,@station_id,@odate, @client_id, @pcs, @dest_city_id,@br_code,@br_name, @br_address,@cell1,@cell2,@email,@remarks);";

                    command.Parameters.AddWithValue("@fileid", FileId);
                    command.Parameters.AddWithValue("@customer_name", bb.Customer_Name);
                    command.Parameters.AddWithValue("@reference_no", bb.Reference_No);
                    command.Parameters.AddWithValue("@address", bb.Address);
                    command.Parameters.AddWithValue("@contact_no", string.IsNullOrEmpty(bb.Contact_No) == true ? "" : bb.Contact_No);
                    command.Parameters.AddWithValue("@product_name", string.IsNullOrEmpty(bb.Product_Name) == true ? "" : bb.Product_Name);
                    command.Parameters.AddWithValue("@user_id", bb.User_Id);
                    command.Parameters.AddWithValue("@station_id", bb.Station_Id);
                    DateTime odate = DateTime.ParseExact(bb.ODate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    command.Parameters.AddWithValue("@odate", string.Format("{0:yyyy-MM-dd}", odate));
                    command.Parameters.AddWithValue("@client_id", bb.Client_Id.PadLeft(6, '0'));

                    command.Parameters.AddWithValue("@br_code", string.IsNullOrEmpty(bb.Br_Code) == true ? "" : bb.Br_Code);//bb.Br_Code);
                    command.Parameters.AddWithValue("@br_name", string.IsNullOrEmpty(bb.Br_Name) == true ? "" : bb.Br_Name);//bb.Br_Name);
                    command.Parameters.AddWithValue("@br_address", string.IsNullOrEmpty(bb.Br_Address) == true ? "" : bb.Br_Address);//bb.Br_Address);

                    //newly added
                    //command.Parameters.AddWithValue("@weight", bb.Weight);
                    command.Parameters.AddWithValue("@pcs", bb.Pcs);
                    //command.Parameters.AddWithValue("@shipment_type_id", DBNull.Value);
                    //command.Parameters.AddWithValue("@pbag", DBNull.Value);
                    command.Parameters.AddWithValue("@dest_city_id", bb.Destination_Id);
                    //command.Parameters.AddWithValue("@bank_date", DBNull.Value);
                    //command.Parameters.AddWithValue("@costcenter", DBNull.Value);
                    //command.Parameters.AddWithValue("@booking_type", DBNull.Value);
                    command.Parameters.AddWithValue("@cell1", bb.Cell1);
                    command.Parameters.AddWithValue("@cell2", bb.Cell2);
                    command.Parameters.AddWithValue("@email", bb.Email);
                    command.Parameters.AddWithValue("@remarks", bb.Remarks);

                    command.ExecuteNonQuery();
                    command.Parameters.Clear();
                }

                myTrans.Commit();

                conn.Close();

                return true;

            }
            catch (Exception ex)
            {
                myTrans.Rollback();
                throw ex;
            }

        }
        public bool New_SaveFileData(List<BankBooking> list, string FileName, string City, long fileLength)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            conn.Open();
            MySqlTransaction myTrans = conn.BeginTransaction();

            try
            {



                command.CommandText = @"replace into lcs_billing.bank_file (file_name,station_id,filelength) 
                values(@file_name, @station_id,@filelength);";

                command.Parameters.AddWithValue("@file_name", FileName);
                command.Parameters.AddWithValue("@station_id", City);
                command.Parameters.AddWithValue("@filelength", fileLength);
                command.ExecuteNonQuery();

                long FileId = command.LastInsertedId;
                command.Parameters.Clear();

                StringBuilder Query = new StringBuilder();
                Query.Append(@"insert into lcs_billing.bank_file_detail (fileid, customer_name, reference_no, address, contact_no, product_name, user_id, station_id, odate, client_id, pcs, dest_city_id,br_code, br_name, br_address, cell1, cell2, email, remarks) values ");
                foreach (BankBooking bb in list)
                {
                    DateTime odate = DateTime.ParseExact(bb.ODate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    Query.Append(string.Format("({0},'{1}','{2}','{3}','{4}','{5}',{6},'{7}','{8}','{9}',{10},'{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}'),"
                                ,
                                FileId,
                                bb.Customer_Name,
                                bb.Reference_No,
                                bb.Address,
                                string.IsNullOrEmpty(bb.Contact_No) == true ? "" : bb.Contact_No,
                                string.IsNullOrEmpty(bb.Product_Name) == true ? "" : bb.Product_Name,
                                bb.User_Id,
                                bb.Station_Id,
                                string.Format("{0:yyyy-MM-dd}", odate),
                                bb.Client_Id.PadLeft(6, '0'),
                                bb.Pcs,
                                bb.Destination_Id,
                                string.IsNullOrEmpty(bb.Br_Code) == true ? "" : bb.Br_Code,
                                string.IsNullOrEmpty(bb.Br_Name) == true ? "" : bb.Br_Name,
                                string.IsNullOrEmpty(bb.Br_Address) == true ? "" : bb.Br_Address,
                                bb.Cell1,
                                bb.Cell2,
                                bb.Email,
                                bb.Remarks
                            ));
                }
                var query = Query.ToString().Replace(",,", ",");
                query = query.TrimEnd(',');
                var rs =  conn.ExecuteAsync(query);
                if (rs.Result > 0)
                {
                    myTrans.Commit();
                }
                else
                {
                    myTrans.Rollback();
                }
                
                conn.Close();

                return true;

            }
            catch (Exception ex)
            {
                myTrans.Rollback();
                conn.Close();
                throw ex;
            }

        }
        //old save with data
        public bool SaveBankBooking(BankBooking bb, string ClientId, string ODate)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);//centeral billing
            MySqlConnection conn2 = new MySqlConnection(globalVariables.ConStrDotNet);//online

            MySqlCommand command = conn.CreateCommand();
            MySqlTransaction tran = null;
            int Result = 0;

            try
            {
                conn.Open();
                tran = conn.BeginTransaction();

                command.Transaction = tran;
                ////                command.CommandText = @"update lcs_billing.bank_booking
                ////                SET cn_number= @cn_number,  booking_date= @booking_date, client_id = @client_id,cour_id= @cour_id, weight= @weight,
                ////                shipment_type_id= @shipment_type_id, pbag= @pbag, user_id= @user_id,dest_city_id= @dest,insurance= @insurance,
                ////                Pcs = @pcs,  costcenter = @costcenter,  cell1 = @cell1,  cell2 = @cell2,  email = @email,  remarks = @remarks
                ////                WHERE reference_no=@ref_no  and client_id=@client_id and odate=@odate";

                //                command.CommandText = @"INSERT INTO lcs_billing.bank_booking
                //                (customer_name, reference_no, address, contact_no, product_name,  user_id, station_id, fileid, odate, cn_number, booking_date, client_id, cour_id, weight, pcs, shipment_type_id, pbag, dest_city_id, bank_date, br_code, br_name, br_address, insurance, costcenter, booking_type, shipper_vendor_no, shipper_vendor_name, shipper_vendor_phone, shipper_vendor_address, shipper_name, shipper_phone, shipper_address, shipper_origin, cell1, cell2, email, remarks)      
                //                values(@customer_name, @reference_no, @address, @contact_no, @product_name,  @user_id, @station_id, @fileid,@odate, @cn_number, @booking_date, @client_id, @cour_id, @weight, @pcs, @shipment_type_id, @pbag, @dest_city_id,@bank_date,@br_code,@br_name,@br_address,@insurance,@costcenter,@booking_type,@shipper_vendor_no, @shipper_vendor_name, @shipper_vendor_phone, @shipper_vendor_address, @shipper_name, @shipper_phone, @shipper_address, @shipper_origin, @cell1, @cell2, @email, @remarks)
                //                on duplicate key update address=@address,customer_name=@customer_name,reference_no=@reference_no,booking_date=@booking_date,
                //                client_id= @client_id, cour_id=@cour_id, weight=@weight, pcs=@pcs, shipment_type_id=@shipment_type_id, pbag=@pbag, user_id=@user_id,dest_city_id=@dest_city_id,bank_date=@bank_date,br_code=@br_code,br_name=@br_name,br_address=@br_address,insurance=@insurance,costcenter=@costcenter,booking_type=@booking_type,shipper_vendor_no=@shipper_vendor_no, shipper_vendor_name=@shipper_vendor_name, shipper_vendor_phone=@shipper_vendor_phone, shipper_vendor_address=@shipper_vendor_address=@shipper_vendor_address, 
                //                shipper_name=@shipper_name, shipper_phone=@shipper_phone, shipper_address=@shipper_address, shipper_origin=@shipper_origin";


                command.CommandText = @"INSERT INTO lcs_billing.bank_booking
                (customer_name, reference_no, address, contact_no, product_name,  user_id, station_id, fileid, odate, cn_number, booking_date, client_id, cour_id, weight, pcs, shipment_type_id, pbag, dest_city_id, bank_date, br_code, br_name, br_address, insurance, costcenter, booking_type, shipper_vendor_no, shipper_vendor_name, shipper_vendor_phone, shipper_vendor_address, shipper_name, shipper_phone, shipper_address, shipper_origin, cell1, cell2, email, remarks)      
                VALUES (@customer_name, @reference_no, @address, @contact_no, @product_name,  @user_id, @station_id, @fileid,@odate, @cn_number, @booking_date, @client_id, @cour_id, @weight, @pcs, @shipment_type_id, @pbag, @dest_city_id,@bank_date,@br_code,@br_name,@br_address,@insurance,@costcenter,@booking_type,@shipper_vendor_no, @shipper_vendor_name, @shipper_vendor_phone, @shipper_vendor_address, @shipper_name, @shipper_phone, @shipper_address, @shipper_origin, @cell1, @cell2, @email, @remarks)
                ON DUPLICATE KEY UPDATE pbag=@pbag,shipment_type_id=@shipment_type_id,booking_date=@booking_date,cour_id=@cour_id, weight=@weight, pcs=@pcs,  costcenter=@costcenter, remarks = @remarks, dest_city_id=@dest_city_id";


                command.Parameters.AddWithValue("@customer_name", bb.Customer_Name);
                command.Parameters.AddWithValue("@reference_no", bb.Reference_No);
                command.Parameters.AddWithValue("@address", bb.Address);
                command.Parameters.AddWithValue("@contact_no", bb.Contact_No);
                command.Parameters.AddWithValue("@product_name", bb.Product_Name);
                command.Parameters.AddWithValue("@user_id", bb.User_Id);
                command.Parameters.AddWithValue("@Station_id", bb.Station_Id);
                command.Parameters.AddWithValue("@fileid", bb.FileId);
                command.Parameters.AddWithValue("@odate", bb.ODate);
                command.Parameters.AddWithValue("@cn_number", !string.IsNullOrEmpty(bb.Cn_Number) ? bb.Cn_Number.ToUpper() : "");
                command.Parameters.AddWithValue("@booking_date", bb.Booking_Date);
                command.Parameters.AddWithValue("@client_id", bb.Client_Id.PadLeft(6, '0'));
                command.Parameters.AddWithValue("@cour_id", bb.Cour_Id.PadLeft(5, '0'));
                command.Parameters.AddWithValue("@weight", bb.Weight);
                command.Parameters.AddWithValue("@pcs", bb.Pcs);
                command.Parameters.AddWithValue("@shipment_type_id", bb.Shipment_Type_Id);
                command.Parameters.AddWithValue("@pbag", bb.Pbag);
                command.Parameters.AddWithValue("@dest_city_id", bb.Destination_Id.PadLeft(5, '0'));
                command.Parameters.AddWithValue("@bank_date", bb.ODate);
                command.Parameters.AddWithValue("@br_code", bb.Br_Code);
                command.Parameters.AddWithValue("@br_name", bb.Br_Name);
                command.Parameters.AddWithValue("@br_address", bb.Br_Address);
                command.Parameters.AddWithValue("@insurance", bb.Insurance);
                command.Parameters.AddWithValue("@costcenter", bb.CostCenter);
                command.Parameters.AddWithValue("@booking_type", bb.BookingType);
                command.Parameters.AddWithValue("@shipper_vendor_no", bb.Shipper_Vendor_Id);
                command.Parameters.AddWithValue("@shipper_vendor_name", bb.Shipper_Vendor_Name);
                command.Parameters.AddWithValue("@shipper_vendor_phone", bb.Shipper_Vendor_Phone);
                command.Parameters.AddWithValue("@shipper_vendor_address", bb.Shipper_Vendor_Address);
                command.Parameters.AddWithValue("@shipper_name", (!string.IsNullOrEmpty(bb.Shipper_Name) ? bb.Shipper_Name.ToUpper() : ""));
                command.Parameters.AddWithValue("@shipper_phone", bb.Shipper_Phone);
                command.Parameters.AddWithValue("@shipper_address", bb.Shipper_Address);
                command.Parameters.AddWithValue("@shipper_origin", bb.Shipper_Origin);
                command.Parameters.AddWithValue("@cell1", bb.Cell1);
                command.Parameters.AddWithValue("@cell2", bb.Cell2);
                command.Parameters.AddWithValue("@email", bb.Email);
                command.Parameters.AddWithValue("@remarks", (!string.IsNullOrEmpty(bb.Remarks) ? bb.Remarks.ToUpper() : ""));


                Result = command.ExecuteNonQuery();
                command.Parameters.Clear();


                //book_ dispatch
                if (bb.Pbag != null && !string.IsNullOrEmpty(bb.Pbag) && Result > 0)
                {
                    //                    command.Transaction = tran;
                    //                    command.CommandText = @"insert into  lcs.book_dispatch 
                    //                (CN_NUMBER, ISSUE_DATE, BOOK_TYPE_CODE, ORIGON_CITY_ID, DEST_CITY_ID, STATUS_CODE, BOOK_DATE, BOOK_TIME, UNIT_CODE, WEIGHT, NUMBER_PIECES,  AMNT,  COUR_ID, CLNT_ID, USER_ID, REMARKS, Mail_No, Cour_Name, Heavy, ByHand, Van_No, Cour_Rcv_No, Station_id, pbag)
                    //                values
                    //                (@CN_NUMBER, @ISSUE_DATE, @BOOK_TYPE_CODE, @ORIGON_CITY_ID, @DEST_CITY_ID, @STATUS_CODE, @BOOK_DATE, @BOOK_TIME, @UNIT_CODE, @WEIGHT, @NUMBER_PIECES, @AMNT, @COUR_ID, @CLNT_ID, @USER_ID, @REMARKS, @Mail_No, @Cour_Name, @Heavy, @ByHand, @Van_No, @Cour_Rcv_No, @Station_id, @pbag)
                    //                ON DUPLICATE KEY UPDATE
                    //                CN_NUMBER=@CN_NUMBER,ISSUE_DATE=@ISSUE_DATE,BOOK_TYPE_CODE=@BOOK_TYPE_CODE,ORIGON_CITY_ID=@ORIGON_CITY_ID,
                    //                DEST_CITY_ID= @DEST_CITY_ID, BOOK_DATE=@BOOK_DATE, BOOK_TIME=@BOOK_TIME, WEIGHT=@WEIGHT, NUMBER_PIECES=@NUMBER_PIECES, 
                    //                COUR_ID=@COUR_ID, CLNT_ID=@CLNT_ID,USER_ID=@USER_ID,Station_id=@Station_id,pbag=@pbag";

                    //                    command.Parameters.AddWithValue("@CN_NUMBER", !string.IsNullOrEmpty(bb.Cn_Number) ? bb.Cn_Number.ToUpper() : "");
                    //                    command.Parameters.AddWithValue("@ISSUE_DATE", bb.Booking_Date);
                    //                    command.Parameters.AddWithValue("@BOOK_TYPE_CODE", "BANK");
                    //                    command.Parameters.AddWithValue("@ORIGON_CITY_ID", bb.Station_Id);
                    //                    command.Parameters.AddWithValue("@DEST_CITY_ID", bb.Destination_Id);
                    //                    command.Parameters.AddWithValue("@STATUS_CODE", "DP");
                    //                    command.Parameters.AddWithValue("@BOOK_DATE", bb.Booking_Date);
                    //                    command.Parameters.AddWithValue("@BOOK_TIME", DateTime.Now.ToString("HH:mm:ss"));
                    //                    command.Parameters.AddWithValue("@UNIT_CODE", "GMS");
                    //                    command.Parameters.AddWithValue("@WEIGHT", bb.Weight);
                    //                    command.Parameters.AddWithValue("@NUMBER_PIECES", bb.Pcs);
                    //                    command.Parameters.AddWithValue("@AMNT", DBNull.Value);
                    //                    command.Parameters.AddWithValue("@COUR_ID", bb.Cour_Id);
                    //                    command.Parameters.AddWithValue("@CLNT_ID", bb.Client_Id);
                    //                    command.Parameters.AddWithValue("@USER_ID", bb.User_Id);
                    //                    command.Parameters.AddWithValue("@REMARKS", DBNull.Value);
                    //                    command.Parameters.AddWithValue("@Mail_No", 0);
                    //                    command.Parameters.AddWithValue("@Cour_Name", "");
                    //                    command.Parameters.AddWithValue("@Heavy", DBNull.Value);
                    //                    command.Parameters.AddWithValue("@ByHand", DBNull.Value);
                    //                    command.Parameters.AddWithValue("@Van_No", DBNull.Value);
                    //                    command.Parameters.AddWithValue("@Cour_Rcv_No", DBNull.Value);
                    //                    command.Parameters.AddWithValue("@Station_id", bb.Station_Id);
                    //                    command.Parameters.AddWithValue("@pbag", !string.IsNullOrEmpty(bb.Pbag) ? bb.Pbag.ToUpper() : "");

                    //                    Result = command.ExecuteNonQuery();
                    //                    command.Parameters.Clear();


                    UploadManifestOnline(bb);

                }

                if (Result > 0)
                {
                    tran.Commit();
                    conn.Close();
                    conn.Dispose();
                    MySqlConnection.ClearPool(conn);
                    conn.Close();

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
                MySqlConnection.ClearPool(conn);

                throw ex;
            }

        }





        //online manifest entry
        public bool UploadManifestOnline(BankBooking bb)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.ConStrDotNet);//online

            MySqlCommand command = conn.CreateCommand();
            MySqlTransaction tran = null;
            int Result = 0;

            try
            {
                conn.Open();
                //                //book_ dispatch
                //                command.CommandText = @"insert into  lcs_db.book_dispatch 
                //                (CN_NUMBER, ISSUE_DATE, BOOK_TYPE_CODE, ORIGON_CITY_ID, DEST_CITY_ID, STATUS_CODE, BOOK_DATE, BOOK_TIME, UNIT_CODE, WEIGHT, NUMBER_PIECES,  AMNT,  COUR_ID, CLNT_ID, USER_ID, REMARKS, Mail_No, Cour_Name, Heavy, ByHand, Van_No, Cour_Rcv_No, Station_id, pbag)
                //                values
                //                (@CN_NUMBER, @ISSUE_DATE, @BOOK_TYPE_CODE, @ORIGON_CITY_ID, @DEST_CITY_ID, @STATUS_CODE, @BOOK_DATE, @BOOK_TIME, @UNIT_CODE, @WEIGHT, @NUMBER_PIECES, @AMNT, @COUR_ID, @CLNT_ID, @USER_ID, @REMARKS, @Mail_No, @Cour_Name, @Heavy, @ByHand, @Van_No, @Cour_Rcv_No, @Station_id, @pbag)
                //                ON DUPLICATE KEY UPDATE
                //                CN_NUMBER=@CN_NUMBER,ISSUE_DATE=@ISSUE_DATE,BOOK_TYPE_CODE=@BOOK_TYPE_CODE,ORIGON_CITY_ID=@ORIGON_CITY_ID,
                //                DEST_CITY_ID= @DEST_CITY_ID, BOOK_DATE=@BOOK_DATE, BOOK_TIME=@BOOK_TIME, WEIGHT=@WEIGHT, NUMBER_PIECES=@NUMBER_PIECES, 
                //                COUR_ID=@COUR_ID, CLNT_ID=@CLNT_ID,USER_ID=@USER_ID,Station_id=@Station_id,pbag=@pbag";

                command.CommandText = @"insert into  lcs_db.book_dispatch 
                (CN_NUMBER, ISSUE_DATE, BOOK_TYPE_CODE, ORIGON_CITY_ID, DEST_CITY_ID, STATUS_CODE, BOOK_DATE, BOOK_TIME, UNIT_CODE, WEIGHT, NUMBER_PIECES,  AMNT,  COUR_ID, CLNT_ID, USER_ID, REMARKS, Mail_No, Cour_Name, Heavy, ByHand, Van_No, Cour_Rcv_No, Station_id, pbag)
                values
                (@CN_NUMBER, @ISSUE_DATE, @BOOK_TYPE_CODE, @ORIGON_CITY_ID, @DEST_CITY_ID, @STATUS_CODE, @BOOK_DATE, @BOOK_TIME, @UNIT_CODE, @WEIGHT, @NUMBER_PIECES, @AMNT, @COUR_ID, @CLNT_ID, @USER_ID, @REMARKS, @Mail_No, @Cour_Name, @Heavy, @ByHand, @Van_No, @Cour_Rcv_No, @Station_id, @pbag)";

                command.Parameters.AddWithValue("@CN_NUMBER", !string.IsNullOrEmpty(bb.Cn_Number) ? bb.Cn_Number.ToUpper() : "");
                command.Parameters.AddWithValue("@ISSUE_DATE", bb.Booking_Date);
                command.Parameters.AddWithValue("@BOOK_TYPE_CODE", "BANK");
                command.Parameters.AddWithValue("@ORIGON_CITY_ID", bb.Station_Id);
                command.Parameters.AddWithValue("@DEST_CITY_ID", bb.Destination_Id);
                command.Parameters.AddWithValue("@STATUS_CODE", "DP");
                command.Parameters.AddWithValue("@BOOK_DATE", bb.Booking_Date);
                command.Parameters.AddWithValue("@BOOK_TIME", DateTime.Now.ToString("HH:mm:ss"));
                command.Parameters.AddWithValue("@UNIT_CODE", "GMS");
                command.Parameters.AddWithValue("@WEIGHT", bb.Weight);
                command.Parameters.AddWithValue("@NUMBER_PIECES", bb.Pcs);
                command.Parameters.AddWithValue("@AMNT", DBNull.Value);
                command.Parameters.AddWithValue("@COUR_ID", bb.Cour_Id);
                command.Parameters.AddWithValue("@CLNT_ID", bb.Client_Id);
                command.Parameters.AddWithValue("@USER_ID", bb.User_Id);
                command.Parameters.AddWithValue("@REMARKS", DBNull.Value);
                command.Parameters.AddWithValue("@Mail_No", 0);
                command.Parameters.AddWithValue("@Cour_Name", "");
                command.Parameters.AddWithValue("@Heavy", DBNull.Value);
                command.Parameters.AddWithValue("@ByHand", DBNull.Value);
                command.Parameters.AddWithValue("@Van_No", DBNull.Value);
                command.Parameters.AddWithValue("@Cour_Rcv_No", DBNull.Value);
                command.Parameters.AddWithValue("@Station_id", bb.Station_Id);
                command.Parameters.AddWithValue("@pbag", !string.IsNullOrEmpty(bb.Pbag) ? bb.Pbag.ToUpper() : "");

                Result = command.ExecuteNonQuery();
                command.Parameters.Clear();



                if (Result > 0)
                {
                    //tran.Commit();
                    conn.Close();
                    conn.Dispose();
                    MySqlConnection.ClearPool(conn);
                    conn.Close();

                    return true;
                }
                else
                {
                    //tran.Rollback();
                    conn.Close();
                    conn.Dispose();
                    MySqlConnection.ClearPool(conn);

                    return true;
                }


            }
            catch (Exception ex)
            {
                //tran.Rollback();
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                throw ex;
            }

        }


        public bool UpdateBankBooking(BankBooking bb)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            MySqlTransaction tran = null;
            int Result = 0;

            try
            {
                conn.Open();
                tran = conn.BeginTransaction();

                command.Transaction = tran;

                command.CommandText = @"UPDATE lcs_billing.bank_booking
                SET  user_id = @user_id, station_id = @station_id, booking_date = @booking_date, weight = @weight, pcs = @pcs, odate = @odate, shipment_type_id = @shipment_type_id, pbag = @pbag, dest_city_id = @dest_city_id, bank_date = @bank_date, 
                insurance = @insurance, costcenter = @costcenter, booking_type = @booking_type, shipper_name = @shipper_name, cell1 = @cell1, cell2 = @cell2, email = @email, remarks = @remarks
                WHERE client_id = @client_id and reference_no= @reference_no and cn_number = @cn_number";

                //command.Parameters.AddWithValue("@customer_name", bb.Customer_Name);
                command.Parameters.AddWithValue("@reference_no", bb.Reference_No);
                //command.Parameters.AddWithValue("@address", bb.Address);
                //command.Parameters.AddWithValue("@contact_no", bb.Contact_No);
                //command.Parameters.AddWithValue("@product_name", bb.Product_Name);
                command.Parameters.AddWithValue("@user_id", bb.User_Id);
                command.Parameters.AddWithValue("@Station_id", bb.Station_Id);
                //command.Parameters.AddWithValue("@fileid", bb.FileId);
                command.Parameters.AddWithValue("@odate", bb.ODate);
                command.Parameters.AddWithValue("@cn_number", !string.IsNullOrEmpty(bb.Cn_Number) ? bb.Cn_Number.ToUpper() : "");
                command.Parameters.AddWithValue("@booking_date", bb.Booking_Date);
                command.Parameters.AddWithValue("@client_id", bb.Client_Id.PadLeft(6, '0'));
                //command.Parameters.AddWithValue("@cour_id", bb.Cour_Id.PadLeft(5, '0'));
                command.Parameters.AddWithValue("@weight", bb.Weight);
                command.Parameters.AddWithValue("@pcs", bb.Pcs);
                command.Parameters.AddWithValue("@shipment_type_id", bb.Shipment_Type_Id);
                command.Parameters.AddWithValue("@pbag", !string.IsNullOrEmpty(bb.Pbag) ? bb.Pbag.ToUpper() : "");
                command.Parameters.AddWithValue("@dest_city_id", bb.Destination_Id.PadLeft(5, '0'));
                command.Parameters.AddWithValue("@bank_date", bb.ODate);
                //command.Parameters.AddWithValue("@br_code", bb.Br_Code);
                //command.Parameters.AddWithValue("@br_name", bb.Br_Name);
                //command.Parameters.AddWithValue("@br_address", bb.Br_Address);
                command.Parameters.AddWithValue("@insurance", bb.Insurance);
                command.Parameters.AddWithValue("@costcenter", bb.CostCenter);
                command.Parameters.AddWithValue("@booking_type", bb.BookingType);
                //command.Parameters.AddWithValue("@shipper_vendor_no", bb.Shipper_Vendor_Id);
                //command.Parameters.AddWithValue("@shipper_vendor_name", bb.Shipper_Vendor_Name);
                //command.Parameters.AddWithValue("@shipper_vendor_phone", bb.Shipper_Vendor_Phone);
                //command.Parameters.AddWithValue("@shipper_vendor_address", bb.Shipper_Vendor_Address);
                command.Parameters.AddWithValue("@shipper_name", !string.IsNullOrEmpty(bb.Shipper_Name) ? bb.Shipper_Name.ToUpper() : "");
                //command.Parameters.AddWithValue("@shipper_phone", bb.Shipper_Phone);
                //command.Parameters.AddWithValue("@shipper_address", bb.Shipper_Address);
                //command.Parameters.AddWithValue("@shipper_origin", bb.Shipper_Origin);
                command.Parameters.AddWithValue("@cell1", bb.Cell1);
                command.Parameters.AddWithValue("@cell2", bb.Cell2);
                command.Parameters.AddWithValue("@email", bb.Email);
                command.Parameters.AddWithValue("@remarks", !string.IsNullOrEmpty(bb.Remarks) ? bb.Remarks.ToUpper() : "");


                Result = command.ExecuteNonQuery();
                command.Parameters.Clear();

                if (Result > 0)
                {
                    tran.Commit();
                    conn.Close();
                    conn.Dispose();
                    MySqlConnection.ClearPool(conn);
                    conn.Close();

                    return true;
                }
                else
                {
                    tran.Rollback();
                    conn.Close();
                    conn.Dispose();
                    MySqlConnection.ClearPool(conn);

                    return true;
                }


            }
            catch (Exception ex)
            {
                tran.Rollback();
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                throw ex;
            }

        }






        public bool SaveBankBookingWithOutData(BankBooking bb)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            MySqlTransaction tran = null;

            try
            {
                conn.Open();
                tran = conn.BeginTransaction();

                command.Transaction = tran;
                command.CommandText = @"insert into  lcs_billing.bank_booking (customer_name, reference_no, address, contact_no, product_name,
               
                user_id, station_id, fileid, cn_number, booking_date, client_id, cour_id, weight, pcs, shipment_type_id, pbag, dest_city_id,bank_date,br_code,br_name,br_address,odate,insurance,costcenter,booking_type,shipper_vendor_no, shipper_vendor_name, shipper_vendor_phone, shipper_vendor_address, shipper_name, shipper_phone, shipper_address, shipper_origin)
                values(@customer_name, @reference_no, @address, @contact_no, @product_name, 
               
                @user_id, @station_id, @fileid, @cn_number, @booking_date, @client_id, @cour_id, @weight, @pcs, @shipment_type_id, @pbag, @dest_city_id,@bank_date,@br_code,@br_name,@br_address,@odate,@insurance,@costcenter,@booking_type,@shipper_vendor_no, @shipper_vendor_name, @shipper_vendor_phone, @shipper_vendor_address, @shipper_name, @shipper_phone, @shipper_address, @shipper_origin)
                on duplicate key update address=@address,customer_name=@customer_name,reference_no=@reference_no,booking_date=@booking_date,
                client_id= @client_id, cour_id=@cour_id, weight=@weight, pcs=@pcs, shipment_type_id=@shipment_type_id, pbag=@pbag, user_id=@user_id,dest_city_id=@dest_city_id,bank_date=@bank_date,br_code=@br_code,br_name=@br_name,br_address=@br_address,insurance=@insurance,costcenter=@costcenter,booking_type=@booking_type,shipper_vendor_no=@shipper_vendor_no, shipper_vendor_name=@shipper_vendor_name, shipper_vendor_phone=@shipper_vendor_phone, shipper_vendor_address=@shipper_vendor_address=@shipper_vendor_address, 
                shipper_name=@shipper_name, shipper_phone=@shipper_phone, shipper_address=@shipper_address, shipper_origin=@shipper_origin";

                command.Parameters.AddWithValue("@cn_number", bb.Cn_Number);
                command.Parameters.AddWithValue("@customer_name", bb.Customer_Name);
                command.Parameters.AddWithValue("@reference_no", bb.Ref_No);
                command.Parameters.AddWithValue("@address", bb.Address);
                command.Parameters.AddWithValue("@contact_no", bb.Contact_No);
                command.Parameters.AddWithValue("@product_name", bb.Product_Name);
                //command.Parameters.AddWithValue("@activity", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                command.Parameters.AddWithValue("@booking_date", bb.Booking_Date);
                command.Parameters.AddWithValue("@client_id", bb.Client_Id);
                command.Parameters.AddWithValue("@cour_id", bb.Cour_Id);
                command.Parameters.AddWithValue("@weight", bb.Weight);
                command.Parameters.AddWithValue("@pcs", bb.Pcs);
                command.Parameters.AddWithValue("@shipment_type_id", bb.Shipment_Type_Id);
                command.Parameters.AddWithValue("@pbag", bb.Pbag);
                command.Parameters.AddWithValue("@user_id", bb.User_Id);
                command.Parameters.AddWithValue("@dest_city_id", bb.Destination_Id);
                command.Parameters.AddWithValue("@fileid", 0);
                command.Parameters.AddWithValue("@station_id", bb.Station_Id);
                command.Parameters.AddWithValue("@bank_date", bb.Bank_Date);
                command.Parameters.AddWithValue("@br_code", bb.Br_Code);
                command.Parameters.AddWithValue("@br_name", bb.Br_Name);
                command.Parameters.AddWithValue("@br_address", bb.Br_Address);
                command.Parameters.AddWithValue("@odate", bb.ODate);
                command.Parameters.AddWithValue("@insurance", bb.Insurance);
                command.Parameters.AddWithValue("@costcenter", bb.CostCenter);
                command.Parameters.AddWithValue("@booking_type", bb.BookingType);
                command.Parameters.AddWithValue("@shipper_vendor_no", bb.Shipper_Vendor_Id);
                command.Parameters.AddWithValue("@shipper_vendor_name", bb.Shipper_Vendor_Name);
                command.Parameters.AddWithValue("@shipper_vendor_phone", bb.Shipper_Vendor_Phone);
                command.Parameters.AddWithValue("@shipper_vendor_address", bb.Shipper_Vendor_Address);
                command.Parameters.AddWithValue("@shipper_name", bb.Shipper_Name);
                command.Parameters.AddWithValue("@shipper_phone", bb.Shipper_Phone);
                command.Parameters.AddWithValue("@shipper_address", bb.Shipper_Address);
                command.Parameters.AddWithValue("@shipper_origin", bb.Shipper_Origin);

                //command.Parameters.AddWithValue("@shipper_cell1", bb.Shipper_Cell1);
                //command.Parameters.AddWithValue("@shipper_cell2", bb.Shipper_Cell2);
                //command.Parameters.AddWithValue("@shipper_email", bb.Shipper_Email);
                //command.Parameters.AddWithValue("@remarks", bb.Remarks);

                command.ExecuteNonQuery();
                command.Parameters.Clear();

                //book_ dispatch
                if (!string.IsNullOrEmpty(bb.Pbag))
                {
                    //                    command.Transaction = tran;
                    //                    command.CommandText = @"insert into  lcs.book_dispatch 
                    //                (CN_NUMBER, ISSUE_DATE, BOOK_TYPE_CODE, ORIGON_CITY_ID, DEST_CITY_ID, STATUS_CODE, BOOK_DATE, BOOK_TIME, UNIT_CODE, WEIGHT, NUMBER_PIECES,  AMNT,  COUR_ID, CLNT_ID, USER_ID, REMARKS, Mail_No, Cour_Name, Heavy, ByHand, Van_No, Cour_Rcv_No, Station_id, pbag)
                    //                values
                    //                (@CN_NUMBER, @ISSUE_DATE, @BOOK_TYPE_CODE, @ORIGON_CITY_ID, @DEST_CITY_ID, @STATUS_CODE, @BOOK_DATE, @BOOK_TIME, @UNIT_CODE, @WEIGHT, @NUMBER_PIECES, @AMNT, @COUR_ID, @CLNT_ID, @USER_ID, @REMARKS, @Mail_No, @Cour_Name, @Heavy, @ByHand, @Van_No, @Cour_Rcv_No, @Station_id, @pbag)
                    //                ON DUPLICATE KEY UPDATE
                    //                CN_NUMBER=@CN_NUMBER,ISSUE_DATE=@ISSUE_DATE,BOOK_TYPE_CODE=@BOOK_TYPE_CODE,ORIGON_CITY_ID=@ORIGON_CITY_ID,
                    //                DEST_CITY_ID= @DEST_CITY_ID, BOOK_DATE=@BOOK_DATE, BOOK_TIME=@BOOK_TIME, WEIGHT=@WEIGHT, NUMBER_PIECES=@NUMBER_PIECES, 
                    //                COUR_ID=@COUR_ID, CLNT_ID=@CLNT_ID,USER_ID=@USER_ID,Station_id=@Station_id,pbag=@pbag";


                    //                    command.Parameters.AddWithValue("@CN_NUMBER", bb.Cn_Number);
                    //                    command.Parameters.AddWithValue("@ISSUE_DATE", bb.Booking_Date);
                    //                    command.Parameters.AddWithValue("@BOOK_TYPE_CODE", "BANK");
                    //                    command.Parameters.AddWithValue("@ORIGON_CITY_ID", bb.Station_Id);
                    //                    command.Parameters.AddWithValue("@DEST_CITY_ID", bb.Destination_Id);
                    //                    command.Parameters.AddWithValue("@STATUS_CODE", "DP");
                    //                    command.Parameters.AddWithValue("@BOOK_DATE", bb.Booking_Date);
                    //                    command.Parameters.AddWithValue("@BOOK_TIME", DateTime.Now.ToString("HH:mm:ss"));
                    //                    command.Parameters.AddWithValue("@UNIT_CODE", "GMS");
                    //                    command.Parameters.AddWithValue("@WEIGHT", bb.Weight);
                    //                    command.Parameters.AddWithValue("@NUMBER_PIECES", bb.Pcs);
                    //                    command.Parameters.AddWithValue("@COUR_ID", bb.Cour_Id);
                    //                    command.Parameters.AddWithValue("@CLNT_ID", bb.Client_Id);
                    //                    command.Parameters.AddWithValue("@USER_ID", bb.User_Id);
                    //                    command.Parameters.AddWithValue("@REMARKS", DBNull.Value);
                    //                    command.Parameters.AddWithValue("@Mail_No", 0);
                    //                    command.Parameters.AddWithValue("@Cour_Name", "");
                    //                    command.Parameters.AddWithValue("@Heavy", DBNull.Value);
                    //                    command.Parameters.AddWithValue("@ByHand", DBNull.Value);
                    //                    command.Parameters.AddWithValue("@Van_No", DBNull.Value);
                    //                    command.Parameters.AddWithValue("@Cour_Rcv_No", DBNull.Value);
                    //                    command.Parameters.AddWithValue("@Station_id", bb.Station_Id);
                    //                    command.Parameters.AddWithValue("@pbag", bb.Pbag);

                    //                    command.ExecuteNonQuery();
                    //                    command.Parameters.Clear();

                    UploadManifestOnline(bb);


                }



                if (bb.PouchList != null)
                {
                    if (bb.PouchList.Count > 0)
                    {
                        command.Parameters.Clear();
                        command.CommandText = @"DELETE from  lcs_billing.bank_pouch WHERE cn_number=@cn_number AND bookdate=@bookdate";

                        command.Parameters.AddWithValue("@cn_number", bb.Cn_Number);
                        command.Parameters.AddWithValue("@bookdate", bb.Booking_Date);
                        command.ExecuteNonQuery();

                        int Sr = 1;
                        foreach (BankPouch bp in bb.PouchList)
                        {

                            command.Parameters.Clear();
                            command.CommandText = @"insert into  lcs_billing.bank_pouch (cn_number, consignee, department, reference_no,sr,bookdate)
                                                values(@cn_number, @consignee, @department, @reference_no1,@sr,@bookdate);";

                            command.Parameters.AddWithValue("@cn_number", bp.Cn_Number);
                            command.Parameters.AddWithValue("@consignee", bp.Consignee);
                            command.Parameters.AddWithValue("@department", bp.Department);
                            command.Parameters.AddWithValue("@reference_no1", bp.Reference);
                            command.Parameters.AddWithValue("@sr", Sr);
                            command.Parameters.AddWithValue("@bookdate", bb.Booking_Date);
                            command.ExecuteNonQuery();
                            Sr++;

                        }
                    }

                }


                tran.Commit();
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                conn.Close();

                return true;

            }
            catch (Exception ex)
            {
                tran.Rollback();
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);
                throw ex;
            }

        }


        public bool DeleteBankBooking(string Reference)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = @"update lcs_billing.bank_booking set cn_number=@cn_number,  booking_date=@booking_date, client_id= @client_id
                , cour_id=@cour_id, weight=@weight, pcs=@pcs, shipment_type_id=@shipment_type_id, pbag=@pbag, user_id=@user_id,dest_city_id=@dest where reference_no=@ref_no ";

                command.Parameters.AddWithValue("@cn_number", DBNull.Value);
                command.Parameters.AddWithValue("@ref_no", Reference);
                command.Parameters.AddWithValue("@booking_date", DBNull.Value);
                command.Parameters.AddWithValue("@client_id", DBNull.Value);
                command.Parameters.AddWithValue("@cour_id", DBNull.Value);
                command.Parameters.AddWithValue("@weight", DBNull.Value);
                command.Parameters.AddWithValue("@pcs", DBNull.Value);
                command.Parameters.AddWithValue("@shipment_type_id", DBNull.Value);
                command.Parameters.AddWithValue("@pbag", DBNull.Value);

                command.Parameters.AddWithValue("@dest", DBNull.Value);


                command.ExecuteNonQuery();


                conn.Close();

                return true;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public List<BankBooking> new_getFileData(string ClientId,string ODate)
        {
            MySqlConnection con = new MySqlConnection(globalVariables.connString);
            try
            {
                con.Open();
                var query = @"select * from 
            (select fileid from lcs_billing.bank_file_detail where client_id=" + ClientId + @" and odate='" + ODate + @"' and fileid > 0 order by fileid desc limit 1)f,
            (select
            a.fileid,a.reference_no, a.customer_name, a.address, a.contact_no, a.product_name, k.user_id, a.station_id, a.odate, a.client_id, a.pcs,a.dest_city_id, a.br_code, a.br_name, a.br_address, a.cell1, a.cell2, a.email, a.activity,
            k.Cn_Number,k.booking_date,k.Cour_Id,k.weight,k.Insurance,k.shipment_type_id, k.pbag,k.bank_date,k.status, k.costcenter, k.booking_type,k.Shipper_Name,k.Shipper_Address, k.shipper_vendor_no, k.shipper_vendor_name, k.shipper_vendor_phone, k.shipper_vendor_address, k.shipper_phone, k.shipper_origin,if(k.remarks is null, a.remarks,k.remarks) as remarks,
            b.city_name,c.shipment_type,username
            from  lcs_billing.bank_file_detail a
            left join lcs_billing.bank_booking k on a.reference_no = k.reference_no and a.odate = k.odate and a.client_id = k.client_id
            left join lcs.city b on (a.dest_city_id=b.city_id)
            left join  lcs_billing.shipment_codes c on (k.shipment_type_id=c.shipment_code_id)
            left join leopardsadmin.users_mrm d on (k.user_id=d.user_id)
            where a.client_id=" + ClientId + @" and a.odate='" + ODate + @"' and a.fileid > 0
            order by a.fileid desc, a.activity desc, k.activity desc)g
            where g.fileid = f.fileid;";

                var rs = con.Query<BankBooking>(query);
                con.Close();
                return rs.ToList();
            }
            catch(Exception ex)
            {
                con.Close();
                throw ex;
            }
            
        }


        public List<BankBooking> getFileData(string ClientId, string ODate)
        {
            //MySqlConnection conn = new MySqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString);
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();



                //////                //command.CommandText = @"select distinct a.*,b.city_name,c.shipment_type,user_name from  lcs_billing.bank_booking a left join lcs_billing.bank_city b on (a.dest_city_id=b.city_id) left join  lcs_billing.shipment_codes c on (shipment_type_id=c.shipment_code_id) left join leopardsadmin.users d on (a.user_id=d.user_id and d.user_type=3) where client_id=@client and odate=@odate;";

                //////                command.CommandText = @"select * from (select a.*,b.city_name,c.shipment_type,user_name
                //////from  lcs_billing.bank_file_detail a
                //////left join lcs_billing.bank_city b on (a.dest_city_id=b.city_id)
                //////left join  lcs_billing.shipment_codes c on (shipment_type_id=c.shipment_code_id)
                //////left join leopardsadmin.users d on (a.user_id=d.user_id and d.user_type=7)
                //////where client_id=@client and odate=@Odate
                //////order by fileid desc, activity desc)g
                //////group by g.reference_no";



                ////                command.CommandText = @"select * from (select
                ////a.fileid,a.reference_no, a.customer_name, a.address, a.contact_no, a.product_name, a.user_id, a.station_id, a.odate, a.client_id, a.pcs,a.dest_city_id, a.br_code, a.br_name, a.br_address, a.cell1, a.cell2, a.email, a.activity,
                ////k.Cn_Number,k.booking_date,k.Cour_Id,k.weight,k.Insurance,k.shipment_type_id, k.pbag,k.bank_date,k.status, k.costcenter, k.booking_type,k.Shipper_Name,k.Shipper_Address, k.shipper_vendor_no, k.shipper_vendor_name, k.shipper_vendor_phone, k.shipper_vendor_address, k.shipper_phone, k.shipper_origin,if(k.remarks is null, a.remarks,k.remarks) as remarks,
                ////b.city_name,c.shipment_type,user_name
                ////from  lcs_billing.bank_file_detail a
                ////left join lcs_billing.bank_booking k on a.reference_no = k.reference_no and a.odate = k.odate and a.client_id = k.client_id
                ////left join lcs_billing.bank_city b on (a.dest_city_id=b.city_id)
                ////left join  lcs_billing.shipment_codes c on (k.shipment_type_id=c.shipment_code_id)
                ////left join leopardsadmin.users d on (a.user_id=d.user_id and d.user_type=7)
                ////where a.client_id=@client and a.odate=@Odate and a.fileid > 0
                ////order by a.fileid desc, a.activity desc, k.activity desc)g
                ////group by g.reference_no";




                /***this below query will fecth last uploaded file with 'client_id' and o_date  
                 * and show result if data save against last uploaded file only 
                 * Currently, we are showing all records against uploaded files.
                 * ****/

                //                command.CommandText = @"select * from (select
                //a.fileid,a.reference_no, a.customer_name, a.address, a.contact_no, a.product_name, k.user_id, a.station_id, a.odate, a.client_id, a.pcs,a.dest_city_id, a.br_code, a.br_name, a.br_address, a.cell1, a.cell2, a.email, a.activity,
                //k.Cn_Number,k.booking_date,k.Cour_Id,k.weight,k.Insurance,k.shipment_type_id, k.pbag,k.bank_date,k.status, k.costcenter, k.booking_type,k.Shipper_Name,k.Shipper_Address, k.shipper_vendor_no, k.shipper_vendor_name, k.shipper_vendor_phone, k.shipper_vendor_address, k.shipper_phone, k.shipper_origin,if(k.remarks is null, a.remarks,k.remarks) as remarks,
                //b.city_name,c.shipment_type,user_name
                //from  (select a.*
                //       from lcs_billing.bank_file_detail a,
                //       (select fileid from lcs_billing.bank_file_detail where client_id='888888' and odate='2019-10-01' and fileid >0 order by fileid desc limit 1)b
                //       where  a.fileid = b.fileid and a.client_id = '888888' and a.odate = '2019-10-01'
                //      ) a
                //left join lcs_billing.bank_booking k on a.reference_no = k.reference_no and a.odate = k.odate and a.client_id = k.client_id
                //left join lcs.city b on (a.dest_city_id=b.city_id)
                //left join  lcs_billing.shipment_codes c on (k.shipment_type_id=c.shipment_code_id)
                //left join leopardsadmin.users d on (k.user_id=d.user_id)
                //where a.client_id='888888' and a.odate='2019-10-01' and a.fileid > 0
                //order by a.fileid desc, a.activity desc, k.activity desc)g";

                //SELECT* FROM
                //(SELECT fileid FROM lcs_mrm_new.bank_file_detail WHERE client_id= @client AND odate = @Odate AND fileid > 0 ORDER BY fileid DESC LIMIT 1)f,
                //(SELECT
                //a.fileid,a.reference_no, a.customer_name, a.address, a.contact_no, a.product_name, k.user_id, a.station_id, a.odate, a.client_id, a.pcs,a.dest_city_id, a.br_code, a.br_name, a.br_address, a.cell1, a.cell2, a.email, a.activity,
                //k.Cn_Number,k.booking_date,k.Cour_Id,k.weight,k.Insurance,k.shipment_type_id, k.pbag,k.bank_date,k.status, k.costcenter, k.booking_type,k.Shipper_Name,k.Shipper_Address, k.shipper_vendor_no, k.shipper_vendor_name, k.shipper_vendor_phone, k.shipper_vendor_address, k.shipper_phone, k.shipper_origin,IF(k.remarks IS NULL, a.remarks, k.remarks) AS remarks,
                // b.city_name,c.shipment_type,username




                command.CommandTimeout = int.MaxValue;
                command.CommandText = @"SELECT* FROM
                (SELECT fileid FROM lcs_billing.bank_file_detail WHERE client_id= @client AND odate = @Odate AND fileid > 0 ORDER BY fileid DESC LIMIT 1)f,
                (SELECT
                a.fileid,a.reference_no, a.customer_name, a.address, a.contact_no, a.product_name, k.user_id, a.station_id, a.odate, a.client_id, a.pcs,a.dest_city_id, a.br_code, a.br_name, a.br_address, a.cell1, a.cell2, a.email, a.activity,
                k.Cn_Number,k.booking_date,k.Cour_Id,k.weight,k.Insurance,k.shipment_type_id, k.pbag,k.bank_date,k.status, k.costcenter, k.booking_type,k.Shipper_Name,k.Shipper_Address, k.shipper_vendor_no, k.shipper_vendor_name, k.shipper_vendor_phone, k.shipper_vendor_address, k.shipper_phone, k.shipper_origin,IF(k.remarks IS NULL, a.remarks, k.remarks) AS remarks,
                b.city_name,c.shipment_type,username
                from  lcs_billing.bank_file_detail a
                left join lcs_billing.bank_booking k on a.reference_no = k.reference_no and a.odate = k.odate and a.client_id = k.client_id
                left join lcs.city b on(a.dest_city_id = b.city_id)
                left join  lcs_billing.shipment_codes c on(k.shipment_type_id = c.shipment_code_id)
                left join leopardsadmin.users_mrm d on(k.user_id = d.user_id)
                where a.client_id = @client and a.odate = @Odate and a.fileid > 0
                order by a.fileid desc, a.activity desc, k.activity desc)g
                where g.fileid = f.fileid; ";

                //command.CommandTimeout = int.MaxValue;
                //command.CommandText = @"select * from 
                //(select fileid from lcs_billing.bank_file_detail where client_id=@client and odate=@Odate and fileid > 0 order by fileid desc limit 1)f,
                //(select
                //a.fileid,a.reference_no, a.customer_name, a.address, a.contact_no, a.product_name, k.user_id, a.station_id, a.odate, a.client_id, a.pcs,a.dest_city_id, a.br_code, a.br_name, a.br_address, a.cell1, a.cell2, a.email, a.activity,
                //k.Cn_Number,k.booking_date,k.Cour_Id,k.weight,k.Insurance,k.shipment_type_id, k.pbag,k.bank_date,k.status, k.costcenter, k.booking_type,k.Shipper_Name,k.Shipper_Address, k.shipper_vendor_no, k.shipper_vendor_name, k.shipper_vendor_phone, k.shipper_vendor_address, k.shipper_phone, k.shipper_origin,if(k.remarks is null, a.remarks,k.remarks) as remarks,
                //b.city_name,c.shipment_type,username
                //from  lcs_billing.bank_file_detail a
                //left join lcs_billing.bank_booking k on a.reference_no = k.reference_no and a.odate = k.odate and a.client_id = k.client_id
                //left join lcs.city b on (a.dest_city_id=b.city_id)
                //left join  lcs_billing.shipment_codes c on (k.shipment_type_id=c.shipment_code_id)
                //left join leopardsadmin.users_mrm d on (k.user_id=d.user_id)
                //where a.client_id=@client and a.odate=@Odate and a.fileid > 0
                //order by a.fileid desc, a.activity desc, k.activity desc)g
                //where g.fileid = f.fileid;";


                command.Parameters.AddWithValue("@client", ClientId);
                command.Parameters.AddWithValue("@Odate", ODate);



                MySqlDataReader dr = command.ExecuteReader();


                List<BankBooking> listbb = new List<BankBooking>();

                while (dr.Read())
                {

                    BankBooking bb = new BankBooking();

                    bb.Address = dr["Address"].ToString();
                    bb.Contact_No = dr["Contact_No"].ToString();
                    bb.Customer_Name = dr["Customer_Name"].ToString();
                    bb.Product_Name = dr["Product_Name"].ToString();
                    bb.Reference_No = dr["Reference_No"].ToString();
                    bb.Station_Id = dr["Station_Id"].ToString();
                    bb.FileId = Convert.ToInt32(dr["FileId"]);
                    bb.Client_Id = dr["Client_Id"].ToString();
                    bb.ODate = string.Format("{0:yyyy-MM-dd}", dr["ODate"]);

                    bb.Destination_Id = dr["dest_city_id"].ToString();
                    bb.Pcs = dr["Pcs"] != DBNull.Value ? Convert.ToInt32(dr["Pcs"].ToString()) : 0;
                    bb.Cell1 = dr["Cell1"].ToString();
                    bb.Cell2 = dr["Cell2"].ToString();
                    bb.Email = dr["Email"].ToString();

                    bb.Br_Code = dr["Br_Code"].ToString();
                    bb.Br_Name = dr["Br_Name"].ToString();
                    bb.Br_Address = dr["Br_Address"].ToString();
                    bb.Destination = dr["city_name"].ToString();
                    bb.Booking_Date = string.Format("{0:yyyy-MM-dd}", dr["odate"]);
                    bb.IsUsed = false;

                    if (dr["cn_number"] != DBNull.Value)
                    {


                        bb.Booking_Date = string.Format("{0:yyyy-MM-dd}", dr["Booking_Date"]);
                        bb.Client_Id = dr["Client_Id"].ToString();
                        bb.Cn_Number = dr["Cn_Number"].ToString();
                        bb.Cour_Id = dr["Cour_Id"].ToString();
                        bb.Ref_No = dr["Reference_No"].ToString();
                        bb.Shipment_Type_Id = dr["Shipment_Type_Id"].ToString();
                        bb.Weight = Convert.ToInt32(dr["Weight"]);
                        bb.Pbag = dr["Pbag"].ToString();
                        bb.Shipment = dr["shipment_type"].ToString();
                        bb.Station_Id = dr["city_name"].ToString();
                        //bb.Destination_Id = dr["dest_city_id"].ToString();
                        bb.UserName = dr["username"].ToString();
                        bb.User_Id = dr["user_id"].ToString();
                        bb.Insurance = Convert.ToDecimal(dr["Insurance"]);
                        bb.CostCenter = dr["CostCenter"].ToString();
                        bb.Shipper_Name = dr["Shipper_Name"].ToString();
                        bb.Shipper_Address = dr["Shipper_Address"].ToString();
                        bb.Shipper_Phone = dr["Shipper_Phone"].ToString();
                        bb.Shipper_Vendor_Id = dr["Shipper_Vendor_no"].ToString();
                        bb.Shipper_Vendor_Name = dr["Shipper_Vendor_Name"].ToString();
                        bb.Shipper_Vendor_Phone = dr["Shipper_Vendor_Phone"].ToString();
                        bb.Shipper_Vendor_Address = dr["Shipper_Vendor_Address"].ToString();
                        bb.Shipper_Origin = dr["Shipper_Origin"].ToString();

                        //bb.Pcs = dr["Pcs"] != DBNull.Value ? Convert.ToInt32(dr["Pcs"].ToString()) : 0;
                        //bb.Cell1 = dr["Cell1"].ToString();
                        //bb.Cell1 = dr["Cell2"].ToString();
                        //bb.Email = dr["Email"].ToString();
                        bb.Remarks = dr["Remarks"].ToString();

                        bb.IsUsed = true;

                    }

                    listbb.Add(bb);


                }

                //while (dr.Read())
                //{

                //    BankBooking bb = new BankBooking();


                //    bb.Address = dr["Address"].ToString();
                //    bb.Contact_No = dr["Contact_No"].ToString();
                //    bb.Customer_Name = dr["Customer_Name"].ToString();
                //    bb.Product_Name = dr["Product_Name"].ToString();
                //    bb.Reference_No = dr["Reference_No"].ToString();
                //    bb.Station_Id = dr["Station_Id"].ToString();
                //    bb.FileId = Convert.ToInt32(dr["FileId"]);
                //    bb.Client_Id = dr["Client_Id"].ToString();
                //    bb.ODate = string.Format("{0:yyyy-MM-dd}", dr["ODate"]);

                //    bb.Destination_Id = dr["dest_city_id"].ToString();
                //    bb.Pcs = dr["Pcs"] != DBNull.Value ? Convert.ToInt32(dr["Pcs"].ToString()) : 0;
                //    bb.Cell1 = dr["Cell1"].ToString();
                //    bb.Cell2 = dr["Cell2"].ToString();
                //    bb.Email = dr["Email"].ToString();

                //    bb.Br_Code = dr["Br_Code"].ToString();
                //    bb.Br_Name = dr["Br_Name"].ToString();
                //    bb.Br_Address = dr["Br_Address"].ToString();

                //    bb.IsUsed = false;

                //    if (dr["cn_number"] != DBNull.Value)
                //    {

                //        bb.Booking_Date = string.Format("{0:yyyy-MM-dd}", dr["Booking_Date"]);
                //        bb.Client_Id = dr["Client_Id"].ToString();
                //        bb.Cn_Number = dr["Cn_Number"].ToString();
                //        bb.Cour_Id = dr["Cour_Id"].ToString();
                //        bb.Ref_No = dr["Reference_No"].ToString();
                //        bb.Shipment_Type_Id = dr["Shipment_Type_Id"].ToString();
                //        bb.Weight = Convert.ToInt32(dr["Weight"]);
                //        bb.Pbag = dr["Pbag"].ToString();
                //        bb.Shipment = dr["shipment_type"].ToString();
                //        bb.Destination = dr["city_name"].ToString();
                //        //bb.Destination_Id = dr["dest_city_id"].ToString();
                //        bb.UserName = dr["username"].ToString();
                //        bb.User_Id = dr["user_id"].ToString();
                //        bb.Insurance = Convert.ToDecimal(dr["Insurance"]);
                //        bb.CostCenter = dr["CostCenter"].ToString();
                //        bb.Shipper_Name = dr["Shipper_Name"].ToString();
                //        bb.Shipper_Address = dr["Shipper_Address"].ToString();
                //        bb.Shipper_Phone = dr["Shipper_Phone"].ToString();
                //        bb.Shipper_Vendor_Id = dr["Shipper_Vendor_no"].ToString();
                //        bb.Shipper_Vendor_Name = dr["Shipper_Vendor_Name"].ToString();
                //        bb.Shipper_Vendor_Phone = dr["Shipper_Vendor_Phone"].ToString();
                //        bb.Shipper_Vendor_Address = dr["Shipper_Vendor_Address"].ToString();
                //        bb.Shipper_Origin = dr["Shipper_Origin"].ToString();

                //        //bb.Pcs = dr["Pcs"] != DBNull.Value ? Convert.ToInt32(dr["Pcs"].ToString()) : 0;
                //        //bb.Cell1 = dr["Cell1"].ToString();
                //        //bb.Cell1 = dr["Cell2"].ToString();
                //        //bb.Email = dr["Email"].ToString();
                //        bb.Remarks = dr["Remarks"].ToString();

                //        bb.IsUsed = true;

                //    }

                //    listbb.Add(bb);


                //}



                conn.Close();

                return listbb;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }




        public List<BankBooking> getBookingDataByDate(string ODate, string ClientId)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();

                command.CommandTimeout = int.MaxValue;

                command.CommandText = @"select distinct a.*,b.city_name,c.shipment_type,d.username 
from  lcs_billing.bank_booking a left join lcs.city b on (a.dest_city_id=b.city_id) 
left join  lcs_billing.shipment_codes c on (shipment_type_id=c.shipment_code_id) 
left join leopardsadmin.users_mrm d on (a.user_id=d.user_id) 
where fileid=0 and odate=@date and client_id=@client order by activity";

                command.Parameters.AddWithValue("@date", ODate);
                command.Parameters.AddWithValue("@client", ClientId);



                MySqlDataReader dr = command.ExecuteReader();


                List<BankBooking> listbb = new List<BankBooking>();


                while (dr.Read())
                {

                    BankBooking bb = new BankBooking();


                    bb.Address = dr["Address"] == DBNull.Value ? "" : dr["Address"].ToString();
                    bb.Contact_No = dr["Contact_No"] == DBNull.Value ? "" : dr["Contact_No"].ToString();
                    bb.Customer_Name = dr["Customer_Name"] == DBNull.Value ? "" : dr["Customer_Name"].ToString();
                    bb.Product_Name = dr["Product_Name"] == DBNull.Value ? "" : dr["Product_Name"].ToString();
                    bb.Reference_No = dr["Reference_No"] == DBNull.Value ? "" : dr["Reference_No"].ToString();
                    bb.Station_Id = dr["Station_Id"].ToString();
                    bb.FileId = Convert.ToInt32(dr["FileId"]);

                    if (dr["cn_number"] != DBNull.Value)
                    {

                        bb.BookingType = dr["Booking_Type"].ToString();
                        bb.Booking_Date = string.Format("{0:yyyy-MM-dd}", dr["Booking_Date"]);
                        bb.Client_Id = dr["Client_Id"].ToString();
                        bb.Cn_Number = dr["Cn_Number"].ToString();
                        bb.Cour_Id = dr["Cour_Id"].ToString();
                        bb.Ref_No = dr["Reference_No"].ToString();
                        bb.Shipment_Type_Id = dr["Shipment_Type_Id"].ToString();
                        bb.Weight = Convert.ToInt32(dr["Weight"]);
                        bb.Pbag = dr["Pbag"].ToString();
                        bb.Shipment = dr["shipment_type"].ToString();
                        bb.Destination = dr["city_name"].ToString();
                        bb.Destination_Id = dr["dest_city_id"].ToString();
                        bb.UserName = dr["username"].ToString();
                        bb.User_Id = dr["User_Id"].ToString();
                        bb.IsUsed = true;
                        bb.Br_Code = dr["Br_Code"] == DBNull.Value ? "" : dr["Br_Code"].ToString();
                        bb.Br_Name = dr["Br_Name"] == DBNull.Value ? "" : dr["Br_Name"].ToString();
                        bb.Br_Address = dr["Br_Address"] == DBNull.Value ? "" : dr["Br_Address"].ToString();
                        bb.Insurance = Convert.ToDecimal(dr["Insurance"]);
                        bb.Pcs = Convert.ToInt32(dr["pcs"]);
                        bb.CostCenter = dr["CostCenter"] == DBNull.Value ? "" : dr["CostCenter"].ToString();
                        bb.Shipper_Name = dr["Shipper_Name"] == DBNull.Value ? "" : dr["Shipper_Name"].ToString();
                        bb.Shipper_Address = dr["Shipper_Address"] == DBNull.Value ? "" : dr["Shipper_Address"].ToString();
                        bb.Shipper_Phone = dr["Shipper_Phone"] == DBNull.Value ? "" : dr["Shipper_Phone"].ToString();
                        bb.Shipper_Vendor_Id = dr["Shipper_Vendor_no"] == DBNull.Value ? "" : dr["Shipper_Vendor_no"].ToString();
                        bb.Shipper_Vendor_Name = dr["Shipper_Vendor_Name"] == DBNull.Value ? "" : dr["Shipper_Vendor_Name"].ToString();
                        bb.Shipper_Vendor_Phone = dr["Shipper_Vendor_Phone"] == DBNull.Value ? "" : dr["Shipper_Vendor_Phone"].ToString();
                        bb.Shipper_Vendor_Address = dr["Shipper_Vendor_Address"] == DBNull.Value ? "" : dr["Shipper_Vendor_Address"].ToString();
                        bb.Shipper_Origin = dr["Shipper_Origin"] == DBNull.Value ? "" : dr["Shipper_Origin"].ToString();

                        bb.PouchList = getPouchListByCn(dr["Cn_Number"].ToString(), string.Format("{0:yyyy-MM-dd}", dr["Booking_Date"]));

                    }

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


        //For print - Pouch report
        public List<BankPouch> getPouchListByCn(string CN, string bookdate)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();



                command.CommandText = @"select * from lcs_billing.bank_pouch where cn_number=@cn and bookdate=@bookdate;";

                command.Parameters.AddWithValue("@cn", CN);
                command.Parameters.AddWithValue("@bookdate", bookdate);


                MySqlDataReader dr = command.ExecuteReader();


                List<BankPouch> listbb = new List<BankPouch>();


                while (dr.Read())
                {

                    BankPouch bb = new BankPouch();


                    bb.Sr = Convert.ToInt32(dr["Sr"]);
                    bb.Cn_Number = dr["Cn_Number"] == DBNull.Value ? "" : dr["Cn_Number"].ToString();
                    bb.Consignee = dr["Consignee"] == DBNull.Value ? "" : dr["Consignee"].ToString();
                    bb.Department = dr["Department"] == DBNull.Value ? "" : dr["Department"].ToString();
                    bb.Reference = dr["Reference_no"] == DBNull.Value ? "" : dr["Reference_no"].ToString();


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




        //With Data - Export
        public DataTable getExportData(string ClientId, string ODate, int UserId, string Columns)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();



                ////command.CommandText = @"select " + Columns + " from  lcs_billing.bank_booking a left join lcs_billing.bank_city b on (a.dest_city_id=b.city_id) left join  lcs_billing.shipment_codes c on (shipment_type_id=c.shipment_code_id) where client_id=@client and odate=@odate and cn_number is not null and cn_number!='';";

                //command.CommandText = @"select " + Columns + " from  lcs_billing.bank_booking a "+
                //" left join lcs_billing.bank_city b on (a.dest_city_id=b.city_id) "+
                //" left join  lcs_billing.shipment_codes c on (shipment_type_id=c.shipment_code_id) where client_id=@client and odate=@odate;";


                command.CommandText = @"select a.*,b.city_name as Destination,'' as Dest_code, b.zone as dest_zone, c.shipment_type
                from  lcs_billing.bank_booking a
                left join lcs.city b on (a.dest_city_id=b.city_id)
                left join  lcs_billing.shipment_codes c on (shipment_type_id=c.shipment_code_id) where fileid >=0 and client_id=@client and odate=@odate  and a.user_id=@uid";

                command.Parameters.AddWithValue("@client", ClientId.PadLeft(6, '0'));
                command.Parameters.AddWithValue("@odate", ODate);
                command.Parameters.AddWithValue("@uid", UserId);



                MySqlDataReader dr = command.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(dr);


                conn.Close();

                return dt;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        //Without Data - Export
        public DataTable getExportData(string BookingDate, int UserId, string Columns)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();


                command.CommandTimeout = int.MaxValue;
                command.CommandText = @"select a.*,b.city_name as Destination,b.city_code as Dest_code, b.zone as dest_zone, c.shipment_type from  lcs_billing.bank_booking a " +
                " left join lcs.city b on (a.dest_city_id=b.city_id) " +
                " left join  lcs_billing.shipment_codes c on (shipment_type_id=c.shipment_code_id) where fileid=0 and cn_number is not null and cn_number !='' and Odate=@date and a.user_id=@uid;";

                command.Parameters.AddWithValue("@date", BookingDate);
                command.Parameters.AddWithValue("@uid", UserId);

                MySqlDataReader dr = command.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(dr);


                conn.Close();

                return dt;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        //MRM Booking Report
        public List<BankBooking> getMRMBooking(int ReportType, string ClientId, string Central_Id, string ColumnList, string StationList, string DateFrom, string DateTo)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
               // command.CommandTimeout = 0;
                command.CommandTimeout = int.MaxValue;
                //ColumnList = ColumnList.Replace("CONSIGNEE_NAME", "CUSTOMER_NAME")
                //                       .Replace("COST_CENTER", "COSTCENTER")
                //                       .Replace("STATION", "STATION_ID, o.CITY_NAME as STATION")
                //                       .Replace("DESTINATION", "DEST_CITY_ID, d.CITY_NAME as DESTINATION")
                //                       .Replace("DEST_CODE", "d.CITY_CODE as DEST_CODE")
                //                       .Replace("DEST_ZONE", "d.ZONE as DEST_ZONE")
                //                       .Replace("CLIENT_NAME", "d.ZONE as DEST_ZONE")
                //                       .Replace("COUR_NAME", " ' ' as COUR_NAME")
                //                       .Replace("INSURANCE", "a.INSURANCE").Replace(",ADDRESS", ",a.ADDRESS").Replace("CELL1", "a.CELL1").Replace("CELL2", "a.CELL2").Replace("COUR_ID", "a.COUR_ID").Replace("EMAIL", "a.EMAIL");



                ColumnList = ColumnList.Replace("STATION", "STATION_ID, o.CITY_NAME as STATION")
                                                             .Replace("DESTINATION", "DEST_CITY_ID, d.CITY_NAME as DESTINATION")
                                                             .Replace("DEST_CODE", "d.CITY_CODE as DEST_CODE")
                                                             .Replace("DEST_ZONE", "d.ZONE as DEST_ZONE");

                if (ReportType == 1)// 1== By central Id
                {


                    //  // //command.CommandText = @"select " + ColumnList + " from  lcs_billing.bank_booking a " +
                    //  // //" left join lcs_billing.bank_city o on (a.station_id=o.city_id) " +
                    //  // //" left join lcs_billing.bank_city d on (a.dest_city_id=d.city_id) " +
                    //  // //" left join lcs_billing.client cl on (a.client_id=cl.clnt_id and a.station_id = cl.city_id and cl.CLNT_STATUS_CODE = 'ACTIVE') " +
                    //  // //" left join  lcs_billing.shipment_codes c on (shipment_type_id=c.shipment_code_id)  " +
                    //  // //" where  cn_number is not null and cn_number!='' and  client_id in (" + ClientId + ")  and (booking_date between '" + DateFrom + "' and '" + DateTo + "') " +
                    //  // //" union " +
                    //  // //" SELECT billing_details_id,'','','','','',concat(activity_date, activity_time) as Activity,User_id,Station_id, '','',cn_number,billing_date,client_id,cour_id, weight, no_of_peices, shipment_type_id,'',dest_City_id,'','','','','','','',isurance,'',book_type_code,'','','','','','','','','','','',remarks,City_Name,city_Code,Zone,Shipment_Type " +
                    //  // //" FROM lcs_billing.billing_details a " +
                    //  // //" left join lcs_billing.bank_city d on (a.dest_city_id=d.city_id) " +
                    //  // //" left join lcs_billing.shipment_codes c on (shipment_type_id=c.shipment_code_id) " +
                    //  // //" where  a.client_id in (" + ClientId + ") and (a.billing_date between '" + DateFrom + "' and '" + DateTo + "') and is_deleted = 0";


                    //  // //select ODATE,BOOKING_DATE,CN_NUMBER,SHIPPER_ORIGIN,CLIENT_ID,SHIPPER_NAME,SHIPPER_PHONE,SHIPPER_ADDRESS,SHIPPER_VENDOR_NO,SHIPPER_VENDOR_NAME,SHIPPER_VENDOR_PHONE,SHIPPER_VENDOR_ADDRESS,COSTCENTER,CUSTOMER_NAME,REFERENCE_NO,ADDRESS,CONTACT_NO,CELL1,CELL2,EMAIL,BANK_DATE,BR_CODE,BR_NAME,BR_ADDRESS,PRODUCT_NAME,COUR_ID,WEIGHT,PCS,BOOKING_TYPE,SHIPMENT_TYPE_ID,SHIPMENT_TYPE,INSURANCE,o.CITY_NAME as STATION,d.CITY_NAME as DESTINATION,d.CITY_CODE as DEST_CODE,d.ZONE as DEST_ZONE,STATUS,REASON,REASONDATE,REMARKS
                    //  // //from (SELECT booking_id, customer_name, reference_no, address, contact_no, product_name, activity, user_id, station_id, fileid, odate, cn_number, booking_date, client_id, cour_id,'' as cour_name, weight, pcs, shipment_type_id, pbag, dest_city_id, bank_date, br_code, br_name, br_address, reason, status, reasondate, insurance, costcenter, booking_type, shipper_vendor_no, shipper_vendor_name, shipper_vendor_phone, shipper_vendor_address, shipper_name, shipper_phone, shipper_address, shipper_origin, cell1, cell2, email, remarks
                    //  // //     FROM lcs_billing.bank_booking  where  cn_number is not null and cn_number!=''  and (booking_date between '2019-04-12' and '2019-04-12')  and  client_id in ('000190','000254','000308','000311','000319','000679','000711','000736','000891','001058','001075','001103','001104','001203','001354','001356','001357','001490','001491','001492','001493','001494','001497','001498','001499','001539','001582','001620','002030','002160','002295','002321','002735','003310','003311','003312','003313','003496','003513','003515','003545','003551','003725','003994','006132','006264','006406','006407','015029','015030','015031','015032','015033','070239','070239','070239','070239','070239','070239','070239','087101','087107','087108','087109','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087119','087119','087119','087119','087119','087119','087119','087119','087119','087119')
                    //  // //     union
                    //  // //     SELECT billing_details_id,'','','','','',concat(activity_date, activity_time) as Activity,User_id,Station_id, '','',cn_number,billing_date,client_id,cour_id,cour_name, weight, no_of_peices, shipment_type_id,'',dest_City_id,'','','','','','','',isurance,'',book_type_code,'','','','','','','','','','','',remarks
                    //  // //     FROM lcs_billing.billing_details
                    //  // //     Where cn_number is not null and cn_number!='' and is_deleted = 0  and (billing_date between '2019-04-12' and '2019-04-12')  and  client_id in ('000190','000254','000308','000311','000319','000679','000711','000736','000891','001058','001075','001103','001104','001203','001354','001356','001357','001490','001491','001492','001493','001494','001497','001498','001499','001539','001582','001620','002030','002160','002295','002321','002735','003310','003311','003312','003313','003496','003513','003515','003545','003551','003725','003994','006132','006264','006406','006407','015029','015030','015031','015032','015033','070239','070239','070239','070239','070239','070239','070239','087101','087107','087108','087109','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087117','087119','087119','087119','087119','087119','087119','087119','087119','087119','087119')
                    //  // //     )g
                    //  // //left join lcs_billing.bank_city o on (g.station_id=o.city_id)
                    //  // //left join lcs_billing.bank_city d on (g.dest_city_id=d.city_id)
                    //  // //left join lcs_billing.shipment_codes s on (g.shipment_type_id=s.shipment_code_id)";


                    //  //command.CommandText = @"select g.*,s.Shipment_Type, o.city_name as origin, d.city_name as destination " +
                    //  //" from ( " +
                    //  //      " SELECT booking_id, customer_name, reference_no, address, contact_no, product_name, activity, bk.user_id, if(bk.station_id is null,bd.station_id,bk.station_id) as station_id, fileid, odate, if(bk.cn_number is null,bd.cn_number,bk.cn_number) as cn_number, booking_date, bk.client_id, bk.cour_id,'' as cour_name, bk.weight, pcs, bk.shipment_type_id, pbag, bk.dest_city_id, bank_date, br_code, br_name, br_address, reason, status, reasondate, insurance, costcenter, booking_type, shipper_vendor_no, shipper_vendor_name, shipper_vendor_phone, shipper_vendor_address, shipper_name, shipper_phone, shipper_address, shipper_origin, cell1, cell2, email, bk.remarks  " +
                    //  //      " FROM lcs_billing.bank_booking bk " +
                    //  //      " left join lcs_billing.billing_details bd on bk.cn_number != bd.cn_number and bk.booking_date = bd.billing_date and bk.client_id = bd.client_id and bk.station_id = bd.station_id " +
                    //  //      " where  bk.cn_number is not null and bk.cn_number!=''  and (booking_date between  '" + DateFrom + "' and '" + DateTo + "')  and  bk.client_id in (" + ClientId + ")  " +
                    //  //      " )g " +
                    //  //" left join lcs.city o on (g.station_id=o.city_id) " +
                    //  //" left join lcs.city d on (g.dest_city_id=d.city_id) " +
                    //  //" left join lcs_billing.shipment_codes s on (g.shipment_type_id=s.shipment_code_id) " +
                    //  //" group by cn_number";



                    //  command.CommandText = @"select  booking_id, customer_name, reference_no, address, contact_no, product_name, activity, user_id, station_id, fileid, odate, cn_number, booking_date, client_id, cour_id,'' as cour_name, weight, pcs, shipment_type_id, pbag, dest_city_id, bank_date, br_code, br_name, br_address, reason, status, reasondate, insurance, costcenter, booking_type, shipper_vendor_no, shipper_vendor_name, shipper_vendor_phone, shipper_vendor_address, shipper_name, shipper_phone, shipper_address, shipper_origin, cell1, cell2, email, remarks,s.Shipment_Type, o.city_name as origin, d.city_name as destination " +
                    //" from ( " +
                    //" SELECT booking_id, customer_name, reference_no, address, contact_no, product_name, activity, user_id, station_id, fileid, odate, cn_number, booking_date, client_id, cour_id,'' as cour_name, weight, pcs, shipment_type_id, pbag, dest_city_id, bank_date, br_code, br_name, br_address, reason, status, reasondate, insurance, costcenter, booking_type, shipper_vendor_no, shipper_vendor_name, shipper_vendor_phone, shipper_vendor_address, shipper_name, shipper_phone, shipper_address, shipper_origin, cell1, cell2, email, remarks " +
                    //" FROM lcs_billing.bank_booking " +
                    //" where  cn_number is not null and cn_number!='' " +
                    //" and (booking_date between '" + DateFrom + "' and '" + DateTo + "') " +
                    //" and  client_id in (" + ClientId + ") " +
                    //" union " +
                    //" SELECT billing_details_id,c.clnt_name,'','','','',concat(activity_date, activity_time) as Activity,b.User_id,Station_id, '','',cn_number,billing_date,client_id,b.cour_id,b.cour_name, weight, no_of_peices, shipment_type_id,'',dest_City_id,'','','','','','','',isurance,'',book_type_code,'','','','',c.clnt_name,'','','','','','',remarks " + " FROM lcs_billing.billing_details b " +
                    //" LEFT JOIN lcs_billing.client c on b.client_id = c.clnt_id and b.station_id = c.city_id" +
                    //" Where cn_number is not null and cn_number!='' and is_deleted = 0 " +
                    //" and (billing_date between '" + DateFrom + "' and '" + DateTo + "') " +
                    //" and  client_id in (" + ClientId + "))g " +
                    //" left join lcs.city o on (g.station_id=o.city_id) " +
                    //" left join lcs.city d on (g.dest_city_id=d.city_id) " +
                    //" left join lcs_billing.shipment_codes s on (g.shipment_type_id=s.shipment_code_id) group by cn_number";


                    //  command.CommandText = @"select  booking_id, customer_name, reference_no, address, contact_no, product_name, activity, user_id, station_id, fileid, odate, cn_number, booking_date, client_id, cour_id,'' as cour_name, weight, pcs, shipment_type_id, pbag, dest_city_id, bank_date, br_code, br_name, br_address, reason, status, reasondate, insurance, costcenter, booking_type, shipper_vendor_no, shipper_vendor_name, shipper_vendor_phone, shipper_vendor_address, shipper_name, shipper_phone, shipper_address, shipper_origin, cell1, cell2, email, remarks,s.Shipment_Type, o.city_name as origin, d.city_name as destination " +
                    //" from ( " +
                    //" SELECT booking_id, customer_name, reference_no, address, contact_no, product_name, activity, user_id, station_id, fileid, odate, cn_number, booking_date, client_id, cour_id,'' as cour_name, weight, pcs, shipment_type_id, pbag, dest_city_id, bank_date, br_code, br_name, br_address, reason, status, reasondate, insurance, costcenter, booking_type, shipper_vendor_no, shipper_vendor_name, shipper_vendor_phone, shipper_vendor_address, shipper_name, shipper_phone, shipper_address, shipper_origin, cell1, cell2, email, remarks " +
                    //" FROM lcs_billing.bank_booking " +
                    //" where  cn_number is not null and cn_number!='' " +
                    //" and (booking_date between '" + DateFrom + "' and '" + DateTo + "') " +
                    //" and  client_id in (" + ClientId + ") " +
                    //" union " +
                    //" SELECT billing_details_id,c.clnt_name,'','','','',concat(activity_date, activity_time) as Activity,b.User_id,Station_id, '','',cn_number,billing_date,b.client_id,b.cour_id,b.cour_name, weight, no_of_peices, shipment_type_id,'',dest_City_id,'','','','','','','',isurance,'',book_type_code,'','','','',c.clnt_name,'','','','','','',remarks " + " FROM lcs_billing.billing_details b " +
                    //" INNER JOIN lcs_billing.client_central cc  on (cc.client_id = b.client_id and cc.central_id = " + Central_Id + ")" +
                    //" INNER JOIN lcs_billing.client c                  on (cc.client_id = c.clnt_id and cc.city_id = c.city_id and c.clnt_status_code = 'ACTIVE')" +
                    //" Where cn_number is not null and cn_number!='' and is_deleted = 0 " +
                    //" and (billing_date between '" + DateFrom + "' and '" + DateTo + "') " +
                    //" and  cc.client_id in (" + ClientId + "))g " +
                    //" left join lcs.city o on (g.station_id=o.city_id) " +
                    //" left join lcs.city d on (g.dest_city_id=d.city_id) " +
                    //" left join lcs_billing.shipment_codes s on (g.shipment_type_id=s.shipment_code_id) group by cn_number";
                    //DateFrom = "2020-10-10";

                    #region OldQuery-6Dec2021
                    //command.CommandText = @"select  booking_id, customer_name, reference_no, address, contact_no, product_name, activity, user_id, station_id, fileid, odate, cn_number, booking_date, client_id, cour_id,'' as cour_name, weight, pcs, shipment_type_id, pbag, dest_city_id, bank_date, br_code, br_name, br_address, reason, g.status, reasondate, insurance, costcenter, booking_type, shipper_vendor_no, shipper_vendor_name, shipper_vendor_phone, shipper_vendor_address, shipper_name, shipper_phone, shipper_address, shipper_origin, cell1, cell2, email, remarks,s.Shipment_Type, o.city_name as origin, d.city_name as destination " +
                    // " from ( " +
                    // " SELECT booking_id, customer_name, reference_no, address, contact_no, product_name, activity, user_id, station_id, fileid, odate, cn_number, booking_date, client_id, cour_id,'' as cour_name, weight, pcs, shipment_type_id, pbag, dest_city_id, bank_date, br_code, br_name, br_address, reason, status, reasondate, insurance, costcenter, booking_type, shipper_vendor_no, shipper_vendor_name, shipper_vendor_phone, shipper_vendor_address, shipper_name, shipper_phone, shipper_address, shipper_origin, cell1, cell2, email, remarks " +
                    // " FROM lcs_billing.bank_booking " +
                    // " where  cn_number is not null and cn_number!='' " +
                    // " and (booking_date between '" + DateFrom + "' and '" + DateTo + "') " +
                    // " and  client_id in (" + ClientId + ") " +
                    // " union " +
                    // " SELECT billing_details_id,c.clnt_name,'','','','',concat(activity_date, activity_time) as Activity,b.User_id,Station_id, '','',cn_number,billing_date,b.client_id,b.cour_id,b.cour_name, weight, no_of_peices, shipment_type_id,'',dest_City_id,'','','','','','','',isurance,'',book_type_code,'','','','',c.clnt_name,'','','','','','',remarks " + " FROM lcs_billing.billing_details b " +
                    // " INNER JOIN lcs_billing.client_central cc  on (cc.client_id = b.client_id and cc.central_id = " + Central_Id + " AND cc.City_id = b.Station_id)" +
                    // " INNER JOIN lcs_billing.client c                  on (cc.client_id = c.clnt_id and cc.city_id = c.city_id and c.clnt_status_code = 'ACTIVE')" +
                    // " Where cn_number is not null and cn_number!='' and is_deleted = 0 " +
                    // " and (billing_date between '" + DateFrom + "' and '" + DateTo + "') " +
                    // " and  cc.client_id in (" + ClientId + ") " +
                    // " union " +
                    // " SELECT billing_details_id,c.clnt_name,'','','','',concat(activity_date, activity_time) as Activity,b.User_id,Station_id, '','',cn_number,billing_date,b.client_id,b.cour_id,b.cour_name, weight, no_of_peices, shipment_type_id,'',dest_City_id,'','','','','','','',isurance,'',book_type_code,'','','','',c.clnt_name,'','','','','','',remarks " + " FROM lcs_billing.billing_details_hist b " +
                    // " INNER JOIN lcs_billing.client_central cc  on (cc.client_id = b.client_id and cc.central_id = " + Central_Id + " AND cc.City_id = b.Station_id)" +
                    // " INNER JOIN lcs_billing.client c                  on (cc.client_id = c.clnt_id and cc.city_id = c.city_id and c.clnt_status_code = 'ACTIVE')" +
                    // " Where cn_number is not null and cn_number!='' and is_deleted = 0 " +
                    // " and (billing_date between '" + DateFrom + "' and '" + DateTo + "') " +
                    // " and  cc.client_id in (" + ClientId + ") " +
                    // " )g left join lcs.city o on (g.station_id=o.city_id) " +
                    // " left join lcs.city d on (g.dest_city_id=d.city_id) " +
                    // " left join lcs_billing.shipment_codes s on (g.shipment_type_id=s.shipment_code_id) group by cn_number";
                    #endregion

                    //command.Parameters.AddWithValue("@date_from", DateFrom);
                    //command.Parameters.AddWithValue("@date_to", DateTo);

                    command.CommandText = @"SELECT  booking_id, customer_name, reference_no, address, contact_no, product_name, activity, user_id, station_id, fileid, odate, cn_number, booking_date, client_id, cour_id,'' AS cour_name, weight, pcs, shipment_type_id, pbag, dest_city_id, bank_date, br_code, br_name, br_address, reason, g.status, reasondate, insurance, costcenter, booking_type, shipper_vendor_no, shipper_vendor_name, shipper_vendor_phone, shipper_vendor_address, shipper_name, shipper_phone, shipper_address, shipper_origin, cell1, cell2, email, remarks,s.Shipment_Type, o.city_name AS origin, d.city_name AS destination
                     FROM ( 
                     SELECT a.booking_id, a.customer_name, a.reference_no, a.address,a.contact_no, a.product_name,a.activity, a.user_id, a.station_id, a.fileid, a.odate, a.cn_number, a.booking_date, a.client_id, a.cour_id,'' AS cour_name,a.weight,a.pcs,a.shipment_type_id, a.pbag, a.dest_city_id, a.bank_date, a.br_code, a.br_name, a.br_address, a.reason, a.STATUS, a.reasondate, a.insurance, a.costcenter, a.booking_type, a.shipper_vendor_no, a.shipper_vendor_name, a.shipper_vendor_phone, a.shipper_vendor_address, a.shipper_name, a.shipper_phone, a.shipper_address, a.shipper_origin, a.cell1, a.cell2, a.email, a.remarks 
                     FROM lcs_billing.bank_booking a
                     INNER JOIN lcs_billing.client_central cc ON a.client_id=cc.client_id AND a.station_id=cc.city_id
                     WHERE  cn_number IS NOT NULL AND cn_number!='' 
                     AND booking_date BETWEEN '" + DateFrom + "' AND '" + DateTo + @"'
                     AND  cc.central_id in (" + Central_Id + @")


                     UNION 
                     
                      SELECT 
			billing_details_id,c.clnt_name,'','','','',CONCAT(activity_date, activity_time) AS Activity,b.User_id,Station_id, '','',cn_number,billing_date,b.client_id,b.cour_id,b.cour_name, weight, no_of_peices, shipment_type_id,'',dest_City_id,'','','','','','','',isurance,'',book_type_code,'','','','',c.clnt_name,'','','','','','',remarks 
			FROM lcs_billing.billing_details b 
                     INNER JOIN lcs_billing.client c  ON (b.client_id= c.clnt_id AND b.Station_id = c.city_id )
                     INNER JOIN lcs_billing.client_central cc  ON (cc.client_id = c.CLNT_ID AND cc.City_id = c.City_id)
		     WHERE cn_number IS NOT NULL AND cn_number!='' AND is_deleted = 0 
                     AND billing_date BETWEEN '" + DateFrom + "' AND '" + DateTo + @"'
                     AND  cc.central_id in (" + Central_Id + @") 
                     
                     UNION 
                     
                     SELECT 
			billing_details_id,c.clnt_name,'','','','',CONCAT(activity_date, activity_time) AS Activity,b.User_id,Station_id, '','',cn_number,billing_date,b.client_id,b.cour_id,b.cour_name, weight, no_of_peices, shipment_type_id,'',dest_City_id,'','','','','','','',isurance,'',book_type_code,'','','','',c.clnt_name,'','','','','','',remarks 
		     FROM lcs_billing.billing_details_hist b 
                     INNER JOIN lcs_billing.client c  ON (b.client_id= c.clnt_id AND b.Station_id = c.city_id )
                     INNER JOIN lcs_billing.client_central cc  ON (cc.client_id = c.CLNT_ID AND cc.City_id = c.City_id)
		     WHERE cn_number IS NOT NULL AND cn_number!='' AND is_deleted = 0 
                     AND billing_date BETWEEN '" + DateFrom + "' AND '" + DateTo + @"'
                     AND  cc.central_id in (" + Central_Id + @")
                     
                     ) g 
                     LEFT JOIN lcs.city o ON (g.station_id=o.city_id) 
                     LEFT JOIN lcs.city d ON (g.dest_city_id=d.city_id) 
                     LEFT JOIN lcs_billing.shipment_codes s ON (g.shipment_type_id=s.shipment_code_id) GROUP BY cn_number;";

                }
                else //2== By account/client Id
                {

                    ////select ODATE,BOOKING_DATE,CN_NUMBER,SHIPPER_ORIGIN,CLIENT_ID,SHIPPER_NAME,SHIPPER_PHONE,SHIPPER_ADDRESS,SHIPPER_VENDOR_NO,SHIPPER_VENDOR_NAME,SHIPPER_VENDOR_PHONE,SHIPPER_VENDOR_ADDRESS,COSTCENTER,CUSTOMER_NAME,REFERENCE_NO,ADDRESS,CONTACT_NO,CELL1,CELL2,EMAIL,BANK_DATE,BR_CODE,BR_NAME,BR_ADDRESS,PRODUCT_NAME,COUR_ID,WEIGHT,PCS,BOOKING_TYPE,SHIPMENT_TYPE_ID,SHIPMENT_TYPE,INSURANCE,o.CITY_NAME as STATION,d.CITY_NAME as DESTINATION,d.CITY_CODE as DEST_CODE,d.ZONE as DEST_ZONE,STATUS,REASON,REASONDATE,REMARKS
                    ////from (SELECT booking_id, customer_name, reference_no, address, contact_no, product_name, activity, user_id, station_id, fileid, odate, cn_number, booking_date, client_id, cour_id,'' as cour_name, weight, pcs, shipment_type_id, pbag, dest_city_id, bank_date, br_code, br_name, br_address, reason, status, reasondate, insurance, costcenter, booking_type, shipper_vendor_no, shipper_vendor_name, shipper_vendor_phone, shipper_vendor_address, shipper_name, shipper_phone, shipper_address, shipper_origin, cell1, cell2, email, remarks
                    ////     FROM lcs_billing.bank_booking  where  cn_number is not null and cn_number!=''  and (booking_date between '2019-04-12' and '2019-04-12')  and client_id = '087119' and station_d = '00592'
                    ////     union
                    ////     SELECT billing_details_id,'','','','','',concat(activity_date, activity_time) as Activity,User_id,Station_id, '','',cn_number,billing_date,client_id,cour_id,cour_name, weight, no_of_peices, shipment_type_id,'',dest_City_id,'','','','','','','',isurance,'',book_type_code,'','','','','','','','','','','',remarks
                    ////     FROM lcs_billing.billing_details
                    ////     Where cn_number is not null and cn_number!='' and is_deleted = 0  and (billing_date between '2019-04-12' and '2019-04-12')  and  client_id = '087119' and station_d = '00592'
                    ////     )g
                    ////left join lcs_billing.bank_city o on (g.station_id=o.city_id)
                    ////left join lcs_billing.bank_city d on (g.dest_city_id=d.city_id)
                    ////left join lcs_billing.shipment_codes s on (g.shipment_type_id=s.shipment_code_id)";
                    
                    command.CommandText = @"select  booking_id, customer_name, reference_no, address, contact_no, product_name, activity, user_id, station_id, fileid, odate, cn_number, booking_date, client_id, cour_id,'' as cour_name, weight, pcs, shipment_type_id, pbag, dest_city_id, bank_date, br_code, br_name, br_address, reason, g.status, reasondate, insurance, costcenter, booking_type, shipper_vendor_no, shipper_vendor_name, shipper_vendor_phone, shipper_vendor_address, shipper_name, shipper_phone, shipper_address, shipper_origin, cell1, cell2, email, remarks,s.Shipment_Type, o.city_name as origin, d.city_name as destination " +
                    " from ( " +
                    " SELECT booking_id, customer_name, reference_no, address, contact_no, product_name, activity, user_id, station_id, fileid, odate, cn_number, booking_date, client_id, cour_id,'' as cour_name, weight, pcs, shipment_type_id, pbag, dest_city_id, bank_date, br_code, br_name, br_address, reason, status, reasondate, insurance, costcenter, booking_type, shipper_vendor_no, shipper_vendor_name, shipper_vendor_phone, shipper_vendor_address, shipper_name, shipper_phone, shipper_address, shipper_origin, cell1, cell2, email, remarks " +
                    " FROM lcs_billing.bank_booking " +
                    " where  cn_number is not null and cn_number!='' " +
                    " and (booking_date between '" + DateFrom + "' and '" + DateTo + "') " +
                    " and  client_id = '" + ClientId.PadLeft(6, '0') + "' and station_id in ('" + StationList + "') " +
                    " union " +
                    " SELECT billing_details_id,'','','','','',concat(activity_date, activity_time) as Activity,b.User_id,Station_id, '','',cn_number,billing_date,client_id,b.cour_id,b.cour_name, weight, no_of_peices, shipment_type_id,'',dest_City_id,'','','','','','','',isurance,'',book_type_code,'','','','',c.clnt_name,'','','','','','',remarks " +
                    " FROM lcs_billing.billing_details b" +
                    " LEFT JOIN lcs_billing.client c on (b.client_id = c.clnt_id and b.station_id = c.city_id and c.clnt_status_code = 'ACTIVE')" +
                    " Where cn_number is not null and cn_number!='' and is_deleted = 0 " +
                    " and (billing_date between '" + DateFrom + "' and '" + DateTo + "') " +
                    " and client_id =  '" + ClientId.PadLeft(6, '0') + "' and station_id in ('" + StationList + "')  " +
                    " union " +
                    " SELECT billing_details_id,'','','','','',concat(activity_date, activity_time) as Activity,b.User_id,Station_id, '','',cn_number,billing_date,client_id,b.cour_id,b.cour_name, weight, no_of_peices, shipment_type_id,'',dest_City_id,'','','','','','','',isurance,'',book_type_code,'','','','',c.clnt_name,'','','','','','',remarks " +
                    " FROM lcs_billing.billing_details b" +
                    " LEFT JOIN lcs_billing.client c on (b.client_id = c.clnt_id and b.station_id = c.city_id and c.clnt_status_code = 'ACTIVE')" +
                    " Where cn_number is not null and cn_number!='' and is_deleted = 0 " +
                    " and (billing_date between '" + DateFrom + "' and '" + DateTo + "') " +
                    " and client_id =  '" + ClientId.PadLeft(6, '0') + "' and station_id in ('" + StationList + "')  " + " union " +
                    " SELECT billing_details_id,'','','','','',concat(activity_date, activity_time) as Activity,b.User_id,Station_id, '','',cn_number,billing_date,client_id,b.cour_id,b.cour_name, weight, no_of_peices, shipment_type_id,'',dest_City_id,'','','','','','','',isurance,'',book_type_code,'','','','',c.clnt_name,'','','','','','',remarks " +
                    " FROM lcs_billing.billing_details_hist b" +
                    " LEFT JOIN lcs_billing.client c on (b.client_id = c.clnt_id and b.station_id = c.city_id and c.clnt_status_code = 'ACTIVE')" +
                    " Where cn_number is not null and cn_number!='' and is_deleted = 0 " +
                    " and (billing_date between '" + DateFrom + "' and '" + DateTo + "') " +
                    " and client_id =  '" + ClientId.PadLeft(6, '0') + "' and station_id in ('" + StationList + "')  " +
                    " )g left join lcs.city o on (g.station_id=o.city_id) " +
                    " left join lcs.city d on (g.dest_city_id=d.city_id) " +
                    " left join lcs_billing.shipment_codes s on (g.shipment_type_id=s.shipment_code_id) group by cn_number";

                    
                    //command.CommandText = @"select g.*,s.Shipment_Type, o.city_name as origin, d.city_name as destination " +
                    //" from ( " +
                    //      " SELECT booking_id, customer_name, reference_no, address, contact_no, product_name, activity, bk.user_id, if(bk.station_id is null,bd.station_id,bk.station_id) as station_id, fileid, odate, if(bk.cn_number is null,bd.cn_number,bk.cn_number) as cn_number, booking_date, bk.client_id, bk.cour_id,'' as cour_name, bk.weight, pcs, bk.shipment_type_id, pbag, bk.dest_city_id, bank_date, br_code, br_name, br_address, reason, status, reasondate, insurance, costcenter, booking_type, shipper_vendor_no, shipper_vendor_name, shipper_vendor_phone, shipper_vendor_address, shipper_name, shipper_phone, shipper_address, shipper_origin, cell1, cell2, email, bk.remarks  " +
                    //      " FROM lcs_billing.bank_booking bk " +
                    //      " left join lcs_billing.billing_details bd on bk.cn_number != bd.cn_number and bk.booking_date = bd.billing_date and bk.client_id = bd.client_id and bk.station_id = bd.station_id " +
                    //      " where  bk.cn_number is not null and bk.cn_number !=''  and (booking_date between  '" + DateFrom + "' and '" + DateTo + "')  and  bk.client_id  =  '" + ClientId.PadLeft(6, '0') + "' and bk.station_id in ('" + StationList + "') " +
                    //      " )g " +
                    //" left join lcs.city o on (g.station_id=o.city_id) " +
                    //" left join lcs.city d on (g.dest_city_id=d.city_id) " +
                    //" left join lcs_billing.shipment_codes s on (g.shipment_type_id=s.shipment_code_id) " +
                    //" group by cn_number";


                    //command.Parameters.AddWithValue("@date_from", DateFrom);
                    //command.Parameters.AddWithValue("@date_to", DateTo);
                }

                ////DataTable dt = new DataTable();
                //dt.Load(dr);
                //conn.Close();
                //return dt;


                MySqlDataReader dr = command.ExecuteReader();

                List<BankBooking> listbb = new List<BankBooking>();

                while (dr.Read())
                {

                    BankBooking bb = new BankBooking();
                    
                    
                    bb.Customer_Name = dr["Customer_Name"] == DBNull.Value ? "" : dr["Customer_Name"].ToString();
                    bb.Reference_No = dr["Reference_No"] == DBNull.Value ? "" : dr["Reference_No"].ToString();
                    bb.Address = dr["Address"] == DBNull.Value ? "" : dr["Address"].ToString();
                    bb.Contact_No = dr["Contact_No"] == DBNull.Value ? "" : dr["Contact_No"].ToString();
                    bb.Product_Name = dr["Product_Name"] == DBNull.Value ? "" : dr["Product_Name"].ToString();
                    bb.Activity = dr["Activity"] == DBNull.Value ? "" : dr["Activity"].ToString();
                    bb.ActivityDate = dr["Activity"] == DBNull.Value ? "" : dr["Activity"].ToString();
                    bb.Station_Id = dr["Station_Id"] == DBNull.Value ? "" : dr["Station_Id"].ToString();
                    bb.Origin = dr["origin"] == DBNull.Value ? "" : dr["origin"].ToString();
                    bb.FileId = (dr["FileId"] == DBNull.Value || dr["FileId"] == "") ? 0 : Convert.ToInt64(dr["FileId"].ToString());
                    bb.ODate = dr["ODate"] == DBNull.Value ? "" : dr["ODate"].ToString();
                    bb.Cn_Number = dr["Cn_Number"] == DBNull.Value ? "" : dr["Cn_Number"].ToString();
                    bb.Booking_Date = dr["Booking_Date"] == DBNull.Value ? "" : dr["Booking_Date"].ToString();
                    bb.Client_Id = dr["Client_Id"] == DBNull.Value ? "" : dr["Client_Id"].ToString();
                    //bb.Client_Name = dr["Reference_no"] == DBNull.Value ? "" : dr["Reference_no"].ToString();
                    bb.Cour_Id = dr["Cour_Id"] == DBNull.Value ? "" : dr["Cour_Id"].ToString();
                    bb.Weight = dr["Weight"] == DBNull.Value ? 1 : Convert.ToInt32(dr["Weight"].ToString());
                    bb.Pcs = dr["Pcs"] == DBNull.Value ? 0 : Convert.ToInt32(dr["Pcs"].ToString());
                    bb.Shipment_Type_Id = dr["Shipment_Type_Id"] == DBNull.Value ? "" : dr["Shipment_Type_Id"].ToString();
                    bb.Shipment_Type = dr["Shipment_Type"] == DBNull.Value ? "" : dr["Shipment_Type"].ToString();
                    bb.Pbag = dr["Pbag"] == DBNull.Value ? "" : dr["Pbag"].ToString();
                    bb.Destination_Id = dr["dest_city_id"] == DBNull.Value ? "" : dr["dest_city_id"].ToString();
                    bb.Destination = dr["destination"] == DBNull.Value ? "" : dr["destination"].ToString();
                    //bb.Dest_Code = dr["City_Code"] == DBNull.Value ? "" : dr["City_Code"].ToString();
                    //bb.Zone = dr["Zone"] == DBNull.Value ? "" : dr["Zone"].ToString();
                    bb.Bank_Date = dr["Bank_Date"] == DBNull.Value ? "" : dr["Bank_Date"].ToString();
                    bb.Br_Code = dr["Br_Code"] == DBNull.Value ? "" : dr["Br_Code"].ToString();
                    bb.Br_Name = dr["Br_Address"] == DBNull.Value ? "" : dr["Br_Address"].ToString();
                    bb.Br_Address = dr["Br_Address"] == DBNull.Value ? "" : dr["Br_Address"].ToString();
                    bb.Reason = dr["Reason"] == DBNull.Value ? "" : dr["Reason"].ToString();
                    bb.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();
                    bb.Reason_Date = dr["reasondate"] == DBNull.Value ? "" : dr["reasondate"].ToString();
                    bb.Insurance = (dr["Insurance"] == DBNull.Value || dr["Insurance"] == "") ? 0 : Convert.ToDecimal(dr["Insurance"].ToString());
                    bb.CostCenter = (dr["CostCenter"] == DBNull.Value || dr["CostCenter"] == "") ? "" : dr["CostCenter"].ToString();
                    bb.BookingType = (dr["Booking_Type"] == DBNull.Value || dr["Booking_Type"] == "") ? "" : dr["Booking_Type"].ToString();
                    bb.Shipper_Vendor_Id = (dr["shipper_vendor_no"] == DBNull.Value || dr["shipper_vendor_no"] == "") ? "" : dr["shipper_vendor_no"].ToString();
                    bb.Shipper_Vendor_Phone = (dr["Shipper_Vendor_Phone"] == DBNull.Value || dr["Shipper_Vendor_Phone"] == "") ? "" : dr["Shipper_Vendor_Phone"].ToString();
                    bb.Shipper_Vendor_Name = (dr["Shipper_Vendor_Name"] == DBNull.Value || dr["Shipper_Vendor_Name"] == "") ? "" : dr["Shipper_Vendor_Name"].ToString();
                    bb.Shipper_Vendor_Address = (dr["Shipper_Vendor_Address"] == DBNull.Value || dr["Shipper_Vendor_Address"] == "") ? "" : dr["Shipper_Vendor_Address"].ToString();
                    bb.Shipper_Name = (dr["Shipper_Name"] == DBNull.Value || dr["Shipper_Name"] == "") ? "" : dr["Shipper_Name"].ToString();
                    bb.Shipper_Phone = (dr["Shipper_Phone"] == DBNull.Value || dr["Shipper_Phone"] == "") ? "" : dr["Shipper_Phone"].ToString();
                    bb.Shipper_Address = (dr["Shipper_Address"] == DBNull.Value || dr["Shipper_Address"] == "") ? "" : dr["Shipper_Address"].ToString();
                    bb.Shipper_Origin = dr["Shipper_Origin"] == DBNull.Value ? "" : dr["Shipper_Origin"].ToString();
                    bb.Cell1 = (dr["Cell1"] == DBNull.Value || dr["Cell1"] == "") ? "" : dr["Cell1"].ToString();
                    bb.Cell2 = (dr["Cell2"] == DBNull.Value || dr["Cell2"] == "") ? "" : dr["Cell2"].ToString();
                    bb.Email = (dr["Email"] == DBNull.Value || dr["Email"] == "") ? "" : dr["Email"].ToString();
                    bb.Remarks = (dr["Remarks"] == DBNull.Value || dr["Remarks"] == "") ? "" : dr["Remarks"].ToString();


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


        public List<String> getTableColumns()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();

                command.CommandText = @"SELECT COLUMN_NAME FROM information_schema.columns WHERE table_schema='lcs_billing' AND table_name='bank_booking' union select 'City_name' union select 'City_Code' union select 'Zone' union select 'Shipment_Type' ;";

                MySqlDataReader dr = command.ExecuteReader();

                List<String> listbb = new List<String>();

                while (dr.Read())
                {

                    String bb = "";
                    bb = dr["COLUMN_NAME"].ToString().ToUpper();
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


        public List<String> getMrmReportColumns()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();

                command.CommandText = @"SELECT COLUMN_NAME FROM lcs_billing.bank_booking_columns 
                WHERE isActive = 1 and isView = 1 and COLUMN_NAME NOT IN('STATION','DEST_CODE','DEST_ZONE')    Order by sort_order ;";
                //WHERE isActive = 1 and isView = 1 and COLUMN_NAME NOT IN('SHIPPER_VENDOR_NO','STATION','DEST_CODE','DEST_ZONE')    Order by sort_order;

                MySqlDataReader dr = command.ExecuteReader();

                List<String> listbb = new List<String>();

                while (dr.Read())
                {

                    String bb = "";
                    bb = dr["COLUMN_NAME"].ToString().ToUpper();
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



        public List<string> getMissingNumbers(string Cn_From, string Cn_To)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();



                command.CommandText = @"SELECT cast(substr(a.cn_number,3,9) as unsigned) +1 AS start, MIN(cast(substr(b.cn_number,3,9) as unsigned)) - 1 AS end
                FROM bank_booking AS a, bank_booking AS b
                WHERE a.cn_number between @from and @to AND cast(substr(a.cn_number,3,9) as unsigned) < cast(substr(b.cn_number,3,9) as unsigned)
                GROUP BY a.cn_number
                HAVING start < MIN(cast(substr(b.cn_number,3,9) as unsigned));";

                command.Parameters.AddWithValue("@from", Cn_From);
                command.Parameters.AddWithValue("@to", Cn_To);


                MySqlDataReader dr = command.ExecuteReader();
                List<string> numbers = null;
                while (dr.Read())
                {
                    numbers.Add(dr["start"].ToString());
                }


                conn.Close();
                return numbers;


            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public BankBooking getByCn(string ClientId, string Odate, string OdateTo, string Cn, bool IsCn)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            BankBooking bk = null;

            try
            {
                conn.Open();

                string Client = ClientId.PadLeft(6, '0');
                if (IsCn)
                {
                    command.CommandTimeout = int.MaxValue;
                    command.CommandText = "SELECT * FROM lcs_billing.bank_booking where cn_number = '" + Cn + "' and Client_Id='" + Client + "' and odate between '" + Odate + "' and '" + OdateTo + "'";
                }
                else
                {
                    command.CommandTimeout = int.MaxValue;
                    command.CommandText = "SELECT * FROM lcs_billing.bank_booking where reference_no = '" + Cn + "' and Client_Id='" + Client + "' and odate between '" + Odate + "' and '" + OdateTo + "'";
                }


                // command.Parameters.AddWithValue("@city_id", cityid);

                MySqlDataReader dr = command.ExecuteReader();

                while (dr.Read())
                {

                    bk = new BankBooking();

                    bk.Address = dr["Address"].ToString();
                    bk.Customer_Name = dr["Customer_Name"].ToString();
                    bk.Cn_Number = dr["Cn_Number"].ToString();
                    bk.Reference_No = dr["Reference_No"].ToString();

                    //for book_dispatch
                    bk.Booking_Id = dr["Booking_Id"].ToString();
                    bk.Address = dr["Address"] == DBNull.Value ? "" : dr["Address"].ToString();
                    bk.Contact_No = dr["Contact_No"] == DBNull.Value ? "" : dr["Contact_No"].ToString();
                    bk.Customer_Name = dr["Customer_Name"] == DBNull.Value ? "" : dr["Customer_Name"].ToString();
                    bk.Product_Name = dr["Product_Name"] == DBNull.Value ? "" : dr["Product_Name"].ToString();
                    bk.Reference_No = dr["Reference_No"] == DBNull.Value ? "" : dr["Reference_No"].ToString();
                    bk.Station_Id = dr["Station_Id"].ToString();
                    bk.FileId = Convert.ToInt32(dr["FileId"]);
                    bk.Client_Id = dr["Client_Id"] == DBNull.Value ? "" : dr["Client_Id"].ToString();

                    if (dr["cn_number"] != DBNull.Value)
                    {
                        bk.Reason = dr["reason"].ToString();
                        bk.Status = dr["status"].ToString();
                        //bk.Bank_Date = string.Format("{0:yyyy-MM-dd}", dr["bank_date"]);
                        //bk.Reason_Date = string.Format("{0:yyyy-MM-dd}", dr["reasondate"]);
                        bk.ODate = dr["odate"].ToString();
                        bk.BookingType = dr["Booking_Type"].ToString();
                        bk.Booking_Date = string.Format("{0:yyyy-MM-dd}", dr["Booking_Date"]);

                        bk.Cn_Number = dr["Cn_Number"].ToString();
                        bk.Cour_Id = dr["Cour_Id"].ToString();
                        bk.Ref_No = dr["Reference_No"].ToString();
                        bk.Shipment_Type_Id = dr["Shipment_Type_Id"].ToString();
                        bk.Shipment_Type = dr["Booking_Type"].ToString();
                        bk.Weight = Convert.ToInt32(dr["Weight"]);
                        bk.Pbag = dr["Pbag"] == DBNull.Value ? "" : dr["Pbag"].ToString();
                        bk.Shipment = dr["Booking_Type"].ToString();
                        //bk.Destination = dr["city_name"].ToString();
                        //bk.Origin = dr["origin"].ToString();
                        bk.Destination_Id = dr["dest_city_id"].ToString();
                        //bk.UserName = dr["user_name"].ToString();
                        bk.User_Id = dr["User_Id"].ToString();
                        //bk.IsUsed = true;
                        //bk.Br_Code = dr["Br_Code"] == DBNull.Value ? "" : dr["Br_Code"].ToString();
                        //bb.Br_Name = dr["Br_Name"] == DBNull.Value ? "" : dr["Br_Name"].ToString();
                        //bb.Br_Address = dr["Br_Address"] == DBNull.Value ? "" : dr["Br_Address"].ToString();
                        //bb.Insurance = Convert.ToDecimal(dr["Insurance"]);
                        bk.Pcs = Convert.ToInt32(dr["pcs"]);
                        //bb.CostCenter = dr["CostCenter"] == DBNull.Value ? "" : dr["CostCenter"].ToString();
                        //bk.Shipper_Name = dr["Shipper_Name"] == DBNull.Value ? "" : dr["Shipper_Name"].ToString();
                        //bk.Shipper_Address = dr["Shipper_Address"] == DBNull.Value ? "" : dr["Shipper_Address"].ToString();
                        //bk.Shipper_Phone = dr["Shipper_Phone"] == DBNull.Value ? "" : dr["Shipper_Phone"].ToString();
                        //bb.Shipper_Vendor_Id = dr["Shipper_Vendor_no"] == DBNull.Value ? "" : dr["Shipper_Vendor_no"].ToString();
                        //bb.Shipper_Vendor_Name = dr["Shipper_Vendor_Name"] == DBNull.Value ? "" : dr["Shipper_Vendor_Name"].ToString();
                        //bb.Shipper_Vendor_Phone = dr["Shipper_Vendor_Phone"] == DBNull.Value ? "" : dr["Shipper_Vendor_Phone"].ToString();
                        //bb.Shipper_Vendor_Address = dr["Shipper_Vendor_Address"] == DBNull.Value ? "" : dr["Shipper_Vendor_Address"].ToString();
                        bk.Shipper_Origin = dr["Shipper_Origin"] == DBNull.Value ? "" : dr["Shipper_Origin"].ToString();

                        //bb.PouchList = getPouchListByCn(dr["Cn_Number"].ToString(), string.Format("{0:yyyy-MM-dd}", dr["Booking_Date"]));
                    }

                    bk.error = "";

                }


                conn.Close();

                return bk;

            }
            catch (Exception ex)
            {
                conn.Close();
                bk.error = ex.Message.ToString();
                return bk;
            }

        }




        public BankBooking getByCn2(string Odate, string OdateTo, string Cn, bool IsCn)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();


                if (IsCn)
                {
                    command.CommandText = "SELECT * FROM lcs_billing.bank_booking where cn_number = '" + Cn + "' and booking_date between '" + Odate + "' and '" + OdateTo + "'";
                }
                else
                {
                    command.CommandText = "SELECT * FROM lcs_billing.bank_booking where reference_no = '" + Cn + "' and booking_date between '" + Odate + "' and '" + OdateTo + "'";
                }


                // command.Parameters.AddWithValue("@city_id", cityid);

                MySqlDataReader dr = command.ExecuteReader();

                BankBooking bk = null;

                while (dr.Read())
                {

                    bk = new BankBooking();

                    bk.Address = dr["Address"].ToString();
                    bk.Customer_Name = dr["Customer_Name"].ToString();
                    bk.Cn_Number = dr["Cn_Number"].ToString();
                    bk.Reference_No = dr["Reference_No"].ToString();
                }


                conn.Close();

                return bk;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public bool SaveBankReason(BankBooking bb)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            int Result = 0;

            conn.Open();

            try
            {

                if (bb.Cn_Number != null)
                {
                    command.CommandText = @"update lcs_billing.bank_booking set reason=@reason,status=@status,user_id=@user_id,reasondate=@reasondate  where cn_number=@Cn_Number  and Client_Id=@Client and odate between @odate and @odateto";
                    command.Parameters.AddWithValue("@cn_number", bb.Cn_Number);
                }
                else
                {
                    command.CommandText = @"update lcs_billing.bank_booking set reason=@reason,status=@status,user_id=@user_id,reasondate=@reasondate  where reference_no=@ref_no  and Client_Id=@Client and odate between @odate and @odateto";
                    command.Parameters.AddWithValue("@ref_no", bb.Reference_No);
                }


                command.Parameters.AddWithValue("@reasondate", bb.Reason_Date);
                command.Parameters.AddWithValue("@Reason", bb.Reason);
                command.Parameters.AddWithValue("@Status", bb.Status);
                command.Parameters.AddWithValue("@user_id", bb.User_Id);
                command.Parameters.AddWithValue("@Client", bb.Client_Id.PadLeft(6, '0'));
                command.Parameters.AddWithValue("@odate", bb.ODate);
                command.Parameters.AddWithValue("@odateto", bb.ODateTo);

                Result = command.ExecuteNonQuery();
                command.Parameters.Clear();

                //                //Testing
                //                if (Result > 0)
                //                {
                //                    //CN_NUMBER, ARVL_DATE, ARVL_TIME, Arvl_Origin, ARVL_VIA, ARVL_ZONE, ARVL_DEST, CN_TYPE, PCS, WEIGHT, STATUS, REMARKS, SHART_CN, USER_ID, COURIER_ID, COUR_DATE, Cour_Time, BH_REMARKS, REASON, RECEIVER_NAME, ACTIVITY_DATE, ACTIVITY_TIME, DELIVERY_DATE, DELIVERY_TIME, Cour_Name, cnic_no
                //                    command.CommandText = @"insert into arival (CN_NUMBER, ARVL_DATE, ARVL_TIME, Arvl_Origin,Arvl_Via,Arvl_Zone, ARVL_DEST, CN_TYPE, PCS, WEIGHT, STATUS, REMARKS, SHART_CN, USER_ID, COURIER_ID, COUR_DATE, Cour_Time, BH_REMARKS, REASON, ACTIVITY_DATE, ACTIVITY_TIME, DELIVERY_DATE, DELIVERY_TIME, Cour_Name)
                //                    values(@CN_NUMBER, @ARVL_DATE, @ARVL_TIME, @Arvl_Origin,@Arvl_Via,@Arvl_Zone, @ARVL_DEST, @CN_TYPE, @PCS, @WEIGHT, @STATUS, @REMARKS, @SHART_CN, @USER_ID, @COURIER_ID, @COUR_DATE, @Cour_Time, @BH_REMARKS, @REASON, @activity_date, @activity_time, @COUR_DATE, @DELIVERY_TIME, @Cour_Name)";

                //                    command.Parameters.AddWithValue("@CN_NUMBER", bb.Cn_Number.ToUpper());
                //                    command.Parameters.AddWithValue("@ARVL_DATE", string.Format("{0:yyyy-MM-dd}", Convert.ToDateTime(bb.Bank_Date)));
                //                    command.Parameters.AddWithValue("@ARVL_TIME", bb.ArvlTime);
                //                    command.Parameters.AddWithValue("@Arvl_Origin", bb.Origin);
                //                    command.Parameters.AddWithValue("@Arvl_Via", bb.ArvlVia);
                //                    command.Parameters.AddWithValue("@Arvl_Zone", bb.ArvlZone);
                //                    command.Parameters.AddWithValue("@ARVL_DEST", bb.Destination);
                //                    command.Parameters.AddWithValue("@CN_TYPE", (!string.IsNullOrEmpty(bb.CN_Type) ? bb.CN_Type.ToString().ToUpper() : "N"));
                //                    command.Parameters.AddWithValue("@PCS", bb.Pieces);
                //                    command.Parameters.AddWithValue("@WEIGHT", bb.Weight);
                //                    command.Parameters.AddWithValue("@STATUS", (!string.IsNullOrEmpty(bb.Status) ? bb.Status.ToString().ToUpper() : "PN"));
                //                    command.Parameters.AddWithValue("@REMARKS", (!string.IsNullOrEmpty(bb.Action) ? bb.Action.ToString().ToUpper() : ""));
                //                    command.Parameters.AddWithValue("@SHART_CN", bb.CN_Number.Substring(2, 9));
                //                    command.Parameters.AddWithValue("@USER_ID", bb.UserId);
                //                    command.Parameters.AddWithValue("@COURIER_ID", bb.CourId.PadLeft(5, '0')); // depratment Id
                //                    command.Parameters.AddWithValue("@COUR_DATE", string.Format("{0:yyyy-MM-dd}", bb.CourDate));
                //                    command.Parameters.AddWithValue("@Cour_Time", bb.CourTime);
                //                    command.Parameters.AddWithValue("@BH_REMARKS", (!string.IsNullOrEmpty(bb.Bh_Remarks) ? bb.Bh_Remarks.ToString().ToUpper() : ""));
                //                    command.Parameters.AddWithValue("@Cour_Name", (!string.IsNullOrEmpty(bb.CourName) ? bb.CourName.ToString().ToUpper() : "")); // depratment name
                //                    command.Parameters.AddWithValue("@reason", (!string.IsNullOrEmpty(bb.Reason) ? bb.Reason.ToString().ToUpper() : ""));
                //                    command.Parameters.AddWithValue("@DELIVERY_TIME", string.Format("{0:HH:mm:ss}", bb.DeliveryTime + ":00")); //append 00 seconds 
                //                    command.Parameters.AddWithValue("@activity_date", activity.ToString("yyyy-MM-dd"));
                //                    command.Parameters.AddWithValue("@activity_time", activity.ToString("HH:mm:ss"));

                //                    Result = command.ExecuteNonQuery();
                //                    command.Parameters.Clear();
                //                }


                conn.Close();


                //upload return status online
                if (!string.IsNullOrEmpty(bb.Cn_Number) && bb.Status == "RS")
                {
                    UploadReturnStatusOnline(bb);
                }




                return true;

            }
            catch (Exception ex)
            {
                conn.Close();
                throw ex;
            }

        }




        //online return entry
        public bool UploadReturnStatusOnline(BankBooking bb)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.ConStrDotNet);//online

            MySqlCommand command = conn.CreateCommand();
            MySqlTransaction tran = null;
            int Result = 0;

            try
            {
                conn.Open();
                bool isCnExist = false;
                command.CommandText = "SELECT * FROM lcs_db.arival  where cn_number = '" + bb.Cn_Number + "'";
                MySqlDataReader dr = command.ExecuteReader();
                BankBooking bk = new BankBooking();
                while (dr.Read())
                {
                    isCnExist = true;
                    break;
                }
                conn.Close();


                conn.Open();
                if (isCnExist == true)
                {
                    command.CommandText = @"insert into  lcs_db.arival 
                (CN_NUMBER, ARVL_DATE, ARVL_TIME, Arvl_Origin, ARVL_VIA, ARVL_ZONE, ARVL_DEST, CN_TYPE, PCS, WEIGHT, STATUS, REMARKS, SHART_CN, USER_ID, COURIER_ID, COUR_DATE, Cour_Time, BH_REMARKS, REASON, RECEIVER_NAME, ACTIVITY_DATE, ACTIVITY_TIME, DELIVERY_DATE, DELIVERY_TIME, Cour_Name, cnic_no) 
                SELECT 
                CN_NUMBER, ARVL_DATE, ARVL_TIME, '" + bb.Station_Id.PadLeft(5, '0') + "', 'MRM', ARVL_ZONE,  '" + bb.Destination_Id.PadLeft(5, '0') + "', 'G' ,  '" + bb.Pcs + "', '" + bb.Weight + "','DS', '" + bb.Remarks + "', '" + bb.Cn_Number.Substring(2, 9) + "', '" + bb.User_Id + "', '" + bb.Cour_Id + "', cour_date, cour_time, BH_REMARKS, '" + bb.Reason + "', '" + bb.Shipper_Name + "', '" + DateTime.Now.ToString("yyyy-MM-dd") + "', '" + DateTime.Now.ToString("HH:mm:ss") + "', '" + bb.Reason_Date + "',  '" + DateTime.Now.ToString("HH:mm:ss") + "', '', cnic_no " +
               " FROM lcs_db.arival WHERE CN_Number = '" + bb.Cn_Number + "' order by timestamp(activity_date, activity_time) desc limit 1; ";

                }
                else
                {
                    command.CommandText = @"insert into  lcs_db.arival 
                 (CN_NUMBER, ARVL_DATE, ARVL_TIME, Arvl_Origin, ARVL_VIA, ARVL_ZONE, ARVL_DEST, CN_TYPE, PCS, WEIGHT, STATUS, REMARKS, SHART_CN, USER_ID, COURIER_ID, COUR_DATE, Cour_Time, BH_REMARKS, REASON, RECEIVER_NAME, ACTIVITY_DATE, ACTIVITY_TIME, DELIVERY_DATE, DELIVERY_TIME, Cour_Name, cnic_no) 
                 VALUES 
                 ('" + bb.Cn_Number + "', '" + bb.ODate + "', '" + DateTime.Now.ToString("HH:mm:ss") + "', '" + bb.Station_Id.PadLeft(5, '0') + "','MRM', '" + bb.Station_Id.PadLeft(5, '0') + "',  '" + bb.Destination_Id.PadLeft(5, '0') + "', 'G' ,  '" + bb.Pcs + "', '" + bb.Weight + "','DS', '" + bb.Remarks + "', '" + bb.Cn_Number.Substring(2, 9) + "', '" + bb.User_Id + "', '" + bb.Cour_Id + "', '" + bb.Booking_Date + "', '" + DateTime.Now.ToString("HH:mm:ss") + "', '', '" + bb.Reason + "', '" + bb.Shipper_Name + "', '" + DateTime.Now.ToString("yyyy-MM-dd") + "', '" + DateTime.Now.ToString("HH:mm:ss") + "', '" + bb.Reason_Date + "',  '" + DateTime.Now.ToString("HH:mm:ss") + "', '', '') ";
                }
                //command.Parameters.AddWithValue("@CN_NUMBER", !string.IsNullOrEmpty(bb.Cn_Number) ? bb.Cn_Number.ToUpper() : "");
                //command.Parameters.AddWithValue("@ARVL_DATE", activity_date);
                //command.Parameters.AddWithValue("@ARVL_TIME", activity_time);
                //command.Parameters.AddWithValue("@Arvl_Origin", bb.Station_Id);
                //command.Parameters.AddWithValue("@ARVL_VIA", "MRM");
                //command.Parameters.AddWithValue("@ARVL_ZONE", bb.Station_Id);
                //command.Parameters.AddWithValue("@ARVL_DEST", bb.Destination_Id);
                //command.Parameters.AddWithValue("@CN_TYPE", "G");
                //command.Parameters.AddWithValue("@PCS", bb.Pcs);
                //command.Parameters.AddWithValue("@WEIGHT", bb.Weight);
                //command.Parameters.AddWithValue("@STATUS", "DS");
                //command.Parameters.AddWithValue("@REMARKS", bb.Remarks);
                //command.Parameters.AddWithValue("@SHART_CN", bb.Cn_Number.Substring(2, 9));
                //command.Parameters.AddWithValue("@USER_ID", bb.User_Id);
                //command.Parameters.AddWithValue("@COURIER_ID", bb.Cour_Id.PadLeft(5,'0'));
                //command.Parameters.AddWithValue("@COUR_DATE", activity_date);
                //command.Parameters.AddWithValue("@Cour_Time", activity_time); 
                //command.Parameters.AddWithValue("@Cour_Name", "");
                //command.Parameters.AddWithValue("@BH_REMARKS", DBNull.Value);
                //command.Parameters.AddWithValue("@REASON", bb.Reason);
                //command.Parameters.AddWithValue("@RECEIVER_NAME", bb.Shipper_Name);
                //command.Parameters.AddWithValue("@ACTIVITY_DATE", DateTime.Now.ToString("yyyy-MM-dd"));
                //command.Parameters.AddWithValue("@ACTIVITY_TIME",  DateTime.Now.ToString("HH:mm:ss"));
                //command.Parameters.AddWithValue("@DELIVERY_DATE", bb.Reason_Date);///////
                //command.Parameters.AddWithValue("@DELIVERY_TIME", bb.Activity);///////
                //command.Parameters.AddWithValue("@cnic_no", DBNull.Value);


                Result = command.ExecuteNonQuery();
                command.Parameters.Clear();



                if (Result > 0)
                {
                    //tran.Commit();
                    conn.Close();
                    conn.Dispose();
                    MySqlConnection.ClearPool(conn);
                    conn.Close();

                    return true;
                }
                else
                {
                    //tran.Rollback();
                    conn.Close();
                    conn.Dispose();
                    MySqlConnection.ClearPool(conn);

                    return true;
                }


            }
            catch (Exception ex)
            {
                //tran.Rollback();
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                throw ex;
            }

        }

        public bool SaveBankReason2(BankBooking bb)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();

                if (bb.Cn_Number != null)
                {
                    command.CommandText = @"update lcs_billing.bank_booking set reason=@reason,status=@status,user_id=@user_id,reasondate=@reasondate  where cn_number=@Cn_Number   and booking_date between @odate and @odateto";
                    command.Parameters.AddWithValue("@cn_number", bb.Cn_Number);
                }
                else
                {
                    command.CommandText = @"update lcs_billing.bank_booking set reason=@reason,status=@status,user_id=@user_id,reasondate=@reasondate  where reference_no=@ref_no  and booking_date between @odate and @odateto";
                    command.Parameters.AddWithValue("@ref_no", bb.Reference_No);
                }


                command.Parameters.AddWithValue("@reasondate", bb.Reason_Date);
                command.Parameters.AddWithValue("@Reason", bb.Reason);
                command.Parameters.AddWithValue("@Status", bb.Status);
                command.Parameters.AddWithValue("@user_id", bb.User_Id);
                //command.Parameters.AddWithValue("@Client", bb.Client_Id.PadLeft(6, '0'));
                command.Parameters.AddWithValue("@odate", bb.ODate);
                command.Parameters.AddWithValue("@odateto", bb.ODateTo);

                command.ExecuteNonQuery();


                conn.Close();

                return true;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public BankBooking SearchforReason(string Cn)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT * FROM lcs_billing.bank_booking where cn_number = '" + Cn + "' and status in ('UB','RS')";
                // command.Parameters.AddWithValue("@city_id", cityid);

                MySqlDataReader dr = command.ExecuteReader();

                BankBooking bk = null;

                while (dr.Read())
                {

                    bk = new BankBooking();
                    bk.Cn_Number = dr["Cn_Number"].ToString();
                    bk.Reference_No = dr["Reference_No"].ToString();
                    bk.FileId = Convert.ToInt16(dr["FileId"]);
                    //  bk.UserName = dr["UserName"].ToString();
                    bk.User_Id = dr["User_Id"].ToString();
                    bk.Customer_Name = dr["Customer_Name"].ToString();
                    bk.Address = dr["Address"].ToString();
                    bk.Reason = dr["Reason"].ToString();
                    bk.Status = dr["Status"].ToString();
                    bk.Reason_Date = string.Format("{0:yyyy-MM-dd}", dr["ReasonDate"]);
                }

                if (bk == null)
                {
                    conn.Close();
                    conn.Open();
                    command.CommandText = "SELECT * FROM lcs_billing.bank_booking where Reference_No = '" + Cn + "'";
                    dr = command.ExecuteReader();
                    while (dr.Read())
                    {

                        bk = new BankBooking();
                        bk.Cn_Number = dr["Cn_Number"].ToString();
                        bk.Reference_No = dr["Reference_No"].ToString();
                        bk.FileId = Convert.ToInt16(dr["FileId"]);
                        //  bk.UserName = dr["UserName"].ToString();
                        bk.User_Id = dr["User_Id"].ToString();
                        bk.Customer_Name = dr["Customer_Name"].ToString();
                        bk.Address = dr["Address"].ToString();
                        bk.CostCenter = dr["CostCenter"].ToString();
                        bk.Shipper_Name = dr["Shipper_Name"].ToString();
                        bk.Shipper_Address = dr["Shipper_Address"].ToString();
                        bk.Shipper_Phone = dr["Shipper_Phone"].ToString();
                        bk.Shipper_Vendor_Id = dr["Shipper_Vendor_no"].ToString();
                        bk.Shipper_Vendor_Name = dr["Shipper_Vendor_Name"].ToString();
                        bk.Shipper_Vendor_Phone = dr["Shipper_Vendor_Phone"].ToString();
                        bk.Shipper_Vendor_Address = dr["Shipper_Vendor_Address"].ToString();
                        bk.Shipper_Origin = dr["Shipper_Origin"].ToString();
                    }
                }


                conn.Close();

                return bk;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public DataTable ManifestPrint(string BookingDate, string ClientId, string Pbag)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();

                if (ClientId.Trim() == "000000" && Pbag.Trim() == "")
                {
                    command.CommandText = @"SELECT booking_date as trn_date,time(activity) as trn_time, b.city_name as Origin,c.city_name as destination,'' as cn_type,1 as Pcs,weight,cn_number,substr(cn_number,3,9) as shart_cn,0 as mail_no,pbag as Via_City  FROM lcs_billing.bank_booking a,lcs.city b,lcs.city c
                    where a.station_id=b.city_id and a.dest_city_id=c.city_id
                    and booking_date=@bdate";
                }
                else if (ClientId.Trim() == "000000" || Pbag.Trim() != "")
                {
                    command.CommandText = @"SELECT booking_date as trn_date,time(activity) as trn_time, b.city_name as Origin,c.city_name as destination,'' as cn_type,1 as Pcs,weight,cn_number,substr(cn_number,3,9) as shart_cn,0 as mail_no,pbag as Via_City  FROM lcs_billing.bank_booking a,lcs.city b,lcs.city c
                    where a.station_id=b.city_id and a.dest_city_id=c.city_id  
                    and booking_date=@bdate and pbag=@pbag";
                    command.Parameters.AddWithValue("@pbag", Pbag);
                }
                else if (ClientId.Trim() != "000000" || Pbag.Trim() == "")
                {
                    command.CommandText = @"SELECT booking_date as trn_date,time(activity) as trn_time, b.city_name as Origin,c.city_name as destination,'' as cn_type,1 as Pcs,weight,cn_number,substr(cn_number,3,9) as shart_cn,0 as mail_no,pbag as Via_City  FROM lcs_billing.bank_booking a,lcs.city b,lcs.city c
                    where a.station_id=b.city_id and a.dest_city_id=c.city_id  
                    and booking_date=@bdate and client_id=@client";
                    command.Parameters.AddWithValue("@client", ClientId);
                }
                else if (ClientId.Trim() != "000000" || Pbag.Trim() != "")
                {

                    command.CommandText = @"SELECT booking_date as trn_date,time(activity) as trn_time, b.city_name as Origin,c.city_name as destination,'' as cn_type,1 as Pcs,weight,cn_number,substr(cn_number,3,9) as shart_cn,0 as mail_no,pbag as Via_City  FROM lcs_billing.bank_booking a,lcs.city b,lcs.city c
                    where a.station_id=b.city_id and a.dest_city_id=c.city_id  
                    and booking_date=@bdate and client_id=@client and pbag=@pbag";
                    command.Parameters.AddWithValue("@client", ClientId);
                    command.Parameters.AddWithValue("@pbag", Pbag);
                }

                command.Parameters.AddWithValue("@bdate", BookingDate);
                MySqlDataReader dr = command.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);

                conn.Close();

                return dt;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public long ValidateCnRange(string FromCn, string ToCn)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();

                double From = 0;
                double To = 0;
                long Result = 0;

                double.TryParse(FromCn.Substring(2, 9).ToString(), out From);
                double.TryParse(ToCn.Substring(2, 9), out To);
                if ((To - From) > 0)
                {
                    command.CommandText = @"select count(*) from  lcs_billing.bank_booking where cn_number between @from and @to";
                    command.Parameters.AddWithValue("@from", FromCn);
                    command.Parameters.AddWithValue("@to", ToCn);

                    var counter = command.ExecuteScalar();

                    Result = Convert.ToInt32(counter);
                }


                conn.Close();

                return Result;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public bool UpdateBulkEdit(BankBulkEdit bb)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();




                if (bb.Status == "BD")
                {
                    command.CommandText = @"update lcs_billing.bank_booking set booking_date=@bookingdate where cn_number between @from and @to";
                    command.Parameters.AddWithValue("@bookingdate", bb.Booking_Date);

                }
                else if (bb.Status == "OD")
                {
                    command.CommandText = @"update lcs_billing.bank_booking set odate=@odate where cn_number between @from and @to";
                    command.Parameters.AddWithValue("@odate", bb.ODate);
                }
                else if (bb.Status == "CR")
                {
                    command.CommandText = @"update lcs_billing.bank_booking set cour_id=@cour where cn_number between @from and @to";
                    command.Parameters.AddWithValue("@cour", bb.Cour_Id);
                }
                else if (bb.Status == "DN")
                {
                    command.CommandText = @"update lcs_billing.bank_booking set dest_city_id=@dest where cn_number between @from and @to";
                    command.Parameters.AddWithValue("@dest", bb.Destination_Id);
                }
                else if (bb.Status == "WT")
                {
                    command.CommandText = @"update lcs_billing.bank_booking set weight=@weight where cn_number between @from and @to";
                    command.Parameters.AddWithValue("@weight", bb.Weight);
                }
                else if (bb.Status == "RF")
                {
                    command.CommandText = @"update lcs_billing.bank_booking set reference_no=@ref where cn_number between @from and @to";
                    command.Parameters.AddWithValue("@ref", bb.Reference_No);
                }
                else if (bb.Status == "NA")
                {
                    command.CommandText = @"update lcs_billing.bank_booking set customer_name=@name where cn_number between @from and @to";
                    command.Parameters.AddWithValue("@name", bb.Customer_Name);
                }
                else if (bb.Status == "AD")
                {
                    command.CommandText = @"update lcs_billing.bank_booking set address=@address where cn_number between @from and @to";
                    command.Parameters.AddWithValue("@address", bb.Address);
                }
                else if (bb.Status == "CL")
                {
                    command.CommandText = @"update lcs_billing.bank_booking set client_id=@client where cn_number between @from and @to";
                    command.Parameters.AddWithValue("@client", bb.Client_Id);
                }



                command.Parameters.AddWithValue("@from", bb.Cn_From);
                command.Parameters.AddWithValue("@to", bb.Cn_To);




                command.ExecuteNonQuery();


                conn.Close();

                return true;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        //SELECT booking_date as trn_date,time(activity) as trn_time, b.city_name as Origin,dest_city_id,'' as cn_type,1 as Pcs,weight,cn_number,substr(cn_number,1,9),0 as mail_no,c.city_name as Destination FROM bank_booking a,lcs.city b,lcs.city c
        //where a.station_id=b.city_id and a.dest_city_id=c.city_id
        //and booking_date=curdate()




        public List<BankReport> BulkPodReport(string clnt_id, string station_id, string start_dt, string end_dt)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = @"SELECT * FROM lcs_billing.bank_booking
                where client_id = '" + clnt_id + "' and station_id = '" + station_id + "' and booking_date between '" + start_dt + "' and '" + end_dt + "';";

                //                command.CommandText = @"SELECT * FROM lcs_billing.bank_booking
                //                where client_id = '" + clnt_id + "' and dest_city_id = '" + station_id + "' and booking_date between '" + start_dt + "' and '" + end_dt + "';";

                MySqlDataReader dr = command.ExecuteReader();

                List<BankReport> lst = new List<BankReport>();
                while (dr.Read())
                {
                    BankReport bk = new BankReport();
                    //booking_id, customer_name, reference_no, address, contact_no, product_name, activity, user_id, station_id, fileid, odate, cn_number, booking_date, client_id, cour_id, weight, pcs, shipment_type_id, pbag, dest_city_id, bank_date, br_code, br_name, br_address, reason, status, reasondate, insurance, costcenter
                    bk.cn_number = dr["cn_number"].ToString();
                    bk.booking_id = dr["booking_id"].ToString();
                    bk.client_id = dr["client_id"].ToString();
                    bk.booking_date = Convert.ToDateTime(dr["booking_date"].ToString()).ToString("dd-MM-yyyy");
                    bk.customer_name = dr["customer_name"].ToString();
                    bk.reference_no = dr["reference_no"].ToString();
                    bk.product_name = dr["product_name"].ToString();
                    bk.status = dr["status"].ToString();
                    bk.station_id = dr["station_id"].ToString();
                    bk.cn_number = dr["cn_number"].ToString();
                    bk.pcs = dr["pcs"].ToString();
                    bk.weight = dr["weight"].ToString();
                    bk.activity_date = Convert.ToDateTime(dr["activity"].ToString()).ToString("dd-MM-yyyy");

                    lst.Add(bk);

                }

                conn.Close();

                return lst;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }



        //Last update status
        public List<BankReport> GetLatestStatus(string cns)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.ConStrDotNet);
            MySqlCommand command = conn.CreateCommand();


            //string joined = string.Join(",", cn_lst);

            try
            {
                conn.Open();
                /*   command.CommandText = @"select g.* from ( " +
    " SELECT a.* " +
    " FROM (SELECT cn_number, status, remarks as action, reason, timestamp(activity_date,activity_time) as maxdate " +
    "       FROM arival a WHERE a.cn_number in (" + cns + ") " +
    "       ORDER BY timestamp(activity_date,activity_time) desc, cn_number)a " +
    " group by a.cn_number " +
    " union " +
    " SELECT b.* " +
    " FROM (SELECT a.cn_number, a.status_code,'' as action, ''as reason,  timestamp(a.book_date, a.book_time) as maxdate " +
    "       FROM book_dispatch a WHERE a.cn_number in (" + cns + ") " +
    "       ORDER BY timestamp(a.book_date, a.book_time) desc, a.cn_number)b " +
    " group by b.cn_number " +
    " )g group by g.cn_number " +
    " order by g.maxdate desc"; */

                /* command.CommandText = @"SELECT t.cn_number, t.status, t.action, t.reason,  t.activity_date, t.RECEIVER_NAME,t.cnic_no
 FROM(
 SELECT
                                                         a.CN_NUMBER AS cn_number,
                                                         a.STATUS AS 'status',
                                                         a.remarks AS ACTION,
                                                         a.WEIGHT,
                                                         a.PCS,
                                                         a.RECEIVER_NAME,
                                                         a.reason AS `reason`,
                                                         a.Cour_Name,
                                                         a.cnic_no,
                                                         CASE
                                                         WHEN a.STATUS = 'AR' THEN CONCAT(a.ARVL_DATE, ' ', a.ARVL_TIME)
                                                         WHEN a.STATUS IN('IT', 'AC', 'AT') THEN CONCAT(a.COUR_DATE, ' ', a.COUR_TIME)
                                                         WHEN a.STATUS IN('DV', 'DS', 'PN', 'RN', 'NR', 'NP', 'DW', 'DR') THEN CONCAT(a.DELIVERY_DATE, ' ', a.DELIVERY_TIME)
                                                         ELSE CONCAT(a.ACTIVITY_DATE, ' ', a.ACTIVITY_TIME)
                                                         END AS activity_date,
                                                         CONCAT(c.`COUR_CELL`, ',', c.`COUR_CELL1`) AS `CourCellNo`,
                                                         a.ARVL_DEST
                                                         FROM `lcs_db`.`arival` a
                                                         LEFT JOIN `lcs_db`.`courier` c ON c.COUR_ID = a.COURIER_ID AND c.`STATION_ID` = a.ARVL_DEST
                                                         WHERE `CN_NUMBER` in (" + cns + ")) t; "; */

                command.CommandText = @"WITH t (cn_number,`activity_date`,`status`,ACTION,RECEIVER_NAME,Reason,cnic_no) AS (

                                SELECT 
                                CN_NUMBER AS `cn_number`,
                                CASE 
                                WHEN STATUS = 'AR' THEN CONCAT(ARVL_DATE,' ',ARVL_TIME)
                                WHEN STATUS IN ('IT','AC','AT') THEN CONCAT(COUR_DATE,' ',COUR_TIME)
                                WHEN STATUS IN ('DV','DS','PN','RN','NR','NP','DW','DR') THEN CONCAT(DELIVERY_DATE,' ',DELIVERY_TIME)
                                ELSE CONCAT(ACTIVITY_DATE,' ',ACTIVITY_TIME)
                                END AS `activity_date`,
                                STATUS AS `Status`,
                                Remarks AS `ACTION`,
                                IF(STATUS IN ('DV','DS'),RECEIVER_NAME,'') AS `RECEIVER_NAME`,
                                IF(STATUS IN('PN','RN','LD','NP','NR'),Reason,'') AS `Reason`,
                                cnic_no AS `CnicNo`
                                FROM `lcs_db`.`arival` 
                                WHERE CN_NUMBER IN (" + cns + @") AND STATUS <> 'DL'


                                UNION

                                SELECT
                                CN_NUMBER AS `cn_number`,
                                CONCAT(BOOK_DATE, ' ', BOOK_time) AS `activity_date`,
                                STATUS_CODE AS `Status`,
                                REMARKS AS `ACTION`,
                                NULL AS `RECEIVER_NAME`,
                                NULL AS `Reason`,
                                NULL AS `CnicNo`
                                FROM `lcs_db`.`book_dispatch` WHERE CN_NUMBER IN(" + cns + @") AND STATUS_CODE NOT IN('CB','CD')
                                
                                UNION

                                SELECT
                                CN_NUMBER AS `cn_number`,
                                CONCAT(dispatch_date, ' ', dispatch_time) AS `activity_date`,
                                'DP' AS `Status`,
                                `remarks` AS `ACTION`,
                                NULL AS `RECEIVER_NAME`, 
                                NULL AS `Reason`,
                                NULL AS `cnic_no`
                                FROM `lcs_operation`.`dispatch_operations` WHERE CN_NUMBER IN(" + cns + @")
                                )
                                
                                SELECT
                                t.cn_number,
                                t.Status AS 'status',
                                t.ACTION,
                                t.RECEIVER_NAME,
                                t.Reason AS reason,
                                t.cnic_no,
                                IF(WEEKDAY(t.activity_date) IS NOT NULL, STR_TO_DATE(t.activity_date, '%Y-%m-%d %H:%i:%s'), NULL) AS activity_date
                                FROM t";

                //  command.Parameters.AddWithValue("@cn", cns);
                MySqlDataReader dr = command.ExecuteReader();

                List<BankReport> lst = new List<BankReport>();
              
                while (dr.Read())
                {
                   
                    BankReport bk = new BankReport();
                    //cn_number, arvl_date, arvl_origin, arvl_dest, cour_date, delivery_date, delivery_time, receiver_name, relation, cnic_no, remarks, BH_remarks

                    bk.cn_number = dr["cn_number"].ToString();
                    bk.status = dr["status"].ToString();
                    bk.action = dr["action"].ToString();
                    bk.reason = dr["reason"].ToString();
                    bk.receiver_name = dr["RECEIVER_NAME"].ToString();

                    // OLd one Commented by Hammad Shah
                    //bk.activity_date = dr["activity_date"].ToString();

                    if (dr["activity_date"] != DBNull.Value)
                    {
                        DateTime bk_dt = Convert.ToDateTime(dr["activity_date"]);
                        bk.activity_date = bk_dt.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    else
                    {
                        bk.activity_date = null; // or string.Empty, depending on your model
                    }

                    bk.cnic_no = dr["cnic_no"].ToString();

                    lst.Add(bk);
                }

                CultureInfo culture = new CultureInfo("en-US");
                List<BankReport> correctlist = new List<BankReport>();

                foreach (var item in lst.OrderBy(b => b.cn_number).OrderByDescending(b => Convert.ToDateTime(b.activity_date, culture)).GroupBy(b => b.cn_number))
                {
                    var x = item.FirstOrDefault();

                    //var reason = item.Where(y => y.status == "NR").FirstOrDefault();

                    //if (reason == null)
                    //{
                    //    reason = item.Where(a => a.status == "PN").FirstOrDefault();
                    //}

                    //if (reason == null)
                    //{
                    //    correctlist.Add(new BankReport
                    //    {
                    //        cn_number = item.Key,
                    //        status = x.status,
                    //        action = x.action,
                    //        reason = "",
                    //        receiver_name = x.receiver_name,
                    //        activity_date = x.activity_date,
                    //        cnic_no = x.cnic_no
                    //    });
                    //}
                    //else
                    //{

                    correctlist.Add(new BankReport
                    {
                        cn_number = item.Key,
                        status = x.status,
                        action = x.action,
                        reason = x.reason,
                        receiver_name = x.receiver_name,
                        activity_date = x.activity_date,
                        cnic_no = x.cnic_no
                    });


                }

                conn.Close();
                return correctlist;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        //not using-
        public List<BankReport> GetBulkPodOnline(string cns)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.ConStrDotNet);
            MySqlCommand command = conn.CreateCommand();


            //string joined = string.Join(",", cn_lst);

            try
            {
                conn.Open();
                command.CommandText = "SELECT r.*,o.city_name as origin, d.city_name as destination " +
                "FROM (SELECT cn_number, arvl_date,arvl_origin, arvl_dest,cour_date,pcs,weight,status,delivery_date, delivery_time,receiver_name,reason, reason as relation, cnic_no,remarks,BH_remarks " +
                               "FROM arival a " +
                               "WHERE a.cn_number in (" + cns + ") " +
                               "ORDER BY timestamp(activity_date,activity_time) desc, cn_number)r " +
                "LEFT JOIN city o on r.arvl_origin = o.city_id " +
                "LEFT JOIN city d on r.arvl_dest = d.city_id " +
                "group by r.cn_number";

                command.Parameters.AddWithValue("@cn", cns);
                MySqlDataReader dr = command.ExecuteReader();

                List<BankReport> lst = new List<BankReport>();
                while (dr.Read())
                {
                    BankReport bk = new BankReport();
                    //cn_number, arvl_date, arvl_origin, arvl_dest, cour_date, delivery_date, delivery_time, receiver_name, relation, cnic_no, remarks, BH_remarks

                    bk.cn_number = dr["cn_number"].ToString();
                    if (DBNull.Value != dr["arvl_date"])
                    {
                        bk.arvl_date = Convert.ToDateTime(dr["arvl_date"].ToString()).ToString("dd-MM-yyyy");
                    }
                    bk.arvl_origin = dr["arvl_origin"].ToString();
                    bk.origin = dr["origin"].ToString();
                    bk.arvl_dest = dr["arvl_dest"].ToString();
                    bk.destination = dr["destination"].ToString();
                    if (DBNull.Value != dr["cour_date"])
                    {
                        bk.cour_date = Convert.ToDateTime(dr["cour_date"].ToString()).ToString("dd-MM-yyyy");
                    }

                    bk.pcs = dr["pcs"].ToString();
                    bk.weight = dr["weight"].ToString();
                    bk.status = dr["status"].ToString();
                    if (DBNull.Value != dr["delivery_date"])
                    {
                        bk.delivery_date = Convert.ToDateTime(dr["delivery_date"].ToString()).ToString("dd-MM-yyyy");
                        bk.delivery_time = Convert.ToDateTime(dr["delivery_time"].ToString()).ToString("HH:mm:ss");
                    }
                    bk.receiver_name = dr["receiver_name"].ToString();
                    bk.reason = dr["reason"].ToString();
                    bk.relation = dr["relation"].ToString();
                    bk.cnic_no = dr["cnic_no"].ToString();
                    bk.remarks = dr["remarks"].ToString();
                    bk.bh_remarks = dr["bh_remarks"].ToString();

                    lst.Add(bk);
                }
                conn.Close();
                return lst;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public List<BankReport> ReturnReasonReport(string clnt_id, string cour_id, string return_dt)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                //command.CommandText = @"SELECT * FROM lcs_billing.bank_booking 
                //Where cour_id = '" + cour_id + "' and client_id = '" + clnt_id + "' and reasondate = '" + return_dt + "' and reason is not null;";
                command.CommandText = @"SELECT * FROM lcs_billing.bank_booking 
                Where client_id = '" + clnt_id + "' and reasondate = '" + return_dt + "' and reason is not null;";

                MySqlDataReader dr = command.ExecuteReader();

                List<BankReport> lst = new List<BankReport>();
                while (dr.Read())
                {
                    BankReport bk = new BankReport();

                    bk.cn_number = dr["cn_number"].ToString();
                    bk.customer_name = dr["customer_name"].ToString();
                    bk.reason = dr["reason"].ToString();
                    bk.status = dr["status"].ToString();
                    DateTime bk_dt = Convert.ToDateTime(dr["booking_date"].ToString());
                    bk.booking_date = bk_dt.ToString("yyyy-MM-dd");
                    DateTime rt_dt = Convert.ToDateTime(dr["reasondate"].ToString());
                    bk.reasondate = rt_dt.ToString("yyyy-MM-dd");

                    lst.Add(bk);
                }
                conn.Close();
                return lst;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<Track> OnlineTracking(string Cn)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.ConStrDotNet);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = @"SELECT DISTINCT CONCAT(DATE_FORMAT(t.ARVL_DATE, '%d-%m-%Y'),' ',t.ARVL_TIME) AS arivaldt, 
                CONCAT(CAST(lcs_db.GetStatusFullname(t.STATUS) AS CHAR CHARACTER SET utf8),' ', 
                CAST(IFNULL(CITY_NAME,'')AS CHAR CHARACTER SET utf8), ' ', 
                CAST(IF(t.STATUS='DV', CONCAT(RECEIVER_NAME,' ~ ',relation),'') AS CHAR CHARACTER SET utf8) ,
                CAST(IF(t.STATUS='PN', CONCAT(' ~ ',REASON),'') AS CHAR CHARACTER SET UTF8), ' ', 
                IFNULL(CONCAT(' from ', (SELECT CASE WHEN orgn <> station_id THEN `city_name` END FROM city WHERE city_id = orgn)),'')
                , IFNULL(CONCAT(' to ', (SELECT CASE WHEN dest <> station_id THEN `city_name` END FROM city WHERE city_id = dest)),'')) AS statusdesc, cour_id, Cour_Name, 
                IFNULL(van_no, CONCAT(cour_id,' ',Cour_Name)) AS VanOrCourier,mbag,pbag, 
                CONCAT(IFNULL(mbag,''),IFNULL(pbag,'')) AS bagNo, Remarks, bh_remarks,  RECEIVER_NAME, REASON, pcs, WEIGHT, relation, f.CITY_NAME
                FROM (
                SELECT CN_NUMBER, NULL AS `van_no`, NULL AS mbag, NULL AS pbag,
                IF(STATUS='AR',ARVL_DATE,IF(STATUS='AC',COUR_DATE,IF(STATUS IN ('DV','PN','RN'),DELIVERY_DATE,ACTIVITY_DATE))) AS Arvl_date,
                IF(STATUS='AR',ARVL_TIME,IF(STATUS='AC',COUR_TIME,IF((STATUS='DV')||(STATUS='DS'),DELIVERY_TIME,ACTIVITY_TIME))) AS Arvl_Time,
                STATUS,Remarks AS REMARKS,Bh_Remarks,courier_id AS COUR_ID, RECEIVER_NAME,NULL AS SR,IF(STATUS<>'DV',reason,'') AS Reason,cour_Name,pcs,weight
                ,cnic_no,IF(STATUS='DV',reason,'')AS Relation,arvl_dest AS station_id , NULL AS orgn, NULL AS dest
                FROM arival,city WHERE SUBSTR(cn_number,1,2)=barcode AND CN_NUMBER IN (@cn)
                UNION
                SELECT CN_NUMBER, `van_no`, CASE WHEN SUBSTRING(TRIM(`pbag`), 3, 1) = 'm' THEN TRIM(pbag)END AS mbag, CASE WHEN SUBSTRING(TRIM(`pbag`), 3, 1) = 'p' THEN TRIM(pbag) END AS pbag, BOOK_DATE, BOOK_time, STATUS_CODE, REMARKS, IF(byhand = 'Y', 'BH', '') AS Bh_Remarks,
                IF(heavy = 'Y' AND STATUS_CODE = 'DP', VAN_NO, COUR_ID), NULL, Mail_no AS SR, NULL AS Reason, Cour_Name, NUMBER_PIECES, weight, NULL, NULL, 
                CASE WHEN STATUS_CODE = 'DP' THEN `DEST_CITY_ID` ELSE station_id END station_id, `ORIGON_CITY_ID` AS orgn, `DEST_CITY_ID` AS dest
                FROM BOOK_DISPATCH, city
                WHERE CN_NUMBER IN (@cn) AND book_dispatch.origon_city_id = city.city_id
                UNION
                SELECT cn_number, van_no, mbag, pbag, arrival_date AS Arvl_date, arrival_time AS Arvl_Time, STATUS, remarks, byhand AS Bh_Remarks, NULL AS COUR_ID, NULL AS RECEIVER_NAME, NULL AS SR,
                NULL AS Reason, NULL AS cour_Name, pcs, weight, NULL cnic_no, NULL AS Relation, station_id, `ORIGIN_CITY_ID` AS orgn, NULL AS dest
                FROM lcs_operation.arrival_operations WHERE `cn_number` IN (@cn)
                UNION
                SELECT cn_number, van_no, mbag, pbag, `dispatch_date` AS Arvl_date, dispatch_time AS Arvl_Time, STATUS, remarks, byhand AS Bh_Remarks, NULL AS COUR_ID, NULL AS RECEIVER_NAME, NULL AS SR,
                NULL AS Reason, NULL AS cour_Name, pcs, weight, NULL cnic_no, NULL AS Relation, station_id, NULL AS orgn, destination_city_id AS dest
                FROM lcs_operation.`dispatch_operations` WHERE `cn_number` IN (@cn)
                ) AS T
                LEFT JOIN city f ON(t.station_id = f.city_id)
                ORDER BY TIMESTAMP(CONCAT(t.ARVL_DATE,' ',t.ARVL_TIME)) DESC;";

                command.Parameters.AddWithValue("@cn", Cn);

                MySqlDataReader dr = command.ExecuteReader();

                List<Track> lst = new List<Track>();
                int Sr = 1;
                while (dr.Read())
                {
                    Track bk = new Track();
                    //arivaldt, statusdesc, cour_id, Cour_Name, VanOrCourier, mbag, pbag, bagNo, Remarks, bh_remarks, RECEIVER_NAME, REASON, pcs, WEIGHT, relation, CITY_NAME
                    //  bk.Cn_Number  = dr["cn_number"].ToString();
                    bk.DateTime = dr["arivaldt"].ToString();
                    bk.Status = dr["statusdesc"].ToString();
                    bk.Remakrs = dr["Remarks"] == DBNull.Value ? "" : dr["Remarks"].ToString();
                    bk.VanCourier = dr["VanOrCourier"].ToString();
                    bk.Pcs = Convert.ToInt32(dr["pcs"] == DBNull.Value || dr["pcs"] == "" ? 1 : dr["pcs"]);
                    bk.Weight = Convert.ToDouble(dr["WEIGHT"] == DBNull.Value ? 0 : dr["WEIGHT"]);
                    bk.Bag = dr["bagNo"] == DBNull.Value ? "" : dr["bagNo"].ToString();
                    bk.Sr = Sr;
                    lst.Add(bk);
                    Sr++;
                }
                conn.Close();
                return lst;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public BankBooking getBookingByCn(string Cn)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = @"select distinct a.*,b.city_name,c.shipment_type,d.username,e.clnt_name,e.address as clnt_address,f.city_name as Origin 
                from  lcs_billing.bank_booking a 
                left join lcs.city b on (a.dest_city_id=b.city_id) 
                left join  lcs_billing.shipment_codes c on (shipment_type_id=c.shipment_code_id) 
                left join leopardsadmin.users_mrm d on (a.user_id=d.user_id),lcs_billing.client e,lcs.city f  
                where a.client_id=e.clnt_id and a.station_id=e.city_id and a.station_id=f.city_id and cn_number=@cn;";
                command.Parameters.AddWithValue("@Cn", Cn);

                MySqlDataReader dr = command.ExecuteReader();


                BankBooking bb = new BankBooking();


                while (dr.Read())
                {




                    bb.Address = dr["Address"] == DBNull.Value ? "" : dr["Address"].ToString();
                    bb.Contact_No = dr["Contact_No"] == DBNull.Value ? "" : dr["Contact_No"].ToString();
                    bb.Customer_Name = dr["Customer_Name"] == DBNull.Value ? "" : dr["Customer_Name"].ToString();
                    bb.Product_Name = dr["Product_Name"] == DBNull.Value ? "" : dr["Product_Name"].ToString();
                    bb.Reference_No = dr["Reference_No"] == DBNull.Value ? "" : dr["Reference_No"].ToString();
                    bb.Station_Id = dr["Station_Id"].ToString();
                    bb.FileId = Convert.ToInt32(dr["FileId"]);
                    bb.Client_Name = dr["clnt_name"].ToString();
                    bb.Client_Address = dr["clnt_address"].ToString();
                    bb.Origin = dr["Origin"].ToString();

                    if (dr["cn_number"] != DBNull.Value)
                    {

                        bb.BookingType = dr["Booking_Type"].ToString();
                        bb.Booking_Date = string.Format("{0:yyyy-MM-dd}", dr["Booking_Date"]);
                        bb.Client_Id = dr["Client_Id"].ToString();
                        bb.Cn_Number = dr["Cn_Number"].ToString();
                        bb.Cour_Id = dr["Cour_Id"].ToString();
                        bb.Ref_No = dr["Reference_No"].ToString();
                        bb.Shipment_Type_Id = dr["Shipment_Type_Id"].ToString();
                        bb.Weight = Convert.ToInt32(dr["Weight"]);
                        bb.Pbag = dr["Pbag"].ToString();
                        bb.Shipment = dr["shipment_type"].ToString();
                        bb.Destination = dr["city_name"].ToString();
                        bb.Destination_Id = dr["dest_city_id"].ToString();
                        bb.UserName = dr["username"].ToString();
                        bb.User_Id = dr["User_Id"].ToString();
                        bb.IsUsed = true;
                        bb.Br_Code = dr["Br_Code"] == DBNull.Value ? "" : dr["Br_Code"].ToString();
                        bb.Br_Name = dr["Br_Name"] == DBNull.Value ? "" : dr["Br_Name"].ToString();
                        bb.Br_Address = dr["Br_Address"] == DBNull.Value ? "" : dr["Br_Address"].ToString();
                        bb.Insurance = Convert.ToDecimal(dr["Insurance"]);
                        bb.Pcs = Convert.ToInt32(dr["pcs"] == DBNull.Value || dr["pcs"] == "0" ? 1 : dr["pcs"]);


                        //bb.PouchList = getPouchListByCn(dr["Cn_Number"].ToString(), string.Format("{0:yyyy-MM-dd}", dr["Booking_Date"]));

                    }




                }

                conn.Close();

                return bb;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        //For print - booking Slip
        public List<BankBooking> getBookingByClientIdOrCNRange(string FilterBy, string BookingDate, string ClientId, string CNFrom, string CNTo)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();

                command.CommandTimeout = int.MaxValue;

                if (FilterBy == "1")
                {
                    //                    command.CommandText = @"select distinct a.*,b.city_name,o.city_name as origin, c.shipment_type,d.user_name 
                    //from  lcs_billing.bank_booking a
                    //left join lcs_billing.bank_city b on (a.dest_city_id=b.city_id) 
                    //left join lcs_billing.bank_city o on (a.station_id=o.city_id) 
                    //left join  lcs_billing.shipment_codes c on (shipment_type_id=c.shipment_code_id) 
                    //left join leopardsadmin.users d on (a.user_id=d.user_id and d.user_type=7) 
                    //where  (cn_number between @cn_from and @cn_to) order by activity";

                    command.CommandText = @"select distinct a.*,b.city_name,o.city_name as origin, c.shipment_type,d.username,a.`br_code`, a.`br_name`, a.`br_address`, a.`contact_no` AS Contact_No
from  lcs_billing.bank_booking a
left join lcs.city b on (a.dest_city_id=b.city_id) 
left join lcs.city o on (a.station_id=o.city_id) 
left join  lcs_billing.shipment_codes c on (shipment_type_id=c.shipment_code_id) 
left join leopardsadmin.users_mrm d on (a.user_id=d.user_id and d.user_type=7) 
where  (cn_number between @cn_from and @cn_to) order by activity desc";


                    command.Parameters.AddWithValue("@cn_from", CNFrom);
                    command.Parameters.AddWithValue("@cn_to", CNTo);

                }
                else
                {
                    //                    command.CommandText = @"select distinct a.*,b.city_name,o.city_name as origin, c.shipment_type,d.user_name 
                    //from  lcs_billing.bank_booking a
                    //left join lcs_billing.bank_city b on (a.dest_city_id=b.city_id) 
                    //left join lcs_billing.bank_city o on (a.station_id=o.city_id) 
                    //left join  lcs_billing.shipment_codes c on (shipment_type_id=c.shipment_code_id) 
                    //left join leopardsadmin.users d on (a.user_id=d.user_id and d.user_type=7) 
                    //where  booking_date=@date and client_id=@client order by activity";
                    

                    command.CommandText = @"select distinct a.*,b.city_name,o.city_name as origin, c.shipment_type,d.username,a.`br_code`, a.`br_name`, a.`br_address`, a.`contact_no` AS Contact_No
from  lcs_billing.bank_booking a
left join lcs.city b on (a.dest_city_id=b.city_id) 
left join lcs.city o on (a.station_id=o.city_id) 
left join  lcs_billing.shipment_codes c on (shipment_type_id=c.shipment_code_id) 
left join leopardsadmin.users_mrm d on (a.user_id=d.user_id and d.user_type=7) 
where  booking_date=@date and client_id=LPAD(@client,6,'0') order by activity desc";

                    command.Parameters.AddWithValue("@date", BookingDate);
                    command.Parameters.AddWithValue("@client", ClientId);
                }


                MySqlDataReader dr = command.ExecuteReader();


                List<BankBooking> listbb = new List<BankBooking>();


                while (dr.Read())
                {

                    BankBooking bb = new BankBooking();

                    bb.Booking_Id = dr["Booking_Id"].ToString();
                    bb.Address = dr["Address"] == DBNull.Value ? "" : dr["Address"].ToString();
                    bb.Contact_No = dr["Contact_No"] == DBNull.Value ? "" : dr["Contact_No"].ToString();
                    //bb.Contact_No = "03152505658";
                    bb.Customer_Name = dr["Customer_Name"] == DBNull.Value ? "" : dr["Customer_Name"].ToString();
                    bb.Product_Name = dr["Product_Name"] == DBNull.Value ? "" : dr["Product_Name"].ToString();
                    bb.Reference_No = dr["Reference_No"] == DBNull.Value ? "" : dr["Reference_No"].ToString();
                    bb.Station_Id = dr["Station_Id"].ToString();
                    bb.FileId = Convert.ToInt32(dr["FileId"]);
                    bb.Remarks = dr["Remarks"].ToString();
                    bb.Br_Address = dr["Br_Address"].ToString();
                    bb.Br_Code=dr["Br_Code"] == DBNull.Value ? "" : dr["Br_Code"].ToString();
                    bb.Br_Name= dr["Br_Name"] == DBNull.Value ? "" : dr["Br_Name"].ToString();
                    
                    if (dr["cn_number"] != DBNull.Value)
                    {

                        bb.BookingType = dr["Booking_Type"].ToString();
                        bb.Booking_Date = string.Format("{0:yyyy-MM-dd}", dr["Booking_Date"]);
                        bb.Client_Id = dr["Client_Id"].ToString();
                        bb.Cn_Number = dr["Cn_Number"].ToString();
                        bb.Cour_Id = dr["Cour_Id"].ToString();
                        bb.Ref_No = dr["Reference_No"].ToString();
                        bb.Shipment_Type_Id = dr["Shipment_Type_Id"].ToString();
                        bb.Shipment_Type = dr["Shipment_Type"].ToString();
                        bb.Weight = Convert.ToInt32(dr["Weight"]);
                        //bb.Pbag = dr["Pbag"].ToString();
                        bb.Shipment = dr["shipment_type"].ToString();
                        bb.Destination = dr["city_name"].ToString();
                        bb.Origin = dr["origin"].ToString();
                        bb.Destination_Id = dr["dest_city_id"].ToString();
                        bb.UserName = dr["username"].ToString();
                        bb.User_Id = dr["User_Id"].ToString();
                        bb.IsUsed = true;
                        //bb.Br_Code = dr["Br_Code"] == DBNull.Value ? "" : dr["Br_Code"].ToString();
                        //bb.Br_Name = dr["Br_Name"] == DBNull.Value ? "" : dr["Br_Name"].ToString();
                        //bb.Br_Address = dr["Br_Address"] == DBNull.Value ? "" : dr["Br_Address"].ToString();
                        //bb.Insurance = Convert.ToDecimal(dr["Insurance"]);
                        bb.Pcs = Convert.ToInt32(dr["pcs"]);
                        //bb.CostCenter = dr["CostCenter"] == DBNull.Value ? "" : dr["CostCenter"].ToString();
                        bb.Shipper_Name = dr["Shipper_Name"] == DBNull.Value ? "" : dr["Shipper_Name"].ToString();
                        bb.Shipper_Address = dr["Shipper_Address"] == DBNull.Value ? "" : dr["Shipper_Address"].ToString();
                        bb.Shipper_Phone = dr["Shipper_Phone"] == DBNull.Value ? "" : dr["Shipper_Phone"].ToString();
                        //bb.Shipper_Vendor_Id = dr["Shipper_Vendor_no"] == DBNull.Value ? "" : dr["Shipper_Vendor_no"].ToString();
                        //bb.Shipper_Vendor_Name = dr["Shipper_Vendor_Name"] == DBNull.Value ? "" : dr["Shipper_Vendor_Name"].ToString();
                        //bb.Shipper_Vendor_Phone = dr["Shipper_Vendor_Phone"] == DBNull.Value ? "" : dr["Shipper_Vendor_Phone"].ToString();
                        //bb.Shipper_Vendor_Address = dr["Shipper_Vendor_Address"] == DBNull.Value ? "" : dr["Shipper_Vendor_Address"].ToString();
                        bb.Shipper_Origin = dr["Shipper_Origin"] == DBNull.Value ? "" : dr["Shipper_Origin"].ToString();
                        //bb.Br_Code = dr["Br_Code"] == DBNull.Value ? "" : dr["Br_Code"].ToString();
                        //bb.Br_Name = dr["Br_Name"] == DBNull.Value ? "" : dr["Br_Name"].ToString();
                        //bb.Br_Address = dr["Br_Address"] == DBNull.Value ? "" : dr["Br_Address"].ToString();
                        //bb.PouchList = getPouchListByCn(dr["Cn_Number"].ToString(), string.Format("{0:yyyy-MM-dd}", dr["Booking_Date"]));

                    }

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


        public List<EShipBooking> getEShipBookingByClientIdOrCNRange(string FilterBy, string BookingDate, string ClientId, string CNFrom, string CNTo)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();

                command.CommandTimeout = int.MaxValue;

                if (FilterBy == "1")
                {
                    //                    command.CommandText = @"select distinct a.*,b.city_name,o.city_name as origin, c.shipment_type,d.user_name 
                    //from  lcs_billing.bank_booking a
                    //left join lcs_billing.bank_city b on (a.dest_city_id=b.city_id) 
                    //left join lcs_billing.bank_city o on (a.station_id=o.city_id) 
                    //left join  lcs_billing.shipment_codes c on (shipment_type_id=c.shipment_code_id) 
                    //left join leopardsadmin.users d on (a.user_id=d.user_id and d.user_type=7) 
                    //where  (cn_number between @cn_from and @cn_to) order by activity";

                    command.CommandText = @"SELECT DISTINCT a.*,b.City_name,o.City_name AS origin,p.`province_name`,p.`sales_tax_code`,p.`sales_tax_percentage`,p.`sales_tax_reg`,p.`sales_tax_reg_no`
, c.shipment_type,d.username,a.`br_code`, a.`br_name`, a.`br_address`, a.`contact_no` AS Contact_No,TIME(a.`activity`) AS booking_time
FROM  lcs_billing.bank_booking a
LEFT JOIN leopards.city b ON (a.dest_city_id=b.City_id) 
LEFT JOIN leopards.city o ON (a.station_id=o.City_id) 
LEFT JOIN  lcs_billing.shipment_codes c ON (shipment_type_id=c.shipment_code_id) 
LEFT JOIN leopardsadmin.users_mrm d ON (a.user_id=d.user_id AND d.user_type=7) 
LEFT JOIN leopards.province_ntn p ON (o.`province_id` = p.`province_id` AND p.`is_delete` = 0)
where  (cn_number between @cn_from and @cn_to) order by activity desc";


                    command.Parameters.AddWithValue("@cn_from", CNFrom);
                    command.Parameters.AddWithValue("@cn_to", CNTo);

                }
                else
                {
                    //                    command.CommandText = @"select distinct a.*,b.city_name,o.city_name as origin, c.shipment_type,d.user_name 
                    //from  lcs_billing.bank_booking a
                    //left join lcs_billing.bank_city b on (a.dest_city_id=b.city_id) 
                    //left join lcs_billing.bank_city o on (a.station_id=o.city_id) 
                    //left join  lcs_billing.shipment_codes c on (shipment_type_id=c.shipment_code_id) 
                    //left join leopardsadmin.users d on (a.user_id=d.user_id and d.user_type=7) 
                    //where  booking_date=@date and client_id=@client order by activity";


                    command.CommandText = @"SELECT DISTINCT a.*,b.City_name,o.City_name AS origin,p.`province_name`,p.`sales_tax_code`,p.`sales_tax_percentage`,p.`sales_tax_reg`,p.`sales_tax_reg_no`
, c.shipment_type,d.username,a.`br_code`, a.`br_name`, a.`br_address`, a.`contact_no` AS Contact_No,TIME(a.`activity`) AS booking_time
FROM  lcs_billing.bank_booking a
LEFT JOIN leopards.city b ON (a.dest_city_id=b.City_id) 
LEFT JOIN leopards.city o ON (a.station_id=o.City_id)
LEFT JOIN  lcs_billing.shipment_codes c ON (shipment_type_id=c.shipment_code_id) 
LEFT JOIN leopardsadmin.users_mrm d ON (a.user_id=d.user_id AND d.user_type=7) 
LEFT JOIN leopards.province_ntn p ON (o.`province_id` = p.`province_id` AND p.`is_delete` = 0)
where  booking_date=@date and client_id=LPAD(@client,6,'0') order by activity desc";

                    command.Parameters.AddWithValue("@date", BookingDate);
                    command.Parameters.AddWithValue("@client", ClientId);
                }


                MySqlDataReader dr = command.ExecuteReader();


                List<EShipBooking> listbb = new List<EShipBooking>();


                while (dr.Read())
                {

                    EShipBooking bb = new EShipBooking();

                    bb.Booking_Id = dr["Booking_Id"].ToString();
                    bb.Address = dr["Address"] == DBNull.Value ? "" : dr["Address"].ToString();
                    bb.Contact_No = dr["Contact_No"] == DBNull.Value ? "" : dr["Contact_No"].ToString();
                    //bb.Contact_No = "03152505658";
                    bb.Customer_Name = dr["Customer_Name"] == DBNull.Value ? "" : dr["Customer_Name"].ToString();
                    bb.Product_Name = dr["Product_Name"] == DBNull.Value ? "" : dr["Product_Name"].ToString();
                    bb.Reference_No = dr["Reference_No"] == DBNull.Value ? "" : dr["Reference_No"].ToString();
                    bb.Station_Id = dr["Station_Id"].ToString();
                    bb.FileId = Convert.ToInt32(dr["FileId"]);
                    bb.Remarks = dr["Remarks"].ToString();
                    bb.Br_Address = dr["Br_Address"].ToString();
                    bb.Br_Code = dr["Br_Code"] == DBNull.Value ? "" : dr["Br_Code"].ToString();
                    bb.Br_Name = dr["Br_Name"] == DBNull.Value ? "" : dr["Br_Name"].ToString();

                    if (dr["cn_number"] != DBNull.Value)
                    {

                        bb.BookingType = dr["Booking_Type"].ToString();
                        bb.Booking_Date = string.Format("{0:yyyy-MM-dd}", dr["Booking_Date"]);
                        bb.Client_Id = dr["Client_Id"].ToString();
                        bb.Cn_Number = dr["Cn_Number"].ToString();
                        bb.Cour_Id = dr["Cour_Id"].ToString();
                        bb.Ref_No = dr["Reference_No"].ToString();
                        bb.Shipment_Type_Id = dr["Shipment_Type_Id"].ToString();
                        bb.Shipment_Type = dr["Shipment_Type"].ToString();
                        bb.Weight = Convert.ToInt32(dr["Weight"]);
                        //bb.Pbag = dr["Pbag"].ToString();
                        bb.Shipment = dr["shipment_type"].ToString();
                        bb.Destination = dr["city_name"].ToString();
                        bb.Origin = dr["origin"].ToString();
                        bb.Destination_Id = dr["dest_city_id"].ToString();
                        bb.UserName = dr["username"].ToString();
                        bb.User_Id = dr["User_Id"].ToString();
                        bb.IsUsed = true;
                        //bb.Br_Code = dr["Br_Code"] == DBNull.Value ? "" : dr["Br_Code"].ToString();
                        //bb.Br_Name = dr["Br_Name"] == DBNull.Value ? "" : dr["Br_Name"].ToString();
                        //bb.Br_Address = dr["Br_Address"] == DBNull.Value ? "" : dr["Br_Address"].ToString();
                        //bb.Insurance = Convert.ToDecimal(dr["Insurance"]);
                        bb.Pcs = Convert.ToInt32(dr["pcs"]);
                        //bb.CostCenter = dr["CostCenter"] == DBNull.Value ? "" : dr["CostCenter"].ToString();
                        bb.Shipper_Name = dr["Shipper_Name"] == DBNull.Value ? "" : dr["Shipper_Name"].ToString();
                        bb.Shipper_Address = dr["Shipper_Address"] == DBNull.Value ? "" : dr["Shipper_Address"].ToString();
                        bb.Shipper_Phone = dr["Shipper_Phone"] == DBNull.Value ? "" : dr["Shipper_Phone"].ToString();
                        //bb.Shipper_Vendor_Id = dr["Shipper_Vendor_no"] == DBNull.Value ? "" : dr["Shipper_Vendor_no"].ToString();
                        //bb.Shipper_Vendor_Name = dr["Shipper_Vendor_Name"] == DBNull.Value ? "" : dr["Shipper_Vendor_Name"].ToString();
                        //bb.Shipper_Vendor_Phone = dr["Shipper_Vendor_Phone"] == DBNull.Value ? "" : dr["Shipper_Vendor_Phone"].ToString();
                        //bb.Shipper_Vendor_Address = dr["Shipper_Vendor_Address"] == DBNull.Value ? "" : dr["Shipper_Vendor_Address"].ToString();
                        bb.Shipper_Origin = dr["Shipper_Origin"] == DBNull.Value ? "" : dr["Shipper_Origin"].ToString();
                        //bb.Br_Code = dr["Br_Code"] == DBNull.Value ? "" : dr["Br_Code"].ToString();
                        //bb.Br_Name = dr["Br_Name"] == DBNull.Value ? "" : dr["Br_Name"].ToString();
                        //bb.Br_Address = dr["Br_Address"] == DBNull.Value ? "" : dr["Br_Address"].ToString();
                        //bb.PouchList = getPouchListByCn(dr["Cn_Number"].ToString(), string.Format("{0:yyyy-MM-dd}", dr["Booking_Date"]));
                        bb.sales_tax_code = dr["sales_tax_code"] == DBNull.Value ? "" : dr["sales_tax_code"].ToString();
                        bb.sales_tax_percentage = dr["sales_tax_percentage"] == DBNull.Value ? 0 : Convert.ToInt32(dr["sales_tax_percentage"].ToString());
                        bb.sales_tax_reg = dr["sales_tax_reg"] == DBNull.Value ? "" : dr["sales_tax_reg"].ToString();
                        bb.sales_tax_reg_no = dr["sales_tax_reg_no"] == DBNull.Value ? "" : dr["sales_tax_reg_no"].ToString();
                        bb.booking_time = dr["booking_time"] == DBNull.Value ? "" : dr["booking_time"].ToString();
                        bb.Insurance = dr["insurance"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["insurance"].ToString());
                        bb.Cour_Id = dr["cour_Id"] == DBNull.Value ? "" : dr["cour_Id"].ToString();
                    }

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


        /******Print Slip After Booking*****/
        //For print - booking Slip
        public List<BankBooking> getBookingByCNs(string CnLst, string Clnt_Id)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();

                command.CommandTimeout = int.MaxValue;

                command.CommandText = @"select distinct a.*,b.city_name,o.city_name as origin, c.shipment_type,d.username 
                from  lcs_billing.bank_booking a
                left join lcs.city b on (a.dest_city_id=b.city_id) 
                left join lcs.city o on (a.station_id=o.city_id) 
                left join  lcs_billing.shipment_codes c on (shipment_type_id=c.shipment_code_id) 
                left join leopardsadmin.users_mrm d on (a.user_id=d.user_id and d.user_type=7) 
                where  client_id='" + Clnt_Id.PadLeft(5,'0') + "' and cn_number in ("+CnLst+") order by activity desc";

                MySqlDataReader dr = command.ExecuteReader();

                List<BankBooking> listbb = new List<BankBooking>();

                while (dr.Read())
                {

                    BankBooking bb = new BankBooking();

                    bb.Booking_Id = dr["Booking_Id"].ToString();
                    bb.Address = dr["Address"] == DBNull.Value ? "" : dr["Address"].ToString();
                    bb.Contact_No = dr["Contact_No"] == DBNull.Value ? "" : dr["Contact_No"].ToString();
                    bb.Customer_Name = dr["Customer_Name"] == DBNull.Value ? "" : dr["Customer_Name"].ToString();
                    bb.Product_Name = dr["Product_Name"] == DBNull.Value ? "" : dr["Product_Name"].ToString();
                    bb.Reference_No = dr["Reference_No"] == DBNull.Value ? "" : dr["Reference_No"].ToString();
                    bb.Station_Id = dr["Station_Id"].ToString();
                    bb.FileId = Convert.ToInt32(dr["FileId"]);
                    bb.Remarks = dr["Remarks"].ToString();

                    if (dr["cn_number"] != DBNull.Value)
                    {

                        bb.BookingType = dr["Booking_Type"].ToString();
                        bb.Booking_Date = string.Format("{0:yyyy-MM-dd}", dr["Booking_Date"]);
                        bb.Client_Id = dr["Client_Id"].ToString();
                        bb.Cn_Number = dr["Cn_Number"].ToString();
                        bb.Cour_Id = dr["Cour_Id"].ToString();
                        bb.Ref_No = dr["Reference_No"].ToString();
                        bb.Shipment_Type_Id = dr["Shipment_Type_Id"].ToString();
                        bb.Shipment_Type = dr["Shipment_Type"].ToString();
                        bb.Weight = Convert.ToInt32(dr["Weight"]);
                        //bb.Pbag = dr["Pbag"].ToString();
                        bb.Shipment = dr["shipment_type"].ToString();
                        bb.Destination = dr["city_name"].ToString();
                        bb.Origin = dr["origin"].ToString();
                        bb.Destination_Id = dr["dest_city_id"].ToString();
                        bb.UserName = dr["username"].ToString();
                        bb.User_Id = dr["User_Id"].ToString();
                        bb.IsUsed = true;
                        //bb.Br_Code = dr["Br_Code"] == DBNull.Value ? "" : dr["Br_Code"].ToString();
                        //bb.Br_Name = dr["Br_Name"] == DBNull.Value ? "" : dr["Br_Name"].ToString();
                        //bb.Br_Address = dr["Br_Address"] == DBNull.Value ? "" : dr["Br_Address"].ToString();
                        //bb.Insurance = Convert.ToDecimal(dr["Insurance"]);
                        bb.Pcs = Convert.ToInt32(dr["pcs"]);
                        //bb.CostCenter = dr["CostCenter"] == DBNull.Value ? "" : dr["CostCenter"].ToString();
                        bb.Shipper_Name = dr["Shipper_Name"] == DBNull.Value ? "" : dr["Shipper_Name"].ToString();
                        bb.Shipper_Address = dr["Shipper_Address"] == DBNull.Value ? "" : dr["Shipper_Address"].ToString();
                        bb.Shipper_Phone = dr["Shipper_Phone"] == DBNull.Value ? "" : dr["Shipper_Phone"].ToString();
                        //bb.Shipper_Vendor_Id = dr["Shipper_Vendor_no"] == DBNull.Value ? "" : dr["Shipper_Vendor_no"].ToString();
                        //bb.Shipper_Vendor_Name = dr["Shipper_Vendor_Name"] == DBNull.Value ? "" : dr["Shipper_Vendor_Name"].ToString();
                        //bb.Shipper_Vendor_Phone = dr["Shipper_Vendor_Phone"] == DBNull.Value ? "" : dr["Shipper_Vendor_Phone"].ToString();
                        //bb.Shipper_Vendor_Address = dr["Shipper_Vendor_Address"] == DBNull.Value ? "" : dr["Shipper_Vendor_Address"].ToString();
                        bb.Shipper_Origin = dr["Shipper_Origin"] == DBNull.Value ? "" : dr["Shipper_Origin"].ToString();

                        //bb.PouchList = getPouchListByCn(dr["Cn_Number"].ToString(), string.Format("{0:yyyy-MM-dd}", dr["Booking_Date"]));

                    }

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


        public List<BankDashBoard> getDashBoardReport(string dFrom, string dTo, string ClientId, int UserId)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {

                conn.Open();
                if (Convert.ToInt32(ClientId) == 0)
                {
                    command.CommandText = @"SELECT booking_date,client_id,count(cn_number)shipments FROM lcs_billing.bank_booking
                    where booking_date between @datefrom and @dateto and client_id is not null and user_id=@user
                    group by booking_date,client_id order  by 1,2";
                }
                else
                {
                    command.CommandText = @"SELECT booking_date,client_id,count(cn_number)shipments FROM lcs_billing.bank_booking
                    where booking_date between @datefrom and @dateto and client_id =@client and user_id=@user
                    group by booking_date,client_id order by 1,2";
                    command.Parameters.AddWithValue("@client", ClientId);
                }
                command.Parameters.AddWithValue("@datefrom", dFrom);
                command.Parameters.AddWithValue("@dateto", dTo);
                command.Parameters.AddWithValue("@user", UserId);

                MySqlDataReader dr = command.ExecuteReader();

                List<BankDashBoard> list = new List<BankDashBoard>();
                while (dr.Read())
                {
                    BankDashBoard bd = new BankDashBoard();
                    bd.BookingDate = string.Format("{0:dd-MMM-yyyy}", Convert.ToDateTime(dr["booking_date"]));
                    bd.ClientId = dr["Client_id"].ToString();
                    bd.Shipments = Convert.ToInt32(dr["shipments"]);
                    list.Add(bd);
                }


                conn.Close();

                return list;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public bool checkCNExistBankBooking(string Cn)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT * FROM staging_mrm.bank_booking where cn_number = '" + Cn + "'";
                // command.Parameters.AddWithValue("@city_id", cityid);

                MySqlDataReader dr = command.ExecuteReader();

                BankBooking bk = new BankBooking();
                bool Result = false;
                while (dr.Read())
                {

                    //bk.Client_Id = dr["Client_Id"].ToString();
                    //bk.Cn_Number = dr["Cn_Number"].ToString();
                    //bk.Ref_No = dr["Cn_Number"].ToString();

                    Result = true;

                }


                conn.Close();

                return Result;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        //required for validating cn
        public List<string> getCNsByFileId(int fileid)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            //string str = String.Join(",", mod.Select(s => "'" + s + "'")); 

            try
            {
                List<string> lst = new List<string>();

                conn.Open();
                command.CommandTimeout = int.MaxValue;
                //command.CommandText = "SELECT consignment_no FROM staging_mrm.bank_bulk_file_detail where is_upload = 0;";

                //                command.CommandText = @"SELECT distinct(consignment_no)
                //                FROM staging_mrm.bank_bulk_file_detail a
                //                inner join staging_mrm.bank_booking b
                //                where a.fileid = @fileid and a.is_upload = 0 order by a.consignment_no;";


                command.CommandText = @"SELECT distinct(consignment_no)
                FROM staging_mrm.bank_bulk_file_detail a
                where a.fileid = @fileid and a.is_upload = 0 order by a.consignment_no;";

                command.Parameters.AddWithValue("@fileid", fileid);

                MySqlDataReader dr = command.ExecuteReader();

                while (dr.Read())
                {
                    var cn = dr["consignment_no"].ToString();
                    lst.Add(cn);
                }

                return lst;

                conn.Close();

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public List<string> ValidateCNs(List<string> mod)
        {
            // MySqlConnection conn = new MySqlConnection("server=113.203.251.178;userid=root;password=lcs123*;database=lcs;Max Pool Size=2000;Connect Timeout=120");
            MySqlConnection conn = new MySqlConnection(globalVariables.ConStrDotNet);
            MySqlCommand command = conn.CreateCommand();

            string str = String.Join(",", mod.Select(s => "'" + s + "'"));

            try
            {
                conn.Open();

                command.CommandText = "SELECT distinct(cn_number) FROM book_dispatch where cn_number in (" + str + ")";

                MySqlDataReader dr = command.ExecuteReader();

                List<string> lst = new List<string>();

                bool Result = false;

                while (dr.Read())
                {
                    string cn = cn = dr["cn_number"].ToString();
                    //bk.Cn_Number = dr["Cn_Number"].ToString();
                    //bk.Ref_No = dr["Cn_Number"].ToString();
                    lst.Add(cn);
                }


                conn.Close();

                return lst;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public bool SaveBulkBankBooking(int fileid)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);//centeral billing
            MySqlConnection conn2 = new MySqlConnection(globalVariables.ConStrDotNet);//online

            MySqlCommand command = conn.CreateCommand();
            MySqlTransaction tran = null;
            int Result = 0;

            try
            {
                conn.Open();
                //tran = conn.BeginTransaction();
                //command.Transaction = tran;

                command.CommandText = @"insert into staging_mrm.bank_booking
                (customer_name, reference_no, address, contact_no, product_name, activity, user_id, station_id, fileid, odate, cn_number, booking_date, client_id, cour_id, weight, pcs, shipment_type_id, pbag, dest_city_id, bank_date, br_code, br_name, br_address, reason, status, reasondate, insurance, costcenter, booking_type, shipper_vendor_no, shipper_vendor_name, shipper_vendor_phone, shipper_vendor_address, shipper_name, shipper_phone, shipper_address, shipper_origin, cell1, cell2, email, remarks)
                select
                customer_name, reference_no, address, contact_no, product_name,   now(), user_id, station_id,  fileid,  odate, consignment_no, curdate(),client_id,  null,  weight,  pcs, shipment_type_id, pbag, dest_city_id, curdate(), br_code, br_name, br_address,     null,   null,   null,   insurance,   costcenter,  booking_type, null, null, null,null, null, null,null,null,  cell1, cell2, email,  remarks
                FROM staging_mrm.bank_bulk_file_detail bb where fileid = @fileid and is_error = 0 and is_used = 0
                ON DUPLICATE KEY UPDATE  
                customer_name = bb.customer_name, reference_no=bb.reference_no, address=bb.address, contact_no=bb.contact_no, product_name=bb.product_name, user_id = bb.user_id, fileid = bb.fileid, weight = bb.weight,  pcs = bb.pcs, shipment_type_id=bb.shipment_type_id, pbag = bb.pbag, dest_city_id = bb.dest_city_id,br_code=bb.br_code, br_name=bb.br_name, br_address = bb.br_address,  insurance = bb.insurance,   costcenter=bb.costcenter,  cell1=bb.cell1, cell2=bb.cell2, email=bb.email,  remarks=bb.remarks";

                command.Parameters.AddWithValue("@fileid", fileid);
                //command.Parameters.AddWithValue("@customer_name", bb.Customer_Name);
                //command.Parameters.AddWithValue("@reference_no", bb.Reference_No);
                //command.Parameters.AddWithValue("@address", bb.Address);
                //command.Parameters.AddWithValue("@contact_no", bb.Contact_No);
                //command.Parameters.AddWithValue("@product_name", bb.Product_Name);
                //command.Parameters.AddWithValue("@user_id", bb.User_Id);
                //command.Parameters.AddWithValue("@Station_id", bb.Station_Id);
                //command.Parameters.AddWithValue("@fileid", bb.FileId);
                //command.Parameters.AddWithValue("@odate", bb.ODate);
                //command.Parameters.AddWithValue("@cn_number", !string.IsNullOrEmpty(bb.Cn_Number) ? bb.Cn_Number.ToUpper() : "");
                //command.Parameters.AddWithValue("@booking_date", bb.Booking_Date);
                //command.Parameters.AddWithValue("@client_id", bb.Client_Id.PadLeft(6, '0'));
                //command.Parameters.AddWithValue("@cour_id", bb.Cour_Id.PadLeft(5, '0'));
                //command.Parameters.AddWithValue("@weight", bb.Weight);
                //command.Parameters.AddWithValue("@pcs", bb.Pcs);
                //command.Parameters.AddWithValue("@shipment_type_id", bb.Shipment_Type_Id);
                //command.Parameters.AddWithValue("@pbag", bb.Pbag);
                //command.Parameters.AddWithValue("@dest_city_id", bb.Destination_Id.PadLeft(5, '0'));
                //command.Parameters.AddWithValue("@bank_date", bb.ODate);
                //command.Parameters.AddWithValue("@br_code", bb.Br_Code);
                //command.Parameters.AddWithValue("@br_name", bb.Br_Name);
                //command.Parameters.AddWithValue("@br_address", bb.Br_Address);
                //command.Parameters.AddWithValue("@insurance", bb.Insurance);
                //command.Parameters.AddWithValue("@costcenter", bb.CostCenter);
                //command.Parameters.AddWithValue("@booking_type", bb.BookingType);
                //command.Parameters.AddWithValue("@shipper_vendor_no", bb.Shipper_Vendor_Id);
                //command.Parameters.AddWithValue("@shipper_vendor_name", bb.Shipper_Vendor_Name);
                //command.Parameters.AddWithValue("@shipper_vendor_phone", bb.Shipper_Vendor_Phone);
                //command.Parameters.AddWithValue("@shipper_vendor_address", bb.Shipper_Vendor_Address);
                //command.Parameters.AddWithValue("@shipper_name", (!string.IsNullOrEmpty(bb.Shipper_Name) ? bb.Shipper_Name.ToUpper() : ""));
                //command.Parameters.AddWithValue("@shipper_phone", bb.Shipper_Phone);
                //command.Parameters.AddWithValue("@shipper_address", bb.Shipper_Address);
                //command.Parameters.AddWithValue("@shipper_origin", bb.Shipper_Origin);
                //command.Parameters.AddWithValue("@cell1", bb.Cell1);
                //command.Parameters.AddWithValue("@cell2", bb.Cell2);
                //command.Parameters.AddWithValue("@email", bb.Email);
                //command.Parameters.AddWithValue("@remarks", (!string.IsNullOrEmpty(bb.Remarks) ? bb.Remarks.ToUpper() : ""));


                Result = command.ExecuteNonQuery();
                command.Parameters.Clear();


                if (Result > 0)
                {
                    command.CommandText = @"UPDATE staging_mrm.bank_bulk_file_detail 
                    SET is_upload = 1, is_used = 1
                    WHERE fileid = @fileid and is_error = 0 and is_used = 0;";

                    command.Parameters.AddWithValue("@fileid", fileid);
                    Result = command.ExecuteNonQuery();
                    command.Parameters.Clear();
                }



                command.CommandText = @"select * from staging_mrm.bank_bulk_file_detail where fileid = @fileid and pbag is not null and pbag != '' and is_upload = 1 and is_error = 0 order by sr;";
                command.Parameters.AddWithValue("@fileid", fileid);
                MySqlDataReader dr = command.ExecuteReader();

                List<BankBooking> listbb = new List<BankBooking>();
                while (dr.Read())
                {
                    BankBooking bb = new BankBooking();
                    bb.FileId = Convert.ToInt32(dr["FileId"]);
                    bb.Sr = dr["Sr"].ToString();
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
                    bb.CostCenter = dr["CostCenter"].ToString();
                    bb.Insurance = dr["insurance"] != DBNull.Value ? Convert.ToInt32(dr["insurance"].ToString()) : 0;
                    bb.Cell1 = dr["Cell1"].ToString();
                    bb.Cell2 = dr["Cell2"].ToString();
                    bb.Email = dr["Email"].ToString();
                    bb.Remarks = dr["Remarks"].ToString();
                    bb.Destination_Id = dr["dest_city_id"].ToString();
                    bb.Cn_Number = dr["Consignment_no"].ToString();
                    bb.Pbag = dr["Pbag"].ToString();
                    bb.User_Id = dr["user_id"].ToString();
                    bb.Station_Id = dr["Station_Id"].ToString();

                    UploadManifestOnline(bb);

                    listbb.Add(bb);

                }

                ////book_ dispatch
                //if (bb.Pbag != null && !string.IsNullOrEmpty(bb.Pbag) && Result > 0)
                //{
                //    UploadManifestOnline(bb);
                //}



                if (Result > 0)
                {
                    //tran.Commit();
                    //conn.Close();
                    //conn.Dispose();
                    MySqlConnection.ClearPool(conn);
                    conn.Close();

                    return true;
                }

                return false;


            }
            catch (Exception ex)
            {
                tran.Rollback();
                conn.Close();
                conn.Dispose();
                MySqlConnection.ClearPool(conn);

                throw ex;
            }

        }


        public List<PerformaInvoice> getPerformaInvoice(string CN) 
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connnnString);
            try
            {
                var query = @"SELECT ish.awb_no hawbno,
            ish.cn_number ,
            ish.pieces ,
            ish.weight chargeweight,              
            ish.shipment_value ,       
            ish.shipment_date departuredate,
            ish.shp_company ShipperName,       
            ish.shp_country OriginCountry,       
            CONCAT(ish.shp_address1 ,ish.shp_address2 ,ish.shp_address3)ShipperAddress,              
            ish.shp_city ShipperCityTown,       
            ish.shp_telephone ShipperPhone,       
            ish.rcv_company ConsigneeName,
            CONCAT(ish.rcv_address1,ish.rcv_address2 ,ish.rcv_address3 )ConsigneeAddress,
            ish.rcv_telephone ConsigneePhone1,
            ish.rcv_mobile ConsigneePhone2,
            ish.rcv_country destinationCountry,       
            ish.product ,      
            ish.rcv_city DestinationCity,       
            ish.CNIC CNICNO,
            ish.custom_value
            FROM lcs_cms.intl_shipmentdetail AS ish
            WHERE ish.cn_number='" + CN+@"' 
            -- AND ish.Sno=1
            ;";
                conn.Open();
                var rs = conn.QueryAsync<PerformaInvoice>(query);
                conn.Close();
                return rs.Result.ToList(); ;
            }
            catch(Exception ex)
            {
                conn.Close();
                return null;
            }
        }

        public List<PerformaInvoiceDetails> getPerformaInvoiceDetail(string CN)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connnnString);
            try
            {
                var query = @"SELECT pckList.CN ,              
              pckList.Description item,                            
              pckList.Quantity qty,
              pckList.Unit_Value unitvalue,
              pckList.Item_SubTotal subtoalvalue,              
              pckList.Manufacture_Country manufacturecountry              
              FROM lcs_cms.Intl_Invoice_Items AS pckList
              WHERE pckList.CN= '" + CN+"';";
                conn.Open();
                var rs = conn.QueryAsync<PerformaInvoiceDetails>(query);
                conn.Close();
                return rs.Result.ToList(); ;
            }
            catch (Exception ex)
            {
                conn.Close();
                return null;
            }
        }

        public List<ItemsListDetails> getItemsListDetails(string CN)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connnnString);
            try
            {
                var query = @"SELECT Commodity_Code AS BoxNo,SNO,Description,Net_Weight AS Weight,Quantity FROM lcs_cms.intl_invoice_items
WHERE CN = '" + CN+"';";
                conn.Open();
                var rs = conn.QueryAsync<ItemsListDetails>(query);
                conn.Close();
                return rs.Result.ToList();
            }
            catch(Exception ex)
            {
                conn.Close();
                return null;
            }
        }

        public List<BankBooking> getInternationalBookingByCNs(string CnLst, string Clnt_Id)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connnnString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();

                command.CommandTimeout = int.MaxValue;

                command.CommandText = @"select distinct a.*,b.city_name,o.city_name as origin, c.shipment_type,d.username 
                FROM  lcs_cms.bank_booking a
                LEFT JOIN lcs_cms.city b ON (a.dest_city_id=b.city_id) 
                LEFT JOIN lcs_cms.city o ON (a.station_id=o.city_id) 
                LEFT JOIN  lcs_cms.shipment_codes c ON (shipment_type_id=c.shipment_code_id) 
                LEFT JOIN lcs_cms.users_mrm d ON (a.user_id=d.user_id AND d.user_type=7) 
                where  client_id='" + Clnt_Id + "' and cn_number in (" + CnLst + ") order by activity desc";

                MySqlDataReader dr = command.ExecuteReader();

                List<BankBooking> listbb = new List<BankBooking>();

                while (dr.Read())
                {

                    BankBooking bb = new BankBooking();

                    bb.Booking_Id = dr["Booking_Id"].ToString();
                    bb.Address = dr["Address"] == DBNull.Value ? "" : dr["Address"].ToString();
                    bb.Contact_No = dr["Contact_No"] == DBNull.Value ? "" : dr["Contact_No"].ToString();
                    bb.Customer_Name = dr["Customer_Name"] == DBNull.Value ? "" : dr["Customer_Name"].ToString();
                    bb.Product_Name = dr["Product_Name"] == DBNull.Value ? "" : dr["Product_Name"].ToString();
                    bb.Reference_No = dr["Reference_No"] == DBNull.Value ? "" : dr["Reference_No"].ToString();
                    bb.Station_Id = dr["Station_Id"].ToString();
                    bb.FileId = Convert.ToInt32(dr["FileId"]);
                    bb.Remarks = dr["Remarks"].ToString();

                    if (dr["cn_number"] != DBNull.Value)
                    {

                        bb.BookingType = dr["Booking_Type"].ToString();
                        bb.Booking_Date = string.Format("{0:yyyy-MM-dd}", dr["Booking_Date"]);
                        bb.Client_Id = dr["Client_Id"].ToString();
                        bb.Cn_Number = dr["Cn_Number"].ToString();
                        bb.Cour_Id = dr["Cour_Id"].ToString();
                        bb.Ref_No = dr["Reference_No"].ToString();
                        bb.Shipment_Type_Id = dr["Shipment_Type_Id"].ToString();
                        bb.Shipment_Type = dr["Shipment_Type"].ToString();
                        bb.Weight = Convert.ToInt32(dr["Weight"]);
                        //bb.Pbag = dr["Pbag"].ToString();
                        bb.Shipment = dr["shipment_type"].ToString();
                        bb.Destination = dr["city_name"].ToString();
                        bb.Origin = dr["origin"].ToString();
                        bb.Destination_Id = dr["dest_city_id"].ToString();
                        bb.UserName = dr["username"].ToString();
                        bb.User_Id = dr["User_Id"].ToString();
                        bb.IsUsed = true;
                        //bb.Br_Code = dr["Br_Code"] == DBNull.Value ? "" : dr["Br_Code"].ToString();
                        //bb.Br_Name = dr["Br_Name"] == DBNull.Value ? "" : dr["Br_Name"].ToString();
                        //bb.Br_Address = dr["Br_Address"] == DBNull.Value ? "" : dr["Br_Address"].ToString();
                        //bb.Insurance = Convert.ToDecimal(dr["Insurance"]);
                        bb.Pcs = Convert.ToInt32(dr["pcs"]);
                        //bb.CostCenter = dr["CostCenter"] == DBNull.Value ? "" : dr["CostCenter"].ToString();
                        bb.Shipper_Name = dr["Shipper_Name"] == DBNull.Value ? "" : dr["Shipper_Name"].ToString();
                        bb.Shipper_Address = dr["Shipper_Address"] == DBNull.Value ? "" : dr["Shipper_Address"].ToString();
                        bb.Shipper_Phone = dr["Shipper_Phone"] == DBNull.Value ? "" : dr["Shipper_Phone"].ToString();
                        //bb.Shipper_Vendor_Id = dr["Shipper_Vendor_no"] == DBNull.Value ? "" : dr["Shipper_Vendor_no"].ToString();
                        //bb.Shipper_Vendor_Name = dr["Shipper_Vendor_Name"] == DBNull.Value ? "" : dr["Shipper_Vendor_Name"].ToString();
                        //bb.Shipper_Vendor_Phone = dr["Shipper_Vendor_Phone"] == DBNull.Value ? "" : dr["Shipper_Vendor_Phone"].ToString();
                        //bb.Shipper_Vendor_Address = dr["Shipper_Vendor_Address"] == DBNull.Value ? "" : dr["Shipper_Vendor_Address"].ToString();
                        bb.Shipper_Origin = dr["Shipper_Origin"] == DBNull.Value ? "" : dr["Shipper_Origin"].ToString();

                        //bb.PouchList = getPouchListByCn(dr["Cn_Number"].ToString(), string.Format("{0:yyyy-MM-dd}", dr["Booking_Date"]));

                    }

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



        public string AddBulkBankBooking(HttpPostedFileBase DataFile, string CityId, string userId, string userName)
        {
            string Msg = "";
            //MySqlConnection conn = new MySqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString);
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            Stopwatch sc = new Stopwatch();
            sc.Start();
            try
            {
                if (DataFile != null && DataFile.ContentLength > 0)
                {
                    string root = AppDomain.CurrentDomain.BaseDirectory + "\\Documents\\giftwifts";

                    if (!Directory.Exists(root))
                    {
                        Directory.CreateDirectory(root);
                    }

                    string _path = Path.Combine(root, userId + userName + Path.GetExtension(DataFile.FileName));
                    DataFile.SaveAs(_path);

                    FileInfo excelfile = new FileInfo(_path);

                    using (ExcelPackage package = new ExcelPackage(excelfile))
                    {
                        ExcelWorksheet worksheet = package.Workbook.Worksheets.FirstOrDefault();

                        var total_column = 15; //fixing colums because we have some emty columns in excel file
                        var total_row = GetTotalRow(worksheet);

                        if (worksheet != null)
                        {
                            

                            string _CONSIGNMENTNO, _ReferenceNo, _CUSTOMERNAME,_BookingDate, _DestinationId,_Address, _CONTACT, _Client, _pcs,_Weight, _Shipment_Type_Id,_ProductName;
                            var model = new List<BankBooking>();
                            var rowCount = worksheet.Dimension.Rows;
                            var DBData = GetCitiesss();
                            var DBShipement = GetShipemt();

                            //if (rowCount > 100002)
                            //{
                            //    Msg = "Excel File Limits is 100000 should not be more then it. Current Rows are :" + rowCount;
                            //    return Msg;
                            //}
                            for (int row = 2; row <= rowCount; row++)
                            {
                                if (rowCount > 50003)
                                {
                                    Msg = "Excel File Limits is 10001 should not be more then it. Current Rows are :" + rowCount;
                                    return Msg;
                                }
                                _CONSIGNMENTNO = (worksheet.Cells[row, 2].Value ?? string.Empty).ToString().Trim();

                                if (_CONSIGNMENTNO == "")
                                {
                                    Msg = "CN Should not be Null Row Number:" + row;
                                    return Msg;
                                }
                                else
                                {
                                    //if (_CONSIGNMENTNO.Length > 11 || _CONSIGNMENTNO.Length < 11)
                                    if (_CONSIGNMENTNO.Length < 12 || _CONSIGNMENTNO.Length > 12)
                                    {
                                        //Msg = "In Valid CN  at row Number:" + row;
                                        Msg = "Please Enter 12 Digit CN at row Number:" + row;
                                        return Msg;
                                    }
                                    var DBGetCN = GetCN(_CONSIGNMENTNO);
                                    if (DBGetCN.Count > 0)
                                    {
                                        Msg = "Duplicate CN Not allowed at row Number:" + row;
                                        return Msg;
                                    }

                                }
                                _ReferenceNo = (worksheet.Cells[row, 3].Value ?? string.Empty).ToString().Trim();
                                if (_ReferenceNo == "")
                                {
                                    Msg = "ReferenceNo is Null at Row Number:" + row;
                                    return Msg;
                                }

                                _CUSTOMERNAME = (worksheet.Cells[row, 4].Value ?? string.Empty).ToString().Trim();
                                if (_CUSTOMERNAME == "")
                                {
                                    Msg = "Customer Name is Null at Row Number:" + row;
                                    return Msg;
                                }
                                _Address = (worksheet.Cells[row, 5].Value ?? string.Empty).ToString().Trim();
                                if (_Address == "")
                                {
                                    Msg = "Address is Null at Row Number:" + row;
                                    return Msg;
                                }

                                var dest_id = (worksheet.Cells[row, 6].Value ?? string.Empty).ToString().Trim();
                                _DestinationId = !string.IsNullOrEmpty(dest_id) ? dest_id.PadLeft(5, '0') : dest_id;
                                if (_DestinationId == "")
                                {
                                    Msg = "Destination is Null at Row Number: " + row;
                                    return Msg;
                                }
                                else
                                {
                                    var check = DBData.Where(x => (x.CityId.PadLeft(5, '0')) == _DestinationId).FirstOrDefault();
                                    if (check != null)
                                    {

                                    }

                                    else
                                    {
                                        Msg = "Invalid Destionation at Row Number: " + row;
                                        return Msg;
                                    }
                                }

                                _pcs = (worksheet.Cells[row, 7].Value ?? string.Empty).ToString().Trim();

                                if (_pcs == null || _pcs == "")
                                {
                                    Msg = "Pcs is Mandatory Must Fill Row Number:" + row;
                                    return Msg;
                                }
                                int pcs = Convert.ToInt32(_pcs);
                                if (pcs == 0)
                                {
                                    Msg = "Pcs Can'nt be Zero Row Number:" + row;
                                    return Msg;
                                }

                                _Weight = (worksheet.Cells[row, 8].Value ?? string.Empty).ToString().Trim();
                                int Weight = Convert.ToInt32(_Weight);
                                if (_Weight == null || _Weight == "")
                                {
                                    Msg = "Weight is Mandatory Must Fill Row Number:" + row;
                                    return Msg;
                                }
                                if (Weight == 0)
                                {
                                    Msg = "Weight Can'nt be Zero Row Number:" + row;
                                    return Msg;
                                }

                                _CONTACT = (worksheet.Cells[row, 11].Value ?? string.Empty).ToString().Trim();
                                if (_CONTACT == "")
                                {
                                    Msg = "CONTACT Should not be Null Row Number:" + row;
                                    return Msg;
                                }

                                _ProductName = (worksheet.Cells[row, 12].Value ?? string.Empty).ToString().Trim();
                                if (_ProductName == "")
                                {
                                    Msg = "CONTACT Should not be Null Row Number:" + row;
                                    return Msg;
                                }

                                _Client = (worksheet.Cells[row, 13].Value ?? string.Empty).ToString().Trim();
                                if (_Client == "")
                                {
                                    Msg = "Client Id  is Mandatory Must Fill Row Number:" + row;
                                    return Msg;
                                }


                                _BookingDate = (worksheet.Cells[row, 14].Value ?? string.Empty).ToString().Trim();
                                if (_BookingDate == "")
                                {
                                    Msg = "BookingDate is Null at Row Number: " + row;
                                    return Msg;
                                }

                                _Shipment_Type_Id = (worksheet.Cells[row, 15].Value ?? string.Empty).ToString().Trim();
                                if (_Shipment_Type_Id == "")
                                {
                                    Msg = "Shipment Type is Null at Row Number: " + row;
                                    return Msg;
                                }
                                else
                                {
                                    var check = DBShipement.Where(x => x.shipment_code_id == Convert.ToInt32(_Shipment_Type_Id)).FirstOrDefault();
                                    if (check != null)
                                    {

                                    }
                                    else
                                    {
                                        Msg = "Invalid Shipemt Type  at Row Number: " + row;
                                        return Msg;
                                    }

                                }

                                DateTime odate = DateTime.ParseExact(_BookingDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                                //if ((DateTime.Now - odate).Days > 2)
                                //{
                                //    Msg = "ODate Pervioues : " + row;
                                //    return Msg;
                                //}
                                model.Add(new BankBooking
                                {

                                    Br_Code = (worksheet.Cells[row, 2].Value ?? string.Empty).ToString().Trim(),
                                    Reference_No = (worksheet.Cells[row, 3].Value ?? string.Empty).ToString().Trim(),
                                    Customer_Name = (worksheet.Cells[row, 4].Value ?? string.Empty).ToString().Trim(),
                                    Address = (worksheet.Cells[row, 5].Value ?? string.Empty).ToString().Trim(),
                                    Destination_Id = (_DestinationId),
                                    Pcs = Convert.ToInt32(pcs),
                                    Weight = Convert.ToInt32(Weight),
                                    Cell1 = (worksheet.Cells[row, 9].Value ?? string.Empty).ToString().Trim(),
                                    Email = (worksheet.Cells[row, 10].Value ?? string.Empty).ToString().Trim(),
                                    Contact_No = (worksheet.Cells[row, 11].Value ?? string.Empty).ToString().Trim(),
                                    Product_Name = (worksheet.Cells[row, 12].Value ?? string.Empty).ToString().Trim(),
                                    User_Id = (userId),
                                    Station_Id = (CityId),
                                    Client_Id = (worksheet.Cells[row, 13].Value ?? string.Empty).ToString().Trim(),
                                    ODate = string.Format("{0:yyyy-MM-dd}", odate),
                                    Shipment_Type_Id = (worksheet.Cells[row, 15].Value ?? string.Empty).ToString().Trim(),
                                });


                            }


                            var BookingDetailData = (from d in model
                                                     group d by d.Br_Code into g
                                                     select g.First()).ToList();

                            conn.Open();
                            using (var transaction = conn.BeginTransaction())
                            {
                                try
                                {

                                    string InsertFileName = @"replace into lcs_billing.bank_file (file_name,station_id,filelength) values(@file_name, @station_id,@filelength); SELECT LAST_INSERT_ID();";
                                    BankBooking masterDataFile = new BankBooking()
                                    {
                                        file_name = DataFile.FileName,
                                        Station_Id = CityId,
                                        filelength = DataFile.ContentLength
                                    };

                                    
                                    var filesids = conn.ExecuteScalar<int>(InsertFileName, masterDataFile, transaction);
                                    BookingDetailData.Where(c => c.FileId == filesids).ToList();
                                    List<BankBooking> masterDataFiles = new List<BankBooking>();
                                    masterDataFiles = BookingDetailData.Select(c => { c.FileId = filesids; c.Status = "N"; c.Client_Id = (c.Client_Id.PadLeft(6, '0')); return c; }).ToList();
                                    string InsertDetail = @"insert into lcs_billing.bank_file_detail (fileid, customer_name, reference_no, address, contact_no, product_name, user_id, station_id, odate, client_id, pcs, dest_city_id,br_code, br_name, br_address, cell1, cell2, email,Weight,shipment_type_id,STATUS) Values (@FileId,@Customer_Name,@Reference_No,@Address,@Contact_No,@Product_Name,@user_id,@station_id,@ODate,@Client_Id,@Pcs,@Destination_Id,@Br_Code,@Br_Name,@Br_Address,@Cell1,@Cell2,@Email,@Weight,@Shipment_Type_Id,@STATUS);";

                                    conn.Execute(InsertDetail, masterDataFiles, transaction);
                                    sc.Stop();
                                    transaction.Commit();
                                    Msg = "Data Has Been Uploaded";
                                }
                                catch (Exception ex)
                                {
                                    Msg = ex.Message.ToString();
                                    transaction.Rollback();
                                }
                                finally
                                {
                                    conn.Close();
                                }
                            }

                        }
                    }

                }

            }
            catch (Exception ex)
            {
                Msg = ex.Message.ToString();
            }
            return Msg;
        }


        public static int GetMonthDifference(DateTime startDate, DateTime endDate)
        {
            int monthsApart = 12 * (startDate.Year - endDate.Year) + startDate.Month - endDate.Month;
            return Math.Abs(monthsApart);
        }

        public int GetTotalRow(ExcelWorksheet sheet)
        {
            var row = sheet.Dimension.End.Row;
            while (row >= 1)
            {
                var range = sheet.Cells[row, 1, row, sheet.Dimension.End.Column];
                if (range.Any(c => !string.IsNullOrEmpty(c.Text)))
                {
                    break;
                }
                row--;
            }
            return row;
        }
        public List<BankBooking> getFileExcelFileData(string ClientId, string ODate)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
           // MySqlConnection conn = new MySqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandTimeout = int.MaxValue;
                command.CommandText = @"SELECT* FROM
                (SELECT fileid FROM lcs_billing.bank_file_detail WHERE client_id= @client AND odate = @Odate AND fileid > 0 AND STATUS='N' ORDER BY fileid DESC LIMIT 1)f,
                (SELECT
                a.id,a.fileid,a.reference_no, a.customer_name, a.address, a.contact_no, a.product_name, k.user_id, a.station_id, a.odate, a.client_id, a.pcs,a.dest_city_id, a.br_code, a.br_name, a.br_address, a.cell1, a.cell2, a.email, a.activity,
                k.Cn_Number,k.booking_date,k.Cour_Id,a.weight,k.Insurance,a.shipment_type_id, k.pbag,k.bank_date,k.status, k.costcenter, k.booking_type,k.Shipper_Name,k.Shipper_Address, k.shipper_vendor_no, k.shipper_vendor_name, k.shipper_vendor_phone, k.shipper_vendor_address, k.shipper_phone, k.shipper_origin,IF(k.remarks IS NULL, a.remarks, k.remarks) AS remarks,
                b.city_name,c.shipment_type,username
                from  lcs_billing.bank_file_detail a
                left join lcs_billing.bank_booking k on a.`br_code`=k.`cn_number` and a.odate = k.odate and a.client_id = k.client_id
                left join lcs.city b on(a.dest_city_id = b.city_id)
                left join lcs_billing.shipment_codes c on(k.shipment_type_id = c.shipment_code_id)
                left join leopardsadmin.users_mrm d on(k.user_id = d.user_id)
                where a.client_id = @client and a.odate = @Odate and a.fileid > 0 AND a.`status`='N'
                order by a.fileid desc, a.activity desc, k.activity desc)g
                where g.fileid = f.fileid";
                command.Parameters.AddWithValue("@client", ClientId);
                command.Parameters.AddWithValue("@Odate", ODate);



                MySqlDataReader dr = command.ExecuteReader();


                List<BankBooking> listbb = new List<BankBooking>();

                while (dr.Read())
                {

                    BankBooking bb = new BankBooking();

                    bb.Address = dr["Address"].ToString();
                    bb.Contact_No = dr["Contact_No"].ToString();
                    bb.Customer_Name = dr["Customer_Name"].ToString();
                    bb.Product_Name = dr["Product_Name"].ToString();
                    bb.Reference_No = dr["Reference_No"].ToString();
                    bb.Station_Id = dr["station_id"].ToString();
                    bb.FileId = Convert.ToInt32(dr["FileId"]);
                    bb.Client_Id = dr["Client_Id"].ToString();
                    bb.ODate = string.Format("{0:yyyy-MM-dd}", dr["ODate"]);

                    bb.Destination_Id = dr["dest_city_id"].ToString();
                    bb.Pcs = dr["Pcs"] != DBNull.Value ? Convert.ToInt32(dr["Pcs"].ToString()) : 0;
                    bb.Cell1 = dr["Cell1"].ToString();
                    bb.Cell2 = dr["Cell2"].ToString();
                    bb.Email = dr["Email"].ToString();

                    bb.Br_Code = dr["Br_Code"].ToString();
                    bb.Br_Name = dr["Br_Name"].ToString();
                    bb.Br_Address = dr["Br_Address"].ToString();
                    bb.Destination = dr["city_name"].ToString();
                    bb.Booking_Date = string.Format("{0:yyyy-MM-dd}", dr["odate"]);
                    bb.IsUsed = false;
                    bb.Weight = dr["Weight"] != DBNull.Value ? Convert.ToInt32(dr["Weight"].ToString()) : 0; 
                    bb.Id = dr["Id"].ToString();
                     bb.Shipment_Type_Id = dr["Shipment_Type_Id"].ToString();
                    if (dr["cn_number"] != DBNull.Value)
                    {


                        bb.Booking_Date = string.Format("{0:yyyy-MM-dd}", dr["Booking_Date"]);
                        bb.Client_Id = dr["Client_Id"].ToString();
                        bb.Cn_Number = dr["Cn_Number"].ToString();
                        bb.Cour_Id = dr["Cour_Id"].ToString();
                        bb.Ref_No = dr["Reference_No"].ToString();
                        bb.Shipment_Type_Id = dr["Shipment_Type_Id"].ToString();
                        bb.Weight = Convert.ToInt32(dr["Weight"]);
                        bb.Pbag = dr["Pbag"].ToString();
                        bb.Shipment = dr["shipment_type"].ToString();
                        //bb.Station_Id = dr["city_name"].ToString();
                        //bb.Destination_Id = dr["dest_city_id"].ToString();
                        bb.UserName = dr["username"].ToString();
                        bb.User_Id = dr["user_id"].ToString();
                        bb.Insurance = Convert.ToDecimal(dr["Insurance"]);
                        bb.CostCenter = dr["CostCenter"].ToString();
                        bb.Shipper_Name = dr["Shipper_Name"].ToString();
                        bb.Shipper_Address = dr["Shipper_Address"].ToString();
                        bb.Shipper_Phone = dr["Shipper_Phone"].ToString();
                        bb.Shipper_Vendor_Id = dr["Shipper_Vendor_no"].ToString();
                        bb.Shipper_Vendor_Name = dr["Shipper_Vendor_Name"].ToString();
                        bb.Shipper_Vendor_Phone = dr["Shipper_Vendor_Phone"].ToString();
                        bb.Shipper_Vendor_Address = dr["Shipper_Vendor_Address"].ToString();
                        bb.Shipper_Origin = dr["Shipper_Origin"].ToString();

                        bb.Remarks = dr["Remarks"].ToString();

                        bb.IsUsed = true;

                    }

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



        public string UpdateExcelFileBankBooking(BankBooking bankBooking)
        {
            string Msg = "";
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
 
            try
            {                   
                            conn.Open();
                            using (var transaction = conn.BeginTransaction())
                            {
                                try
                                {
                                    string UpdateDetail = @"UPDATE lcs_billing.bank_file_detail 
                                    SET customer_name=@Customer_Name, reference_no=@Ref_No, address=@Address,
                                    contact_no=@Contact_No,product_name=@Product_Name,pcs=@Pcs,dest_city_id=@Destination_Id
                                    ,cell1=@Cell1, cell2=@Cell2,email=@Email,Weight=@Weight WHERE Id=@id";
                                    var check =  conn.Execute(UpdateDetail, bankBooking, transaction);
                                    transaction.Commit();
                                    Msg = "Data Has Been Updated";
                                }
                                catch (Exception ex)
                                {
                                    Msg = ex.Message.ToString();
                                    transaction.Rollback();
                                }
                                finally
                                {
                                    conn.Close();
                                }
                            }

            }
            catch (Exception ex)
            {
                Msg = ex.Message.ToString();
            }
            return Msg;
        }





        public bool SaveBulkBankBankBooking(List<BankBooking> bankBooking)
        {
            //MySqlConnection conn = new MySqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString);
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            bool ischeck;
            try
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        var InsertQuery = @"INSERT INTO lcs_billing.bank_booking
                        (
                        `cn_number`,`bank_date`,`booking_type`,product_name,`odate`,`booking_date`,`client_id`,cour_id,`shipper_name`,`shipper_phone`,`shipper_address`,`shipment_type_id`,`pbag`,`pcs`,`weight`
                        ,`dest_city_id`,`station_Id`,fileid,`br_name`,`br_address`,`contact_no`,`reference_no`,`customer_name`,`address`,`remarks`,`user_id`
                        ) 
                        Values
                        (
                        @Cn_Number,@bank_date,@BookingType,@product_name,@odate,@Booking_Date,@client_id,@cour_id,@shipper_name,@shipper_phone,@shipper_address,@shipment_type_id,@pbag,@pcs,@weight,@Destination_Id
                        ,@station_Id,@fileid,@br_name,@br_address,@contact_no,@reference_no,@customer_name,@address,@remarks,@user_id);";
                        var check = conn.Execute(InsertQuery, bankBooking, transaction);
                       

                        if (check > 0)
                        {
                            var Referenceids = bankBooking.Select(a => a.Id).ToList();
                            string commasSeparated = string.Join("','", Referenceids);
                            var Updatesql = @"UPDATE lcs_billing.bank_file_detail SET  STATUS = 'Y' WHERE ID IN('" + commasSeparated + "');";
                            conn.Execute(Updatesql, transaction);
                        }
                        transaction.Commit();
                        ischeck = true;
                    }
                    catch (Exception ex)
                    {
                        ischeck = false;
                        ex.Message.ToString();
                        transaction.Rollback();
                    }
                    finally
                    {
                        conn.Close();
                    }
                }

            }
            catch (Exception ex)
            {
                ischeck = false;
                ex.Message.ToString();
            }
            return ischeck;
        }


        private List<City> GetCitiesss()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            conn.Open();
            try
            {
                var query = @"SELECT City_Id AS CityId FROM `lcs`.`city`";
                var result = conn.Query<City>(query).ToList();
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                conn.Close();
            }
        }

        private List<ShipmentType> GetShipemt()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            conn.Open();
            try
            {
                var query = @"SELECT shipment_code_id FROM lcs_billing.shipment_codes WHERE shipment_code_id IN (1,2,3,8,10)";
                var result = conn.Query<ShipmentType>(query).ToList();
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                conn.Close();
            }
        }


        private List<Booking> GetCN(string CN)
        {
            //MySqlConnection conn = new MySqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString);
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            conn.Open();
            try
            {
                var query = @"SELECT CN_NUMBER FROM lcs_billing.bank_booking where cn_number = '" + CN + " and is_deleted=1 '";
                var result = conn.Query<Booking>(query).ToList();
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                conn.Close();
            }
        }


        
        //public IssueType IssueName(int? IssueTypeID)
        //{
        //    try
        //    {
        //        IssueType issue = new IssueType();
        //        if (IssueTypeID != null)
        //        {

        //            string JSONString = string.Empty;
        //            DataSet DbResult = MySqlHelper.ExecuteDataset(Sql_Helper.DBCon, "select Name, CityType, Assignation, UserId from lcs_cms.cms_issuetypes where Id = " + IssueTypeID + " AND IsActive = 1;");
        //            if (DbResult.Tables[0].Rows.Count > 0)
        //            {
        //                issue.IssueName = DbResult.Tables[0].Rows[0]["Name"].ToString();
        //                issue.CityType = DbResult.Tables[0].Rows[0]["CityType"].ToString();
        //                issue.Assignation = DbResult.Tables[0].Rows[0]["Assignation"].ToString();
        //                issue.UserID = Convert.ToInt32(DbResult.Tables[0].Rows[0]["UserId"]);
        //            }

        //            return issue;
        //        }
        //        return issue;
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }

        //}


        public UserResponse GetUserByCityID(int CityID, int ServiceID)
        {
            MySqlConnection StagingConing = new MySqlConnection(globalVariables.CentralOperation);
            try
            {
                UserResponse types = new UserResponse();
                DataSet DbResult = MySqlHelper.ExecuteDataset(StagingConing, "call lcs_cms.sp_getUserIdByCityId(" + CityID + ", " + ServiceID + ")");
                foreach (DataRow dr in DbResult.Tables[0].Rows)
                {
                    types = new UserResponse { UserId = Convert.ToInt32(dr["user_id"]), Email = Convert.ToString(dr["email"]) };
                }
                return types;
            }
            catch (Exception)
            {
                throw;
            }

        }


        public List<RequiredCity> GetRequiredOrigion(string cn)
        {
            MySqlConnection StagingConing = new MySqlConnection(globalVariables.CentralOperation);
            try
            {
                List<RequiredCity> data = new List<RequiredCity>();
                var query = $@"call sp_RequiredOrigion('" + cn + "')";
                StagingConing.Open();
                var rs = StagingConing.Query<RequiredCity>(query, commandTimeout: int.MaxValue);
                StagingConing.Close();

                foreach (var item in rs.OrderBy(x => x.CN).ThenByDescending(x => x.LastActivityDate).GroupBy(x => x.CN))
                {
                    var x = item.FirstOrDefault();
                    data.Add(new RequiredCity
                    {
                        CN = item.Key,
                        CurrentCityID = x?.CurrentCityID,
                        CurrentCity = x?.CurrentCity,
                        OriginID = x?.OriginID,
                        Origin = x?.Origin,
                        DestinationID = x?.DestinationID,
                        Destination = x?.Destination,
                        CurrentStatus = x?.CurrentStatus,
                        LastActivityDate = x?.LastActivityDate,
                        BookingDate = item.Min(y => y.BookingDate)
                    });
                }
                return data;
            }
            catch (MySqlException ex)
            {
                StagingConing.Close();
                return null;
            }
            catch (Exception ex)
            {
                StagingConing.Close();
                return null;
            }
        }



        public CRMTicket GetAccountNumber(string CNNumber)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            conn.Open();
            try
            {
                var query = @"SELECT 
                c.`CLNT_ID` AS AccountCode,c.`CLNT_NAME` AS AccountName,c.`City_id` AS AccountCityID,c1.`city_name` AS AccountCity FROM lcs_billing.`billing_details` bd  
                INNER JOIN lcs_billing.client c ON c.clnt_id = bd.`client_id` AND c.`City_id`=bd.`Station_id`
                INNER JOIN  lcs_billing.`bank_city` c1 ON bd.`Station_id` = c1.city_id
                WHERE cn_number ='" + CNNumber + "';";
                var result = conn.Query<CRMTicket>(query).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                conn.Close();
            }
        }



        //public CurrentBillingDateInforamation BillingCurrrentMonthStatus()
        //{
        //    MySqlConnection conn = new MySqlConnection(globalVariables.Localconnectionstring);
        //    conn.Open();
        //    try
        //    {
        //        var query = @"SELECT
        //            book_month AS MONTH,
        //            book_year AS YEAR,
        //            current_month_date AS DATE,
        //            created_at CreatedDate,
        //            updated_at UpdateDate,
        //            STATUS,
        //            DATE_FORMAT(current_month_date, '%Y-%m') AS Currentyearandmonth
        //            FROM lcs_eshipment.lss_billing_invoice_log;";
        //        var result = conn.Query<CurrentBillingDateInforamation>(query).FirstOrDefault();
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //    finally
        //    {
        //        conn.Close();
        //    }
        //}


        //public MessageData InsertTicket(CRMTicket model)
        //{
        //    MySqlConnection conn = new MySqlConnection(globalVariables.CentralOperation);
        //    UserResponse user = new UserResponse();
        //    IssueType issue = IssueName(model.IssueType);
        //    user.UserId = issue.UserID;
        //    if (issue.Assignation != null)
        //    {
        //        if (issue.Assignation == Assignation.AUTO)
        //        {
        //            if (issue.CityType == CityType.ORIGIN)
        //            {
        //                user = GetUserByCityID(Convert.ToInt32(model.originId), Convert.ToInt32(model.ServiceType));
        //            }
        //            else
        //            {
        //                var requiredCities = GetRequiredOrigion(model.CN);
        //                if (requiredCities != null && requiredCities.Any())
        //                {
        //                    var data = requiredCities.Select(x => new
        //                    {
        //                        x.CN,
        //                        x.OriginID,
        //                        x.Origin,
        //                        x.DestinationID,
        //                        x.Destination,
        //                        BookingDate = x.BookingDate?.ToString("dd-MMM-yyyy HH:mm"),
        //                        x.CurrentStatus,
        //                        LastActivityDate = x.LastActivityDate?.ToString("dd-MMM-yyyy HH:mm"),
        //                        x.CurrentCityID,
        //                        x.CurrentCity
        //                    }).FirstOrDefault();

        //                    if (issue.CityType == CityType.CURRENTCITY)
        //                    {
        //                        user = GetUserByCityID(Convert.ToInt32(data.CurrentCityID), Convert.ToInt32(model.ServiceType));
        //                    }
        //                    else if (issue.CityType == CityType.DELIVERYCITY)
        //                    {
        //                        if (data.CurrentStatus == Assignation.DV || data.CurrentStatus == Assignation.AC)
        //                            user = GetUserByCityID(Convert.ToInt32(data.CurrentCityID), Convert.ToInt32(model.ServiceType));
        //                    }
        //                    else if (issue.CityType == CityType.COMPLAINTCITY)
        //                    {
        //                        user = GetUserByCityID(592, Convert.ToInt32(model.ServiceType));
        //                    }

        //                }
        //            }
        //            model.CreatedBy = 1850;
        //        }
        //        else
        //        {
        //            user.UserId = issue.UserID;
        //            model.CreatedBy = 1850;
        //        }
        //    }


        //    conn.Open();
        //    using (var DBTrans = conn.BeginTransaction())
        //    {
        //        try
        //        {
        //            MessageData data = new MessageData();
        //            MySqlParameter[] param = new MySqlParameter[]
        //            {
        //                new MySqlParameter("@CNNumber", model.CN)
        //            };
        //            var ExistingTicket = MySqlHelper.ExecuteReader(Sql_Helper.DBCon, "lcs_cms.sp_TicketCount", CommandType.StoredProcedure, param);
        //            ExistingTicket.Read();
        //            if (ExistingTicket.HasRows)
        //            {
        //                string Value = ExistingTicket[0].ToString();
        //                MySqlParameter[] BillingParam = new MySqlParameter[]
        //                {
        //                    new MySqlParameter("@CNNumber", model.CN),
        //                    new MySqlParameter("@clientId", model.AccountCode),
        //                    new MySqlParameter("@cityID", model.cityid)
        //                };
        //                var ExisitingCN = MySqlHelper.ExecuteReader(Sql_Helper.DBCon_Bill, "sp_CheckCN", CommandType.StoredProcedure, BillingParam);
        //                ExisitingCN.Read();
        //                if (ExisitingCN.HasRows)
        //                {
        //                    ExisitingCN.Close();
        //                    MySqlParameter[] ViaAPIPara = new MySqlParameter[]
        //                    {
        //                        new MySqlParameter("@TicketId", Value),
        //                        new MySqlParameter("@UserId", model.UserId),
        //                        new MySqlParameter("@UserName", model.Username),
        //                        new MySqlParameter("@Via", Convert.ToInt32(TicketViaType.COD_PORTAL)),
        //                        new MySqlParameter("@AccountCity", model.AccountCity),
        //                        new MySqlParameter("@AccountCityID", model.AccountCityID),
        //                        new MySqlParameter("@AccountCode", model.AccountCode),
        //                        new MySqlParameter("@AccountName", model.AccountName)
        //                    };
        //                    var queryStr = @"call lcs_cms.sp_InsertViaTicketAPI(@TicketId,@UserId,@UserName,@Via,@AccountCity,@AccountCityID,@AccountCode,@AccountName);";
        //                    var ResultVIAAPI = MySqlHelper.ExecuteReader(Sql_Helper.DBCon, queryStr, ViaAPIPara);
        //                    ResultVIAAPI.Close();
        //                    data.cnNumber = model.CN;
        //                    data.message = "Ticket already exist and has now been assigned to you. CN Number - " + model.CN;
        //                    data.ticketID = Value;

        //                }
        //                else
        //                {
        //                    ExisitingCN.Close();
        //                    data.cnNumber = model.CN;
        //                    data.message = "Ticket already exist against this CN - " + model.CN;
        //                    data.ticketID = Value;
        //                }
        //                return data;
        //            }
        //            ExistingTicket.Close();
        //            MySqlParameter[] insertPara = new MySqlParameter[]{
        //                    new MySqlParameter("@Cn_Number", model.CN),
        //                    new MySqlParameter("@Shipper", model.Shipper),
        //                    new MySqlParameter("@ShipperContact", model.ShipperContact),
        //                    new MySqlParameter("@ShipperAddress", model.ShipperAddress),
        //                    new MySqlParameter("@Consignee", model.Consignee),
        //                    new MySqlParameter("@ConsigneeContact", model.ConsigneeContact),
        //                    new MySqlParameter("@ConsigneeAddress", model.ConsigneeAddress),
        //                    new MySqlParameter("@ComplaintName", model.ComplaintContact),
        //                    new MySqlParameter("@ComplaintContact", model.ComplaintContact),
        //                    new MySqlParameter("@Origin", model.Origin),
        //                    new MySqlParameter("@Destination", model.Destination),
        //                    new MySqlParameter("@BookingDate", model.BookingDate),
        //                    new MySqlParameter("@Weight", model.Weight),
        //                    new MySqlParameter("@Pieces", model.Pieces),
        //                    new MySqlParameter("@Content", model.Content),
        //                    new MySqlParameter("@PriorityType", model.Priority),
        //                    new MySqlParameter("@RequestType", model.RequestType),
        //                    new MySqlParameter("@cityid", model.cityid),
        //                    new MySqlParameter("@ServiceType", model.ServiceType),
        //                    new MySqlParameter("@IsSendSMS", model.IsSendSMS),
        //                    new MySqlParameter("@LastStatus", model.LastStatus),
        //                    new MySqlParameter("@LastUpdatedOn", DateTime.Now),
        //                    new MySqlParameter("@LastUpdatedBy", model.LastUpdatedBy),
        //                    new MySqlParameter("@CreatedOn", DateTime.Now),
        //                    new MySqlParameter("@LastOpenDate", DateTime.Now),
        //                    new MySqlParameter("@CreatedBy", model.CreatedBy),
        //                    new MySqlParameter("@UserId", user.UserId),
        //                    new MySqlParameter("@LastRemarks", model.LastRemarks),
        //                    new MySqlParameter("@IssueType", model.IssueType),
        //                    new MySqlParameter("@IsActive", model.IsActive),
        //                    new MySqlParameter("@IsClosed", model.IsClosed),
        //                    new MySqlParameter("@BackOffBy", model.BackOffBy),
        //                    new MySqlParameter("@IsApi", model.IsApi),
        //                    new MySqlParameter("@OriginId", model.originId),
        //                    new MySqlParameter("@DestinationId", model.destinationId),
        //                    new MySqlParameter("@CODAmount", model.CODAmount),
        //                    new MySqlParameter("@NatureID", model.Nature),
        //                };
        //            string query = @"call lcs_cms.sp_CreateTicket(@Cn_Number,@Shipper,@ShipperContact,@ShipperAddress,@Consignee,@ConsigneeContact,@ConsigneeAddress,
        //                        @ComplaintName,@ComplaintContact,@Origin,@Destination,@BookingDate,@Weight,@Pieces,@Content,@PriorityType,@RequestType,@cityid,@ServiceType,@IsSendSMS,@LastStatus,@LastUpdatedOn,
        //                        @LastUpdatedBy,@CreatedOn,@LastOpenDate,@CreatedBy,@UserId,@LastRemarks,@IssueType,@IsActive,@IsClosed, @BackOffBy, @IsApi, @OriginId, @DestinationId, @CODAmount, @NatureID)";
        //            //var DBResult = MySqlHelper.ExecuteReader(DBCon, "lcs_cms.sp_CreateTicket", CommandType.StoredProcedure, insertPara);
        //            var DBResult = MySqlHelper.ExecuteReader(conn, query, insertPara);
        //            DBResult.Read();
        //            long TicketID = Convert.ToInt64(DBResult[0]);
        //            DBResult.Close();
        //            MySqlParameter[] insertDetailPara = new MySqlParameter[]{
        //                    new MySqlParameter("@TicketId", TicketID),
        //                    new MySqlParameter("@CurrentStatus", model.LastStatus),
        //                    new MySqlParameter("@CurrentRemarks", model.CurrentRemarks),
        //                    new MySqlParameter("@UpdatedDate", DateTime.Now),
        //                    new MySqlParameter("@UserId", user.UserId),
        //                    new MySqlParameter("@DocPath", model.DocPath),
        //                    new MySqlParameter("@IsActive", model.IsActive),
        //                    new MySqlParameter("@CreatedBy", model.CreatedBy),
        //                    new MySqlParameter("@isLastUpdate", true),
        //                    new MySqlParameter("@isVisible", model.IsVisible)
        //                };
        //            query = @"call lcs_cms.sp_InsertTicketDetail(@TicketId,@CurrentStatus,@CurrentRemarks,@UpdatedDate,@UserId,@DocPath,@IsActive,@CreatedBy,1,@isVisible);";
        //            var DBResultDetails = MySqlHelper.ExecuteReader(conn, query, insertDetailPara);
        //            DBResultDetails.Close();
        //            MySqlParameter[] insertVIAPara = new MySqlParameter[]{
        //                    new MySqlParameter("@TicketId", TicketID),
        //                    new MySqlParameter("@UserId", model.UserId),
        //                    new MySqlParameter("@UserName", model.Username),
        //                    new MySqlParameter("@Via", Convert.ToInt32(TicketViaType.COD_PORTAL)),
        //                    new MySqlParameter("@AccountCity", model.AccountCity),
        //                    new MySqlParameter("@AccountCityID", model.AccountCityID),
        //                    new MySqlParameter("@AccountCode", model.AccountCode),
        //                    new MySqlParameter("@AccountName", model.AccountName)
        //                };
        //            query = @"call lcs_cms.sp_InsertViaTicketAPI(@TicketId,@UserId,@UserName,@Via,@AccountCity,@AccountCityID,@AccountCode,@AccountName);";
        //            var DBResultVIAAPI = MySqlHelper.ExecuteReader(conn, query, insertVIAPara);
        //            DBResultVIAAPI.Close();
        //            DBTrans.Commit();

        //            data.message = "Ticket against CN - " + model.CN + " has been generated";
        //            data.ticketID = TicketID.ToString();
        //            data.cnNumber = model.CN;
        //            return data;

        //        }
        //        catch (Exception)
        //        {
        //            DBTrans.Rollback();
        //            throw;
        //        }
        //    }
        //}


    }


    //public class BankData {
    //    public List<BankFileUpload> BookingFileData { get; set; }
    //    public List<BankBooking> BankBookedList { get; set; }
    //}


    public enum TicketViaType
    {
        MRM = 1,
        COD_PORTAL = 2,
        CONSUMER_APP = 3,
        WHATSAPP = 4
    }
    static class CityType
    {
        public const string ORIGIN = "ORIGIN";
        public const string CURRENTCITY = "CURRENTCITY";
        public const string COMPLAINTCITY = "COMPLAINTCITY";
        public const string DELIVERYCITY = "DELIVERYCITY";
    }
    static class Assignation
    {
        public const string AUTO = "Auto";
        public const string DV = "DV";
        public const string AC = "AC";

    }

}
