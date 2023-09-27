using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using DAL;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using OfficeOpenXml;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using TopayClient.Report;
using ZXing;


namespace TopayClient.Controllers
{
    public class BankBookingWithoutController : Controller
    {
        CardHelper cd = new CardHelper();
        ////static List<BankBooking> filedata = new List<BankBooking>();
        //static List<Client> Clients = new List<Client>();
        //static List<BankBooking> bookingList = new List<BankBooking>();
        //static List<BankBranch> bankbranch = new List<BankBranch>();
        //static List<BankPouch> bankpouchlist = new List<BankPouch>();

        //static string CityId = "";
        //static Int32 LoadedFileId = 0;

        public ActionResult getCities()
        {
            //List<City> cityList = null;

            //if (Session["app"].ToString() != "MRM")
            //{
            //    cityList = (List<City>)Session["user_cities"];
            //}
            //else
            //{
            //    cityList = cd.getAllCities();
            //}

            //return Json(cityList, JsonRequestBehavior.AllowGet);

            var cityList = cd.getAllCities();
            return Json(cityList, JsonRequestBehavior.AllowGet);
        }


        public ActionResult GetUserAssignStations()
        {
            //List<City> user_assign_cities = null;

            //if (Session["app"].ToString() != "MRM")
            //{
            //    user_assign_cities = (List<City>)Session["user_cities"];
            //}
            //else
            //{
            //    user_assign_cities = cd.getAllCities();
            //}

            //return Json(user_assign_cities, JsonRequestBehavior.AllowGet);

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }

            var cityList = (List<City>)Session["user_cities"];
            return Json(cityList, JsonRequestBehavior.AllowGet);

        }




        //
        // GET: /CardConsignment/
        public ActionResult Index()
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            //bankpouchlist.Clear();
            //bookingList.Clear();
            //bankbranch.Clear();
            return View();
        }




        public ActionResult WithoutData()
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                //bankpouchlist.Clear();
                //bookingList.Clear();
                //bankbranch.Clear();
                //CityId = Session["ctid"].ToString();
                //Clients = cd.getClients(CityId);

                Session["bank_pouch"] = null;
                Session["booking_lst"] = null;
                Session["loaded_brn_data"] = null;

                var cityList = cd.getAllCities();
                var shpList = cd.getAllShipmentTypes();

                ViewBag.Destination = new SelectList(cityList, "City_Id", "City_Name");
                ViewBag.ShipmentType = new SelectList(shpList, "shipment_code_id", "shipment_type");

                return View();
            }
        }


        [HttpPost]
        public ActionResult BranchesUpload()
        {
            try
            {

                if (Session["userId"] == null)
                {
                    return RedirectToAction("Login", "Users");
                }


                if (Request.Files.Count > 0)
                {
                    HttpPostedFileBase excelFile = null;

                    excelFile = Request.Files[0];

                    var ext = Path.GetExtension(excelFile.FileName);

                    List<BankBranch> bankbranch = new List<BankBranch>();

                    if (ext.ToLower() == ".xls" || ext.ToLower() == ".xlsx")
                    {

                        using (var package = new ExcelPackage(excelFile.InputStream))
                        {
                            BankBranch s = null;
                            ExcelWorksheet worksheet = package.Workbook.Worksheets[1];

                            var total_column = GetTotalColumns(worksheet);
                            var total_row = GetTotalRow(worksheet);

                            int col = 1;
                            var start = worksheet.Dimension.Start;
                            var end = worksheet.Dimension.End;


                            for (int row = start.Row + 1; row <= total_row; row++)
                            {
                                s = new BankBranch();
                                for (col = 1; worksheet.Cells[row, col].Value != null; col++)
                                {
                                    if (col == 2)
                                    {
                                        s.Branch_Code = Convert.ToString(worksheet.Cells[row, col].Value);

                                    }
                                    else if (col == 3)
                                    {
                                        s.Branch_Name = Convert.ToString(worksheet.Cells[row, col].Value);

                                    }
                                    else if (col == 4)
                                    {
                                        s.City_Id = Convert.ToString(worksheet.Cells[row, col].Value);
                                    }
                                    else if (col == 5)
                                    {
                                        s.Branch_Address = Convert.ToString(worksheet.Cells[row, col].Value);
                                    }
                                    else if (col == 6)
                                    {
                                        s.Contact = Convert.ToString(worksheet.Cells[row, col].Value);
                                    }


                                }
                                
                                bankbranch.Add(s);
                            }

                            
                            

                        }

                        var distingbranches = (from num in bankbranch
                                               select num.Branch_Code).Distinct();
                        if (distingbranches.Count() == bankbranch.Count())
                        {
                            Session["loaded_brn_data"] = null;
                            Session["loaded_brn_data"] = bankbranch;

                            string Userid = Session["userId"].ToString();
                            return Json("File Uploaded", JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            Session["loaded_brn_data"] = null;
                           // Session["loaded_brn_data"] = bankbranch;

                            string Userid = Session["userId"].ToString();
                            return Json("Br Code Must be Unique for every data", JsonRequestBehavior.AllowGet);
                        }
                        
                    }
                    else
                    {
                        return Json("NotExcel", JsonRequestBehavior.AllowGet);
                    }


                }
                else
                {
                    return Json("NoFile", JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }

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

        public int GetTotalColumns(ExcelWorksheet sheet)
        {
            var column = sheet.Dimension.End.Column;
            while (column >= 1)
            {
                var range = sheet.Cells[column, 1, column, sheet.Dimension.End.Column];
                if (range.Any(c => !string.IsNullOrEmpty(c.Text)))
                {
                    break;
                }
                column--;
            }
            return column;
        }

        public ActionResult getByBranchCode(string Branchcode)
        {

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }

            try
            {
                if (Session["loaded_brn_data"] != null)
                {
                    var bankbranch = (List<BankBranch>)Session["loaded_brn_data"];

                    var data = bankbranch.Where(a => a.Branch_Code == Branchcode).FirstOrDefault();
                    if (data != null)
                    {
                        return Json(data, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json("", JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    return Json("", JsonRequestBehavior.AllowGet);
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }





        public ActionResult getBookingDataByDate(string Date, string ClientId)
        {

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }

            try
            {

                var dataLoad = cd.getBookingDataByDate(Date, ClientId);

                if (dataLoad != null)
                {
                    List<BankBooking> bookingList = new List<BankBooking>();
                    string UserId = Session["userId"].ToString();
                    bookingList = dataLoad.Where(a => a.User_Id == UserId).ToList();

                    Session["booking_lst"] = bookingList;

                    var result = Json(bookingList.Take(100), JsonRequestBehavior.AllowGet);
                    result.MaxJsonLength = int.MaxValue;
                    return result;
                }
                else
                {
                    return Json("", JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }




        public ActionResult getClient(string ClientId)
        {

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }

            try
            {
                List<Client> Clients = null;

                if (Session["app"].ToString() == "MRM" && Session["user_clients"].ToString() != "ALL")
                {
                    Clients = (List<Client>)Session["user_clients"];
                }
                else
                {
                    var CityId = Session["ctid"].ToString();
                    Clients = cd.getClients(CityId);
                }

                var data = Clients.Where(a => a.Clnt_Id == ClientId).FirstOrDefault();
                if (data != null)
                {
                    Session["client_id_check"] = data.Clnt_Id;
                    return Json(data, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json("", JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        


        [HttpPost]
        public ActionResult CreateComplaintTicket(CRMTicket bb)
        {
            try
            {

                CardHelper ch = new CardHelper();
              
                if (bb.DocFile.ContentLength > 0)
                {
                    byte[] fileInBytes = new byte[bb.DocFile.ContentLength];
                    using (BinaryReader theReader = new BinaryReader(bb.DocFile.InputStream))
                    {
                        fileInBytes = theReader.ReadBytes(bb.DocFile.ContentLength);
                    }
                    string fileAsString = Convert.ToBase64String(fileInBytes);
                    bb.Base64Attachment = fileAsString.Split(',').ToList();
                }
                
                CRMTicket AccountDetailInforamation = ch.GetAccountNumber(bb.CN);

                if (AccountDetailInforamation!=null)
                {
                    bb.AccountName = (AccountDetailInforamation.AccountName);
                    bb.AccountCode = (AccountDetailInforamation.AccountCode);
                    bb.AccountCityID = (AccountDetailInforamation.AccountCityID);
                    bb.AccountCity = (AccountDetailInforamation.AccountCity);

                }
                bb.Via = 1;
                
                List<CRMTicket> list = new List<CRMTicket>();
                list.Add(bb);
                bb.DocFile = null;
                var client = new RestClient("http://172.16.1.84/MRMTicketAPI/api/CODTicket/InsertTicket");
                // var client = new RestClient("http://172.16.1.84/CODTicketAPI/api/CODTicket/InsertTicket");
                //var client = new RestClient("https://leopardsweb.com/CODTicketAPI/api/CODTicket/InsertTicket");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Authorization", "Basic Y29kX2FwaV9zaGlwcGVyOlBAayEkdEBuNDYwMSQkKy0j");
                request.AddHeader("Content-Type", "application/json");
                var json = new JavaScriptSerializer().Serialize(list);
                var data = JsonConvert.DeserializeObject(json);
                request.AddParameter("application/json", data, RestSharp.ParameterType.RequestBody);
                var response = client.Execute(request);                
                var content = response.Content;
                var jsonResult = JsonConvert.DeserializeObject(content).ToString();
                var result = JsonConvert.DeserializeObject<Root>(jsonResult);
                Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(jsonResult);
                return Json(myDeserializedClass, JsonRequestBehavior.AllowGet);
               

            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
                //return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex);
            }

        }

        [HttpPost]
        public ActionResult SaveBankData(BankBooking bb)
        {
            
            CardHelper cardHelper = new CardHelper();
            //CurrentBillingDateInforamation CurrentBillingDateInforamation = new CurrentBillingDateInforamation();
            //CurrentBillingDateInforamation = cardHelper.BillingCurrrentMonthStatus();
           
            var fdate_string = Convert.ToDateTime(bb.Booking_Date).ToString("yyyy-MM");
            
            //if (CurrentBillingDateInforamation.Currentyearandmonth!= fdate_string)
            //{
            //    return Json("Billing is Running right now", JsonRequestBehavior.AllowGet);
            //}
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {

                try
                {
                    if (Session["bank_pouch"] != null)
                    {
                        var bankpouchlist = (List<BankPouch>)Session["bank_pouch"];

                        List<BankPouch> list = new List<BankPouch>();
                        list.AddRange(bankpouchlist);
                        bb.PouchList = list;

                    }

                    var CityId = Session["ctid"].ToString();
                    if (!string.IsNullOrEmpty(CityId))
                    {
                        bb.Station_Id = CityId;
                    }

                    string client_idcheck = Session["client_id_check"].ToString();
                    if (client_idcheck != bb.Client_Id)
                    {
                        return Json("Client Data Should not be change", JsonRequestBehavior.AllowGet);
                    }
                    var result = cd.SaveBankBookingWithOutData(bb);

                    if (result == true)
                    {
                        if (Session["booking_lst"] != null)
                        {
                            var bookingList = (List<BankBooking>)Session["booking_lst"];

                            if (bookingList.Count > 0)
                            {
                                bookingList.Remove(bb);
                                bookingList.Add(bb);

                                Session["booking_lst"] = null;
                                Session["booking_lst"] = bookingList;
                            }

                        }

                        Session["bank_pouch"] = null;
                        //bankpouchlist.Clear();

                        return Json(true, JsonRequestBehavior.AllowGet);

                    }
                    else
                    {
                        return Json(false, JsonRequestBehavior.AllowGet);
                    }

                }
                catch (Exception ex)
                {
                    return Json(ex.Message.ToString(), JsonRequestBehavior.AllowGet);
                }

            }

        }



        [HttpPost]
        public ActionResult DeleteBankData(string Reference)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            //string currentUrl = "/ToPay/AddReason";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {

                try
                {
                    var result = cd.DeleteBankBooking(Reference);
                    if (result == true)
                    {

                        if (Session["booking_lst"] != null)
                        {
                            var bookingList = (List<BankBooking>)Session["booking_lst"];

                            if (bookingList.Count > 0)
                            {

                                bookingList.Remove(bookingList.Where(a => a.Ref_No.Contains(Reference)).FirstOrDefault());
                                bookingList.Where(a => a.Reference_No.Contains(Reference)).FirstOrDefault().IsUsed = false;

                                Session["booking_lst"] = null;
                                Session["booking_lst"] = bookingList;
                            }

                        }

                        return Json(true, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(false, JsonRequestBehavior.AllowGet);
                    }

                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }

        }


        public ActionResult getEditByCN(string Cn)
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            
            try
            {
                if (Session["booking_lst"] != null)
                {
                    var bookingList = (List<BankBooking>)Session["booking_lst"];

                    var data = bookingList.Where(a => a.Cn_Number.Contains(Cn) || a.Reference_No.Contains(Cn)).LastOrDefault();
                    if (data != null)
                    {

                        Session["bank_pouch"] = null;
                        Session["bank_pouch"] = data.PouchList;

                        //bankpouchlist.Clear();
                        //bankpouchlist.AddRange();

                        return Json(data, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json("", JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    return Json("", JsonRequestBehavior.AllowGet);
                }
               
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public JsonResult getByCn(string CN, bool IsEdit)
        {
            try
            {

                if (!IsEdit)
                {
                    if (cd.checkCNExits(CN))
                    {
                        return Json("AS", JsonRequestBehavior.AllowGet);
                    }

                }

                var data = cd.getByCN(CN);
                return Json(data, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public JsonResult getColumns()
        {
            try
            {

                var data = cd.getTableColumns();

                return Json(data, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        //public ActionResult Pouch()
        //{
        //    return View();
        //}

        [HttpPost]
        public ActionResult SavePouch(BankPouch bb)
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }

            try
            {

                List<BankPouch> bankpouchlist = new List<BankPouch>();

                //bankpouchlist.Remove(bankpouchlist.Where(a => a.Cn_Number.Equals(bb.Cn_Number) && a.Sr == bb.Sr).FirstOrDefault());
                //bankpouchlist.Add(bb);

                //Session["bank_pouch"] = null;
                //Session["bank_pouch"] = bankpouchlist;

                if (Session["bank_pouch"] != null)
                {
                    bankpouchlist = (List<BankPouch>)Session["bank_pouch"];
                    bankpouchlist.Remove(bankpouchlist.Where(a => a.Cn_Number.Equals(bb.Cn_Number) && a.Sr == bb.Sr).FirstOrDefault());
                    bankpouchlist.Add(bb);

                    //Session["bank_pouch"] = null;
                    Session["bank_pouch"] = bankpouchlist;
                }
                else
                {
                    bankpouchlist.Remove(bankpouchlist.Where(a => a.Cn_Number.Equals(bb.Cn_Number) && a.Sr == bb.Sr).FirstOrDefault());
                    bankpouchlist.Add(bb);

                    //Session["bank_pouch"] = null;
                    Session["bank_pouch"] = bankpouchlist;
                }

                return Json(true, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public ActionResult getPouchbySr(int Sr)
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            
            try
            {
                if (Session["bank_pouch"] != null)
                {
                    var bankpouchlist = (List<BankPouch>)Session["bank_pouch"];

                    var data = bankpouchlist.Where(a => a.Sr == Sr).FirstOrDefault();

                    return Json(data, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json("", JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public ActionResult DelPouchbySr(int Sr)
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }

            try
            {

                if (Session["bank_pouch"] != null)
                {
                    var bankpouchlist = (List<BankPouch>)Session["bank_pouch"];

                    var data = bankpouchlist.Where(a => a.Sr == Sr).FirstOrDefault();
                    bankpouchlist.Remove(data);

                    Session["bank_pouch"] = null;
                    Session["bank_pouch"] = bankpouchlist;

                    return Json(data, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json("", JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public ActionResult DelAllPouch(string cn)
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }

            try
            {

                if (Session["bank_pouch"] != null)
                {
                    var bankpouchlist = (List<BankPouch>)Session["bank_pouch"];

                    if (bankpouchlist.Count > 0)
                    {
                        //bankpouchlist.Clear();
                        Session["bank_pouch"] = null;

                        return Json(true, JsonRequestBehavior.AllowGet);
                    }

                    return Json("ok", JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json("", JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public ActionResult CnTracking(string Cn)
        {

            BankTracking tracking = new BankTracking();
            tracking.Booking = cd.getBookingByCn(Cn);
            tracking.Tracklist = cd.OnlineTracking(Cn);

            return View(tracking);

        }

        public ActionResult Inward()
        {

            return View();

        }
        public ActionResult DownloadSampleFile()
        {
            //string path = Server.MapPath(String.Format("~/App_Data/uploads/{0}", fileName));
            string path = Server.MapPath("~/App_Data/SampleMRMWithOutData.xlsx");
            if (System.IO.File.Exists(path))
            {
                return File(path, "application/vnd.ms-excel", "SampleBookingWithoutData.xlsx");
            }
            return HttpNotFound();
        }





        public ActionResult ExportToExcel(string BookingDate, int UserId, string Columnlist)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            //string currentUrl = "/ExportToExcel/ExportData";

            if (Session["userId"] != null)
            {
                ExportHelper ek = new ExportHelper();
                //List<BankBooking> bklist = new List<BankBooking>();

                //bklist = cd.getExportData(FileId);


                DataTable bklist = new DataTable();
                bklist = cd.getExportData(BookingDate, UserId, Columnlist);


                if (bklist.Rows.Count == 0)
                {
                    //TempData["Msg"] = "No data found...!";
                    //return RedirectToAction("Index", "BookingDetail");
                    return Json("NoRecord", JsonRequestBehavior.AllowGet);
                }
                else
                {
                    //var excelresult = bklist.Select(x => new
                    //{
                    //   x.Booking_Date,
                    //   x.Client_Id
                    //}).ToList();

                    GridView gv = new GridView();

                    if (true) //file type
                    {
                        Response.ClearContent();
                        gv.DataSource = bklist;
                        gv.DataBind();
                        Response.Buffer = true;
                        Response.AddHeader("content-disposition", "attachment; filename=BankDataExport.xls");
                        Response.ContentType = "application/ms-excel";
                        Response.Charset = "";
                        StringWriter sw = new StringWriter();
                        HtmlTextWriter htw = new HtmlTextWriter(sw);
                        gv.HeaderRow.Style.Add("background-color", "#ffd11a"); //header color
                        gv.HeaderRow.Style.Add("height", "50px"); //header color
                        gv.RowStyle.HorizontalAlign = HorizontalAlign.Center;
                        //gv.AlternatingRowStyle.BackColor = System.Drawing.Color.LightGray;
                        gv.RenderControl(htw);
                        string style = @"<style> td { mso-number-format:\@;} </style>";
                        Response.Write(style);
                        Response.Write(sw.ToString());
                        Response.Flush();
                        Response.End();

                    }
                    else
                    {

                    }


                    return File("BankDataExport.xls", "application/ms-excel");
                }


            }
            else
            {
                return RedirectToAction("Login", "Users");
            }


        }

        public ActionResult PrintReport(string BookingDate, string ClientId, string Pbag)
        {

            ReportDocument rd = new ReportDocument();
            CardHelper hp = new CardHelper();

            try
            {


                // var station = Oirgin;

                if (Session["userId"] == null)
                {
                    return RedirectToAction("Index", "Login");
                }




                //blist = hp.getBillingData(hp.getBagData(blist));


                string strRptPath = System.Web.HttpContext.Current.Server.MapPath("~/Report/Manifest.rpt");

                rd.Load(Path.Combine(strRptPath));

                rd.SetDataSource(hp.ManifestPrint(BookingDate, ClientId, Pbag));

                //if (blist.Bags.Count() > 0)
                //{

                //    {
                rd.ExportToHttpResponse(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "All_" + string.Format("{0:yyyyMMddHHmmss}", DateTime.Now));
                //    }

                //    return View();
                //}
                return View();

            }
            catch (Exception ex)
            {
                // return RedirectToAction("NoDataFound", "Reports");
                throw ex;
            }

        }


        //Print Pouch report
        public ActionResult PrintPouchReport(string cn, string bookdate)
        {
            CardHelper ch = new CardHelper();
            ReportDocument Rd = new ReportDocument();

            var result = ch.getPouchListByCn(cn, bookdate);

            var lst = (from p in result
                       select new
                       {
                           Sr = p.Sr.ToString(),
                           CN_Number = p.Cn_Number,
                           Customer_Name = p.Consignee,
                           Reference_Number = p.Reference,
                       }).ToList();
            try
            {
                if (lst.Count > 0)
                {

                    Rd.Load(Path.Combine(Server.MapPath("~/Report/"), "PouchReport.rpt"));
                    Rd.SetDataSource(lst);
                    Rd.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "PouchReport");
                    Rd.Close();
                    return Json(true, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    Rd.Close();
                    return Json("No data found..!", JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                //throw ex;
                Rd.Close();
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }

        }





        //Booking Slips
        public ActionResult PrintBookingSlips(string Client_Id, string CNs)
        {

            if (Session["booking_lst"] != null)
            {

               var bk_lst = (List<BankBooking>)Session["booking_lst"];
               var cnlst = string.Join(",", bk_lst.Select(s => "'" + s.Cn_Number + "'"));

               CardHelper ch = new CardHelper();
               ReportDocument Rd = new ReportDocument();

               var result = ch.getBookingByCNs(cnlst, Client_Id);

               foreach (var item in result)
               {

                   BarcodeWriter writer = new BarcodeWriter { Format = BarcodeFormat.QR_CODE };
                   //writer.Options = options; 

                   var bc_result = writer.Write(item.Cn_Number);// ERRO OCCURED OCCERED HERE AFE
                   var barcodeBitmap = new Bitmap(bc_result);
                   Bitmap qrCodeImage = barcodeBitmap;

                   using (MemoryStream ms = new MemoryStream())
                   {
                       qrCodeImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                       byte[] byteImage = ms.ToArray();

                       //Convert.ToBase64String(byteImage);
                       //item.QrCode = "data:image/png;base64," + Convert.ToBase64String(byteImage);

                       item.QrCode = byteImage;
                   }

               }

               var lst = (from p in result
                          select new
                          {
                              Customer_Name = p.Customer_Name,
                              Consignee_Address = p.Address,
                              Consignee_Contact = p.Contact_No,
                              Shipper_Name = p.Client_Id + "/ " + p.Shipper_Name,
                              Shipper_Address = p.Shipper_Address,
                              Shipper_Contact = p.Shipper_Phone,
                              CN_Number = p.Cn_Number.ToString(),
                              Short_CN = p.Cn_Number.Substring(2, 9).ToString(),
                              Destination = p.Destination,
                              Pcs = p.Pcs,
                              Weight = p.Weight,
                              Reference_Number = p.Reference_No,
                              Origin = p.Origin,
                              Booking_Date = p.Booking_Date,
                              ShipmentType = p.Shipment_Type,
                              Remarks = p.Remarks,
                              Username = p.UserName,
                              //Barcode = "*"+p.Cn_Number+"*",
                              p.QrCode
                          }).ToList();
               try
               {
                   if (lst.Count > 0)
                   {

                       Rd.Load(Path.Combine(Server.MapPath("~/Report/"), "BookingSlip.rpt"));
                       Rd.SetDataSource(lst);
                       Rd.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "BookingSlips");
                       Rd.Close();
                       return Json(true, JsonRequestBehavior.AllowGet);
                   }
                   else
                   {
                       Rd.Close();
                       return Json("No data found..!", JsonRequestBehavior.AllowGet);
                   }
               }
               catch (Exception ex)
               {
                   //throw ex;
                   Rd.Close();
                   return Json(ex.Message, JsonRequestBehavior.AllowGet);
               }
            }
            else
            {
                return Json("", JsonRequestBehavior.AllowGet);
            }
            
                            

        }


        public ActionResult PrintInternationalBookingSlip(string Client_Id, string CNs) 
        {
            CardHelper ch = new CardHelper();
            ReportDocument Rd = new ReportDocument();
            var cnlst = string.Join(",", "'" + CNs + "'");
            var result = ch.getInternationalBookingByCNs(cnlst, Client_Id);

            foreach (var item in result)
            {

                BarcodeWriter writer = new BarcodeWriter { Format = BarcodeFormat.QR_CODE };
                //writer.Options = options; 

                var bc_result = writer.Write(item.Cn_Number);// ERRO OCCURED OCCERED HERE AFE
                var barcodeBitmap = new Bitmap(bc_result);
                Bitmap qrCodeImage = barcodeBitmap;

                using (MemoryStream ms = new MemoryStream())
                {
                    qrCodeImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                    byte[] byteImage = ms.ToArray();

                    //Convert.ToBase64String(byteImage);
                    //item.QrCode = "data:image/png;base64," + Convert.ToBase64String(byteImage);

                    item.QrCode = byteImage;
                }

            }

            var lst = (from p in result
                       select new
                       {
                           Customer_Name = p.Customer_Name,
                           Consignee_Address = p.Address,
                           Consignee_Contact = p.Contact_No,
                           Shipper_Name = p.Client_Id + "/ " + p.Shipper_Name,
                           Shipper_Address = p.Shipper_Address,
                           Shipper_Contact = p.Shipper_Phone,
                           CN_Number = p.Cn_Number.ToString(),
                           Short_CN = p.Cn_Number.Substring(2, 9).ToString(),
                           Destination = p.Destination,
                           Pcs = p.Pcs,
                           Weight = p.Weight,
                           Reference_Number = p.Reference_No,
                           Origin = p.Origin,
                           Booking_Date = p.Booking_Date,
                           ShipmentType = p.Shipment_Type,
                           Remarks = p.Remarks,
                           Username = p.UserName,
                           //Barcode = "*"+p.Cn_Number+"*",
                           p.QrCode
                       }).ToList();
            try
            {
                if (lst.Count > 0)
                {

                    Rd.Load(Path.Combine(Server.MapPath("~/Report/"), "BookingSlip.rpt"));
                    Rd.SetDataSource(lst);
                    Rd.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "BookingSlips");
                    Rd.Close();
                    return Json(true, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    Rd.Close();
                    return Json("No data found..!", JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                //throw ex;
                Rd.Close();
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }

        }

        public ActionResult PrintPackingListItems(string CN)
        {
            try
            {
                BankReports DSBR = new BankReports();
                CardHelper cd = new CardHelper();
                ReportDocument Rd = new ReportDocument();
                var packinglist = cd.getItemsListDetails(CN);
                DataTable dtPK = ToDataTable(packinglist.ToList());
                DSBR.Tables["BoxItems"].Merge(dtPK, true, MissingSchemaAction.Ignore);
                var head = cd.getPerformaInvoice(CN);
                DataTable dtH = ToDataTable(head.ToList());
                DSBR.Tables["head"].Merge(dtH, true, MissingSchemaAction.Ignore);
                if (packinglist.Count > 0)
                {

                    Rd.Load(Path.Combine(Server.MapPath("~/Report/"), "PackingList.rpt"));
                    Rd.SetDataSource(DSBR);
                    Rd.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "PackingListSlip");
                    Rd.Close();
                    return Json(true, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    Rd.Close();
                    return Json("No data found..!", JsonRequestBehavior.AllowGet);
                }
            }
            catch(Exception ex)
            {

                return Json("Error Generating Slips..!", JsonRequestBehavior.AllowGet);
            }
            

        }
        public ActionResult PrintInternationalPerformaInvoice(string CNs)
        {
            try
            {
                BankReports DSBR = new BankReports();
                CardHelper ch = new CardHelper();
                ReportDocument Rd = new ReportDocument();
                var head = ch.getPerformaInvoice(CNs);
                DataTable dtH = ToDataTable(head.ToList());
                DSBR.Tables["head"].Merge(dtH, true, MissingSchemaAction.Ignore);
                var detail = ch.getPerformaInvoiceDetail(CNs);
                DataTable dtD = ToDataTable(detail.ToList());
                DSBR.Tables["details"].Merge(dtD, true, MissingSchemaAction.Ignore);

                if (head.Count > 0)
                {

                    Rd.Load(Path.Combine(Server.MapPath("~/Report/"), "PerformaRpt.rpt"));
                    Rd.SetDataSource(DSBR);
                    //Rd.SetDataSource(detail);
                    Rd.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "PerformaInvoice");
                    Rd.Close();
                    return Json(true, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    Rd.Close();
                    return Json("No data found..!", JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {

                return Json("Error Generating Slips..!", JsonRequestBehavior.AllowGet);
            }
            

        }



        public static DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);

            //Get all the properties
           PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                //Defining type of data column gives proper data table 
                var type = (prop.PropertyType.IsGenericType && prop.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>) ? Nullable.GetUnderlyingType(prop.PropertyType) : prop.PropertyType);
                //Setting column names as Property names
                dataTable.Columns.Add(prop.Name, type);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {
                    //inserting property values to datatable rows
                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }
            //put a breakpoint here and check datatable
            return dataTable;
        }

    }
}