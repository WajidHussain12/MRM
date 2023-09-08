using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{

    public class LovelineHelper
    {

        public List<LoveLine> isCNAvailable(string cn)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT cn_number FROM lcs_db.loveline_booking_head where cn_number = '" + cn + "' ";

                MySqlDataReader dr = command.ExecuteReader();

                List<LoveLine> lst = new List<LoveLine>();

                while (dr.Read())
                {
                    LoveLine tp = new LoveLine();
                    tp.cn_number = dr["cn_number"].ToString();
                    lst.Add(tp);

                }

                conn.Close();
                return lst;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        // New category validation
        public List<Category> isCategoryAvailable(string catg)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT category_name FROM lcs_db.loveline_category where category_name = '" + catg + "' ";

                MySqlDataReader dr = command.ExecuteReader();

                List<Category> lst = new List<Category>();

                while (dr.Read())
                {
                    Category tp = new Category();
                    tp.category_name = dr["category_name"].ToString();
                    lst.Add(tp);

                }

                conn.Close();
                return lst;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        // New product validation
        public List<LoveLine> isProductAvailable(string pcode)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "SELECT product_code FROM lcs_db.loveline_product where product_code = '" + pcode + "' ";

                MySqlDataReader dr = command.ExecuteReader();

                List<LoveLine> lst = new List<LoveLine>();

                while (dr.Read())
                {
                    LoveLine tp = new LoveLine();
                    tp.product_code = dr["product_code"].ToString();
                    lst.Add(tp);

                }

                conn.Close();
                return lst;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public LoveLine getOrderHeadByCN(string cn)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            MySqlDataReader dr = null;

            try
            {
                List<Product> lstProducts = new List<Product>();

                //For complete order List
                conn.Open();
                command.CommandText = @"SELECT * from lcs_db.loveline_booking_head where cn_number = '" + cn + "' ";
                dr = command.ExecuteReader();
                LoveLine lvn = new LoveLine();
                while (dr.Read())
                {
                    lvn.cn_number = dr["cn_number"].ToString();
                    lvn.shipper_name = dr["shipper_name"].ToString();
                    lvn.shipper_address = dr["shipper_address"].ToString();
                    lvn.shipper_contact_no = dr["shipper_contact_no"].ToString();
                    lvn.consignee_name = dr["consignee_name"].ToString();
                    lvn.consignee_address = dr["consignee_address"].ToString();
                    lvn.consignee_contact_no = dr["consignee_contact_no"].ToString();
                    lvn.origin_city_id = dr["origin_city_id"].ToString();
                    lvn.destination_city_id = dr["destination_city_id"].ToString();
                    lvn.booking_code = dr["booking_code"].ToString();
                    if (dr["booking_date"].ToString() != null)
                    {
                        DateTime bk_date = Convert.ToDateTime(dr["booking_date"].ToString());
                        lvn.booking_date = bk_date.Date.ToString("yyyy-MM-dd");
                    }
                    if (dr["delivery_date"].ToString() != null)
                    {
                        DateTime dlv_date = Convert.ToDateTime(dr["delivery_date"].ToString());
                        lvn.delivery_date = dlv_date.Date.ToString("yyyy-MM-dd");
                    }
                    lvn.status = dr["order_status"].ToString();
                    lvn.reason = dr["reason"].ToString();
                    lvn.message = dr["message"].ToString();
                    lvn.special_instruction = dr["special_instruction"].ToString();
                    lvn.user_id = dr["user_id"].ToString();
                    lvn.activity = dr["activity"].ToString();
                    lvn.lut = dr["lut"].ToString();

                    lvn.products = lstProducts;

                }
                conn.Close();

                return lvn;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public List<LoveLine> getLovelineOrder(string cn)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            MySqlDataReader dr = null;

            try
            {
                conn.Open();
                command.CommandText = @"SELECT lh.*,ld.product_code,ld.product_name,oc.city_name as origin_city, dc.city_name as destination_city FROM lcs_db.loveline_booking_head lh
                inner join lcs_db.loveline_booking_detail ld on lh.cn_number = ld.cn_number
                inner join lcs.city oc on lh.origin_city_id = oc.city_id
                inner join lcs.city dc on lh.destination_city_id = dc.city_id
                where lh.cn_number = '" + cn + "' ";
                dr = command.ExecuteReader();
                List<LoveLine> lst = new List<LoveLine>();
                while (dr.Read())
                {
                    LoveLine prd = new LoveLine();
                    prd.cn_number = dr["cn_number"].ToString();
                    prd.product_code = dr["product_code"].ToString();
                    prd.product_name = dr["product_name"].ToString();
                    prd.shipper_name = dr["shipper_name"].ToString();
                    prd.shipper_address = dr["shipper_address"].ToString();
                    prd.shipper_contact_no = dr["shipper_contact_no"].ToString();
                    prd.consignee_name = dr["consignee_name"].ToString();
                    prd.consignee_address = dr["consignee_address"].ToString();
                    prd.consignee_contact_no = dr["consignee_contact_no"].ToString();
                    prd.origin_city_id = dr["origin_city_id"].ToString();
                    prd.origin_city = dr["origin_city"].ToString();
                    prd.destination_city_id = dr["destination_city_id"].ToString();
                    prd.destination_city = dr["destination_city"].ToString();
                    prd.booking_code = dr["booking_code"].ToString();
                    if (dr["booking_date"].ToString() != null)
                    {
                        DateTime bk_date = Convert.ToDateTime(dr["booking_date"].ToString());
                        prd.booking_date = bk_date.Date.ToString("yyyy-MM-dd");
                    }
                    if (dr["delivery_date"].ToString() != null)
                    {
                        DateTime dlv_date = Convert.ToDateTime(dr["delivery_date"].ToString());
                        prd.delivery_date = dlv_date.Date.ToString("yyyy-MM-dd");
                    }
                    prd.status = dr["order_status"].ToString();
                    prd.message = dr["message"].ToString();
                    prd.special_instruction = dr["special_instruction"].ToString();
                    prd.user_id = dr["user_id"].ToString();
                    prd.activity = dr["activity"].ToString();
                    prd.lut = dr["lut"].ToString();

                    lst.Add(prd);

                }
                conn.Close();

                return lst;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public LoveLine getOrderDeailByCN(string cn)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            MySqlDataReader dr = null;

            try
            {
                List<Product> lstProducts = new List<Product>();
                //For products List
                conn.Open();
                command.CommandText = @"SELECT * FROM lcs_db.loveline_booking_detail ld where cn_number = '" + cn + "' ";
                dr = command.ExecuteReader();

                while (dr.Read())
                {
                    Product prd = new Product();
                    prd.ser = Convert.ToInt32(dr["ser"].ToString());
                    prd.cn_number = dr["cn_number"].ToString();
                    prd.product_code = dr["product_code"].ToString();
                    prd.product_name = dr["product_name"].ToString();
                    prd.category_id = Convert.ToInt32(dr["category_id"].ToString());
                    if (dr["delivery_date"].ToString() != null)
                    {
                        DateTime dlv_date = Convert.ToDateTime(dr["delivery_date"].ToString());
                        prd.delivery_date = dlv_date.Date.ToString("yyyy-MM-dd");
                    }
                    prd.user_id = dr["user_id"].ToString();
                    prd.activity = dr["activity"].ToString();
                    prd.lut = dr["lut"].ToString();

                    lstProducts.Add(prd);

                }
                conn.Close();

                //For complete order List
                conn.Open();
                command.CommandText = @"SELECT lh.*,oc.city_name as origin_city, dc.city_name as destination_city FROM lcs_db.loveline_booking_head lh
                                                                        inner join lcs_db.loveline_booking_detail ld on lh.cn_number = ld.cn_number
                                                                        inner join lcs.city oc on lh.origin_city_id = oc.city_id
                                                                        inner join lcs.city dc on lh.destination_city_id = dc.city_id
                                                                        where lh.cn_number = '" + cn + "' ";
                dr = command.ExecuteReader();
                LoveLine lvn = new LoveLine();
                while (dr.Read())
                {
                    lvn.cn_number = dr["cn_number"].ToString();
                    lvn.shipper_name = dr["shipper_name"].ToString();
                    lvn.shipper_address = dr["shipper_address"].ToString();
                    lvn.shipper_contact_no = dr["shipper_contact_no"].ToString();
                    lvn.consignee_name = dr["consignee_name"].ToString();
                    lvn.consignee_address = dr["consignee_address"].ToString();
                    lvn.consignee_contact_no = dr["consignee_contact_no"].ToString();
                    lvn.origin_city_id = dr["origin_city_id"].ToString();
                    lvn.origin_city = dr["origin_city"].ToString();
                    lvn.destination_city_id = dr["destination_city_id"].ToString();
                    lvn.destination_city = dr["destination_city"].ToString();
                    lvn.booking_code = dr["booking_code"].ToString();
                    if (dr["booking_date"].ToString() != null)
                    {
                        DateTime bk_date = Convert.ToDateTime(dr["booking_date"].ToString());
                        lvn.booking_date = bk_date.Date.ToString("yyyy-MM-dd");
                    }
                    if (dr["delivery_date"].ToString() != null)
                    {
                        DateTime dlv_date = Convert.ToDateTime(dr["delivery_date"].ToString());
                        lvn.delivery_date = dlv_date.Date.ToString("yyyy-MM-dd");
                    }
                    lvn.status = dr["order_status"].ToString();
                    lvn.reason = dr["reason"].ToString();
                    lvn.message = dr["message"].ToString();
                    lvn.special_instruction = dr["special_instruction"].ToString();
                    lvn.user_id = dr["user_id"].ToString();
                    lvn.activity = dr["activity"].ToString();
                    lvn.lut = dr["lut"].ToString();

                    lvn.products = lstProducts;

                }
                conn.Close();

                return lvn;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public List<Category> getLovelineCategories()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            MySqlDataReader dr = null;

            try
            {
                conn.Open();
                command.CommandText = @"SELECT * FROM lcs_db.loveline_category order by category_name ";
                dr = command.ExecuteReader();
                List<Category> lst = new List<Category>();
                while (dr.Read())
                {
                    Category ctg = new Category();
                    ctg.category_id = Convert.ToInt32(dr["category_id"].ToString());
                    ctg.category_name = dr["category_name"].ToString();
                    lst.Add(ctg);

                }
                conn.Close();

                return lst;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }



        public List<Reasons> getLovelineReasons()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            MySqlDataReader dr = null;

            try
            {
                conn.Open();
                command.CommandText = @"SELECT * FROM lcs_db.reasons order by reason ";
                dr = command.ExecuteReader();
                List<Reasons> lst = new List<Reasons>();
                while (dr.Read())
                {
                    Reasons rs = new Reasons();
                    rs.R_Code = Convert.ToInt32(dr["R_Code"].ToString());
                    rs.Reason = dr["Reason"].ToString();
                    lst.Add(rs);

                }
                conn.Close();

                return lst;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public List<Product> getLovelineProducts()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            MySqlDataReader dr = null;

            try
            {
                conn.Open();
                command.CommandText = @"SELECT * FROM lcs_db.loveline_product p order by category, product_code ";
                dr = command.ExecuteReader();
                List<Product> lst = new List<Product>();
                while (dr.Read())
                {
                    Product prd = new Product();
                    prd.product_id = Convert.ToInt32(dr["product_id"].ToString());
                    prd.product_code = dr["product_code"].ToString();
                    prd.product_name = dr["product_name"].ToString();
                    prd.category_id = Convert.ToInt32(dr["category_id"].ToString());
                    prd.category = dr["category"].ToString();

                    lst.Add(prd);

                }
                conn.Close();

                return lst;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public List<Product> getProductsByCN(string cn)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();
            MySqlDataReader dr = null;

            try
            {
                conn.Open();
                command.CommandText = @"SELECT p.product_code,p.product_name,p.category,ld.* FROM lcs_db.loveline_product p
                                                                    left join lcs_db.loveline_booking_detail ld on p.product_code = ld.product_code and ld.cn_number = '" + cn + "' ";
                dr = command.ExecuteReader();
                List<Product> lst = new List<Product>();
                while (dr.Read())
                {
                    Product prd = new Product();
                    //if (dr["ser"].ToString() != null)
                    //{
                    //    prd.ser = Convert.ToInt32(dr["ser"].ToString());
                    //}               
                    prd.cn_number = dr["cn_number"].ToString();
                    prd.product_code = dr["product_code"].ToString();
                    prd.product_name = dr["product_name"].ToString();
                    prd.category = dr["category"].ToString();

                    lst.Add(prd);

                }
                conn.Close();

                return lst;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public List<City> getAllCities()
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                conn.Open();
                command.CommandText = "select * from lcs.city  order by City_Name";

                MySqlDataReader dr = command.ExecuteReader();

                List<City> lstBooking = new List<City>();
                while (dr.Read())
                {
                    City bk = new City();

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


        //Add NEw Order
        public bool AddLovelineOrder(LoveLine s)
        {
            int Result = 0;
            long lut = (long)(DateTime.Now - new DateTime(1970, 1, 1)).TotalMilliseconds;
            try
            {
                MySqlConnection conn = new MySqlConnection(globalVariables.connString);
                MySqlCommand command = conn.CreateCommand();  //new MySqlCommand("insertUser", con)
                MySqlTransaction tr = null;
                try
                {
                    conn.Open();
                    command.CommandText = "insert into lcs_db.loveline_booking_head (cn_number,shipper_name,shipper_address, shipper_contact_no, consignee_name, consignee_address, consignee_contact_no,origin_city_id,destination_city_id,booking_code,booking_date,delivery_date,order_status, reason, message,special_instruction,user_id,activity,lut)" +
                                                                                                   "values(@cn_number, @shipper_name,@shipper_address, @shipper_contact_no, @consignee_name, @consignee_address, @consignee_contact_no,@origin_city_id,@destination_city_id,@booking_code,curdate(),@delivery_date,@order_status,@reason,@message,@special_instruction,@user_id,NOW(),@lut)";

                    command.Parameters.AddWithValue("@cn_number", s.cn_number.ToUpper());
                    //command.Parameters.AddWithValue("@product_code", s.product_code);
                    //command.Parameters.AddWithValue("@product_name", s.product_name.ToUpper());
                    command.Parameters.AddWithValue("@shipper_name", s.shipper_name.ToUpper());
                    command.Parameters.AddWithValue("@shipper_address", (!string.IsNullOrEmpty(s.shipper_address)) ? s.shipper_address.ToUpper() : "");
                    command.Parameters.AddWithValue("@shipper_contact_no", s.shipper_contact_no.ToUpper());
                    command.Parameters.AddWithValue("@consignee_name", s.consignee_name.ToUpper());
                    command.Parameters.AddWithValue("@consignee_address", (!string.IsNullOrEmpty(s.consignee_address)) ? s.consignee_address.ToUpper() : "");
                    command.Parameters.AddWithValue("@consignee_contact_no", s.consignee_contact_no.ToUpper());
                    command.Parameters.AddWithValue("@origin_city_id", s.origin_city_id.ToUpper());
                    command.Parameters.AddWithValue("@destination_city_id", s.destination_city_id.ToUpper());
                    command.Parameters.AddWithValue("@booking_code", s.booking_code.ToUpper());
                    command.Parameters.AddWithValue("@delivery_date", s.delivery_date.ToUpper());
                    command.Parameters.AddWithValue("@order_status", 1);
                    command.Parameters.AddWithValue("@reason", "");
                    command.Parameters.AddWithValue("@message", (!string.IsNullOrEmpty(s.message)) ? s.message.ToUpper() : "");
                    command.Parameters.AddWithValue("@special_instruction", (!string.IsNullOrEmpty(s.special_instruction)) ? s.special_instruction.ToUpper() : "");
                    command.Parameters.AddWithValue("@user_id", s.user_id);
                    command.Parameters.AddWithValue("@lut", lut);

                    Result = command.ExecuteNonQuery();

                    conn.Close();

                    if (Result > 0)
                    {
                        conn.Open();
                        foreach (var item in s.products)
                        {
                            //command.CommandType = CommandType.StoredProcedure;
                            command.CommandText = "insert into lcs_db.loveline_booking_detail (cn_number, product_code ,product_name,category_id, delivery_date,user_id,lut)" +
                                                                                                           "values('" + item.cn_number.ToUpper() + "','" + item.product_code + "','" + item.product_name.ToUpper() + "','" + item.category_id + "','" + item.delivery_date.ToUpper() + "', '" + item.user_id.ToUpper() + "'," + lut + ")";
                            //command.Parameters.AddWithValue("@cn", item.cn_number.ToUpper());
                            //command.Parameters.AddWithValue("@prod_code", item.product_code);
                            //command.Parameters.AddWithValue("@prod_name", item.product_name.ToUpper());
                            //command.Parameters.AddWithValue("@categ", item.category.ToUpper());
                            //command.Parameters.AddWithValue("@deliverydate", item.delivery_date.ToUpper());
                            //command.Parameters.AddWithValue("@userid", item.user_id);
                            //command.Parameters.AddWithValue("@lt", lut);
                            Result = command.ExecuteNonQuery();
                        }
                        conn.Close();
                    }


                    if (Result <= 0)
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }

                }
                catch (Exception ex)
                {

                    throw ex;
                }


            }

            catch (Exception ex)
            {
                throw ex;
            }
        }


        //Update orer
        public bool UpdateLovelineOrder(LoveLine s)
        {
            int Result = 0;
            long lut = (long)(DateTime.Now - new DateTime(1970, 1, 1)).TotalMilliseconds;
            try
            {
                MySqlConnection conn = new MySqlConnection(globalVariables.connString);
                MySqlCommand command = conn.CreateCommand();  //new MySqlCommand("insertUser", con)
                MySqlTransaction tr = null;
                try
                {
                                                       
                    conn.Open();
                    command.CommandText = "Update lcs_db.loveline_booking_head " +
                       "Set shipper_name = '" + s.shipper_name.ToUpper() + "',shipper_address='" + s.shipper_address.ToUpper() + "', shipper_contact_no='" + s.shipper_contact_no + "', consignee_name='" + s.consignee_name.ToUpper() + "', " +
                       " consignee_address= '" + s.consignee_address.ToUpper() + "', consignee_contact_no= '" + s.consignee_contact_no + "',origin_city_id='" + s.origin_city_id + "',destination_city_id='" + s.destination_city_id + "',booking_code= '" + s.booking_code + "', " +
                       " booking_date = curdate(),delivery_date= '" + s.delivery_date + "',order_status= '" + s.status + "',reason= '" + s.reason + "',message= '" + s.message.ToUpper() + "',special_instruction = '" + s.special_instruction.ToUpper() + "',user_id= '" + s.user_id + "',activity = NOW(),lut=" + lut + " " +
                        " Where cn_number ='" + s.cn_number + "' ";
                    Result = command.ExecuteNonQuery();
                    conn.Close();

                    if (s.status == "1") //only for edit order (skip for pending & delivered)
                    {
                        if (Result > 0)
                        {
                            conn.Open();
                            command.CommandText = "delete From lcs_db.loveline_booking_detail where cn_number = '" + s.cn_number + "' ";
                            Result = command.ExecuteNonQuery();
                            conn.Close();

                            if (Result > 0)
                            {
                                conn.Open();
                                foreach (var item in s.products)
                                {
                                    //command.CommandType = CommandType.StoredProcedure;
                                    command.CommandText = "insert into lcs_db.loveline_booking_detail (cn_number, product_code ,product_name,category_id, delivery_date,user_id,lut)" +
                                                                                                                   "values('" + item.cn_number.ToUpper() + "','" + item.product_code + "','" + item.product_name.ToUpper() + "'," + item.category_id + ",'" + item.delivery_date.ToUpper() + "', '" + item.user_id.ToUpper() + "'," + lut + ")";
                                    Result = command.ExecuteNonQuery();
                                }
                                conn.Close();
                            }
                        }
                    }


                    if (Result <= 0)
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }

                }
                catch (Exception ex)
                {
                    throw ex;
                }


            }

            catch (Exception ex)
            {
                throw ex;
            }
        }



        //Add NEw Category
        public bool AddLovelineCategory(Category s)
        {
            int Result = 0;
            long lut = (long)(DateTime.Now - new DateTime(1970, 1, 1)).TotalMilliseconds;
            try
            {
                MySqlConnection conn = new MySqlConnection(globalVariables.connString);
                MySqlCommand command = conn.CreateCommand();  //new MySqlCommand("insertUser", con)

                conn.Open();
                command.CommandText = "insert into lcs_db.loveline_category (category_name, activity)" +
                                                                                               "values(@category_name, NOW())";

                command.Parameters.AddWithValue("@category_name", s.category_name.ToString().ToUpper());


                Result = command.ExecuteNonQuery();

                conn.Close();

                if (Result <= 0)
                {
                    return false;
                }
                else
                {
                    return true;
                }

            }

            catch (Exception ex)
            {
                throw ex;
            }
        }


        //Update Category
        public bool UpdateLovelineCategory(Category s)
        {
            int Result = 0;
            long lut = (long)(DateTime.Now - new DateTime(1970, 1, 1)).TotalMilliseconds;
            try
            {
                MySqlConnection conn = new MySqlConnection(globalVariables.connString);
                MySqlCommand command = conn.CreateCommand();  //new MySqlCommand("insertUser", con)

                conn.Open();
                command.CommandText = "Update lcs_db.loveline_category Set category_name = '" + s.category_name.ToUpper() + "', activity = NOW() Where category_id = " + s.category_id + " ";

                Result = command.ExecuteNonQuery();

                conn.Close();

                if (Result <= 0)
                {
                    return false;
                }
                else
                {
                    return true;
                }

            }

            catch (Exception ex)
            {
                throw ex;
            }
        }




        //Add NEw Product
        public bool AddLovelineProduct(Product s)
        {
            int Result = 0;
            long lut = (long)(DateTime.Now - new DateTime(1970, 1, 1)).TotalMilliseconds;
            try
            {
                MySqlConnection conn = new MySqlConnection(globalVariables.connString);
                MySqlCommand command = conn.CreateCommand();  //new MySqlCommand("insertUser", con)

                conn.Open();
                command.CommandText = "insert into lcs_db.loveline_product (product_code,product_name,category_id,category, activity)" +
                                                                                                   "values(@product_code, @product_name,@category_id,@category, NOW())";

                command.Parameters.AddWithValue("@product_code", s.product_code.ToString().ToUpper());
                command.Parameters.AddWithValue("@product_name", s.product_name.ToUpper());
                command.Parameters.AddWithValue("@category_id", s.category_id);
                command.Parameters.AddWithValue("@category", s.category.ToUpper());


                Result = command.ExecuteNonQuery();

                conn.Close();

                if (Result <= 0)
                {
                    return false;
                }
                else
                {
                    return true;
                }

            }

            catch (Exception ex)
            {
                throw ex;
            }
        }


        //Update Product
        public bool UpdateLovelineProduct(Product s)
        {
            int Result = 0;
            long lut = (long)(DateTime.Now - new DateTime(1970, 1, 1)).TotalMilliseconds;
            try
            {
                MySqlConnection conn = new MySqlConnection(globalVariables.connString);
                MySqlCommand command = conn.CreateCommand();  //new MySqlCommand("insertUser", con)

                conn.Open();
                command.CommandText = "Update lcs_db.loveline_product Set product_code = '" + s.product_code.ToUpper() + "',product_name = '" + s.product_name.ToUpper() + "',category_id = '" + s.category_id + "',category = '" + s.category.ToUpper() + "', activity = NOW() Where product_id = " + s.product_id + " ";

                Result = command.ExecuteNonQuery();

                conn.Close();

                if (Result <= 0)
                {
                    return false;
                }
                else
                {
                    return true;
                }

            }

            catch (Exception ex)
            {
                throw ex;
            }
        }





        /******* Total Rows (Loveline) ******/
        public int totalLovelineRows(string filter, string filter_by, string search)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                //var offset = (15 * page) - 15;
                //var limt = offset + 15;
                //var pageSize = 15;
                int totalRows = 0;
                conn.Open();

                if (filter != "" && filter_by != "" && search != "")
                {
                    command.CommandText = "SELECT  count(cn_number) as Total_Rows,oc.city_name as origin_city, dc.city_name as destination_city FROM lcs_db.loveline_booking_head lh " +
                         "  inner join lcs.city oc on lh.origin_city_id = oc.city_id " +
                                                                     "  inner join lcs.city dc on lh.destination_city_id = dc.city_id " +
                        " WHERE lh.order_status != '2' and  (" + filter + " = '" + filter_by + "') and   ( lh.cn_number like '%" + search + "%' or  lh.shipper_name like '%" + search + "%' or  lh.shipper_contact_no like '%" + search + "%' or  lh.consignee_name like '%" + search + "%' or  lh.consignee_contact_no like '%" + search + "%' or  oc.city_name like '%" + search + "%' or  dc.city_name like '%" + search + "%' or  lh.booking_date like '%" + search + "%' or  lh.delivery_date like '%" + search + "%' or  lh.message like '%" + search + "%')  ";
                }
                else if (filter != "" && filter_by != "" && search == "")
                {
                    command.CommandText = "SELECT   count(cn_number) as Total_Rows,oc.city_name as origin_city, dc.city_name as destination_city FROM lcs_db.loveline_booking_head lh " +
                         "  inner join lcs.city oc on lh.origin_city_id = oc.city_id " +
                                                                     "  inner join lcs.city dc on lh.destination_city_id = dc.city_id " +
                        " where lh.order_status != '2' and   (" + filter + " = '" + filter_by + "')  ";
                }
                else if (filter == "" && filter_by == "" && search != "")
                {
                    command.CommandText = "SELECT   count(cn_number) as Total_Rows FROM lcs_db.loveline_booking_head lh " +
                         "  inner join lcs.city oc on lh.origin_city_id = oc.city_id " +
                                                                     "  inner join lcs.city dc on lh.destination_city_id = dc.city_id " +
                                                                  "  Where lh.order_status != '2' and  ( lh.cn_number like '%" + search + "%' or  lh.shipper_name like '%" + search + "%' or  lh.shipper_contact_no like '%" + search + "%' or  lh.consignee_name like '%" + search + "%' or  lh.consignee_contact_no like '%" + search + "%' or  oc.city_name like '%" + search + "%' or  dc.city_name like '%" + search + "%' or  lh.booking_date like '%" + search + "%' or  lh.delivery_date like '%" + search + "%' or  lh.message like '%" + search + "%')  ";
                }
                else
                {
                    command.CommandText = "SELECT  count(cn_number) as Total_Rows FROM lcs_db.loveline_booking_head lh " +
                                                                     "  inner join lcs.city oc on lh.origin_city_id = oc.city_id " +
                                                                     "  inner join lcs.city dc on lh.destination_city_id = dc.city_id where lh.order_status != '2' ";
                }


                MySqlDataReader dr = command.ExecuteReader();
                int totalrwos = 0;
                //List<ShipmentType> lstShipmentTypes = new List<ShipmentType>();
                while (dr.Read())
                {
                    totalrwos = Convert.ToInt32(dr["Total_Rows"].ToString());

                }

                conn.Close();

                return totalrwos;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }



        /****(Love Line)***/
        public List<LoveLine> filterSearchLoveline(string filter, string filter_by, string search, int page)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                var offset = (50 * page) - 50;
                var limt = offset + 50;
                var pageSize = 50;
                int totalRows = 0;
                conn.Open();

                if (filter != "" && filter_by != "" && search != "")
                {
                    command.CommandText = "SELECT lh.*,oc.city_name as origin_city, dc.city_name as destination_city, GROUP_CONCAT(p.product_name  SEPARATOR ', ') AS products  FROM lcs_db.loveline_booking_head  lh " +
                                                                     "  inner join lcs_db.loveline_booking_detail p on lh.cn_number = p.cn_number " +
                                                                     "  inner join lcs.city oc on lh.origin_city_id = oc.city_id " +
                                                                     "  inner join lcs.city dc on lh.destination_city_id = dc.city_id " +
                                                                     " WHERE lh.order_status != '2' and  (" + filter + " = '" + filter_by + "') and  ( lh.cn_number like '%" + search + "%' or  lh.shipper_name like '%" + search + "%' or  lh.shipper_contact_no like '%" + search + "%' or  lh.consignee_name like '%" + search + "%' or  lh.consignee_contact_no like '%" + search + "%' or  oc.city_name like '%" + search + "%' or  dc.city_name like '%" + search + "%' or  lh.booking_date like '%" + search + "%' or  lh.delivery_date like '%" + search + "%' or  lh.message like '%" + search + "%')  " +
                                                                     "  group by lh.cn_number  order by lh.activity desc LIMIT " + pageSize + " OFFSET " + offset;

                }
                else if (filter != "" && filter_by != "" && search == "")
                {
                    command.CommandText = "SELECT lh.*,oc.city_name as origin_city, dc.city_name as destination_city, GROUP_CONCAT(p.product_name  SEPARATOR ', ') AS products  FROM lcs_db.loveline_booking_head  lh " +
                                                                     "  inner join lcs_db.loveline_booking_detail p on lh.cn_number = p.cn_number " +
                                                                     "  inner join lcs.city oc on lh.origin_city_id = oc.city_id " +
                                                                     "  inner join lcs.city dc on lh.destination_city_id = dc.city_id " +
                                                                    " WHERE lh.order_status != '2' and   (" + filter + " = '" + filter_by + "') " +
                                                                    " group by lh.cn_number  order by lh.activity desc LIMIT " + pageSize + " OFFSET " + offset;

                }
                else if (filter == "" && filter_by == "" && search != "")
                {
                    command.CommandText = "SELECT lh.*,oc.city_name as origin_city, dc.city_name as destination_city, GROUP_CONCAT(p.product_name  SEPARATOR ', ') AS products  FROM lcs_db.loveline_booking_head  lh " +
                                                                     "  inner join lcs_db.loveline_booking_detail p on lh.cn_number = p.cn_number " +
                                                                     "  inner join lcs.city oc on lh.origin_city_id = oc.city_id " +
                                                                     "  inner join lcs.city dc on lh.destination_city_id = dc.city_id " +
                                                                     " WHERE lh.order_status != '2' and  ( lh.cn_number like '%" + search + "%' or  lh.shipper_name like '%" + search + "%' or  lh.shipper_contact_no like '%" + search + "%' or  lh.consignee_name like '%" + search + "%' or  lh.consignee_contact_no like '%" + search + "%' or  oc.city_name like '%" + search + "%' or  dc.city_name like '%" + search + "%' or  lh.booking_date like '%" + search + "%' or  lh.delivery_date like '%" + search + "%' or  lh.message like '%" + search + "%')  " +
                                                                     " group by lh.cn_number order by lh.activity desc LIMIT " + pageSize + " OFFSET " + offset;
                }
                else
                {
                    command.CommandText = @"SELECT lh.*,oc.city_name as origin_city, dc.city_name as destination_city, GROUP_CONCAT(p.product_name  SEPARATOR ', ') AS products  FROM lcs_db.loveline_booking_head  lh
                                                                        inner join lcs_db.loveline_booking_detail p on lh.cn_number = p.cn_number
                                                                        inner join lcs.city oc on lh.origin_city_id = oc.city_id
                                                                        inner join lcs.city dc on lh.destination_city_id = dc.city_id WHERE lh.order_status != '2' 
                                                                        group by lh.cn_number
                                                                        order by lh.activity desc LIMIT " + pageSize + " OFFSET " + offset;
                }

                MySqlDataReader dr = command.ExecuteReader();

                var count = 1;
                int totalrwos = 0;

                List<LoveLine> lst = new List<LoveLine>();
                while (dr.Read())
                {
                    LoveLine s = new LoveLine();

                    s.cn_number = dr["cn_number"].ToString();
                    s.shipper_name = dr["shipper_name"].ToString();
                    s.shipper_address = dr["shipper_address"].ToString(); //concat result
                    s.shipper_contact_no = dr["shipper_contact_no"].ToString();
                    s.consignee_name = dr["consignee_name"].ToString();
                    s.consignee_address = dr["consignee_address"].ToString();
                    s.consignee_contact_no = dr["consignee_contact_no"].ToString();
                    s.origin_city = dr["origin_city"].ToString();
                    s.destination_city = dr["destination_city"].ToString();
                    s.product_name = dr["products"].ToString();
                    s.booking_code = dr["booking_code"].ToString();
                    if (dr["booking_date"].ToString() != null)
                    {
                        DateTime bk_date = Convert.ToDateTime(dr["booking_date"].ToString());
                        s.booking_date = bk_date.Date.ToString("yyyy-MM-dd");
                    }
                    if (dr["delivery_date"].ToString() != null)
                    {
                        DateTime dlv_date = Convert.ToDateTime(dr["delivery_date"].ToString());
                        s.delivery_date = dlv_date.Date.ToString("yyyy-MM-dd");
                    }
                    if (dr["order_status"].ToString() != null)
                    {
                        //int sts = Convert.ToInt32(dr["order_status"].ToString());
                        //if (sts == 1)
                        //{
                        //    s.status = "New";
                        //}
                        //else if (sts == 2)
                        //{
                        //    s.status = "Pending";
                        //}
                        s.status = dr["order_status"].ToString();
                    }
                    if (dr["reason"].ToString() != null)
                    {
                        s.reason = dr["reason"].ToString();
                    }
                    s.message = dr["message"].ToString();
                    s.user_id = dr["user_id"].ToString();
                    s.activity = dr["activity"].ToString();
                    s.lut = dr["lut"].ToString();

                    lst.Add(s);


                }

                conn.Close();

                return lst;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }





        /******* Total Rows (Delived) ******/
        public int totalOrderDeliveredRows(string filter, string filter_by, string search)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                //var offset = (15 * page) - 15;
                //var limt = offset + 15;
                //var pageSize = 15;
                int totalRows = 0;
                conn.Open();

                if (filter != "" && filter_by != "" && search != "")
                {
                    command.CommandText = "SELECT  count(cn_number) as Total_Rows,oc.city_name as origin_city, dc.city_name as destination_city FROM lcs_db.loveline_booking_head lh " +
                         "  inner join lcs.city oc on lh.origin_city_id = oc.city_id " +
                                                                     "  inner join lcs.city dc on lh.destination_city_id = dc.city_id " +
                        " WHERE lh.order_status = '2' and  (" + filter + " = '" + filter_by + "') and   ( lh.cn_number like '%" + search + "%' or  lh.shipper_name like '%" + search + "%' or  lh.shipper_contact_no like '%" + search + "%' or  lh.consignee_name like '%" + search + "%' or  lh.consignee_contact_no like '%" + search + "%' or  oc.city_name like '%" + search + "%' or  dc.city_name like '%" + search + "%' or  lh.booking_date like '%" + search + "%' or  lh.delivery_date like '%" + search + "%' or  lh.message like '%" + search + "%')  ";
                }
                else if (filter != "" && filter_by != "" && search == "")
                {
                    command.CommandText = "SELECT   count(cn_number) as Total_Rows,oc.city_name as origin_city, dc.city_name as destination_city FROM lcs_db.loveline_booking_head lh " +
                         "  inner join lcs.city oc on lh.origin_city_id = oc.city_id " +
                                                                     "  inner join lcs.city dc on lh.destination_city_id = dc.city_id " +
                        " where lh.order_status = '2' and   (" + filter + " = '" + filter_by + "')  ";
                }
                else if (filter == "" && filter_by == "" && search != "")
                {
                    command.CommandText = "SELECT   count(cn_number) as Total_Rows FROM lcs_db.loveline_booking_head lh " +
                         "  inner join lcs.city oc on lh.origin_city_id = oc.city_id " +
                                                                     "  inner join lcs.city dc on lh.destination_city_id = dc.city_id " +
                                                                  "  Where lh.order_status = '2' and  ( lh.cn_number like '%" + search + "%' or  lh.shipper_name like '%" + search + "%' or  lh.shipper_contact_no like '%" + search + "%' or  lh.consignee_name like '%" + search + "%' or  lh.consignee_contact_no like '%" + search + "%' or  oc.city_name like '%" + search + "%' or  dc.city_name like '%" + search + "%' or  lh.booking_date like '%" + search + "%' or  lh.delivery_date like '%" + search + "%' or  lh.message like '%" + search + "%')  ";
                }
                else
                {
                    command.CommandText = "SELECT  count(cn_number) as Total_Rows FROM lcs_db.loveline_booking_head lh " +
                                                                     "  inner join lcs.city oc on lh.origin_city_id = oc.city_id " +
                                                                     "  inner join lcs.city dc on lh.destination_city_id = dc.city_id where lh.order_status = '2' ";
                }


                MySqlDataReader dr = command.ExecuteReader();
                int totalrwos = 0;
                //List<ShipmentType> lstShipmentTypes = new List<ShipmentType>();
                while (dr.Read())
                {
                    totalrwos = Convert.ToInt32(dr["Total_Rows"].ToString());

                }

                conn.Close();

                return totalrwos;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }



        /****(Love Line Order delivered)***/
        public List<LoveLine> filterSearchOrderDelivered(string filter, string filter_by, string search, int page)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                var offset = (50 * page) - 50;
                var limt = offset + 50;
                var pageSize = 50;
                int totalRows = 0;
                conn.Open();

                if (filter != "" && filter_by != "" && search != "")
                {
                    command.CommandText = "SELECT lh.*,oc.city_name as origin_city, dc.city_name as destination_city, GROUP_CONCAT(p.product_name  SEPARATOR ', ') AS products  FROM lcs_db.loveline_booking_head  lh " +
                                                                     "  inner join lcs_db.loveline_booking_detail p on lh.cn_number = p.cn_number " +
                                                                     "  inner join lcs.city oc on lh.origin_city_id = oc.city_id " +
                                                                     "  inner join lcs.city dc on lh.destination_city_id = dc.city_id " +
                                                                     " WHERE lh.order_status = '2' and  (" + filter + " = '" + filter_by + "') and  ( lh.cn_number like '%" + search + "%' or  lh.shipper_name like '%" + search + "%' or  lh.shipper_contact_no like '%" + search + "%' or  lh.consignee_name like '%" + search + "%' or  lh.consignee_contact_no like '%" + search + "%' or  oc.city_name like '%" + search + "%' or  dc.city_name like '%" + search + "%' or  lh.booking_date like '%" + search + "%' or  lh.delivery_date like '%" + search + "%' or  lh.message like '%" + search + "%')  " +
                                                                     "  group by lh.cn_number  order by lh.activity desc LIMIT " + pageSize + " OFFSET " + offset;

                }
                else if (filter != "" && filter_by != "" && search == "")
                {
                    command.CommandText = "SELECT lh.*,oc.city_name as origin_city, dc.city_name as destination_city, GROUP_CONCAT(p.product_name  SEPARATOR ', ') AS products  FROM lcs_db.loveline_booking_head  lh " +
                                                                     "  inner join lcs_db.loveline_booking_detail p on lh.cn_number = p.cn_number " +
                                                                     "  inner join lcs.city oc on lh.origin_city_id = oc.city_id " +
                                                                     "  inner join lcs.city dc on lh.destination_city_id = dc.city_id " +
                                                                    " WHERE lh.order_status = '2' and   (" + filter + " = '" + filter_by + "') " +
                                                                    " group by lh.cn_number  order by lh.activity desc LIMIT " + pageSize + " OFFSET " + offset;

                }
                else if (filter == "" && filter_by == "" && search != "")
                {
                    command.CommandText = "SELECT lh.*,oc.city_name as origin_city, dc.city_name as destination_city, GROUP_CONCAT(p.product_name  SEPARATOR ', ') AS products  FROM lcs_db.loveline_booking_head  lh " +
                                                                     "  inner join lcs_db.loveline_booking_detail p on lh.cn_number = p.cn_number " +
                                                                     "  inner join lcs.city oc on lh.origin_city_id = oc.city_id " +
                                                                     "  inner join lcs.city dc on lh.destination_city_id = dc.city_id " +
                                                                     " WHERE lh.order_status = '2' and  ( lh.cn_number like '%" + search + "%' or  lh.shipper_name like '%" + search + "%' or  lh.shipper_contact_no like '%" + search + "%' or  lh.consignee_name like '%" + search + "%' or  lh.consignee_contact_no like '%" + search + "%' or  oc.city_name like '%" + search + "%' or  dc.city_name like '%" + search + "%' or  lh.booking_date like '%" + search + "%' or  lh.delivery_date like '%" + search + "%' or  lh.message like '%" + search + "%')  " +
                                                                     " group by lh.cn_number order by lh.activity desc LIMIT " + pageSize + " OFFSET " + offset;
                }
                else
                {
                    command.CommandText = @"SELECT lh.*,oc.city_name as origin_city, dc.city_name as destination_city, GROUP_CONCAT(p.product_name  SEPARATOR ', ') AS products  FROM lcs_db.loveline_booking_head  lh
                                                                        inner join lcs_db.loveline_booking_detail p on lh.cn_number = p.cn_number
                                                                        inner join lcs.city oc on lh.origin_city_id = oc.city_id
                                                                        inner join lcs.city dc on lh.destination_city_id = dc.city_id WHERE lh.order_status = '2' 
                                                                        group by lh.cn_number
                                                                        order by lh.activity desc LIMIT " + pageSize + " OFFSET " + offset;
                }

                MySqlDataReader dr = command.ExecuteReader();

                var count = 1;
                int totalrwos = 0;

                List<LoveLine> lst = new List<LoveLine>();
                while (dr.Read())
                {
                    LoveLine s = new LoveLine();

                    s.cn_number = dr["cn_number"].ToString();
                    s.shipper_name = dr["shipper_name"].ToString();
                    s.shipper_address = dr["shipper_address"].ToString(); //concat result
                    s.shipper_contact_no = dr["shipper_contact_no"].ToString();
                    s.consignee_name = dr["consignee_name"].ToString();
                    s.consignee_address = dr["consignee_address"].ToString();
                    s.consignee_contact_no = dr["consignee_contact_no"].ToString();
                    s.origin_city = dr["origin_city"].ToString();
                    s.destination_city = dr["destination_city"].ToString();
                    s.product_name = dr["products"].ToString();
                    s.booking_code = dr["booking_code"].ToString();
                    if (dr["booking_date"].ToString() != null)
                    {
                        DateTime bk_date = Convert.ToDateTime(dr["booking_date"].ToString());
                        s.booking_date = bk_date.Date.ToString("yyyy-MM-dd");
                    }
                    if (dr["delivery_date"].ToString() != null)
                    {
                        DateTime dlv_date = Convert.ToDateTime(dr["delivery_date"].ToString());
                        s.delivery_date = dlv_date.Date.ToString("yyyy-MM-dd");
                    }
                    if (dr["order_status"].ToString() != null)
                    {
                        //int sts = Convert.ToInt32(dr["order_status"].ToString());
                        //if (sts == 1)
                        //{
                        //    s.status = "New";
                        //}
                        //else if (sts == 2)
                        //{
                        //    s.status = "Pending";
                        //}
                        s.status = dr["order_status"].ToString();
                    }
                    if (dr["reason"].ToString() != null)
                    {
                        s.reason = dr["reason"].ToString();
                    }
                    s.message = dr["message"].ToString();
                    s.user_id = dr["user_id"].ToString();
                    s.activity = dr["activity"].ToString();
                    s.lut = dr["lut"].ToString();

                    lst.Add(s);


                }

                conn.Close();

                return lst;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }




        /****(Love Line Products)***/
        public List<Product> filterSearchLovelineProducts(string filter, string filter_by, string search)
        {
            MySqlConnection conn = new MySqlConnection(globalVariables.connString);
            MySqlCommand command = conn.CreateCommand();

            try
            {
                //var offset = (50 * page) - 50;
                //var limt = offset + 50;
                //var pageSize = 50;
                //int totalRows = 0;
                conn.Open();

                if (filter != "" && filter_by != "" && search != "")
                {
                    command.CommandText = @"SELECT * FROM lcs_db.loveline_product p 
                                                                     WHERE (" + filter + " = '" + filter_by + "') and  ( product_code like '%" + search + "%' or  product_name like '%" + search + "%' or  category like '%" + search + "%' )  order by category, product_code ";

                }
                else if (filter != "" && filter_by != "" && search == "")
                {
                    command.CommandText = @"SELECT * FROM lcs_db.loveline_product p 
                                                                       WHERE  (" + filter + " = '" + filter_by + "')  order by category, product_code ";

                }
                else if (filter == "" && filter_by == "" && search != "")
                {
                    command.CommandText = @"SELECT * FROM lcs_db.loveline_product p  
                                                                        WHERE   ( product_code like '%" + search + "%' or  product_name like '%" + search + "%' or  category like '%" + search + "%' )   order by category, product_code ";
                }
                else
                {
                    command.CommandText = @"SELECT * FROM lcs_db.loveline_product p order by category, product_code ";
                }

                MySqlDataReader dr = command.ExecuteReader();

                int count = 1;
                //int totalrwos = 0;

                List<Product> lst = new List<Product>();
                while (dr.Read())
                {
                    Product prd = new Product();
                    prd.product_id = Convert.ToInt32(dr["product_id"].ToString());
                    prd.product_code = dr["product_code"].ToString();
                    prd.product_name = dr["product_name"].ToString();
                    prd.category = dr["category"].ToString();
                    prd.total_rows = count;
                    lst.Add(prd);
                    count++;
                }

                conn.Close();

                return lst;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

    }
}
