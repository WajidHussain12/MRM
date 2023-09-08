using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using DAL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace TopayClient.Controllers
{
    public class LoveLineController : Controller
    {

        public ActionResult getReasons()
        {
            LovelineHelper ln = new LovelineHelper();
            var result = ln.getLovelineReasons();

            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public ActionResult getCategories()
        {
            LovelineHelper ln = new LovelineHelper();
            var catgList = ln.getLovelineCategories();

            return Json(catgList, JsonRequestBehavior.AllowGet);
        }

        public ActionResult getProducts(string filter, string filterby, string search)
        {
            LovelineHelper ln = new LovelineHelper();
            var prodList = ln.getLovelineProducts();

            var jsonResult = Json(prodList, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public ActionResult getCities()
        {
            LovelineHelper ln = new LovelineHelper();
            var cityList = ln.getAllCities();

            return Json(cityList, JsonRequestBehavior.AllowGet);
        }

        //
        // GET: /LoveLine/
        public ActionResult OrderList()
        {
            string currentUrl = "/LoveLine/OrderList";
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                foreach (var item in (List<Role>)Session["Permissions"])
                {
                    if (item.Url == currentUrl)
                    {
                        return View();
                    }
                }
                return RedirectToAction("Error", "Home");
            }

        }


        //
        public ActionResult CNValidation(string cn)
        {
            LovelineHelper ln = new LovelineHelper();

            if (cn.Length > 11 || cn.Length < 11)
            {
                return Json("CN is not correct", JsonRequestBehavior.AllowGet);
            }
            if (!Regex.IsMatch(cn.ToString(), "^[A-Za-z]{2}[0-9]{9}$"))
            {
                return Json("CN is not in proper format", JsonRequestBehavior.AllowGet);
            }
            else
            {
                var cn_num = ln.isCNAvailable(cn).ToList();
                if (cn_num.Count > 0)
                {
                    return Json(false, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(true, JsonRequestBehavior.AllowGet);
                }
                //var cnum = cn_num.Any(x => x.CN_NUMBER == cn);  //// for single cn
                //return Json(cnum, JsonRequestBehavior.AllowGet);  //returns bool result
            }

        }



        public ActionResult ProductValidation(string p_code)
        {
            LovelineHelper ln = new LovelineHelper();

            if (p_code.Length > 6 || p_code.Length < 6)
            {
                return Json("Product code is not correct", JsonRequestBehavior.AllowGet);
            }
            if (!Regex.IsMatch(p_code.ToString(), "^[a-zA-Z]{2}[0-9]{4}$"))
            {
                return Json("Product Code is not in proper format", JsonRequestBehavior.AllowGet);
            }
            else
            {
                var pcode = ln.isProductAvailable(p_code).ToList();
                if (pcode.Count > 0)
                {
                    return Json(false, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(true, JsonRequestBehavior.AllowGet);
                }
                //var cnum = cn_num.Any(x => x.CN_NUMBER == cn);  //// for single cn
                //return Json(cnum, JsonRequestBehavior.AllowGet);  //returns bool result
            }

        }


        public ActionResult CategoryValidation(string catg_name)
        {
            LovelineHelper ln = new LovelineHelper();

            if (catg_name.Length <= 0)
            {
                return Json("Please enter category name", JsonRequestBehavior.AllowGet);
            }
            else
            {
                var pcode = ln.isCategoryAvailable(catg_name).ToList();
                if (pcode.Count > 0)
                {
                    return Json(false, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(true, JsonRequestBehavior.AllowGet);
                }
                //var cnum = cn_num.Any(x => x.CN_NUMBER == cn);  //// for single cn
                //return Json(cnum, JsonRequestBehavior.AllowGet);  //returns bool result
            }

        }


        //Create new order
        public ActionResult LovelineOrder()
        {
            string currentUrl = "/LoveLine/LovelineOrder";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                foreach (var item in (List<Role>)Session["Permissions"])
                {
                    if (item.Url == currentUrl)
                    {
                        LovelineHelper ln = new LovelineHelper();

                        //var lstProducts = ln.getLovelineProducts();
                        //ViewBag.Products = new SelectList(lstProducts, "product_code", "product_name");

                        //var cityList = ln.getAllCities();
                        //ViewBag.Station = new SelectList(cityList, "City_Id", "City_Name");
                        //ViewBag.Destination = new SelectList(cityList, "City_Id", "City_Name");
                        var prodList = ln.getLovelineProducts();
                        return View(prodList);
                    }
                }
                return RedirectToAction("Error", "Home");

            }
        }

        //Save new order
        public ActionResult SaveLovelineOrder(LoveLine order)
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                LovelineHelper ln = new LovelineHelper();
                var result = ln.AddLovelineOrder(order);

                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }



        //Pending Order Form
        public ActionResult PendingOrder(string cn_num)
        {
            string currentUrl = "/LoveLine/PendingOrder";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                foreach (var item in (List<Role>)Session["Permissions"])
                {
                    if (item.Url == currentUrl)
                    {
                        LovelineHelper lh = new LovelineHelper();
                        LoveLine lvn = new LoveLine();

                        List<Product> prodList = lh.getProductsByCN(cn_num);
                        ViewBag.Products = prodList;

                        var order = lh.getOrderDeailByCN(cn_num);

                        var cityList = lh.getAllCities();
                        ViewBag.Origin = new SelectList(cityList, "CityId", "City_Name", order.origin_city_id);
                        ViewBag.Dest = new SelectList(cityList, "CityId", "City_Name", order.destination_city_id);

                        var result = lh.getLovelineReasons();
                        ViewBag.Reason = new SelectList(result, "R_Code", "Reason");

                        return View(order);
                    }
                }
                return Json("UnAuthorized", JsonRequestBehavior.AllowGet);

            }
        }



        public ActionResult OrderDelivered()
        {
            string currentUrl = "/LoveLine/OrderDelivered";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                //LovelineHelper ln = new LovelineHelper();
                //var ordr = ln.getOrderHeadByCN();

                ////for delivered
                //ordr.type = "delivered";
                //var result = ln.UpdateLovelineOrder(ordr);

                //return Json(result, JsonRequestBehavior.AllowGet);

                return View();

            }
        }



        public ActionResult DeliverOrder(string cn_num)
        {
            string currentUrl = "/LoveLine/DeliverOrder";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                LovelineHelper ln = new LovelineHelper();
                var ordr = ln.getOrderHeadByCN(cn_num);

                //for delivered
                ordr.status = "2";
                var result = ln.UpdateLovelineOrder(ordr);

                return Json(result, JsonRequestBehavior.AllowGet);

            }
        }




        //Edit Order Form
        public ActionResult EditLovelineOrder(string cn_num)
        {
            string currentUrl = "/LoveLine/EditLovelineOrder";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                foreach (var item in (List<Role>)Session["Permissions"])
                {
                    if (item.Url == currentUrl)
                    {
                        LovelineHelper lh = new LovelineHelper();
                        LoveLine lvn = new LoveLine();

                        List<Product> prodList = lh.getProductsByCN(cn_num);
                        ViewBag.Products = prodList;

                        var order = lh.getOrderDeailByCN(cn_num);

                        var cityList = lh.getAllCities();
                        ViewBag.Origin = new SelectList(cityList, "CityId", "City_Name", order.origin_city_id);
                        ViewBag.Dest = new SelectList(cityList, "CityId", "City_Name", order.destination_city_id);

                        var result = lh.getLovelineReasons();
                        ViewBag.Reason = new SelectList(result, "R_Code", "Reason");

                        return View(order);
                    }
                }
                return Json("UnAuthorized", JsonRequestBehavior.AllowGet);

            }
        }

        //Update Order
        public ActionResult UpdateLovelineOrder(LoveLine order)
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                LovelineHelper ln = new LovelineHelper();
                var result = ln.UpdateLovelineOrder(order);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }



        //Add new product form
        public ActionResult AddCategory()
        {
            string currentUrl = "/LoveLine/AddCategory";
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                foreach (var item in (List<Role>)Session["Permissions"])
                {
                    if (item.Url == currentUrl)
                    {
                        return View();
                    }
                }
                return RedirectToAction("Error", "Home");
            }
        }

        //Save new product
        public ActionResult SaveCategory(Category catg)
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                LovelineHelper ln = new LovelineHelper();
                var result = ln.AddLovelineCategory(catg);

                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }



        //Edit category form
        public ActionResult EditCategory(int catgid)
        {
            string currentUrl = "/LoveLine/EditCategory";
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                foreach (var item in (List<Role>)Session["Permissions"])
                {
                    if (item.Url == currentUrl)
                    {
                        LovelineHelper ln = new LovelineHelper();
                        var result = ln.getLovelineCategories();
                        var category = result.Where(x => x.category_id == catgid).FirstOrDefault();
                        return View(category);
                    }
                }
                return Json("UnAuthorized", JsonRequestBehavior.AllowGet);

            }
        }

        //Update category
        public ActionResult UpdateCategory(Category catg)
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                LovelineHelper ln = new LovelineHelper();
                var result = ln.UpdateLovelineCategory(catg);

                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }


        //Category List Form
        public ActionResult CategoryList()
        {
            string currentUrl = "/LoveLine/CategoryList";
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                foreach (var item in (List<Role>)Session["Permissions"])
                {
                    if (item.Url == currentUrl)
                    {
                        return View();
                    }
                }
                return RedirectToAction("Error", "Home");
            }
        }



        //Add new product form
        public ActionResult AddProduct()
        {
            string currentUrl = "/LoveLine/AddProduct";
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                foreach (var item in (List<Role>)Session["Permissions"])
                {
                    if (item.Url == currentUrl)
                    {
                        //LovelineHelper lh = new LovelineHelper();
                        //var result = lh.getLovelineCategories();
                        //ViewBag.Categories = new SelectList(result, "category_id", "category_name");

                        return View();
                    }
                }
                return RedirectToAction("Error", "Home");
            }
        }

        //Save new product
        public ActionResult SaveProduct(Product prod)
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                LovelineHelper ln = new LovelineHelper();
                var result = ln.AddLovelineProduct(prod);

                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }



        //Editproduct form
        public ActionResult EditProduct(int prodid)
        {
            string currentUrl = "/LoveLine/EditProduct";
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                foreach (var item in (List<Role>)Session["Permissions"])
                {
                    if (item.Url == currentUrl)
                    {
                        LovelineHelper ln = new LovelineHelper();
                        var result = ln.getLovelineProducts();
                        var product = result.Where(x => x.product_id == prodid).FirstOrDefault();

                        var catgList = ln.getLovelineCategories();
                        ViewBag.Categories = new SelectList(catgList, "category_id", "category_name", product.category_id);

                        return View(product);
                    }
                }
                return Json("UnAuthorized", JsonRequestBehavior.AllowGet);

            }
        }

        //Update product
        public ActionResult UpdateProduct(Product prod)
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                LovelineHelper ln = new LovelineHelper();
                var result = ln.UpdateLovelineProduct(prod);

                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }



        public ActionResult ProductList()
        {
            string currentUrl = "/LoveLine/ProductList";
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                foreach (var item in (List<Role>)Session["Permissions"])
                {
                    if (item.Url == currentUrl)
                    {
                        return View();
                    }
                }
                return RedirectToAction("Error", "Home");
            }
        }





        //public ActionResult SendEmail(string from_ctid, string to_ctid, string shipper, string consignee, string from_addrs, string to_addrs, string msg, string type)
        public ActionResult SendEmail(LoveLineEmail order)
        {
            //string currentUrl = "/ToPay/TopayPost";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                TopayHelper t = new TopayHelper();
                var usr_email = Session["userEmail"].ToString();
                var from_email = t.getCityEmail(order.origin_city_id).FirstOrDefault();
                var to_email = t.getCityEmail(order.destination_city_id).FirstOrDefault();
                List<string> mTo = new List<string>();
                string m_subj;
                string m_msg;
                string result;

                if (string.IsNullOrWhiteSpace(to_email.City_Email))
                {
                    result = "Email not sent due to missing 'Mail To:' Address";
                }
                else if (string.IsNullOrWhiteSpace(from_email.City_Email))
                {
                    result = "Email not sent due to missing 'Mail From:' Address";
                }
                else
                {
                    ////Email To
                    //mTo.Add(from_email.City_Email);
                    //mTo.Add(to_email.City_Email);

                    //Request Type
                    if (order.type == "update")
                    {
                        m_subj = "Update GiftWifts Order " + from_email.City_Name + " To " + to_email.City_Name;
                    }
                    else
                    {
                        m_subj = "GiftWifts Order Form " + from_email.City_Name + " To " + to_email.City_Name;
                    }

                    //Email body
                    m_msg = "Please Arrange Gift Wifts Order \n\n";
                    m_msg = m_msg + "Shipper Name : " + order.shipper_name + " \n";
                    m_msg = m_msg + "Shipper Address : " + order.shipper_address + " \n";
                    m_msg = m_msg + "Consignee name : " + order.consignee_name + " \n";
                    m_msg = m_msg + "To Address : " + order.consignee_address + " \n";
                    m_msg = m_msg + "Message : " + order.message + " \n";
                    string prods = "";
                    foreach (var item in order.products)
                    {
                        prods = prods + item.product_name + ", ";
                    }
                    prods = prods.Replace(", $", ""); //remove comma from last prod
                    m_msg = m_msg + "Products ("+order.products.Count+") : " + prods + " \n\n";

                    m_msg = m_msg + "Regards, " + " \n";
                    m_msg = m_msg + Session["UserName"].ToString().ToUpper() + " \n";

                    try
                    {
                        //test
                        mTo.Add("m.ayyub@leopardscourier.com");
                        mTo.Add("m.ayyub@leopardscourier.com");

                        t.SendMail(from_email.City_Email, mTo, m_subj, m_msg);
                        result = "success";
                    }
                    catch (Exception ex)
                    {
                        result = ex.Message;
                    }
                }
                return Json(result, JsonRequestBehavior.AllowGet);

            }

        }



        ////Report
        public ActionResult ReportLoveLineOrder(string cn_num)
        {
            LovelineHelper ln = new LovelineHelper();
            //var lstProd = ln.getLovelineOrder(cn_num);
            string result = "";


            ////dummy record
            //var ord = new List<LoveLine>
            //{
            //    new LoveLine{cn_number="LE000000001", product_code="3123", product_name="asdas",origin_city="asd",destination_city="sad",consignee_address="sadas",shipper_address="safds", message="sdfg", booking_date="2017-05-02",delivery_date="2017-05-02"},
            //    new LoveLine{cn_number="LE000000002", product_code="3123", product_name="asdas",origin_city="asd",destination_city="sad",consignee_address="sadas",shipper_address="safds", message="sdfg", booking_date="2017-05-02",delivery_date="2017-05-02"},
            //    new LoveLine{cn_number="LE000000003", product_code="3123", product_name="asdas",origin_city="asd",destination_city="sad",consignee_address="sadas",shipper_address="safds", message="sdfg", booking_date="2017-05-02",delivery_date="2017-05-02"},
            //    new LoveLine{cn_number="LE000000004", product_code="3123", product_name="asdas",origin_city="asd",destination_city="sad",consignee_address="sadas",shipper_address="safds", message="sdfg", booking_date="2017-05-02",delivery_date="2017-05-02"},
            //    new LoveLine{cn_number="LE000000005", product_code="3123", product_name="asdas",origin_city="asd",destination_city="sad",consignee_address="sadas",shipper_address="safds", message="sdfg", booking_date="2017-05-02",delivery_date="2017-05-02"},
            //    new LoveLine{cn_number="LE000000006", product_code="3123", product_name="asdas",origin_city="asd",destination_city="sad",consignee_address="sadas",shipper_address="safds", message="sdfg", booking_date="2017-05-02",delivery_date="2017-05-02"},
            //    new LoveLine{cn_number="LE000000007", product_code="3123", product_name="asdas",origin_city="asd",destination_city="sad",consignee_address="sadas",shipper_address="safds", message="sdfg", booking_date="2017-05-02",delivery_date="2017-05-02"},
            //    new LoveLine{cn_number="LE000000008", product_code="3123", product_name="asdas",origin_city="asd",destination_city="sad",consignee_address="sadas",shipper_address="safds", message="sdfg", booking_date="2017-05-02",delivery_date="2017-05-02"},
            //    new LoveLine{cn_number="LE000000009", product_code="3123", product_name="asdas",origin_city="asd",destination_city="sad",consignee_address="sadas",shipper_address="safds", message="sdfg", booking_date="2017-05-02",delivery_date="2017-05-02"},
            //};

            

            var lst = (from p in ln.getLovelineOrder(cn_num)
                       select new
                       {
                           CN_Number = p.cn_number,
                           Product_Code = p.product_code,
                           Product_Name = p.product_name,
                           Origin = p.origin_city,
                           Destination = p.destination_city,
                           Address_To = p.consignee_address,
                           Address_From = p.shipper_address,
                           Message = p.message,
                           Booking_Date = p.booking_date,
                           Delivery_Date = p.delivery_date
                       }).ToList();
            try
            {
                ReportDocument Rd = new ReportDocument();
                Rd.Load(Path.Combine(Server.MapPath("~/Report/"), "LoveLineOrderForm.rpt"));
                Rd.SetDataSource(lst);
                Rd.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "GiftWiftsOrderForm");
                //Rd.ExportToDisk(ExportFormatType.PortableDocFormat, @"D:\LoveLineOrderForm.pdf"); //save to local disk
                Rd.Close();
                //Stream stream = Rd.ExportToStream(ExportFormatType.PortableDocFormat);
                return  Json(true, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                //throw ex;
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }

        }


    }
}