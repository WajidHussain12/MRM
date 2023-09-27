using CefSharp.DevTools.Page;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using DAL;
using DAL.infrastructure.Interface;
using DAL.infrastructure.Models;
using DAL.infrastructure.Repositories;
using Microsoft.Ajax.Utilities;
using OfficeOpenXml;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using System.Web.UI.WebControls;
using Twilio.TwiML.Voice;
using ZXing;

namespace TopayClient.Controllers
{
    public class BankBookingController : Controller
    {
        CardHelper cd = new CardHelper();
        ////static List<BankBooking> filedata = new List<BankBooking>();
        //static List<Client> Clients = new List<Client>();
        ////static List<BankBooking> LoadedData = new List<BankBooking>();
        //// static List<BankBooking> filedata = new List<BankBooking>();
        //static string CityId = "";
        //static Int32 LoadedFileId = 0;
        //static string LoadClientId = "";
        //static string LoadODate = "";


        //Update to Date

        private readonly IReport _report;
        public BankBookingController() 
        {
            _report = new ReportRepository();
        }

        public ActionResult getAllCentralIds()
        {
            List<DAL.Client> cc_lst = null;

            //if (Session["app"].ToString() == "MRM")
            //{
            //    cc_lst = (List<Client>)Session["user_central_clients"];
            //}
            //else
            //{
            //    cc_lst = cd.getCentralClients();
            //}

            cc_lst = cd.getCentralIds();

            return Json(cc_lst, JsonRequestBehavior.AllowGet);
        }



        public ActionResult getAllCentralClients()
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }

            List<DAL.Client> cc_lst = null;

            if (Session["app"].ToString() == "MRM" && Session["user_central_clients"] != null)
            {
                cc_lst = (List<DAL.Client>)Session["user_central_clients"];
            }
            else
            {
                var CityId = Session["ctid"] != null ? Session["ctid"].ToString() : "0";

                var lst = cd.getCentralClients();
                cc_lst = lst.Where(x => x.CityId.PadLeft(5, '0') == CityId.PadLeft(5, '0')).ToList();
            }

            return Json(cc_lst, JsonRequestBehavior.AllowGet);
        }



        public ActionResult getClientsByCentralId(int Central_Id)
        {

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }


            List<DAL.Client> usr_cc_lst = null;
            List<City> usr_ct_lst = null;
            //List<Client> usr_c_lst = null;


            var lst = cd.getClientsByCentralId(Central_Id);


            if (Session["app"].ToString() == "MRM" && Session["user_central_clients"] != null)
            {
                usr_cc_lst = (List<DAL.Client>)Session["user_central_clients"];
                usr_cc_lst = usr_cc_lst.Where(x => Convert.ToInt32(x.Central_Id) == Central_Id).ToList();
               var usr_cc_lsts = usr_cc_lst.Where(x => Convert.ToInt32(x.Central_Id) == Central_Id).FirstOrDefault();                
                var jsonResult = Json(usr_cc_lst, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }

            return Json(lst, JsonRequestBehavior.AllowGet);
        }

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

            var cityList = (List<City>)Session["user_cities"];
            return Json(cityList, JsonRequestBehavior.AllowGet);

        }

        public ActionResult GetUserAssignClients(string CityId,string sch)
        {
            List<DAL.Client> clientList = null;
            if (Session["user_clients"].ToString() != "ALL")
            {
                clientList = (List<DAL.Client>)Session["user_clients"];
            }
            else
            {
                if (CityId != "" && CityId != "undefined")
                {
                    clientList = cd.getCentralClients().Where(x => x.CityId == CityId).ToList();
                }
                else
                {
                    var CityIdSession = Session["ctid"] != null ? Session["ctid"].ToString() : "0";
                    clientList = cd.getCentralClients().Where(x => x.CityId == CityIdSession).ToList();
                }
                
            }
            //List<Select2DTO> ClientList = new List<Select2DTO>();
            //if ((clientList != null) && (!(string.IsNullOrEmpty(sch) || string.IsNullOrWhiteSpace(sch))))
            //{
            //    clientList = clientList.Where(x => x.Clnt_Name.ToLower().Contains(sch.ToLower()) || x.Clnt_Id.Contains(sch)).ToList();

            //    Select2DTO singleClient;
            //    foreach (var item in clientList.Take(10))
            //    {
            //        singleClient = new Select2DTO();
            //        singleClient.id = item.Clnt_Id;
            //        singleClient.text = item.Clnt_Name;
            //        ClientList.Add(singleClient);
            //    }

            //}

            string JSONString = string.Empty;
          
            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(clientList);
            return new ContentResult { Content = JSONString, ContentType = "application/json" };

          

        }

        public ActionResult DownloadShipmentFile()
        {
            //string path = Server.MapPath(String.Format("~/App_Data/uploads/{0}", fileName));
            string path = Server.MapPath("~/App_Data/ShipmentTypes.xlsx");
            if (System.IO.File.Exists(path))
            {
                return File(path, "application/vnd.ms-excel", "Shipment Types.xlsx");
            }
            return HttpNotFound();
        }

        public ActionResult DownloadMrmFile()
        {
            //string path = Server.MapPath(String.Format("~/App_Data/uploads/{0}", fileName));
            string path = Server.MapPath("~/App_Data/SampleMRMWithData.xlsx");
            if (System.IO.File.Exists(path))
            {
                return File(path, "application/vnd.ms-excel", "Sample MRM With Data.xlsx");
            }
            return HttpNotFound();
        }


        


        public ActionResult DownloadCityFile()
        {
            //string path = Server.MapPath(String.Format("~/App_Data/uploads/{0}", fileName));
            string path = Server.MapPath("~/App_Data/MRMCityList.xlsx");
            if (System.IO.File.Exists(path))
            {
                return File(path, "application/vnd.ms-excel", "MRM City File.xlsx");
            }
            return HttpNotFound();
        }



        //
        // GET: /CardConsignment/
        public ActionResult Index()
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            return View();
        }


        //public ActionResult BookingPrints()
        //{
        //    if (Session["userId"] == null)
        //    {
        //        return RedirectToAction("Login", "Users");
        //    }
        //    return View();
        //}




        //Booking Slips
        public ActionResult BookingSlips(string FilterBy, string BookingDate, string ClientId, string CnFrom, string CnTo)
        {
            CardHelper ch = new CardHelper();
            ReportDocument Rd = new ReportDocument();

            var result = ch.getBookingByClientIdOrCNRange(FilterBy, BookingDate, ClientId, CnFrom, CnTo);

            //foreach (var item in result)
            //{
            //    QRCodeGenerator qrGenerator = new QRCodeGenerator();
            //    QRCodeData qrCodeData = qrGenerator.CreateQrCode("The text which should be encoded.", QRCodeGenerator.ECCLevel.Q);
            //    QRCode qrCode = new QRCode(qrCodeData);
            //    Bitmap qrCodeImage = qrCode.GetGraphic(20);

            //    using (MemoryStream ms = new MemoryStream())
            //    {
            //        qrCodeImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
            //        byte[] byteImage = ms.ToArray();
            //        item.QrCode = byteImage;
            //    }

            //}


            foreach (var item in result)
            {

                BarcodeWriter writer = new BarcodeWriter { Format = BarcodeFormat.QR_CODE };
                //writer.Options = options; 

                var bc_result = writer.Write(item.Cn_Number);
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



        //Bank Stickers
        public ActionResult BankStickers(string FilterBy, string BookingDate, string ClientId, string CnFrom, string CnTo)
        {
            CardHelper ch = new CardHelper();
            ReportDocument Rd = new ReportDocument();

            var result = ch.getBookingByClientIdOrCNRange(FilterBy, BookingDate, ClientId, CnFrom, CnTo);


            //test start
            List<BankBooking> lst = new List<BankBooking>();
            foreach (BankBooking item in result)
            {
                BankBooking bk1 = new BankBooking();
                if (item.Pcs > 1)
                {
                    for (int i = 1; i <= item.Pcs; i++)
                    {
                        BankBooking bk2 = new BankBooking();
                        bk2.Customer_Name = item.Customer_Name;
                        bk2.Cn_Number = item.Cn_Number;
                        bk2.Short_CN = item.Cn_Number.Substring(2, 9).ToString();
                        bk2.Destination = item.Destination;
                        bk2.Pcs = item.Pcs;
                        bk2.Multiple_Pcs = i.ToString() + "/" + item.Pcs.ToString();
                        bk2.Weight = item.Weight;
                        lst.Add(bk2);
                    }
                }
                else
                {
                    bk1.Customer_Name = item.Customer_Name;
                    bk1.Cn_Number = item.Cn_Number;
                    bk1.Short_CN = item.Cn_Number.Substring(2, 9).ToString();
                    bk1.Destination = item.Destination;
                    bk1.Pcs = item.Pcs;
                    bk1.Weight = item.Weight;
                    bk1.Multiple_Pcs = item.Pcs.ToString() + "/" + item.Pcs.ToString();
                    lst.Add(bk1);
                }

            }

            //for (int i = 1; i < result.Count; i++)
            //{
            //    if (result[i].Pcs > 1)
            //    {
            //        for (int j = 1; j < result[i].Pcs; j++)
            //        {
            //            result[i].Multiple_Pcs = j.ToString() + "/" + result[i].Pcs.ToString();
            //            bk_lst.Add(result[i]);
            //        }
            //    }
            //    else
            //    {
            //        result[i].Multiple_Pcs = result[i].Pcs.ToString() + "/" + result[i].Pcs.ToString();
            //        bk_lst.Add(result[i]);
            //    }
            //}

            //test end



            //var lst = (from p in bk_lst
            //           select new
            //           {
            //               Customer_Name = p.Customer_Name,
            //               Cn_Number = p.Cn_Number,
            //               Short_CN = p.Cn_Number.Substring(2, 9).ToString(),
            //               Destination = p.Destination,
            //               Pcs = p.Pcs,
            //               Multiple_Pcs = p.Multiple_Pcs,
            //               Weight = p.Weight + "Grm"
            //           }).ToList();

            try
            {
                if (lst.Count > 0)
                {

                    Rd.Load(Path.Combine(Server.MapPath("~/Report/"), "BankSticker.rpt"));
                    Rd.SetDataSource(lst);
                    Rd.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "Stickers");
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











        public ActionResult FileUpload()
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {

                return View();
            }


        }




        public ActionResult WithData()
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {

                Session["loaded_data"] = null;//Clear all loaded files

                //CityId = Session["ctid"].ToString();
                //Clients = cd.getClients(CityId);
                var cityList = cd.getAllCities();
                var shpList = cd.getAllShipmentTypes();
                var filesList = cd.getAllFiles();



                ViewBag.Destination = new SelectList(cityList, "City_Id", "City_Name");
                ViewBag.ShipmentType = new SelectList(shpList, "shipment_code_id", "shipment_type");
                ViewBag.Files = new SelectList(filesList, "FileId", "file_name");

                return View();
            }
        }



        public ActionResult MissingNumber()
        {
            //if (Session["userId"] == null)
            //{
            //    return RedirectToAction("Login", "Users");
            //}
            //else
            //{


            return View();
            // }
        }




        [HttpPost]
        public ActionResult ExcelUpload()
        {
            try
            {

                if (Session["userId"] == null)
                {
                    return RedirectToAction("Login", "Users");
                }

                var CityId = Session["ctid"] != null ? Session["ctid"].ToString() : "0";

                if (Request.Files.Count > 0)
                {
                    HttpPostedFileBase excelFile = null;
                    List<BankBooking> bankdata = new List<BankBooking>();

                    excelFile = Request.Files[0];

                    var ext = Path.GetExtension(excelFile.FileName);

                    //   long   FileId= cd.SaveFile(excelFile.FileName, CityId, excelFile.ContentLength);

                    if (ext.ToLower() == ".xls" || ext.ToLower() == ".xlsx")
                    {

                        using (var package = new ExcelPackage(excelFile.InputStream))
                        {
                            BankBooking s = null;
                            ExcelWorksheet worksheet = package.Workbook.Worksheets[1];

                            //var total_column = GetTotalColumns(worksheet);
                            var total_column = 17; //fixing colums because we have some emty columns in excel file
                            var total_row = GetTotalRow(worksheet);

                            int col = 1;
                            var start = worksheet.Dimension.Start;
                            var end = worksheet.Dimension.End;



                            for (int row = start.Row; row <= total_row; row++)
                            {





                                if (row == 1)
                                {
                                    for (col = 1; col <= total_column; col++)
                                    {
                                        if (col == 1)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "").Trim();
                                            if (h.ToLower() != "ser no.")
                                            {
                                                return Json("File is not in correct format. Please check '" + h + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 2)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "customer name")
                                            {
                                                return Json("File is not in correct format. Please check '" + h + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 3)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "reference no")
                                            {
                                                return Json("File is not in correct format. Please check " + h + " column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 4)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "address")
                                            {
                                                return Json("File is not in correct format. Please check '" + h + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 5)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "contact #")
                                            {
                                                return Json("File is not in correct format. Please check '" + h + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 6)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "product name")
                                            {
                                                return Json("File is not in correct format. Please check '" + h + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 7)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "branch code")
                                            {
                                                return Json("File is not in correct format. Please check '" + h + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 8)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "br name")
                                            {
                                                return Json("File is not in correct format. Please check '" + h + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 9)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "br address")
                                            {
                                                return Json("File is not in correct format. Please check '" + h + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 10)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "client id")
                                            {
                                                return Json("File is not in correct format. Please check '" + h + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 11)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "o_date")
                                            {
                                                return Json("File is not in correct format. Please check '" + h + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 12)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "pcs")
                                            {
                                                return Json("File is not in correct format. Please check '" + h + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 13)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "cost center")
                                            {
                                                return Json("File is not in correct format. Please check '" + h + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 14)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "cell 1")
                                            {
                                                return Json("File is not in correct format. Please check '" + h + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 15)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "cell 2")
                                            {
                                                return Json("File is not in correct format. Please check '" + h + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 16)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "email")
                                            {
                                                return Json("File is not in correct format. Please check '" + h + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 17)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "destination id")
                                            {
                                                return Json("File is not in correct format. Please check '" + h + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            }
                                        }

                                    }
                                }
                                else if (row > 1)
                                {
                                    s = new BankBooking();
                                    // for (col = 1; worksheet.Cells[row, col].Value != null; col++)
                                    for (col = 1; col <= total_column; col++)
                                    {
                                        if (col == 2)
                                        {
                                            s.Customer_Name = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "").Trim();
                                        }
                                        else if (col == 3)
                                        {
                                            s.Reference_No = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "").Trim();
                                            //if (s.Reference_No.Length < 10)
                                            //{
                                            //    s.error = "Reference # " + s.Reference_No + " is not correct ";
                                            //    return Json(s, JsonRequestBehavior.AllowGet);
                                            //    // break;
                                            //}
                                        }
                                        else if (col == 4)
                                        {
                                            s.Address = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "").Trim();
                                        }
                                        else if (col == 5)
                                        {
                                            s.Contact_No = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "").Trim();
                                        }
                                        else if (col == 6)
                                        {
                                            s.Product_Name = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "").Trim();
                                        }
                                        else if (col == 7)
                                        {
                                            s.Br_Code = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "").Trim();
                                        }
                                        else if (col == 8)
                                        {
                                            s.Br_Name = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "").Trim();
                                        }
                                        else if (col == 9)
                                        {
                                            s.Br_Address = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "").Trim();
                                        }
                                        else if (col == 10)
                                        {
                                            s.Client_Id = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "").Trim();
                                        }
                                        else if (col == 11)
                                        {
                                            //double date = double.Parse(Convert.ToString(worksheet.Cells[row, col].Value));
                                            //s.ODate = DateTime.FromOADate(date).ToString("dd-MM-yyyy");
                                            s.ODate = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "").Trim();
                                        }
                                        else if (col == 12)
                                        {
                                            string pcs = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "");
                                            s.Pcs = !string.IsNullOrEmpty(pcs) ? Convert.ToInt32(pcs) : 1;
                                        }
                                        else if (col == 13)
                                        {
                                            s.CostCenter = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "");
                                        }
                                        else if (col == 14)
                                        {
                                            s.Cell1 = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "");
                                        }
                                        else if (col == 15)
                                        {
                                            s.Cell2 = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "");
                                        }
                                        else if (col == 16)
                                        {
                                            s.Email = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "");
                                        }
                                        else if (col == 17)
                                        {
                                            var dest_id = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "");
                                            s.Destination_Id = !string.IsNullOrEmpty(dest_id) ? dest_id.PadLeft(5, '0') : dest_id;
                                        }
                                        s.IsUsed = false;
                                        s.User_Id = Session["userId"].ToString();
                                    }


                                    //if (cd.getByReference(s.Reference_No))
                                    //{

                                    //    s.IsUsed = true;
                                    //}

                                    if (row == 1625)
                                    {
                                        var x = 1;
                                    }

                                    s.Station_Id = CityId;
                                    // s.FileId = FileId;
                                    bankdata.Add(s);


                                }



                            }


                        }


                        var rs = cd.New_SaveFileData(bankdata, excelFile.FileName, CityId, excelFile.ContentLength);

                        //if file uploaded successfully fill static loaded data.
                        if (rs == true)
                        {
                            //LoadClientId = bankdata[0].Client_Id.PadLeft(6, '0');
                            //LoadODate = bankdata[0].ODate;

                            Session["loaded_data"] = null;
                            Session["loaded_data"] = bankdata;

                            string Userid = Session["userId"].ToString();
                            var bookingList = bankdata.Where(a => !string.IsNullOrEmpty(a.Cn_Number) && a.User_Id == Userid).ToList();
                        }





                        // filedata = bankdata;

                        //var jsonResult = Json(bankdata, JsonRequestBehavior.AllowGet);
                        //jsonResult.MaxJsonLength = int.MaxValue;
                        //return jsonResult;
                        return Json("File Uploaded", JsonRequestBehavior.AllowGet);
                    }
                    else if (excelFile.FileName.EndsWith(".csv"))
                    {
                        StreamReader csvReader = new StreamReader(excelFile.InputStream);
                        {
                            string inputLine = "";
                            var count = 1;
                            while ((inputLine = csvReader.ReadLine()) != null)
                            {
                                if(count == 1)
                                {
                                    string[] values = inputLine.Split(new Char[] { ',' });
                                        if (values[0].ToLower() != "ser no.")
                                        {
                                            return Json("File is not in correct format. Please check '" + values[0] + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                          
                                        }
                                        else if (values[1].ToLower() != "customer name")
                                        {
                                            
                                            return Json("File is not in correct format. Please check '" + values[1] + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            
                                        }
                                        else if (values[2].ToLower() != "reference no")
                                        {
                                            return Json("File is not in correct format. Please check " + values[2] + " column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            
                                        }
                                        else if (values[3].ToLower() != "address")
                                        {
                                            return Json("File is not in correct format. Please check '" + values[3] + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            
                                        }
                                        else if (values[4].ToLower() != "contact #")
                                        {
                                            return Json("File is not in correct format. Please check '" + values[4] + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            
                                        }
                                        else if (values[5].ToLower() != "product name")
                                        {
                                            return Json("File is not in correct format. Please check '" + values[5] + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            
                                        }
                                        else if (values[6].ToLower() != "branch code")
                                        {
                                            return Json("File is not in correct format. Please check '" + values[6] + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            
                                        }
                                        else if (values[7].ToLower() != "br name")
                                        {
                                            return Json("File is not in correct format. Please check '" + values[7] + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            
                                        }
                                        else if (values[8].ToLower() != "br address")
                                        {
                                            return Json("File is not in correct format. Please check '" + values[8] + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            
                                        }
                                        else if (values[9].ToLower() != "client id")
                                        {
                                            return Json("File is not in correct format. Please check '" + values[9] + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            
                                        }
                                        else if (values[10].ToLower() != "o_date")
                                        {
                                            return Json("File is not in correct format. Please check '" + values[10] + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            
                                        }
                                        else if (values[11].ToLower() != "pcs")
                                        {
                                            return Json("File is not in correct format. Please check '" + values[11] + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            
                                        }
                                        else if (values[12].ToLower() != "cost center")
                                        {
                                            return Json("File is not in correct format. Please check '" + values[12] + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            
                                        }
                                        else if (values[13].ToLower() != "cell 1")
                                        {
                                            return Json("File is not in correct format. Please check '" + values[13] + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            
                                        }
                                        else if (values[14].ToLower() != "cell 2")
                                        {
                                            return Json("File is not in correct format. Please check '" + values[14] + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            
                                        }
                                        else if (values[15].ToLower() != "email")
                                        {
                                            return Json("File is not in correct format. Please check '" + values[15] + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            
                                        }
                                        else if (values[16].ToLower() != "destination id")
                                        {
                                            return Json("File is not in correct format. Please check '" + values[16] + "' column or download sample file for detail.", JsonRequestBehavior.AllowGet);
                                            
                                        }
                                        else
                                        {
                                            count++;
                                        }

                                }
                                else
                                {
                                    string[] values = inputLine.Split(new Char[] { ',' });
                                    BankBooking booking = new BankBooking();
                                    booking.Customer_Name = values[1].ToString();
                                    booking.Reference_No = values[2].ToString();
                                    booking.Address = values[3].ToString();
                                    booking.Contact_No = values[4].ToString();
                                    booking.Product_Name = values[5].ToString();
                                    booking.Br_Code = values[6].ToString();
                                    booking.Br_Name = values[7].ToString();
                                    booking.Br_Address = values[8].ToString();
                                    booking.Client_Id = values[9].ToString();
                                    booking.ODate = values[10].ToString();
                                    booking.Pcs = Convert.ToInt32(values[11]);
                                    booking.CostCenter = values[12].ToString();
                                    booking.Cell1 = values[13].ToString();
                                    booking.Cell2 = values[14].ToString();
                                    booking.Email = values[15].ToString();
                                    booking.Destination_Id = values[16].ToString();
                                    booking.IsUsed = false;
                                    booking.User_Id = Session["userId"].ToString();
                                    booking.Station_Id = CityId;
                                    bankdata.Add(booking);
                                    
                                }
                                count++;
                            }
                            csvReader.Close();
                        }
                        var rs = cd.New_SaveFileData(bankdata, excelFile.FileName, CityId, excelFile.ContentLength);
                        return Json("File Uploaded", JsonRequestBehavior.AllowGet);
                        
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



        public JsonResult getFileDataByFileId(string ClientId, string ODate)
        {
            try
            {

                //var filedataLoad = cd.getFileData(ClientId, ODate);
                var filedataLoad = cd.getFileData(ClientId, ODate);

                if (filedataLoad != null && filedataLoad.Count > 0)
                {
                    //LoadClientId = ClientId;
                    //LoadODate = ODate;

                    Session["loaded_data"] = null;
                    Session["loaded_data"] = filedataLoad;

                    string Userid = Session["userId"].ToString();
                    //var bookingList = filedataLoad.Where(a => !string.IsNullOrEmpty(a.Cn_Number) && a.User_Id == Userid).ToList();
                    var bookingList = filedataLoad.Where(a => !string.IsNullOrEmpty(a.Cn_Number)).ToList();

                    //return Json(bookingList, JsonRequestBehavior.AllowGet);

                    string rs1 = (filedataLoad.Count > 0) ? "ok" : "No file record found.";
                    List<BankBooking> rs2 = (bookingList.Count > 0) ? bookingList.OrderByDescending(x => x.Activity).Take(100).ToList() : filedataLoad;
                    var tuple = new Tuple<string, List<BankBooking>>(rs1, rs2);

                    var jsonResult = Json(tuple, JsonRequestBehavior.AllowGet);
                    jsonResult.MaxJsonLength = int.MaxValue;
                    return jsonResult;

                    //return Json(tuple, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json("", JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }







        public JsonResult getByReference(string Reference, string ClientId)
        {
            try
            {
                CardHelper ch = new CardHelper();

                //ch.getByClientStationOdate(,,);

                if (Session["loaded_data"] != null)
                {
                    var loaded_data = (List<BankBooking>)Session["loaded_data"];

                    //var data = loaded_data.Where(a => a.Reference_No == Reference && a.Client_Id == LoadClientId && a.ODate == LoadODate).FirstOrDefault();

                    var data = loaded_data.Where(a => a.Reference_No == Reference && a.Client_Id == ClientId.PadLeft(6, '0')).FirstOrDefault();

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



        public JsonResult getClient(string ClientId)
        {
            try
            {

                var CityId = Session["ctid"].ToString();
                var Clients = cd.getClients(CityId);

                var data = Clients.Where(a => a.Clnt_Id.PadLeft(6, '0') == ClientId.PadLeft(6, '0')).FirstOrDefault();
                if (data != null)
                {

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




        //For MRM Booking Reports - Client Name
        public JsonResult getClientById(string ClientId, string CityId)
        {
            try
            {
                if (string.IsNullOrEmpty(CityId))
                {
                    CityId = Session["ctid"] != null ? Session["ctid"].ToString() : "0";
                }
                else
                {

                }

                DAL.Client data = null;
                if (Session["app"].ToString() == "MRM" && Session["user_clients"].ToString() != "ALL")
                {
                    var lst = (List<DAL.Client>)Session["user_clients"];
                    data = lst.Where(a => a.Clnt_Id.PadLeft(6, '0') == ClientId.PadLeft(6, '0')).FirstOrDefault();
                }
                else
                {
                    //CityId = Session["ctid"].ToString();
                    data = cd.getClients(CityId).Where(a => a.Clnt_Id.PadLeft(6, '0') == ClientId.PadLeft(6, '0')).FirstOrDefault();
                    Session["ClientInforamtion"] = data;
                }


                if (data != null)
                {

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
        //With Data Save
        public ActionResult SaveBankData(BankBooking bb)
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
                    // bb.UserName=Session["userName"].ToString ();

                    bb.Station_Id = Session["ctid"].ToString();

                    if (bb.IsEdit == false)
                    {
                        if (cd.checkCNExits(bb.Cn_Number))
                        {
                            return Json("duplicate", JsonRequestBehavior.AllowGet);
                        }
                    }

                    if (Session["loaded_data"] != null)
                    {
                        var loaded_data = (List<BankBooking>)Session["loaded_data"];

                        var mod = loaded_data.Where(x => x.Reference_No == bb.Reference_No && x.ODate == bb.ODate && x.Client_Id.PadLeft(6, '0') == bb.Client_Id.PadLeft(6, '0')).FirstOrDefault();
                        if (mod != null)
                        {
                            bb.Contact_No = mod.Contact_No;
                            bb.FileId = mod.FileId;
                            bb.Product_Name = mod.Product_Name;
                            bb.Br_Code = mod.Br_Code;
                            bb.Br_Name = mod.Br_Name;
                            bb.Br_Address = mod.Br_Address;
                        }
                        else
                        {
                            return Json("", JsonRequestBehavior.AllowGet);
                        }

                    }

                    var result = cd.SaveBankBooking(bb, bb.Client_Id, bb.ODate);

                    if (result == true)
                    {

                        //if (bookingList.Where(a => a.Ref_No == bb.Ref_No).Count() > 0)
                        //{
                        //    bookingList.Remove(bookingList.Where(a => a.Ref_No == bb.Ref_No).FirstOrDefault());
                        //}


                        //  LoadedData.Add(bb);

                        //LoadedData.Where(a => a.Reference_No.Contains(bb.Reference_No) && a.Client_Id == LoadClientId && a.ODate == LoadODate).FirstOrDefault(b => b.IsUsed == true && b.Cn_Number == bb.Cn_Number);
                        var loaded_data = (List<BankBooking>)Session["loaded_data"];
                        
                        loaded_data.Where(a => a.Reference_No == bb.Reference_No && a.Client_Id == bb.Client_Id && a.ODate == bb.ODate).
                                                Select(b =>
                                                {
                                                    b.IsUsed = true;
                                                    b.Cn_Number = bb.Cn_Number;
                                                    b.Pbag = bb.Pbag;
                                                    b.Shipper_Name = bb.Shipper_Name;
                                                    b.Booking_Date = bb.Booking_Date;
                                                    b.Cour_Id = bb.Cour_Id.PadLeft(5, '0');
                                                    b.Weight = bb.Weight;
                                                    b.Insurance = bb.Insurance;
                                                    b.Pcs = bb.Pcs;
                                                    b.CostCenter = bb.CostCenter;
                                                    b.Remarks = bb.Remarks;

                                                    return b;

                                                }).ToList();
                        Session["loaded_data"] = null;
                        Session["loaded_data"] = loaded_data;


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
        //With Data Update
        public ActionResult UpdateBankData(BankBooking bb)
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
                    // bb.UserName=Session["userName"].ToString ();

                    bb.Station_Id = Session["ctid"].ToString();

                    var result = cd.UpdateBankBooking(bb);
                    if (result == true)
                    {
                        //LoadedData.Where(a => a.Reference_No == bb.Reference_No && a.Cn_Number == bb.Cn_Number && a.Client_Id == bb.Client_Id).FirstOrDefault().Pbag == bb.Pbag;

                        if (Session["loaded_data"] != null)
                        {
                            var loaded_data = (List<BankBooking>)Session["loaded_data"];

                            foreach (var item in loaded_data.Where(x => x.Cn_Number == bb.Cn_Number && x.Reference_No == bb.Reference_No && x.Client_Id == bb.Client_Id))
                            {
                                item.Pbag = !string.IsNullOrEmpty(bb.Pbag) ? bb.Pbag.ToUpper() : item.Pbag;
                                item.Shipment_Type_Id = !string.IsNullOrEmpty(bb.Shipment_Type_Id) ? bb.Shipment_Type_Id : item.Shipment_Type_Id;
                                item.Bank_Date = !string.IsNullOrEmpty(bb.Bank_Date) ? bb.Bank_Date : item.Bank_Date;
                                item.Cour_Id = !string.IsNullOrEmpty(bb.Cour_Id) ? bb.Cour_Id : item.Cour_Id;
                                item.Weight = bb.Weight;
                                item.Insurance = bb.Insurance;
                                item.Pcs = bb.Pcs;
                                item.CostCenter = !string.IsNullOrEmpty(bb.CostCenter) ? bb.CostCenter : item.CostCenter;
                                item.Remarks = !string.IsNullOrEmpty(bb.Remarks) ? bb.Remarks : item.Remarks;
                                item.Destination_Id = !string.IsNullOrEmpty(bb.Destination_Id) ? bb.Destination_Id : item.Destination_Id;
                                item.Cell1 = !string.IsNullOrEmpty(bb.Cell1) ? bb.Cell1 : item.Cell1;
                                item.Cell2 = !string.IsNullOrEmpty(bb.Cell2) ? bb.Cell2 : item.Cell2;
                                item.Email = !string.IsNullOrEmpty(bb.Email) ? bb.Email : item.Email;

                            }

                            Session["loaded_data"] = null;
                            Session["loaded_data"] = loaded_data;

                        }

                        //  LoadedData.Where(a => a.Reference_No.Contains(bb.Ref_No) && a.Client_Id == LoadClientId && a.ODate == LoadODate).FirstOrDefault().Cn_Number = bb.Cn_Number;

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

                        if (Session["loaded_data"] != null)
                        {
                            var loaded_data = (List<BankBooking>)Session["loaded_data"];

                            loaded_data.Remove(loaded_data.Where(a => a.Reference_No == Reference).FirstOrDefault());

                            loaded_data.Where(a => a.Reference_No == Reference).FirstOrDefault().IsUsed = false;

                            Session["loaded_data"] = null;
                            Session["loaded_data"] = loaded_data;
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
                    return Json(ex.Message.ToString(), JsonRequestBehavior.AllowGet);
                }

            }

        }


        public JsonResult getEditByReference(string Reference, string Cn)
         {
            try
            {
                if (Session["loaded_data"] != null)
                {
                    var loaded_data = (List<BankBooking>)Session["loaded_data"];

                    var data = loaded_data.Where(a => a.Reference_No == Reference && a.Cn_Number == Cn).LastOrDefault();

                    if (data != null)
                    {
                        loaded_data.Where(a => a.Reference_No == Reference && a.Cn_Number == Cn).LastOrDefault().IsUsed = false;

                        Session["loaded_data"] = null;
                        Session["loaded_data"] = loaded_data;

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

                var loaded_data = (List<BankBooking>)Session["loaded_data"];

                if (IsEdit == false && loaded_data.Where(a => a.Cn_Number != null).Where(b => b.Cn_Number.Contains(CN)).Count() > 0)
                {
                    return Json("", JsonRequestBehavior.AllowGet);
                }


                //if (LoadedData.Where(a => a.Cn_Number.Contains(CN) && IsEdit==false).Count() > 0)
                //{
                //    return Json("", JsonRequestBehavior.AllowGet);
                //}

                var data = cd.getByCN(CN).ToString();

                return Json(data, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                //return Json(ex.Message, JsonRequestBehavior.AllowGet);
                return Json("error", JsonRequestBehavior.AllowGet);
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




        public ActionResult ExportToExcel(string Columnlist, string ODate, string ClientId)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            //string currentUrl = "/ExportToExcel/ExportData";

            if (Session["userId"] != null)
            {
                ExportHelper ek = new ExportHelper();
                ////List<BankBooking> bklist = new List<BankBooking>();

                ////bklist = cd.getExportData(FileId);
                //string ClientId = LoadClientId;
                //string oDate = LoadODate;

                DataTable bklist = new DataTable();

                var uid = Convert.ToInt32(Session["userId"].ToString());

                bklist = cd.getExportData(ClientId, ODate, uid, Columnlist);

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




        //Export MRM Booking - Excel
        public ActionResult MRMBookingReport(int ReportType, string C_Id, string ColumnList, string StationList, string DateFrom, string DateTo,string report_type_Booking, string report_type_Booking_Delivery)
        {
            List<DAL.Client> lst;
            if (Session["userId"] != null)
            {
                try
                {

                    
                    ExportHelper ek = new ExportHelper();
                    //DataTable bklist = new DataTable();

                    List<BankBooking> bklist = new List<BankBooking>();

                    //For ReportType = 1 Only - Filter Central Client Data With User Allowed City
                    if (ReportType == 1)
                    {

                      //  var central_clnt_lst = cd.getClientsByCentralId(Convert.ToInt32(C_Id));

                      //  List<Client> usr_cc_lst = null;
                       // List<City> usr_ct_lst = null;
                        //if (Session["app"].ToString() == "MRM" && Session["user_central_clients"] != null)
                        //{
                        //    usr_cc_lst = (List<Client>)Session["user_central_clients"];
                        //    usr_cc_lst = usr_cc_lst.Where(x => Convert.ToInt32(x.Central_Id) == Convert.ToInt32(C_Id)).ToList();
                        //}

                        //  string clnts = string.Join(",", usr_cc_lst.Select(s => "'" + s.Clnt_Id + "'"));

                        //    bklist = cd.getMRMBooking(ReportType, clnts, C_Id, ColumnList, StationList, DateFrom, DateTo);
                        bklist = cd.getMRMBooking(ReportType, "", C_Id, ColumnList, StationList, DateFrom, DateTo);

                    }
                    else
                    {
                        if (Session["user_clients"].ToString() != "ALL")
                        {
                            lst = (List<DAL.Client>)Session["user_clients"];
                            lst = lst.Where(x => x.Clnt_Id == C_Id.PadLeft(6, '0')).ToList();
                            if (!lst.Any())
                            {
                                return Json("No Data / Client Not Assigned", JsonRequestBehavior.AllowGet);
                            }
                        }
                        
                        bklist = cd.getMRMBooking(ReportType, C_Id, "", ColumnList, StationList, DateFrom, DateTo);
                    }

                    var user_cities = (List<City>)Session["user_cities"];

                    //////List<int> ct_ids = (List<int>)Session["cityId"];
                    ////bklist = bklist.AsEnumerable().Where(x => user_cities.Select(c => Convert.ToInt32(c.City_Id)).Contains(Convert.ToInt32(x.Field<string>("Station_Id")))).CopyToDataTable();
                    bklist = bklist.Where(x => user_cities.Select(c => Convert.ToInt32(c.City_Id)).Contains(Convert.ToInt32(x.Station_Id))).ToList();
                    if (Session["user_clients"].ToString() != "ALL")
                    {
                        lst = (List<DAL.Client>)Session["user_clients"];
                        bklist = bklist.Where(x => lst.Select(c => Convert.ToInt32(c.Clnt_Id)).Contains(Convert.ToInt32(x.Client_Id))).ToList();
                    }
                    if (bklist.Count > 0)
                    {
                        if (report_type_Booking_Delivery == "on")
                        {
                            var filter_cols = ColumnList.Split(',').ToList();


                            //Filter CN NUmber for online
                            var cn_list = bklist.Where(x => string.IsNullOrEmpty(x.Reason) && !string.IsNullOrEmpty(x.Cn_Number)).Select(x => x.Cn_Number).ToList();


                            //Creating comma seprated string of cn numbers
                            string cns = string.Join(",", cn_list.Select(s => "'" + s + "'"));

                            //Get POD from online
                            ////var online_pod = cd.GetBulkPodOnline(cns);
                            var online_pod = cd.GetLatestStatus(cns);
                            List<SampleBankBookingModel> info = new List<SampleBankBookingModel>();
                            //Fill online result in Bulk POD Report
                            if (online_pod.Count > 0)
                            {


                                /* foreach (var item in online_pod)
                                 {
                                     bklist.Where(x => x.Cn_Number == item.cn_number).FirstOrDefault().Status = item.status;
                                     bklist.Where(x => x.Cn_Number == item.cn_number).FirstOrDefault().Reason = item.reason;
                                     bklist.Where(x => x.Cn_Number == item.cn_number).FirstOrDefault().receivername = item.receiver_name;
                                 } */


                                //if (report_type_Booking_Delivery == "on")
                                //{
                                info = (from y in bklist
                                        join x in online_pod on y.Cn_Number equals x.cn_number
                                        into gj
                                        from b in gj.DefaultIfEmpty()
                                        select new SampleBankBookingModel
                                        {
                                            ODate = y.ODate == null ? "" : y.ODate,
                                            Booking_Date = y.Booking_Date == null ? "" : y.Booking_Date,
                                            Cn_Number = y.Cn_Number == null ? "" : y.Cn_Number,
                                            Shipper_Origin = y.Shipper_Origin == null ? "" : y.Shipper_Origin,
                                            Client_Id = y.Client_Id == null ? "" : y.Client_Id,
                                            Shipper_Name = y.Shipper_Name == null ? "" : y.Shipper_Name,
                                            Shipper_Phone = y.Shipper_Phone == null ? "" : y.Shipper_Phone,
                                            Shipper_Address = y.Shipper_Address == null ? "" : y.Shipper_Address,
                                            Shipper_Vendor_Id = y.Shipper_Vendor_Id == null ? "" : y.Shipper_Vendor_Id,
                                            Shipper_Vendor_Name = y.Shipper_Vendor_Name == null ? "" : y.Shipper_Vendor_Name,
                                            Shipper_Vendor_Phone = y.Shipper_Vendor_Phone == null ? "" : y.Shipper_Vendor_Phone,
                                            Shipper_Vendor_Address = y.Shipper_Vendor_Address == null ? "" : y.Shipper_Vendor_Address,
                                            CostCenter = y.CostCenter == null ? "" : y.CostCenter,
                                            Customer_Name = y.Customer_Name == null ? "" : y.Customer_Name,
                                            Reference_No = y.Reference_No == null ? "" : y.Reference_No,
                                            Address = y.Address == null ? "" : y.Address,
                                            Contact_No = y.Contact_No == null ? "" : y.Contact_No,
                                            Cell1 = y.Cell1 == null ? "" : y.Cell1,
                                            Cell2 = y.Cell2 == null ? "" : y.Cell2,
                                            Email = y.Email == null ? "" : y.Email,
                                            Bank_Date = y.Bank_Date == null ? "" : y.Bank_Date,
                                            Br_Code = y.Br_Code == null ? "" : y.Br_Code,
                                            Br_Name = y.Br_Name == null ? "" : y.Br_Name,
                                            Br_Address = y.Br_Address == null ? "" : y.Br_Address,
                                            Product_Name = y.Product_Name == null ? "" : y.Product_Name,
                                            Cour_Id = y.Cour_Id == null ? "" : y.Cour_Id,
                                            Weight = y.Weight,
                                            Pcs = y.Pcs,
                                            BookingType = y.BookingType == null ? "" : y.BookingType,
                                            Shipment_Type = y.Shipment_Type == null ? "" : y.Shipment_Type,
                                            Insurance = 0,
                                            Destination = y.Destination == null ? "" : y.Destination,
                                            Status = string.IsNullOrEmpty(gj.Select(x => x.status).FirstOrDefault()) ? y.Status : gj.Select(x => x.status).FirstOrDefault(),
                                            Reason = !string.IsNullOrEmpty(y.Reason) ? y.Reason : gj.Select(x => x.reason).FirstOrDefault(),
                                            Reason_Date = string.IsNullOrEmpty(gj.Select(x => x.reasondate).FirstOrDefault()) ? y.Reason_Date : gj.Select(x => x.reasondate).FirstOrDefault(),
                                            Remarks = string.IsNullOrEmpty(gj.Select(x => x.remarks).FirstOrDefault()) ? y.Remarks : gj.Select(x => x.remarks).FirstOrDefault(),
                                            receivername = string.IsNullOrEmpty(gj.Select(x => x.receiver_name).FirstOrDefault()) ? y.receivername : gj.Select(x => x.receiver_name).FirstOrDefault(),
                                            cnic_no = string.IsNullOrEmpty(gj.Select(x => x.cnic_no).FirstOrDefault()) ? y.cnic_no : gj.Select(x => x.cnic_no).FirstOrDefault(),
                                            ActivityDate = string.IsNullOrEmpty(gj.Select(x => x.activity_date).FirstOrDefault()) ? y.ActivityDate : gj.Select(x => x.activity_date).FirstOrDefault()
                                        }).ToList();
                                
                                GridView gv = new GridView();

                                Response.ClearContent();
                                gv.DataSource = info;
                                //gv.DataSource = bklist;
                                gv.DataBind();
                                ExcelPackage excel = new ExcelPackage();
                                var workSheet = excel.Workbook.Worksheets.Add("Sheet1");

                                var memoryStream = new MemoryStream();



                                var range = workSheet.Cells[1, 1].LoadFromCollection(info, true);
                                ///  workSheet.Column.filter_cols
                                ///  

                                //workSheet.Tables.Add(range ,$"data");

                                int beforeCount = workSheet.Dimension.End.Column;




                                if (!filter_cols.Contains("ACTIVITYDATE"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(38);

                                }
                                if (!filter_cols.Contains("CNIC_NO"))
                                {
                                    // workSheet.InsertColumn()

                                    workSheet.DeleteColumn(37);
                                }
                                if (!filter_cols.Contains("RECEIVERNAME"))
                                {
                                    // workSheet.InsertColumn()

                                    workSheet.DeleteColumn(36);
                                }
                                if (!filter_cols.Contains("REMARKS"))
                                {
                                    // workSheet.InsertColumn()

                                    workSheet.DeleteColumn(35);
                                }
                                if (!filter_cols.Contains("REASONDATE"))
                                {
                                    // workSheet.InsertColumn()

                                    workSheet.DeleteColumn(34);
                                }
                                if (!filter_cols.Contains("REASON"))
                                {
                                    // workSheet.InsertColumn()

                                    workSheet.DeleteColumn(33);
                                }
                                if (!filter_cols.Contains("STATUS"))
                                {
                                    // workSheet.InsertColumn()

                                    workSheet.DeleteColumn(32);
                                }
                                if (!filter_cols.Contains("DESTINATION"))
                                {
                                    // workSheet.InsertColumn()

                                    workSheet.DeleteColumn(31);
                                }
                                if (!filter_cols.Contains("INSURANCE"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(30);
                                }
                                if (!filter_cols.Contains("SHIPMENT_TYPE"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(29);
                                }

                                if (!filter_cols.Contains("BOOKING_TYPE"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(28);
                                }
                                if (!filter_cols.Contains("PCS"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(27);
                                }
                                if (!filter_cols.Contains("WEIGHT"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(26);
                                }

                                if (!filter_cols.Contains("COUR_ID"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(25);
                                }

                                if (!filter_cols.Contains("PRODUCT_NAME"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(24);
                                }

                                if (!filter_cols.Contains("BR_ADDRESS"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(23);
                                }
                                if (!filter_cols.Contains("BR_NAME"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(22);
                                }


                                if (!filter_cols.Contains("BR_CODE"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(21);
                                }


                                if (!filter_cols.Contains("BANK_DATE"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(20);
                                }
                                if (!filter_cols.Contains("EMAIL"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(19);
                                }


                                if (!filter_cols.Contains("CELL2"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(18);
                                }

                                if (!filter_cols.Contains("CELL1"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(17);
                                }

                                if (!filter_cols.Contains("CONTACT_NO"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(16);
                                }

                                if (!filter_cols.Contains("ADDRESS"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(15);
                                }
                                if (!filter_cols.Contains("REFERENCE_NO"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(14);
                                }
                                if (!filter_cols.Contains("CUSTOMER_NAME"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(13);
                                }

                                if (!filter_cols.Contains("COSTCENTER"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(12);
                                }
                                if (!filter_cols.Contains("SHIPPER_VENDOR_ADDRESS"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(11);
                                }
                                if (!filter_cols.Contains("SHIPPER_VENDOR_PHONE"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(10);

                                }
                                if (!filter_cols.Contains("SHIPPER_VENDOR_NAME"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(9);
                                }


                                if (!filter_cols.Contains("SHIPPER_ADDRESS"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(8);
                                }

                                if (!filter_cols.Contains("SHIPPER_PHONE"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(7);
                                }
                                if (!filter_cols.Contains("SHIPPER_NAME"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(6);
                                }
                                if (!filter_cols.Contains("CLIENT_ID"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(5);
                                }
                                if (!filter_cols.Contains("SHIPPER_ORIGIN"))
                                {
                                    // workSheet.InsertColumn()
                                    workSheet.DeleteColumn(4);
                                }
                                if (!filter_cols.Contains("CN_NUMBER"))
                                {
                                    workSheet.DeleteColumn(3);
                                    //  workSheet.Column(2).Hidden = false;
                                }
                                if (!filter_cols.Contains("BOOKING_DATE"))
                                {
                                    workSheet.DeleteColumn(2);
                                    // workSheet.Column(5).Hidden = false;
                                }
                                if (!filter_cols.Contains("ODATE"))
                                {
                                    workSheet.DeleteColumn(1);
                                    // workSheet.Column(6).Hidden = false;
                                }


                                var rptnamebooking = "MRMBookingReport.xlsx";
                                excel.SaveAs(memoryStream);
                                excel.Dispose();
                                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                                Response.AddHeader("content-disposition", "attachment;  filename=" + rptnamebooking);
                                memoryStream.WriteTo(Response.OutputStream);
                                memoryStream.Dispose();
                                Response.Flush();
                                Response.End();


                            }
                            else
                            {
                                return Json("No Data", JsonRequestBehavior.AllowGet);
                            }
                        }
                        else
                        {
                            //   List<SampleBankBookingModel> data = bklist.Select();

                            GridView gv = new GridView();

                            Response.ClearContent();
                            gv.DataSource = bklist;
                            //gv.DataSource = bklist;
                            gv.DataBind();
                            ExcelPackage excel = new ExcelPackage();
                            var workSheet = excel.Workbook.Worksheets.Add("Sheet1");

                            var memoryStream = new MemoryStream();
                            workSheet.Cells[1, 1].LoadFromCollection(bklist, true);
                            ///  workSheet.Column.filter_cols
                            ///  
                            int colCount = workSheet.Dimension.End.Column;

                            var rptname = "MRMBookingReport.csv";
                            excel.SaveAs(memoryStream);
                            excel.Dispose();
                            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                            Response.AddHeader("content-disposition", "attachment;  filename=" + rptname);
                            memoryStream.WriteTo(Response.OutputStream);
                            memoryStream.Dispose();
                            Response.Flush();
                            Response.End();
                        }

                        return File("MRMBookingReport.xls", "application/ms-excel");
                    }
                    else
                    {
                        return Json("No Data", JsonRequestBehavior.AllowGet);
                    }

                }

                catch (Exception ex)
                {
                    return Json(ex.Message, JsonRequestBehavior.AllowGet);
                }
            }
            else
            {
                return RedirectToAction("Login", "Users");
            }

        }


        public ActionResult getBookingAndDeliveryData(int ReportType, string C_Id, string ColumnList, string StationList, string DateFrom, string DateTo, string report_type_Booking, string report_type_Booking_Delivery)
        {
            List<DAL.Client> lst;
            if (Session["userId"] != null)
            {
                try
                {


                    ExportHelper ek = new ExportHelper();

                    List<BankBooking> bklist = new List<BankBooking>();
                    if (ReportType == 1)
                    {

                        var central_clnt_lst = cd.getClientsByCentralId(Convert.ToInt32(C_Id));

                        List<DAL.Client> usr_cc_lst = null;
                        List<City> usr_ct_lst = null;
                        if (Session["app"].ToString() == "MRM" && Session["user_central_clients"] != null)
                        {
                            usr_cc_lst = (List<DAL.Client>)Session["user_central_clients"];
                            usr_cc_lst = usr_cc_lst.Where(x => Convert.ToInt32(x.Central_Id) == Convert.ToInt32(C_Id)).ToList();
                        }

                        string clnts = string.Join(",", usr_cc_lst.Select(s => "'" + s.Clnt_Id + "'"));

                        bklist = cd.getMRMBooking(ReportType, clnts, C_Id, ColumnList, StationList, DateFrom, DateTo);

                    }
                    else
                    {
                        if (Session["user_clients"].ToString() != "ALL")
                        {
                            lst = (List<DAL.Client>)Session["user_clients"];
                            lst = lst.Where(x => x.Clnt_Id == C_Id.PadLeft(6, '0')).ToList();
                            if (!lst.Any())
                            {
                                return Json("No Data / Client Not Assigned", JsonRequestBehavior.AllowGet);
                            }
                        }
                        bklist = cd.getMRMBooking(ReportType, C_Id, "", ColumnList, StationList, DateFrom, DateTo);
                    }

                    var user_cities = (List<City>)Session["user_cities"];
                    bklist = bklist.Where(x => user_cities.Select(c => Convert.ToInt32(c.City_Id)).Contains(Convert.ToInt32(x.Station_Id))).ToList();
                    if (Session["user_clients"].ToString() != "ALL")
                    {
                        lst = (List<DAL.Client>)Session["user_clients"];
                        bklist = bklist.Where(x => lst.Select(c => Convert.ToInt32(c.Clnt_Id)).Contains(Convert.ToInt32(x.Client_Id))).ToList();
                    }
                    if (bklist.Count > 0)
                    {
                        if (report_type_Booking_Delivery == "on")
                        {
                            var filter_cols = ColumnList.Split(',').ToList();
                            var cn_list = bklist.Where(x => string.IsNullOrEmpty(x.Reason) && !string.IsNullOrEmpty(x.Cn_Number)).Select(x => x.Cn_Number).ToList();
                            string cns = string.Join(",", cn_list.Select(s => "'" + s + "'"));
                            var online_pod = cd.GetLatestStatus(cns);
                            List<SampleBankBookingModel> info = new List<SampleBankBookingModel>();
                            if (online_pod.Count > 0)
                            {
                                info = (from y in bklist
                                        join x in online_pod on y.Cn_Number equals x.cn_number
                                        into gj
                                        from b in gj.DefaultIfEmpty()
                                        select new SampleBankBookingModel
                                        {
                                            Origin = y.Origin == null ? "" : y.Origin,

                                            ODate = y.ODate == null ? "" : y.ODate,
                                            Booking_Date = y.Booking_Date == null ? "" : y.Booking_Date,
                                            Cn_Number = y.Cn_Number == null ? "" : y.Cn_Number,

                                            Shipper_Origin = y.Shipper_Origin == null ? "" : y.Shipper_Origin,
                                            Client_Id = y.Client_Id == null ? "" : y.Client_Id,
                                            Shipper_Name = y.Shipper_Name == null ? "" : y.Shipper_Name,
                                            Shipper_Phone = y.Shipper_Phone == null ? "" : y.Shipper_Phone,
                                            Shipper_Address = y.Shipper_Address == null ? "" : y.Shipper_Address,
                                            Shipper_Vendor_Name = y.Shipper_Vendor_Name == null ? "" : y.Shipper_Vendor_Name,
                                            Shipper_Vendor_Phone = y.Shipper_Vendor_Phone == null ? "" : y.Shipper_Vendor_Phone,
                                            Shipper_Vendor_Address = y.Shipper_Vendor_Address == null ? "" : y.Shipper_Vendor_Address,
                                            CostCenter = y.CostCenter == null ? "" : y.CostCenter,
                                            Customer_Name = y.Customer_Name == null ? "" : y.Customer_Name,
                                            Reference_No = y.Reference_No == null ? "" : y.Reference_No,
                                            Address = y.Address == null ? "" : y.Address,
                                            Contact_No = y.Contact_No == null ? "" : y.Contact_No,
                                            Cell1 = y.Cell1 == null ? "" : y.Cell1,
                                            Cell2 = y.Cell2 == null ? "" : y.Cell2,
                                            Email = y.Email == null ? "" : y.Email,
                                            Bank_Date = y.Bank_Date == null ? "" : y.Bank_Date,
                                            Br_Code = y.Br_Code == null ? "" : y.Br_Code,
                                            Br_Name = y.Br_Name == null ? "" : y.Br_Name,
                                            Br_Address = y.Br_Address == null ? "" : y.Br_Address,
                                            Product_Name = y.Product_Name == null ? "" : y.Product_Name,
                                            Cour_Id = y.Cour_Id == null ? "" : y.Cour_Id,
                                            Weight = y.Weight,
                                            Pcs = y.Pcs,
                                            BookingType = y.BookingType == null ? "" : y.BookingType,
                                            Shipment_Type = y.Shipment_Type == null ? "" : y.Shipment_Type,
                                            Insurance = 0,
                                            Destination = y.Destination == null ? "" : y.Destination,
                                            Status = string.IsNullOrEmpty(gj.Select(x => x.status).FirstOrDefault()) ? y.Status : gj.Select(x => x.status).FirstOrDefault(),
                                            Reason = !string.IsNullOrEmpty(y.Reason) ? y.Reason : gj.Select(x => x.reason).FirstOrDefault(),
                                            Reason_Date = string.IsNullOrEmpty(gj.Select(x => x.reasondate).FirstOrDefault()) ? y.Reason_Date : gj.Select(x => x.reasondate).FirstOrDefault(),
                                            Remarks = string.IsNullOrEmpty(gj.Select(x => x.remarks).FirstOrDefault()) ? y.Remarks : gj.Select(x => x.remarks).FirstOrDefault(),
                                            receivername = string.IsNullOrEmpty(gj.Select(x => x.receiver_name).FirstOrDefault()) ? y.receivername : gj.Select(x => x.receiver_name).FirstOrDefault(),
                                            cnic_no = string.IsNullOrEmpty(gj.Select(x => x.cnic_no).FirstOrDefault()) ? y.cnic_no : gj.Select(x => x.cnic_no).FirstOrDefault(),
                                            ActivityDate = string.IsNullOrEmpty(gj.Select(x => x.activity_date).FirstOrDefault()) ? y.ActivityDate : gj.Select(x => x.activity_date).FirstOrDefault()





                                        }).ToList();


                                Response.ClearContent();
                                return Json(info, JsonRequestBehavior.AllowGet);

                            }
                            else
                            {
                                return Json("No Data", JsonRequestBehavior.AllowGet);
                            }
                        }
                        else
                        {
                            return Json(bklist, JsonRequestBehavior.AllowGet);

                        }
                    }
                    else
                    {
                        return Json("No Data", JsonRequestBehavior.AllowGet);
                    }

                }

                catch (Exception ex)
                {
                    return Json(ex.Message, JsonRequestBehavior.AllowGet);
                }
            }
            else
            {
                return RedirectToAction("Login", "Users");
            }

        }




        public ActionResult WithDataExcelFile()
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {

                Session["loaded_data"] = null;//Clear all loaded files

                //CityId = Session["ctid"].ToString();
                //Clients = cd.getClients(CityId);
                var cityList = cd.getAllCities();
                var shpList = cd.getAllShipmentTypes();
                var filesList = cd.getAllFiles();



                ViewBag.Destination = new SelectList(cityList, "City_Id", "City_Name");
                ViewBag.ShipmentType = new SelectList(shpList, "shipment_code_id", "shipment_type");
                ViewBag.Files = new SelectList(filesList, "FileId", "file_name");

                return View();
            }


        }


        [HttpPost]
        public ActionResult WithDataExcelUpload(HttpPostedFileBase DataFile)
        {
            TempData["Msg"] = null;


            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            if (DataFile == null)
            {
                string msg123 = "Please Upload File";
                TempData["Msg"] = msg123;
                return RedirectToAction("WithDataExcelFile");
            }

            var CityId = Session["ctid"] != null ? Session["ctid"].ToString() : "0";
            string userid = Session["userId"].ToString();
            string userName = Session["userName"].ToString();
            string msg = cd.AddBulkBankBooking(DataFile, CityId, userid, userName.Replace(" ", ""));
            BankBooking model = new BankBooking();

            TempData["Msg"] = msg;
            return RedirectToAction("WithDataExcelFile");


        }

        public JsonResult getEditByReferenceExcelFile(string Reference, string Cn)
        {
            try
            {
                if (Session["loaded_data"] != null)
                {
                    var loaded_data = (List<BankBooking>)Session["loaded_data"];

                    var data = loaded_data.Where(a => a.Reference_No == Reference && a.Br_Code == Cn).FirstOrDefault();

                    if (data != null)
                    {
                        loaded_data.Where(a => a.Reference_No == Reference && a.Br_Code == Cn).FirstOrDefault();

                        Session["loaded_data"] = null;
                        Session["loaded_data"] = loaded_data;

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

        public JsonResult getFileExcelFileData(string ClientId, string ODate)
        {
            try
            {

                //if ((DateTime.Now - Convert.ToDateTime(ODate)).Days > 3)
                //{
                //    return Json("", JsonRequestBehavior.AllowGet);
                //}

                //var filedataLoad = cd.getFileData(ClientId, ODate);
                var filedataLoad = cd.getFileExcelFileData(ClientId, ODate);

                if (filedataLoad != null && filedataLoad.Count > 0)
                {
                    //LoadClientId = ClientId;
                    //LoadODate = ODate;

                    Session["loaded_data"] = null;
                    Session["loaded_data"] = filedataLoad;

                    string Userid = Session["userId"].ToString();
                    var bookingList = filedataLoad.Where(a => !string.IsNullOrEmpty(a.Cn_Number)).ToList();
                    string rs1 = (filedataLoad.Count > 0) ? "ok" : "No file record found.";
                    List<BankBooking> rs2 = (bookingList.Count > 0) ? bookingList.OrderByDescending(x => x.Activity).Take(100).ToList() : filedataLoad;
                    var tuple = new Tuple<string, List<BankBooking>>(rs1, rs2);

                    var jsonResult = Json(tuple, JsonRequestBehavior.AllowGet);
                    jsonResult.MaxJsonLength = int.MaxValue;
                    return jsonResult;

                }
                else
                {
                    return Json("", JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult UpdateExcelFile(BankBooking bb)
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }

            else
            {
                try
                {

                    var result = cd.UpdateExcelFileBankBooking(bb);
                    if (result.Length > 0 )
                    {
                        var loaded_data = (List<BankBooking>)Session["loaded_data"];
                        loaded_data.Where(a => a.Reference_No == bb.Ref_No && a.Id == bb.Id && a.ODate == bb.ODate && a.Br_Code==bb.Br_Code).
                                                Select(b =>
                                                {
                                                    b.Customer_Name = bb.Customer_Name;
                                                    b.Reference_No = bb.Ref_No;
                                                    b.Barcode=bb.Barcode;
                                                    b.Weight = bb.Weight;
                                                    b.Pcs = bb.Pcs;
                                                    b.Address = bb.Address;
                                                    b.Product_Name = bb.Product_Name;
                                                    b.Customer_Name = bb.Customer_Name;
                                                    b.Shipper_Name = bb.Shipper_Name;
                                                    b.Shipper_Phone = bb.Shipper_Phone;
                                                    b.Remarks = bb.Remarks;
                                                    b.IsUsed = true;
                                                    b.Client_Id = b.Client_Id;
                                                    b.Client_Name = b.Client_Name;
                                                    b.FileId = b.FileId;
                                                    b.Cn_Number = bb.Cn_Number;
                                                    b.Pbag = bb.Pbag;
                                                    b.Booking_Date = bb.Booking_Date;
                                                    b.ODate = bb.ODate;
                                                    b.Insurance = bb.Insurance;
                                                    b.CostCenter = bb.CostCenter;
                                                    b.Cell1 = bb.Cell1;
                                                    b.Email = bb.Email;
                                                    b.Contact_No = bb.Contact_No;
                                                    b.Cell2 = bb.Contact_No;
                                                    b.Destination_Id = bb.Destination_Id;
                                                    b.Destination = bb.Destination;
                                                    
                                                    return b;

                                                }).ToList();
                        Session["loaded_data"] = null;
                        Session["loaded_data"] = loaded_data;


                        return Json(loaded_data, JsonRequestBehavior.AllowGet);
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
        //With Data Save
        public ActionResult SaveBulkBankBankBooking(BankBooking bb)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            //string currentUrl = "/ToPay/AddReason";

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
                try
                {
                    // bb.UserName=Session["userName"].ToString ();

                    bb.Station_Id = Session["ctid"].ToString();
                    string userss = Session["userId"].ToString();

                List<BankBooking> Module = new List<BankBooking>();

                if(Session["loaded_data"] != null)
                {
                   Module = (List<BankBooking>)Session["loaded_data"];
                    
                } 
                var BankBookings = Module.Where(b => !string.IsNullOrEmpty(bb.Client_Id)).
                                               Select(b =>
                                               {
                                                   b.Client_Id = bb.Client_Id;
                                                   b.Shipper_Name = bb.Shipper_Name;
                                                   b.Shipper_Phone = bb.Shipper_Phone;
                                                   b.Shipper_Address = bb.Shipper_Address;
                                                   b.Cn_Number = b.Br_Code;
                                                   b.Booking_Date = bb.Booking_Date;
                                                   b.Cour_Id = bb.Cour_Id;
                                                   b.User_Id = userss;
                                                   b.BookingType = "GENERAL";
                                                   b.Booking_Date= DateTime.Now.ToString("yyyy-MM-dd");
                                                   return b;
                                               }).ToList();

                    var result = cd.SaveBulkBankBankBooking(BankBookings);


                    if (result == true)
                    {
                    Session["loaded_data"] = null;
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

        public ActionResult DownloadShipmentFileUpload()
        {
            //string path = Server.MapPath(String.Format("~/App_Data/uploads/{0}", fileName));
            string path = Server.MapPath("~/App_Data/SampleShipmentType.xlsx");
            if (System.IO.File.Exists(path))
            {
                return File(path, "application/vnd.ms-excel", "SampleShipmentType.xlsx");
            }
            return HttpNotFound();
        }

        public ActionResult DownloadMrmFileUpload()
        {
            //string path = Server.MapPath(String.Format("~/App_Data/uploads/{0}", fileName));
            string path = Server.MapPath("~/App_Data/ExcelSampleFile.xlsx");
            if (System.IO.File.Exists(path))
            {
                return File(path, "application/vnd.ms-excel", "ExcelSampleFile.xlsx");
            }
            return HttpNotFound();
        }

        public ActionResult ReportDashboardUser()
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            return View();
        }

        public ActionResult ReportDashboard()
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            return View();
        }

        public async Task<ActionResult> GetReportDashboard(string CentralId, string fromDate, string ToDate)
        {
            try
            {
                List<DAL.Client> usr_cc_lst = null;
                usr_cc_lst = (List<DAL.Client>)Session["user_central_clients"];
                usr_cc_lst = usr_cc_lst.Where(x => Convert.ToInt32(x.Central_Id) == Convert.ToInt32(CentralId)).ToList();

                if (usr_cc_lst.Count==0)
                {
                    return Json("Central Id not found", JsonRequestBehavior.AllowGet);
                }
                if (Session["userId"] == null)
                {
                    return RedirectToAction("Login", "Users");
                }

                ExcelPackage excel = new ExcelPackage();
                var memoryStream = new MemoryStream();
                var rptName = "";

                var DashboardReportresponse = await _report.GetDashboardReport(fromDate, ToDate, CentralId);
                DashboardReportresponse = DashboardReportresponse.Distinct().OrderBy(item => item.BookingDate).ToList();
                var Summarresponse =  await _report.GetDashboardReportSummary(fromDate, ToDate, CentralId);
                var responseDeliveryStatus = await _report.CentralWiseDeliveryStatus(fromDate, ToDate, CentralId);

                var groupedDatas = responseDeliveryStatus
                .Where(d => d.STATUS.StartsWith("DV") || d.STATUS.StartsWith("DS"))
                .GroupBy(d => new { d.BookingDate })
                .Select(g => new
                {
                    Date = g.Key.BookingDate,
                    Deliverd = g.Count()
                })
                .OrderBy(g => g.Date);



                //var DashboardReportAccounts = from ccBooking in DashboardReportresponse
                //                              join ccDeliverd in responseDeliveryStatus
                //                              on ccBooking.ConsignmentNo equals ccDeliverd.ConsignmentNo
                //                              select new
                //                              {
                //                                  ccBooking.provincename,
                //                                  ccBooking.InvioceNo,
                //                                  ccBooking.Invoice_City,
                //                                  ccBooking.BranchCode,
                //                                  ccBooking.Client_Id,
                //                                  ccBooking.ClientName,
                //                                  ccBooking.BookingDate,
                //                                  ccBooking.ConsignmentNo,
                //                                  ccDeliverd.STATUS,
                //                                  ccBooking.Destination,
                //                                  ccBooking.ServiceType,
                //                                  ccBooking.Invoice_Month,
                //                                  ccBooking.FromDate,
                //                                  ccBooking.ToDate
                //                              };
                var DashboardReportAccounts = from ccBooking in DashboardReportresponse
                                              join ccDeliverd in responseDeliveryStatus
                                              on ccBooking.ConsignmentNo equals ccDeliverd.ConsignmentNo into ccDeliverdGroup
                                              from ccDeliverd in ccDeliverdGroup.DefaultIfEmpty()
                                              select new
                                              {
                                                  ccBooking.provincename,
                                                  ccBooking.InvioceNo,
                                                  ccBooking.Invoice_City,
                                                  ccBooking.BranchCode,
                                                  ccBooking.Client_Id,
                                                  ccBooking.ClientName,
                                                  ccBooking.BookingDate,
                                                  ccBooking.ConsignmentNo,
                                                  STATUS = ccDeliverd?.STATUS, // Use ?. to handle null value
                                                  ccBooking.Destination,
                                                  ccBooking.ServiceType,
                                                  ccBooking.Invoice_Month,
                                                  ccBooking.FromDate,
                                                  ccBooking.ToDate
                                              };


                var responses = from booking in Summarresponse
                                join customer in groupedDatas
                                on booking.BookingDate equals customer.Date
                                select new
                                {
                                    booking.BookingDate,
                                    booking.ClientName,
                                    booking.Account,
                                    booking.BranchCode,
                                    booking.TotalShipmentBooked,
                                    customer.Deliverd,
                                    TotalShipmentPending = booking.TotalShipmentBooked  - customer.Deliverd
                                };


                if (groupedDatas.Any())
                {

                }
                else
                {
                    groupedDatas = responseDeliveryStatus
                   .GroupBy(d => new { d.BookingDate})
                   .Select(g => new
                   {
                       Date = g.Key.BookingDate,
                       Deliverd = g.Count()
                   })
                   .OrderBy(g => g.Date);


                    responses = from booking in Summarresponse
                                    join customer in groupedDatas
                                    on booking.BookingDate equals customer.Date
                                    select new
                                    {
                                        booking.BookingDate,
                                        booking.ClientName,
                                        booking.Account,
                                        booking.BranchCode,
                                        booking.TotalShipmentBooked,
                                        customer.Deliverd,
                                        TotalShipmentPending = booking.TotalShipmentBooked - customer.Deliverd
                                    };

                }

                if (DashboardReportresponse.Count == 0)
                {
                    return Json("No data found..!", JsonRequestBehavior.AllowGet);
                }

                else
                {
                    var workSheet1 = excel.Workbook.Worksheets.Add("DashboardReportresponse");
                    var workSheet2 = excel.Workbook.Worksheets.Add("DashboardReportSummary");




                    workSheet1.Cells[1, 1].LoadFromCollection(DashboardReportAccounts, true, OfficeOpenXml.Table.TableStyles.Light1);
                    workSheet1.Cells.AutoFitColumns();

                    workSheet2.Cells[1, 1].LoadFromCollection(responses, true, OfficeOpenXml.Table.TableStyles.Light1);
                    workSheet2.Cells.AutoFitColumns();


                    workSheet1.Cells["A1:F1"].Style.Font.Bold = true;
                    workSheet1.Cells["A1:F1"].Style.Font.Size = 10;
                    workSheet1.Cells["A1:F1"].Style.Font.Color.SetColor(Color.White);
                    workSheet1.Cells["A1:F1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    workSheet1.Cells["A1:F1"].Style.Fill.BackgroundColor.SetColor(Color.RoyalBlue);


                    workSheet2.Cells["A1:D1"].Style.Font.Bold = true;
                    workSheet2.Cells["A1:D1"].Style.Font.Size = 10;
                    workSheet2.Cells["A1:D1"].Style.Font.Color.SetColor(Color.White);
                    workSheet2.Cells["A1:D1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    workSheet2.Cells["A1:D1"].Style.Fill.BackgroundColor.SetColor(Color.RoyalBlue);


                    rptName = "DashboardReportCentralWise.xlsx";
                    excel.SaveAs(memoryStream);
                    excel.Dispose();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;  filename=" + rptName);
                    memoryStream.WriteTo(Response.OutputStream);
                    memoryStream.Dispose();
                    Response.Flush();
                    Response.End();

                    return Json("Data SuccessFully Download!", JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex) 
            {
                return Json("Error found..!", JsonRequestBehavior.AllowGet);
            }

        }

        public async Task<ActionResult> GetReportDashboardAccount(string fromDate, string ToDate, string AccountId, string CityId)
        {
            try
            {
                if (Session["userId"] == null)
                {
                    return RedirectToAction("Login", "Users");
                }

                ExcelPackage excel = new ExcelPackage();
                var memoryStream = new MemoryStream();
                var rptName = "";
                var DashboardReportAccount = await _report.GetDashboardReportAccount(fromDate, ToDate, AccountId, CityId);

                DashboardReportAccount = DashboardReportAccount.OrderBy(item => item.BookingDate).ToList();

                var DashboadAccountWiseSummary = await _report.ReportDashboadAccountWiseSummary(fromDate, ToDate, AccountId, CityId);

                var responseDeliveryStatus = await _report.AccountWiseDeliveryStatus(fromDate, ToDate, AccountId, CityId);

                var groupedDatas = responseDeliveryStatus
                .Where(d => d.STATUS.StartsWith("DV") || d.STATUS.StartsWith("DS"))
                .GroupBy(d => new { d.BookingDate, d.STATUS })
                .Select(g => new
                {
                    Date = g.Key.BookingDate,
                    Status = g.Key.STATUS,
                    Deliverd = g.Count()
                })
                .OrderBy(g => g.Date)
                .ThenBy(g => g.Status);



                var responses = from booking in DashboadAccountWiseSummary
                                join customer in groupedDatas
                                on booking.BookingDate equals customer.Date
                                select new
                                {
                                    booking.BookingDate,
                                    booking.ClientName,
                                    booking.Account,
                                    booking.BranchCode,
                                    booking.TotalShipmentBooked,
                                    customer.Deliverd,
                                    TotalShipmentPending = booking.TotalShipmentBooked - customer.Deliverd
                                };

                if (groupedDatas.Any())
                {

                }
                else
                {
                 groupedDatas = responseDeliveryStatus
                .GroupBy(d => new { d.BookingDate, d.STATUS })
                .Select(g => new
                {
                    Date = g.Key.BookingDate,
                    Status = g.Key.STATUS,
                    Deliverd = g.Count()
                })
                .OrderBy(g => g.Date)
                .ThenBy(g => g.Status);



                    responses = from booking in DashboadAccountWiseSummary
                                    join customer in groupedDatas
                                    on booking.BookingDate equals customer.Date
                                    select new
                                    {
                                        booking.BookingDate,
                                        booking.ClientName,
                                        booking.Account,
                                        booking.BranchCode,
                                        booking.TotalShipmentBooked,
                                        customer.Deliverd,
                                        TotalShipmentPending = booking.TotalShipmentBooked - customer.Deliverd
                                    };

                }

                var DashboardReportAccounts = from ccBooking in DashboardReportAccount
                                              join ccDeliverd in responseDeliveryStatus
                                              on ccBooking.ConsignmentNo equals ccDeliverd.ConsignmentNo
                                              select new
                                              {
                                                  ccBooking.provincename,
                                                  ccBooking.InvioceNo,
                                                  ccBooking.Invoice_City,
                                                  ccBooking.BranchCode,
                                                  ccBooking.Client_Id,
                                                  ccBooking.ClientName,
                                                  ccBooking.BookingDate,
                                                  ccBooking.ConsignmentNo,
                                                  ccDeliverd.STATUS,
                                                  ccBooking.Destination,
                                                  ccBooking.ServiceType,
                                                  ccBooking.Invoice_Month,
                                                  ccBooking.FromDate,
                                                  ccBooking.ToDate
                                              };


                if (DashboardReportAccount.Count == 0)
                {
                    return Json("No data found..!", JsonRequestBehavior.AllowGet);
                }                
                else
                {
                    var workSheet1 = excel.Workbook.Worksheets.Add("DashboardReportAccount");
                    var workSheet2 = excel.Workbook.Worksheets.Add("DashboadAccountWiseSummary");

                    workSheet1.Cells[1, 1].LoadFromCollection(DashboardReportAccounts, true, OfficeOpenXml.Table.TableStyles.Light1);
                    workSheet1.Cells.AutoFitColumns();

                    workSheet2.Cells[1, 1].LoadFromCollection(DashboadAccountWiseSummary, true, OfficeOpenXml.Table.TableStyles.Light1);
                    workSheet2.Cells.AutoFitColumns();


                    workSheet1.Cells["A1:Q1"].Style.Font.Bold = true;
                    workSheet1.Cells["A1:Q1"].Style.Font.Size = 10;
                    workSheet1.Cells["A1:Q1"].Style.Font.Color.SetColor(Color.White);
                    workSheet1.Cells["A1:Q1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    workSheet1.Cells["A1:Q1"].Style.Fill.BackgroundColor.SetColor(Color.RoyalBlue);


                    workSheet2.Cells["A1:D1"].Style.Font.Bold = true;
                    workSheet2.Cells["A1:D1"].Style.Font.Size = 10;
                    workSheet2.Cells["A1:D1"].Style.Font.Color.SetColor(Color.White);
                    workSheet2.Cells["A1:D1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    workSheet2.Cells["A1:D1"].Style.Fill.BackgroundColor.SetColor(Color.RoyalBlue);


                    rptName = "DashboadAccountWiseSummary.xlsx";
                    excel.SaveAs(memoryStream);
                    excel.Dispose();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;  filename=" + rptName);
                    memoryStream.WriteTo(Response.OutputStream);
                    memoryStream.Dispose();
                    Response.Flush();
                    Response.End();

                    return Json("Data SuccessFully Download!", JsonRequestBehavior.AllowGet);
                }
            }
            catch (SqlException ex)
            {

                return Json("No data found..!" , JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        public async  Task<ActionResult> GetReportDashboardTable(string CentralId, string fromDate, string ToDate)
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }

            else
            {
                try
                {
                    List<DAL.Client> usr_cc_lst = null;
                    usr_cc_lst = (List<DAL.Client>)Session["user_central_clients"];
                    usr_cc_lst = usr_cc_lst.Where(x => Convert.ToInt32(x.Central_Id) == Convert.ToInt32(CentralId)).ToList();

                    if (usr_cc_lst.Count == 0)
                    {
                        return Json("Central Id not found", JsonRequestBehavior.AllowGet);
                    }

                    var response = await _report.GetDashboardReportSummary(fromDate,ToDate,CentralId);

                    // Changed
                    var responseCount = await _report.GetDashboardFromDateandTodate(fromDate, ToDate, CentralId);

                    var TotalCount = response.Select(a=>a.TotalShipmentBooked).Sum();
                    var responseDeliveryStatus = await _report.CentralWiseDeliveryStatus(fromDate, ToDate, CentralId);
                    int TotalDeliverd = responseDeliveryStatus.Where(item => item.STATUS == "DV" || item.STATUS == "DS").Count();

                    int TotalPending = TotalCount- TotalDeliverd;
                   
                   var groupedDatas = responseDeliveryStatus
                  .Where(d => d.STATUS.StartsWith("DV") || d.STATUS.StartsWith("DS"))
                  .GroupBy(d => new { d.BookingDate })
                  .Select(g => new
                  {
                      Date = g.Key.BookingDate,
                      Deliverd = g.Count()
                  })
                  .OrderBy(g => g.Date);

                    //  int totalSumDv = responseDeliveryStatus.Where(item => item.STATUS == "DV").Sum(item => item.Value); 
                    //var responses = from booking in response
                    //                join customer in groupedDatas
                    //                on booking.BookingDate equals customer.Date 
                    //                select new
                    //                {
                    //                    booking.BookingDate,
                    //                    booking.ClientName,
                    //                    booking.Account,
                    //                    booking.BranchCode,
                    //                    booking.TotalShipmentBooked,
                    //                    customer.Deliverd,
                    //                    TotalShipmentPending = booking.TotalShipmentBooked - customer.Deliverd
                    //                };

                    var responses = from booking in response
                                    join customer in groupedDatas
                                    on booking.BookingDate equals customer.Date into joinedData
                                    from customer in joinedData.DefaultIfEmpty() // Left join behavior
                                    select new
                                    {
                                        booking.BookingDate,
                                        booking.ClientName,
                                        booking.Account,
                                        booking.BranchCode,
                                        booking.TotalShipmentBooked,
                                        Deliverd = customer?.Deliverd ?? 0, // Use ?. to handle null value
                                        TotalShipmentPending = booking.TotalShipmentBooked - (customer?.Deliverd ?? 0)
                                    };

                    if (groupedDatas.Any())
                    {

                    }
                    else
                    {
                        groupedDatas = responseDeliveryStatus
                        .GroupBy(d => new { d.BookingDate })
                        .Select(g => new
                        {
                           Date = g.Key.BookingDate,
                           Deliverd = g.Count()
                        })
                        .OrderBy(g => g.Date);

                         responses = from booking in response
                                        join customer in groupedDatas
                                        on booking.BookingDate equals customer.Date into joinedData
                                        from customer in joinedData.DefaultIfEmpty() // Left join behavior
                                        select new
                                        {
                                            booking.BookingDate,
                                            booking.ClientName,
                                            booking.Account,
                                            booking.BranchCode,
                                            booking.TotalShipmentBooked,
                                            Deliverd = customer?.Deliverd ?? 0, // Use ?. to handle null value
                                            TotalShipmentPending = booking.TotalShipmentBooked - (customer?.Deliverd ?? 0)
                                        };

                    }
                    //var result = groupedDatas.Select(p => new { p.Date, p.Deliverd });
                    #region TodayDate

                    DateTime dateTime = DateTime.Today;
                    var todayCountList = responseCount.Where(b => b.BookingDate == Convert.ToDateTime(dateTime)).ToList();
                    var todayCount = todayCountList.Select(b => b.BookingCount).Sum();
                    #endregion

                    #region MonthDate
                    var monthCount = responseCount.Select(b => b.BookingCount).Sum();
                    #endregion


                    #region CurrentWeekDate
                    // Get the start and end date of the current week
                    var startOfWeek = Convert.ToDateTime(DateTime.Today).AddDays(-(int)DateTime.Today.DayOfWeek);
                    DateTime endOfWeek = startOfWeek.AddDays(6);
                    var CurrentWeekCountList = responseCount.Where(b => b.BookingDate == startOfWeek).ToList();

                    var WeekData = responseCount.Where(item => item.BookingDate >= startOfWeek && item.BookingDate <= dateTime).ToList();
                    var weekCount = WeekData.Select(b => b.BookingCount).Sum();
                    #endregion


                    #region CurrentWeekDate

                    var startTenDays = DateTime.Today.AddDays(-10);
                    var TenDaysData = responseCount.Where(item => item.BookingDate >= startTenDays && item.BookingDate <= dateTime).ToList();
                    var tenDaysCount = TenDaysData.Select(b => b.BookingCount).Sum();
                    #endregion


                    // fromDate,ToDate

                    var fdate_string = Convert.ToDateTime(fromDate).ToString("yyyy-MM-dd");
                    //var responseGraph = await _report.BookingGraph(fromDate, CentralId);

                    var responseGraph = await _report.BookingGraphDateRange(fromDate, ToDate, CentralId);

                    var provinceCounts = responseGraph.GroupBy(item => item.Province)
                                 .Select(group => new { Province = group.Key, Count = group.Count() })
                                 .ToList();

                     return Json(new { response = responses, monthCount = monthCount, todayCount = todayCount, weekCount = weekCount, tenDaysCount = tenDaysCount, TotalBookingCount = TotalCount, TotalDeliverd = TotalDeliverd, TotalPending = TotalPending, provinceCounts = provinceCounts }, JsonRequestBehavior.AllowGet);

                    //return Json(new { response = responses, TotalBookingCount= TotalCount , TotalDeliverd = TotalDeliverd, TotalPending= TotalPending, provinceCounts = provinceCounts }, JsonRequestBehavior.AllowGet);

                }
                catch (Exception ex)
                {
                    return Json(ex.Message.ToString(), JsonRequestBehavior.AllowGet);
                }

            }

        }

        [HttpPost]
        public async Task<ActionResult> GetReportDashboardAccountWise(string fromDate, string ToDate, string AccountId, string CityId)
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }

            else
            {
                try
                { 
                    var response = await _report.ReportDashboadAccountWiseSummary(fromDate, ToDate, AccountId, CityId);

                    var responseCount = await _report.GetDashboardAccountCount(fromDate, ToDate,AccountId, CityId);

                    var responseDeliveryStatus = await _report.AccountWiseDeliveryStatus(fromDate, ToDate, AccountId, CityId);


                    var TotalCount = response.Select(a => a.TotalShipmentBooked).Sum();
                    int TotalDeliverd = responseDeliveryStatus.Where(item => item.STATUS == "DV" || item.STATUS == "DS").Count();
                    int TotalPending = responseDeliveryStatus.Where(item => item.STATUS != "DV" && item.STATUS != "DS").Count();

                    var groupedDatas = responseDeliveryStatus
                    .Where(d => d.STATUS.StartsWith("DV") || d.STATUS.StartsWith("DS"))
                    .GroupBy(d => new { d.BookingDate, d.STATUS })
                    .Select(g => new
                    {
                        Date = g.Key.BookingDate,
                        Status = g.Key.STATUS,
                        Deliverd = g.Count()
                    })
                    .OrderBy(g => g.Date)
                    .ThenBy(g => g.Status);



                    var responses = from booking in response
                                    join customer in groupedDatas
                                    on booking.BookingDate equals customer.Date
                                    select new
                                    {
                                        booking.BookingDate,
                                        booking.ClientName,
                                        booking.Account,
                                        booking.BranchCode,
                                        booking.TotalShipmentBooked,
                                        customer.Deliverd,
                                        TotalShipmentPending = booking.TotalShipmentBooked - customer.Deliverd
                                    };

                    #region TodayDate

                    DateTime dateTime = DateTime.Today;
                    var todayCountList = responseCount.Where(b => b.BookingDate == dateTime.Date).ToList();
                    var todayCount = todayCountList.Select(b => b.BookingCount).Sum();
                    #endregion

                    #region MonthDate
                    var monthCount = responseCount.Select(b => b.BookingCount).Sum();
                    #endregion


                    #region CurrentWeekDate
                    // Get the start and end date of the current week
                    var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                    DateTime endOfWeek = startOfWeek.AddDays(6);
                    var CurrentWeekCountList = responseCount.Where(b => b.BookingDate == startOfWeek).ToList();

                    var WeekData = responseCount.Where(item => item.BookingDate >= startOfWeek && item.BookingDate <= dateTime).ToList();
                    var weekCount = WeekData.Select(b => b.BookingCount).Sum();
                    #endregion


                    #region CurrentWeekDate

                    var startTenDays = DateTime.Today.AddDays(-10);
                    var TenDaysData = responseCount.Where(item => item.BookingDate >= startTenDays && item.BookingDate <= dateTime).ToList();
                    var tenDaysCount = TenDaysData.Select(b => b.BookingCount).Sum();
                    #endregion

                    var responseGraph = await _report.BookingGraphAccountWise(fromDate, ToDate, AccountId, CityId);

                    var provinceCounts = responseGraph.GroupBy(item => item.Province)
                                 .Select(group => new { Province = group.Key, Count = group.Count() })
                                 .ToList();
                    return Json(new { response = responses, monthCount = monthCount, todayCount = todayCount, weekCount = weekCount, tenDaysCount = tenDaysCount, TotalBookingCount = TotalCount, TotalDeliverd = TotalDeliverd, TotalPending = TotalPending , provinceCounts = provinceCounts }, JsonRequestBehavior.AllowGet);
                    //return Json(new { response = responses,  TotalBookingCount = TotalCount, TotalDeliverd = TotalDeliverd, TotalPending = TotalPending }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    return Json(ex.Message.ToString(), JsonRequestBehavior.AllowGet);
                }

            }

        }

        public async Task<ActionResult> GetChartData(string CentralId)
        {

            List<DAL.Client> usr_cc_lst = null;
            usr_cc_lst = (List<DAL.Client>)Session["user_central_clients"];
            usr_cc_lst = usr_cc_lst.Where(x => Convert.ToInt32(x.Central_Id) == Convert.ToInt32(CentralId)).ToList();

            if (usr_cc_lst == null)
            {
                return Json("Central Id not found", JsonRequestBehavior.AllowGet);
            }

            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }

            try
            {

                DateTime dateTime = DateTime.Today;
                var fdate_string = Convert.ToDateTime(dateTime).ToString("yyyy-MM-dd");
                var responseCount = await _report.GetDashboardCentralCount(fdate_string, CentralId);

                #region TodayDate

                
                var todayCountList = responseCount.Where(b => b.BookingDate == dateTime.Date).ToList();
                var todayCount = todayCountList.Select(b => b.BookingCount).Sum();
                #endregion

                #region MonthDate
                var monthCount = responseCount.Select(b => b.BookingCount).Sum();
                #endregion


                #region CurrentWeekDate
                // Get the start and end date of the current week
                var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                DateTime endOfWeek = startOfWeek.AddDays(6);
                var CurrentWeekCountList = responseCount.Where(b => b.BookingDate == startOfWeek).ToList();

                var WeekData = responseCount.Where(item => item.BookingDate >= startOfWeek && item.BookingDate <= dateTime).ToList();
                var weekCount = WeekData.Select(b => b.BookingCount).Sum();
                #endregion

                #region CurrentWeekDate

                var startTenDays = DateTime.Today.AddDays(-10);
                var TenDaysData = responseCount.Where(item => item.BookingDate >= startTenDays && item.BookingDate <= dateTime).ToList();
                var tenDaysCount = TenDaysData.Select(b => b.BookingCount).Sum();
                #endregion

                #region
                var response = await _report.BookingGraph(fdate_string, CentralId);
                var provinceCounts = response.GroupBy(item => item.Province)
                             .Select(group => new { Province = group.Key, Count = group.Count() })
                             .ToList();
                #endregion
                return Json( new { provinceCounts, monthCount = monthCount, todayCount = todayCount, weekCount = weekCount, tenDaysCount = tenDaysCount }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {

                throw;
            }

        }

        [HttpPost]
        public async Task<ActionResult> GetReportDashboardAllAccountWise(string fromDate, string ToDate,string AccountId, string CityId)
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }

            else
            {
                try
                {
                    List<string> stringList = new List<string>(AccountId.Split(','));

                    string commaSeparatedString = string.Join(",", stringList);

                    var response = await _report.ReportDashboadMultipleAccountWiseSummary(fromDate, ToDate, stringList, CityId);
                    var responseCount = await _report.GetDashboardAccountCount(fromDate, ToDate, commaSeparatedString, CityId);
                    var responseDeliveryStatus = await _report.AccountWiseDeliveryStatus(fromDate, ToDate, stringList, CityId);

                    var TotalCount = response.Select(a => a.TotalShipmentBooked).Sum();
                    int TotalDeliverd = responseDeliveryStatus.Where(item => item.STATUS == "DV" || item.STATUS =="DS").Count();
                    //int TotalPending =  responseDeliveryStatus.Where(item => item.STATUS != "DV" && item.STATUS != "DS").Count();
                    int TotalPending = TotalCount - TotalDeliverd;



                    var groupedDatas = responseDeliveryStatus
                   .Where(d => d.STATUS.StartsWith("DV") || d.STATUS.StartsWith("DS"))
                   .GroupBy(d => new { d.BookingDate, d.STATUS })
                   .Select(g => new
                   {
                       Date = g.Key.BookingDate,
                       Status = g.Key.STATUS,
                       Deliverd = g.Count()
                   })
                   .OrderBy(g => g.Date)
                   .ThenBy(g => g.Status);



                    var responses = from booking in response
                                    join customer in groupedDatas
                                    on booking.BookingDate equals customer.Date
                                    select new
                                    {
                                        booking.BookingDate,
                                        booking.ClientName,
                                        booking.Account,
                                        booking.BranchCode,
                                        booking.TotalShipmentBooked,
                                        customer.Deliverd,
                                        TotalShipmentPending = booking.TotalShipmentBooked - customer.Deliverd
                                    };

                    #region TodayDate

                    DateTime dateTime = DateTime.Today;
                    var todayCountList = responseCount.Where(b => b.BookingDate == dateTime.Date).ToList();
                    var todayCount = todayCountList.Select(b => b.BookingCount).Sum();
                    #endregion

                    #region MonthDate
                    var monthCount = responseCount.Select(b => b.BookingCount).Sum();
                    #endregion


                    #region CurrentWeekDate
                    // Get the start and end date of the current week
                    var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                    DateTime endOfWeek = startOfWeek.AddDays(6);
                    var CurrentWeekCountList = responseCount.Where(b => b.BookingDate == startOfWeek).ToList();

                    var WeekData = responseCount.Where(item => item.BookingDate >= startOfWeek && item.BookingDate <= dateTime).ToList();
                    var weekCount = WeekData.Select(b => b.BookingCount).Sum();
                    #endregion


                    #region CurrentWeekDate

                    var startTenDays = DateTime.Today.AddDays(-10);
                    var TenDaysData = responseCount.Where(item => item.BookingDate >= startTenDays && item.BookingDate <= dateTime).ToList();
                    var tenDaysCount = TenDaysData.Select(b => b.BookingCount).Sum();
                    #endregion
                    var responseGraph = await _report.BookingGraphAccountWise(fromDate, ToDate, stringList, CityId);
                    var provinceCounts = responseGraph.GroupBy(item => item.Province)
                    .Select(group => new { Province = group.Key, Count = group.Count() })
                    .ToList();
                    //return Json("", JsonRequestBehavior.AllowGet);
                    return Json(new { response = responses, monthCount = monthCount, todayCount = todayCount, weekCount = weekCount, tenDaysCount = tenDaysCount, TotalBookingCount = TotalCount, TotalDeliverd = TotalDeliverd, TotalPending = TotalPending, provinceCounts = provinceCounts }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    return Json(ex.Message.ToString(), JsonRequestBehavior.AllowGet);
                }

            }
            }

        public async Task<ActionResult> GetReportDashboardAccountAll(string fromDate, string ToDate, string AccountId, string CityId)
        {
            try
            {
                if (Session["userId"] == null)
                {
                    return RedirectToAction("Login", "Users");
                }

                List<string> stringList = new List<string>(AccountId.Split(','));
                string commaSeparatedString = string.Join(",", stringList);

                ExcelPackage excel = new ExcelPackage();
                var memoryStream = new MemoryStream();
                var rptName = "";
                var DashboardReportAccount = await _report.GetDashboardReportAccount(fromDate, ToDate, stringList, CityId);
                DashboardReportAccount = DashboardReportAccount.OrderBy(item => item.BookingDate).ToList();
                var DashboadAccountWiseSummary = await _report.ReportDashboadMultipleAccountWiseSummary(fromDate, ToDate, stringList, CityId);
                var responseDeliveryStatus = await _report.AccountWiseDeliveryStatus(fromDate, ToDate, stringList, CityId);
                var groupedDatas = responseDeliveryStatus
                .Where(d => d.STATUS.StartsWith("DV") || d.STATUS.StartsWith("DS"))
                .GroupBy(d => new { d.BookingDate, d.STATUS })
                .Select(g => new
                {
                    Date = g.Key.BookingDate,
                    Status = g.Key.STATUS,
                    Deliverd = g.Count()
                })
                .OrderBy(g => g.Date)
                .ThenBy(g => g.Status);



                var DashboardReportAccounts = from ccBooking in DashboardReportAccount
                                              join ccDeliverd in responseDeliveryStatus
                                              on ccBooking.ConsignmentNo equals ccDeliverd.ConsignmentNo into ccDeliverdGroup
                                              from ccDeliverd in ccDeliverdGroup.DefaultIfEmpty()
                                              select new
                                              {
                                                  ccBooking.provincename,
                                                  ccBooking.InvioceNo,
                                                  ccBooking.Invoice_City,
                                                  ccBooking.BranchCode,
                                                  ccBooking.Client_Id,
                                                  ccBooking.ClientName,
                                                  ccBooking.BookingDate,
                                                  STATUS = ccDeliverd?.STATUS,
                                                  ccBooking.ConsignmentNo,
                                                  ccBooking.Destination,
                                                  ccBooking.ServiceType,
                                                  ccBooking.Invoice_Month,
                                                  ccBooking.FromDate,
                                                  ccBooking.ToDate
                                              };

            
                var responses = from booking in DashboadAccountWiseSummary
                                join customer in groupedDatas
                                on booking.BookingDate equals customer.Date
                                select new
                                {
                                    booking.BookingDate,
                                    booking.ClientName,
                                    booking.Account,
                                    booking.BranchCode,
                                    booking.TotalShipmentBooked,
                                    customer.Deliverd,
                                    TotalShipmentPending = booking.TotalShipmentBooked - customer.Deliverd
                                };

                if (groupedDatas.Any())
                {

                }
                else
                {
                    groupedDatas = responseDeliveryStatus
                   .GroupBy(d => new { d.BookingDate, d.STATUS })
                   .Select(g => new
                   {
                       Date = g.Key.BookingDate,
                       Status = g.Key.STATUS,
                       Deliverd = g.Count()
                   })
                   .OrderBy(g => g.Date)
                   .ThenBy(g => g.Status);



                    responses = from booking in DashboadAccountWiseSummary
                                join customer in groupedDatas
                                on booking.BookingDate equals customer.Date
                                select new
                                {
                                    booking.BookingDate,
                                    booking.ClientName,
                                    booking.Account,
                                    booking.BranchCode,
                                    booking.TotalShipmentBooked,
                                    customer.Deliverd,
                                    TotalShipmentPending = booking.TotalShipmentBooked - customer.Deliverd
                                };

                }

                if (DashboardReportAccount.Count ==0)
                {
                    return Json("No data found..!", JsonRequestBehavior.AllowGet);
                }
                else
                {

                    var workSheet1 = excel.Workbook.Worksheets.Add("DashboardReportAccount");
                    var workSheet2 = excel.Workbook.Worksheets.Add("DashboadAccountWiseSummary");

                    workSheet1.Cells[1, 1].LoadFromCollection(DashboardReportAccounts, true, OfficeOpenXml.Table.TableStyles.Light1);
                    workSheet1.Cells.AutoFitColumns();

                    workSheet2.Cells[1, 1].LoadFromCollection(DashboadAccountWiseSummary, true, OfficeOpenXml.Table.TableStyles.Light1);
                    workSheet2.Cells.AutoFitColumns();


                    workSheet1.Cells["A1:Q1"].Style.Font.Bold = true;
                    workSheet1.Cells["A1:Q1"].Style.Font.Size = 10;
                    workSheet1.Cells["A1:Q1"].Style.Font.Color.SetColor(Color.White);
                    workSheet1.Cells["A1:Q1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    workSheet1.Cells["A1:Q1"].Style.Fill.BackgroundColor.SetColor(Color.RoyalBlue);


                    workSheet2.Cells["A1:D1"].Style.Font.Bold = true;
                    workSheet2.Cells["A1:D1"].Style.Font.Size = 10;
                    workSheet2.Cells["A1:D1"].Style.Font.Color.SetColor(Color.White);
                    workSheet2.Cells["A1:D1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    workSheet2.Cells["A1:D1"].Style.Fill.BackgroundColor.SetColor(Color.RoyalBlue);


                    rptName = "DashboadAccountWiseSummary.xlsx";
                    excel.SaveAs(memoryStream);
                    excel.Dispose();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;  filename=" + rptName);
                    memoryStream.WriteTo(Response.OutputStream);
                    memoryStream.Dispose();
                    Response.Flush();
                    Response.End();

                    return Json("Data SuccessFully Download!", JsonRequestBehavior.AllowGet);
                }
            }
            catch (SqlException ex)
            {

                return Json("No data found..!", JsonRequestBehavior.AllowGet);
            }

        }

        public async Task<ActionResult> GetReportDashboardUser(string CentralId, string fromDate, string ToDate)
        {
            try
            {
                List<DAL.Client> usr_cc_lst = null;
                usr_cc_lst = (List<DAL.Client>)Session["user_central_clients"];
                usr_cc_lst = usr_cc_lst.Where(x => Convert.ToInt32(x.Central_Id) == Convert.ToInt32(CentralId)).ToList();

                if (usr_cc_lst.Count == 0)
                {
                    return Json("Central Id not found", JsonRequestBehavior.AllowGet);
                }
                if (Session["userId"] == null)
                {
                    return RedirectToAction("Login", "Users");
                }

                ExcelPackage excel = new ExcelPackage();
                var memoryStream = new MemoryStream();
                var rptName = "";

                var DashboardReportresponse = await _report.GetDashboardReport(fromDate, ToDate, CentralId);
                DashboardReportresponse = DashboardReportresponse.Distinct().OrderBy(item => item.BookingDate).ToList();
                var Summarresponse = await _report.GetDashboardReportSummary(fromDate, ToDate, CentralId);
                var responseDeliveryStatus = await _report.CentralWiseDeliveryStatus(fromDate, ToDate, CentralId);

                var groupedDatas = responseDeliveryStatus
                .Where(d => d.STATUS.StartsWith("DV") || d.STATUS.StartsWith("DS"))
                .GroupBy(d => new { d.BookingDate })
                .Select(g => new
                {
                    Date = g.Key.BookingDate,
                    Deliverd = g.Count()
                })
                .OrderBy(g => g.Date);



                //var DashboardReportAccounts = from ccBooking in DashboardReportresponse
                //                              join ccDeliverd in responseDeliveryStatus
                //                              on ccBooking.ConsignmentNo equals ccDeliverd.ConsignmentNo
                //                              select new
                //                              {
                //                                  ccBooking.provincename,
                //                                  ccBooking.InvioceNo,
                //                                  ccBooking.Invoice_City,
                //                                  ccBooking.BranchCode,
                //                                  ccBooking.Client_Id,
                //                                  ccBooking.ClientName,
                //                                  ccBooking.BookingDate,
                //                                  ccBooking.ConsignmentNo,
                //                                  ccDeliverd.STATUS,
                //                                  ccBooking.Destination,
                //                                  ccBooking.ServiceType,
                //                                  ccBooking.Invoice_Month,
                //                                  ccBooking.FromDate,
                //                                  ccBooking.ToDate
                //                              };

                var DashboardReportAccounts = from ccBooking in DashboardReportresponse
                                              join ccDeliverd in responseDeliveryStatus
                                              on ccBooking.ConsignmentNo equals ccDeliverd.ConsignmentNo into ccDeliverdGroup
                                              from ccDeliverd in ccDeliverdGroup.DefaultIfEmpty()
                                              select new
                                              {
                                                  ccBooking.provincename,
                                                  ccBooking.InvioceNo,
                                                  ccBooking.Invoice_City,
                                                  ccBooking.BranchCode,
                                                  ccBooking.Client_Id,
                                                  ccBooking.ClientName,
                                                  ccBooking.BookingDate,
                                                  ccBooking.ConsignmentNo,
                                                  ccBooking.Destination,
                                                  ccBooking.ServiceType,
                                                  ccBooking.Invoice_Month,
                                                  ccBooking.FromDate,
                                                  ccBooking.ToDate
                                              };


                var responses = from booking in Summarresponse
                                join customer in groupedDatas
                                on booking.BookingDate equals customer.Date
                                select new
                                {
                                    booking.BookingDate,
                                    booking.ClientName,
                                    booking.Account,
                                    booking.BranchCode,
                                    booking.TotalShipmentBooked
                                };


                if (groupedDatas.Any())
                {

                }
                else
                {
                    groupedDatas = responseDeliveryStatus
                   .GroupBy(d => new { d.BookingDate })
                   .Select(g => new
                   {
                       Date = g.Key.BookingDate,
                       Deliverd = g.Count()
                   })
                   .OrderBy(g => g.Date);


                    responses = from booking in Summarresponse
                                join customer in groupedDatas
                                on booking.BookingDate equals customer.Date
                                select new
                                {
                                    booking.BookingDate,
                                    booking.ClientName,
                                    booking.Account,
                                    booking.BranchCode,
                                    booking.TotalShipmentBooked
                                };

                }

                if (DashboardReportresponse.Count == 0)
                {
                    return Json("No data found..!", JsonRequestBehavior.AllowGet);
                }

                else
                {
                    var workSheet1 = excel.Workbook.Worksheets.Add("DashboardReportresponse");
                    var workSheet2 = excel.Workbook.Worksheets.Add("DashboardReportSummary");




                    workSheet1.Cells[1, 1].LoadFromCollection(DashboardReportAccounts, true, OfficeOpenXml.Table.TableStyles.Light1);
                    workSheet1.Cells.AutoFitColumns();

                    workSheet2.Cells[1, 1].LoadFromCollection(responses, true, OfficeOpenXml.Table.TableStyles.Light1);
                    workSheet2.Cells.AutoFitColumns();


                    workSheet1.Cells["A1:F1"].Style.Font.Bold = true;
                    workSheet1.Cells["A1:F1"].Style.Font.Size = 10;
                    workSheet1.Cells["A1:F1"].Style.Font.Color.SetColor(Color.White);
                    workSheet1.Cells["A1:F1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    workSheet1.Cells["A1:F1"].Style.Fill.BackgroundColor.SetColor(Color.RoyalBlue);


                    workSheet2.Cells["A1:D1"].Style.Font.Bold = true;
                    workSheet2.Cells["A1:D1"].Style.Font.Size = 10;
                    workSheet2.Cells["A1:D1"].Style.Font.Color.SetColor(Color.White);
                    workSheet2.Cells["A1:D1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    workSheet2.Cells["A1:D1"].Style.Fill.BackgroundColor.SetColor(Color.RoyalBlue);


                    rptName = "DashboardReportCentralWise.xlsx";
                    excel.SaveAs(memoryStream);
                    excel.Dispose();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;  filename=" + rptName);
                    memoryStream.WriteTo(Response.OutputStream);
                    memoryStream.Dispose();
                    Response.Flush();
                    Response.End();

                    return Json("Data SuccessFully Download!", JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json("Error found..!", JsonRequestBehavior.AllowGet);
            }

        }


        public async Task<ActionResult> GetReportDashboardAccountAllUser(string fromDate, string ToDate, string AccountId, string CityId)
        {
            try
            {
                if (Session["userId"] == null)
                {
                    return RedirectToAction("Login", "Users");
                }

                List<string> stringList = new List<string>(AccountId.Split(','));
                string commaSeparatedString = string.Join(",", stringList);

                ExcelPackage excel = new ExcelPackage();
                var memoryStream = new MemoryStream();
                var rptName = "";
                var DashboardReportAccount = await _report.GetDashboardReportAccount(fromDate, ToDate, stringList, CityId);
                DashboardReportAccount = DashboardReportAccount.OrderBy(item => item.BookingDate).ToList();
                var DashboadAccountWiseSummary = await _report.ReportDashboadMultipleAccountWiseSummary(fromDate, ToDate, stringList, CityId);
                var responseDeliveryStatus = await _report.AccountWiseDeliveryStatus(fromDate, ToDate, stringList, CityId);
                var groupedDatas = responseDeliveryStatus
                .Where(d => d.STATUS.StartsWith("DV") || d.STATUS.StartsWith("DS"))
                .GroupBy(d => new { d.BookingDate, d.STATUS })
                .Select(g => new
                {
                    Date = g.Key.BookingDate,
                    Status = g.Key.STATUS,
                    Deliverd = g.Count()
                })
                .OrderBy(g => g.Date)
                .ThenBy(g => g.Status);



                var DashboardReportAccounts = from ccBooking in DashboardReportAccount
                                              join ccDeliverd in responseDeliveryStatus
                                              on ccBooking.ConsignmentNo equals ccDeliverd.ConsignmentNo into ccDeliverdGroup
                                              from ccDeliverd in ccDeliverdGroup.DefaultIfEmpty()
                                              select new
                                              {
                                                  ccBooking.provincename,
                                                  ccBooking.InvioceNo,
                                                  ccBooking.Invoice_City,
                                                  ccBooking.BranchCode,
                                                  ccBooking.Client_Id,
                                                  ccBooking.ClientName,
                                                  ccBooking.BookingDate,
                                                  ccBooking.ConsignmentNo,
                                                  ccBooking.Destination,
                                                  ccBooking.ServiceType,
                                                  ccBooking.Invoice_Month,
                                                  ccBooking.FromDate,
                                                  ccBooking.ToDate
                                              };


                var responses = from booking in DashboadAccountWiseSummary
                                join customer in groupedDatas
                                on booking.BookingDate equals customer.Date
                                select new
                                {
                                    booking.BookingDate,
                                    booking.ClientName,
                                    booking.Account,
                                    booking.BranchCode,
                                    booking.TotalShipmentBooked,
                                    customer.Deliverd,
                                    TotalShipmentPending = booking.TotalShipmentBooked - customer.Deliverd
                                };

                if (groupedDatas.Any())
                {

                }
                else
                {
                    groupedDatas = responseDeliveryStatus
                   .GroupBy(d => new { d.BookingDate, d.STATUS })
                   .Select(g => new
                   {
                       Date = g.Key.BookingDate,
                       Status = g.Key.STATUS,
                       Deliverd = g.Count()
                   })
                   .OrderBy(g => g.Date)
                   .ThenBy(g => g.Status);



                    responses = from booking in DashboadAccountWiseSummary
                                join customer in groupedDatas
                                on booking.BookingDate equals customer.Date
                                select new
                                {
                                    booking.BookingDate,
                                    booking.ClientName,
                                    booking.Account,
                                    booking.BranchCode,
                                    booking.TotalShipmentBooked,
                                    customer.Deliverd,
                                    TotalShipmentPending = booking.TotalShipmentBooked - customer.Deliverd
                                };

                }

                if (DashboardReportAccount.Count == 0)
                {
                    return Json("No data found..!", JsonRequestBehavior.AllowGet);
                }
                else
                {

                    var workSheet1 = excel.Workbook.Worksheets.Add("DashboardReportAccount");
                    var workSheet2 = excel.Workbook.Worksheets.Add("DashboadAccountWiseSummary");

                    workSheet1.Cells[1, 1].LoadFromCollection(DashboardReportAccounts, true, OfficeOpenXml.Table.TableStyles.Light1);
                    workSheet1.Cells.AutoFitColumns();

                    workSheet2.Cells[1, 1].LoadFromCollection(DashboadAccountWiseSummary, true, OfficeOpenXml.Table.TableStyles.Light1);
                    workSheet2.Cells.AutoFitColumns();


                    workSheet1.Cells["A1:Q1"].Style.Font.Bold = true;
                    workSheet1.Cells["A1:Q1"].Style.Font.Size = 10;
                    workSheet1.Cells["A1:Q1"].Style.Font.Color.SetColor(Color.White);
                    workSheet1.Cells["A1:Q1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    workSheet1.Cells["A1:Q1"].Style.Fill.BackgroundColor.SetColor(Color.RoyalBlue);


                    workSheet2.Cells["A1:D1"].Style.Font.Bold = true;
                    workSheet2.Cells["A1:D1"].Style.Font.Size = 10;
                    workSheet2.Cells["A1:D1"].Style.Font.Color.SetColor(Color.White);
                    workSheet2.Cells["A1:D1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    workSheet2.Cells["A1:D1"].Style.Fill.BackgroundColor.SetColor(Color.RoyalBlue);


                    rptName = "DashboadAccountWiseSummary.xlsx";
                    excel.SaveAs(memoryStream);
                    excel.Dispose();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;  filename=" + rptName);
                    memoryStream.WriteTo(Response.OutputStream);
                    memoryStream.Dispose();
                    Response.Flush();
                    Response.End();

                    return Json("Data SuccessFully Download!", JsonRequestBehavior.AllowGet);
                }
            }
            catch (SqlException ex)
            {

                return Json("No data found..!", JsonRequestBehavior.AllowGet);
            }

        }

        public async Task<ActionResult> GetReportDashboardAccountUser(string fromDate, string ToDate, string AccountId, string CityId)
        {
            try
            {
                if (Session["userId"] == null)
                {
                    return RedirectToAction("Login", "Users");
                }

                ExcelPackage excel = new ExcelPackage();
                var memoryStream = new MemoryStream();
                var rptName = "";
                var DashboardReportAccount = await _report.GetDashboardReportAccount(fromDate, ToDate, AccountId, CityId);

                DashboardReportAccount = DashboardReportAccount.OrderBy(item => item.BookingDate).ToList();

                var DashboadAccountWiseSummary = await _report.ReportDashboadAccountWiseSummary(fromDate, ToDate, AccountId, CityId);

                var responseDeliveryStatus = await _report.AccountWiseDeliveryStatus(fromDate, ToDate, AccountId, CityId);

                var groupedDatas = responseDeliveryStatus
                .Where(d => d.STATUS.StartsWith("DV") || d.STATUS.StartsWith("DS"))
                .GroupBy(d => new { d.BookingDate, d.STATUS })
                .Select(g => new
                {
                    Date = g.Key.BookingDate,
                    Status = g.Key.STATUS,
                    Deliverd = g.Count()
                })
                .OrderBy(g => g.Date)
                .ThenBy(g => g.Status);



                var responses = from booking in DashboadAccountWiseSummary
                                join customer in groupedDatas
                                on booking.BookingDate equals customer.Date
                                select new
                                {
                                    booking.BookingDate,
                                    booking.ClientName,
                                    booking.Account,
                                    booking.BranchCode,
                                    booking.TotalShipmentBooked,
                                    customer.Deliverd,
                                    TotalShipmentPending = booking.TotalShipmentBooked - customer.Deliverd
                                };

                if (groupedDatas.Any())
                {

                }
                else
                {
                    groupedDatas = responseDeliveryStatus
                   .GroupBy(d => new { d.BookingDate, d.STATUS })
                   .Select(g => new
                   {
                       Date = g.Key.BookingDate,
                       Status = g.Key.STATUS,
                       Deliverd = g.Count()
                   })
                   .OrderBy(g => g.Date)
                   .ThenBy(g => g.Status);



                    responses = from booking in DashboadAccountWiseSummary
                                join customer in groupedDatas
                                on booking.BookingDate equals customer.Date
                                select new
                                {
                                    booking.BookingDate,
                                    booking.ClientName,
                                    booking.Account,
                                    booking.BranchCode,
                                    booking.TotalShipmentBooked,
                                    customer.Deliverd,
                                    TotalShipmentPending = booking.TotalShipmentBooked - customer.Deliverd
                                };

                }

                var DashboardReportAccounts = from ccBooking in DashboardReportAccount
                                              join ccDeliverd in responseDeliveryStatus
                                              on ccBooking.ConsignmentNo equals ccDeliverd.ConsignmentNo
                                              select new
                                              {
                                                  ccBooking.provincename,
                                                  ccBooking.InvioceNo,
                                                  ccBooking.Invoice_City,
                                                  ccBooking.BranchCode,
                                                  ccBooking.Client_Id,
                                                  ccBooking.ClientName,
                                                  ccBooking.BookingDate,
                                                  ccBooking.ConsignmentNo,
                                                  ccBooking.Destination,
                                                  ccBooking.ServiceType,
                                                  ccBooking.Invoice_Month,
                                                  ccBooking.FromDate,
                                                  ccBooking.ToDate
                                              };


                if (DashboardReportAccount.Count == 0)
                {
                    return Json("No data found..!", JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var workSheet1 = excel.Workbook.Worksheets.Add("DashboardReportAccount");
                    var workSheet2 = excel.Workbook.Worksheets.Add("DashboadAccountWiseSummary");

                    workSheet1.Cells[1, 1].LoadFromCollection(DashboardReportAccounts, true, OfficeOpenXml.Table.TableStyles.Light1);
                    workSheet1.Cells.AutoFitColumns();

                    workSheet2.Cells[1, 1].LoadFromCollection(DashboadAccountWiseSummary, true, OfficeOpenXml.Table.TableStyles.Light1);
                    workSheet2.Cells.AutoFitColumns();


                    workSheet1.Cells["A1:Q1"].Style.Font.Bold = true;
                    workSheet1.Cells["A1:Q1"].Style.Font.Size = 10;
                    workSheet1.Cells["A1:Q1"].Style.Font.Color.SetColor(Color.White);
                    workSheet1.Cells["A1:Q1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    workSheet1.Cells["A1:Q1"].Style.Fill.BackgroundColor.SetColor(Color.RoyalBlue);


                    workSheet2.Cells["A1:D1"].Style.Font.Bold = true;
                    workSheet2.Cells["A1:D1"].Style.Font.Size = 10;
                    workSheet2.Cells["A1:D1"].Style.Font.Color.SetColor(Color.White);
                    workSheet2.Cells["A1:D1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    workSheet2.Cells["A1:D1"].Style.Fill.BackgroundColor.SetColor(Color.RoyalBlue);


                    rptName = "DashboadAccountWiseSummary.xlsx";
                    excel.SaveAs(memoryStream);
                    excel.Dispose();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;  filename=" + rptName);
                    memoryStream.WriteTo(Response.OutputStream);
                    memoryStream.Dispose();
                    Response.Flush();
                    Response.End();

                    return Json("Data SuccessFully Download!", JsonRequestBehavior.AllowGet);
                }
            }
            catch (SqlException ex)
            {

                return Json("No data found..!", JsonRequestBehavior.AllowGet);
            }

        }



        // Here we end the code & updated one


        //Topay Code started from here


        public ActionResult TopayBooking()
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            return View();
        }
    }

}

