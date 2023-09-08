using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using DAL;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using System.Web.UI.WebControls;
using ZXing;


namespace TopayClient.Controllers
{
    public class BankBulkBookingController : Controller
    {
        static List<ShipmentType> shpList = new List<ShipmentType>();
        static List<City> cityList = new List<City>();
        static List<int> cityIdList = new List<int>();
        static List<int> shpIdList = new List<int>();

        Regex regx_cn = new Regex("^[A-Za-z]{2}[0-9]{9}$");
        Regex regx_pbag = new Regex("^[A-Za-z]{3}[0-9]{8}$");

        #region Bulk Excel Upload

        public ActionResult BulkWithData()
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {

                CardHelper cd = new CardHelper();

                //var d_cityid = Session["ctid"].ToString();
                //var clients = cd.getClients(d_cityid);
                cityList = cd.getAllCities();
                cityIdList = cityList.Select(x => x.City_Id).ToList();
                shpList = cd.getAllShipmentTypes();
                shpList = shpList.Where(x => x.shipment_code_id == 1 || x.shipment_code_id == 2 || x.shipment_code_id == 3 || x.shipment_code_id == 4 || x.shipment_code_id == 8 || x.shipment_code_id == 10 || x.shipment_code_id == 30 || x.shipment_code_id == 31).ToList();//filter mrm shipments
                shpIdList = shpList.Select(x => x.shipment_code_id).ToList();
                

                //StagingHelper sh = new StagingHelper();
                //var filesList = sh.getAllFiles();

                Session["loaded_data"] = null;

                return View();
            }
        }


        public ActionResult DownloadBulkMrmFile()
        {
            //string path = Server.MapPath(String.Format("~/App_Data/uploads/{0}", fileName));
            string path = Server.MapPath("~/App_Data/SampleBulkMRMWithData.xlsx");
            if (System.IO.File.Exists(path))
            {
                return File(path, "application/vnd.ms-excel", "Sample Bulk MRM With Data.xlsx");
            }
            return HttpNotFound();
        }



        [HttpPost]
        public ActionResult BulkExcelUpload()
        {
            try
            {

                if (Session["userId"] == null)
                {
                    return RedirectToAction("Login", "Users");
                }

                CardHelper cd = new CardHelper();

                if (Request.Files.Count > 0)
                {
                    HttpPostedFileBase excelFile = null;
                    List<BankBooking> bankdata = new List<BankBooking>();

                    excelFile = Request.Files[0];

                    var ext = Path.GetExtension(excelFile.FileName);

                    //   long   FileId= cd.SaveFile(excelFile.FileName, CityId, excelFile.ContentLength);

                    if (ext.ToLower() == ".xls" || ext.ToLower() == ".xlsx")
                    {
                        List<string> uniq_cn = new List<string>();
                        List<string> already_saved_cns = new List<string>();
                        var user_id = Session["userId"].ToString();
                        var d_cityid = Session["ctid"].ToString();
                        var clients = cd.getClients(d_cityid);
                        var clientIdList = clients.Select(x => Convert.ToInt32(x.Clnt_Id)).ToList();//int
                        //var cn_lst = cd.getUploadedCN();//for validation

                        using (var package = new ExcelPackage(excelFile.InputStream))
                        {
                            BankBooking s = null;
                            ExcelWorksheet worksheet = package.Workbook.Worksheets[1];

                            //var total_column = GetTotalColumns(worksheet);
                            var total_column = 23; //fixing colums because we have some emty columns in excel file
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
                                            if (h.ToLower() != "ser no")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 2)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "customer name")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 3)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "reference no")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 4)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "address")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 5)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "contact no")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 6)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "product name")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 7)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "branch code")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 8)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "br name")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 9)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "br address")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 10)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "client id")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 11)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "o_date")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 12)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "pcs")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 13)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "weight")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 14)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "service id")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 15)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "cost center")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 16)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "insurance")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 17)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "cell 1")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 18)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "cell 2")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 19)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "email")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 20)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "destination id")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 21)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "remarks")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 22)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "consignment no")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 23)
                                        {
                                            var h = Convert.ToString(worksheet.Cells[row, col].Value).Trim();
                                            if (h.ToLower() != "pbag")
                                            {
                                                var tple = new Tuple<string, BankBooking>("Column '" + h + "' is not correct. Download sample file for detail.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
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
                                        if (col == 1)
                                        {
                                            s.Sr = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "").Trim();
                                            if (string.IsNullOrEmpty(s.Sr))
                                            {
                                                var tple = new Tuple<string, BankBooking>("Please enter sr no before uploading excel file", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 2)
                                        {
                                            s.Customer_Name = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "").Trim();
                                            if (string.IsNullOrEmpty(s.Customer_Name))
                                            {
                                                s.IsError = true;
                                                //var tple = new Tuple<string, BankBooking>("Please enter customer name at sr # " + s.Sr + " before uploading excel file", null);
                                                //return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 3)
                                        {
                                            s.Reference_No = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "").Trim();
                                            if (string.IsNullOrEmpty(s.Reference_No))
                                            {
                                                s.IsError = true;
                                                //var tple = new Tuple<string, BankBooking>("Please enter reference no at sr # " + s.Sr + " at sr # " + s.Sr + " before uploading excel file", null);
                                                //return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                            if (s.Reference_No.Length > 25)
                                            {
                                                var tple = new Tuple<string, BankBooking>("Reference No " + s.Reference_No + " at sr # " + s.Sr + " is not correct.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 4)
                                        {
                                            s.Address = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "").Trim();
                                        }
                                        else if (col == 5)
                                        {
                                            s.Contact_No = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "").Trim();
                                            if (s.Contact_No.Length > 15)
                                            {
                                                var tple = new Tuple<string, BankBooking>("Contact No " + s.Contact_No + " at sr # " + s.Sr + " is not correct.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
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
                                            if (string.IsNullOrEmpty(s.Client_Id))
                                            {
                                                var tple = new Tuple<string, BankBooking>("Please enter client id at sr # " + s.Sr + " before uploading excel file", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }

                                            int n;
                                            bool isNumeric = int.TryParse(s.Client_Id, out n);
                                            if (isNumeric == false)
                                            {
                                                var tple = new Tuple<string, BankBooking>("Client ID " + s.Client_Id + " at sr # " + s.Sr + " is not valid.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                            if (!clientIdList.Contains(Convert.ToInt32(s.Client_Id)))
                                            {
                                                var tple = new Tuple<string, BankBooking>("Client ID " + s.Client_Id + " at sr # " + s.Sr + " does not exist.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                            if (s.Client_Id.Length > 6)
                                            {
                                                var tple = new Tuple<string, BankBooking>("Client ID " + s.Client_Id + " at sr # " + s.Sr + " is not correct.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }


                                        }
                                        else if (col == 11)
                                        {
                                            //double date = double.Parse(Convert.ToString(worksheet.Cells[row, col].Value));
                                            //s.ODate = DateTime.FromOADate(date).ToString("dd-MM-yyyy");
                                            s.ODate = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "").Trim();

                                            if (string.IsNullOrEmpty(s.ODate))
                                            {
                                                var tple = new Tuple<string, BankBooking>("Please enter O_date at sr # " + s.Sr + " before uploading excel file", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                            else
                                            {
                                                DateTime dDate;
                                                if (DateTime.TryParseExact(s.ODate, "dd-MM-yyyy", null, DateTimeStyles.None, out dDate) == false)
                                                {
                                                    var tple = new Tuple<string, BankBooking>("O Date " + s.ODate + " at sr # " + s.Sr + " is not in given format (dd-MM-yyyy).", null);
                                                    return Json(tple, JsonRequestBehavior.AllowGet);
                                                }

                                            }


                                        }
                                        else if (col == 12)
                                        {
                                            string pcs = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "");
                                            if (string.IsNullOrEmpty(pcs))
                                            {
                                                s.IsError = true;
                                                //var tple = new Tuple<string, BankBooking>("Please enter pieces at sr # " + s.Sr + " before uploading excel file", null);
                                                //return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                            else
                                            {
                                                int n;
                                                bool isNumeric = int.TryParse(pcs, out n);
                                                if (isNumeric == false)
                                                {
                                                    var tple = new Tuple<string, BankBooking>("PCS " + pcs + " at sr # " + s.Sr + " is not valid.", null);
                                                    return Json(tple, JsonRequestBehavior.AllowGet);
                                                }
                                            }

                                            if (pcs.Length > 6)
                                            {
                                                var tple = new Tuple<string, BankBooking>("PCS " + pcs + " at sr # " + s.Sr + " is not correct.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }

                                            s.Pcs = !string.IsNullOrEmpty(pcs) ? Convert.ToInt32(pcs) : 0;
                                        }
                                        else if (col == 13)
                                        {
                                            var wgt = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "");
                                            if (string.IsNullOrEmpty(wgt))
                                            {
                                                s.IsError = true;
                                                //var tple = new Tuple<string, BankBooking>("Please enter weight at sr # " + s.Sr + " before uploading excel file", null);
                                                //return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                            else
                                            {
                                                int n;
                                                bool isNumeric = int.TryParse(wgt.ToString(), out n);
                                                if (isNumeric == false)
                                                {
                                                    var tple = new Tuple<string, BankBooking>("Weight " + wgt + " at sr # " + s.Sr + " is not valid.", null);
                                                    return Json(tple, JsonRequestBehavior.AllowGet);
                                                }
                                            }
                                            

                                            if (wgt.Length > 10)
                                            {
                                                var tple = new Tuple<string, BankBooking>("Weight " + wgt + " at sr # " + s.Sr + " is not correct.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }

                                            s.Weight = !string.IsNullOrEmpty(wgt) ? Convert.ToInt32(wgt) : 0;
                                        }
                                        else if (col == 14)
                                        {
                                            s.Shipment_Type_Id = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "");
                                            if (string.IsNullOrEmpty(s.Shipment_Type_Id))
                                            {
                                                s.IsError = true;
                                                //var tple = new Tuple<string, BankBooking>("Please enter service id at sr # " + s.Sr + " before uploading excel file", null);
                                                //return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                            else
                                            {
                                                int n;
                                                bool isNumeric = int.TryParse(s.Shipment_Type_Id, out n);
                                                if (isNumeric == false)
                                                {
                                                    var tple = new Tuple<string, BankBooking>("Service ID " + s.Shipment_Type_Id + " at sr # " + s.Sr + " is not valid.", null);
                                                    return Json(tple, JsonRequestBehavior.AllowGet);
                                                }

                                                if (!shpIdList.Contains(Convert.ToInt32(s.Shipment_Type_Id)))
                                                {
                                                    var tple = new Tuple<string, BankBooking>("Serice ID " + s.Shipment_Type_Id + " at sr # " + s.Sr + " is not found in shipment file.", null);
                                                    return Json(tple, JsonRequestBehavior.AllowGet);
                                                }

                                            }
                                                                                    
                                        }
                                        else if (col == 15)
                                        {
                                            s.CostCenter = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "");
                                        }
                                        else if (col == 16)
                                        {
                                            var ins = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "");

                                            //int n;
                                            //bool isNumeric = int.TryParse(ins, out n);
                                            //if (isNumeric == false)
                                            //{
                                            //    var tple = new Tuple<string, BankBooking>("Insurance " + ins + " at sr # " + s.Sr + " is not valid.", null);
                                            //    return Json(tple, JsonRequestBehavior.AllowGet);
                                            //}

                                            if (ins.Length > 5)
                                            {
                                                var tple = new Tuple<string, BankBooking>("Insurance " + ins + " at sr # " + s.Sr + " is not correct.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }

                                            s.Insurance = !string.IsNullOrEmpty(ins) ? Convert.ToInt32(ins) : 0;
                                        }
                                        else if (col == 17)
                                        {
                                            s.Cell1 = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "");
                                            if (s.Cell1.Length > 15)
                                            {
                                                var tple = new Tuple<string, BankBooking>("Cell1 " + s.Cell1 + " at sr # " + s.Sr + " is not correct.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 18)
                                        {
                                            s.Cell2 = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "");
                                            if (s.Cell2.Length > 15)
                                            {
                                                var tple = new Tuple<string, BankBooking>("Cell2 " + s.Cell2 + " at sr # " + s.Sr + " is not correct.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                        }
                                        else if (col == 19)
                                        {
                                            s.Email = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "");
                                        }
                                        else if (col == 20)
                                        {
                                            var dest_id = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "");

                                            if (string.IsNullOrEmpty(dest_id))
                                            {
                                                s.IsError = true;
                                                //var tple = new Tuple<string, BankBooking>("Please enter destination id at sr # " + s.Sr + " before uploading excel file", null);
                                                //return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                            else
                                            {
                                                int n;
                                                bool isNumeric = int.TryParse(dest_id, out n);
                                                if (isNumeric == false)
                                                {
                                                    var tple = new Tuple<string, BankBooking>("Destination ID " + dest_id + " at sr # " + s.Sr + " is not valid.", null);
                                                    return Json(tple, JsonRequestBehavior.AllowGet);
                                                }

                                                if (!cityIdList.Contains(Convert.ToInt32(dest_id)))
                                                {
                                                    var tple = new Tuple<string, BankBooking>("Destination ID " + dest_id + " at sr # " + s.Sr + " is not found in city file.", null);
                                                    return Json(tple, JsonRequestBehavior.AllowGet);
                                                }
                                            }
                                            if (dest_id.Length > 5)
                                            {
                                                var tple = new Tuple<string, BankBooking>("Destination ID " + dest_id + " at sr # " + s.Sr + " is not correct.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                           
                                            

                                            s.Destination_Id = !string.IsNullOrEmpty(dest_id) ? dest_id.PadLeft(5, '0') : dest_id;
                                        }
                                        else if (col == 21)
                                        {
                                            s.Remarks = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "");
                                        }
                                        else if (col == 22)
                                        {
                                            s.Cn_Number = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "");
                                            if (string.IsNullOrEmpty(s.Cn_Number))
                                            {
                                                //s.error = "Please enter Reference No at sr # " + s.Sr + " before uploading excel file";
                                                var tple = new Tuple<string, BankBooking>("Please enter Consignment No at sr # " + s.Sr + " before uploading excel file", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                            else if (s.Cn_Number.Length != 11)
                                            {
                                                var tple = new Tuple<string, BankBooking>("Consignment No " + s.Cn_Number + " at sr # " + s.Sr + " is not correct.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                            else if (!regx_cn.IsMatch(s.Cn_Number))
                                            {
                                                var tple = new Tuple<string, BankBooking>("Consignment No " + s.Cn_Number + " at sr # " + s.Sr + " is not valid.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                            else if (s.Cn_Number.Substring(0, 2).ToLower() != Session["d_barcode"].ToString().ToLower())
                                            {
                                                var tple = new Tuple<string, BankBooking>("Consignment No " + s.Cn_Number + " at sr # " + s.Sr + " is not valid.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }

                                            string unq_cn = uniq_cn.Where(x => x.Contains(s.Cn_Number)).FirstOrDefault();
                                            if (!string.IsNullOrEmpty(unq_cn))
                                            {
                                                var tple = new Tuple<string, BankBooking>("Consignment No " + s.Cn_Number + " at sr # " + s.Sr + "  is duplicate.", null);
                                                return Json(tple, JsonRequestBehavior.AllowGet);
                                            }
                                            else
                                            {
                                                uniq_cn.Add(s.Cn_Number);
                                            }

                                            var dup = cd.checkCNExistBankBooking(s.Cn_Number);//cn already saved
                                            if (dup)
                                            {
                                                s.IsUsed = true;
                                                already_saved_cns.Add(s.Cn_Number);
                                            }

                                            ////valid if cn already exist - not required at this stage
                                            //string rs = cn_lst.Where(x => x.Contains(s.Cn_Number)).FirstOrDefault();
                                            //if (!string.IsNullOrEmpty(rs))
                                            //{
                                            //    var tple = new Tuple<string, BankBooking>("Consignment No " + s.Cn_Number + " already saved.", null);
                                            //    return Json(tple, JsonRequestBehavior.AllowGet);
                                            //}

                                        }
                                        else if (col == 23)
                                        {
                                            s.Pbag = Convert.ToString(worksheet.Cells[row, col].Value).Replace("'", "");
                                            if (!string.IsNullOrEmpty(s.Pbag))
                                            {
                                                if (!regx_pbag.IsMatch(s.Pbag))
                                                {
                                                    var tple = new Tuple<string, BankBooking>("Menifest No " + s.Pbag + " at sr # " + s.Sr + " is not correct.", null);
                                                    return Json(tple, JsonRequestBehavior.AllowGet);
                                                }
                                                if (s.Pbag.Substring(2, 1) == "M")
                                                {
                                                    var tple = new Tuple<string, BankBooking>("Menifest No " + s.Pbag + " at sr # " + s.Sr + " is not valid.", null);
                                                    return Json(tple, JsonRequestBehavior.AllowGet);
                                                }
                                                if (s.Pbag.Substring(0, 2).ToLower() != Session["d_barcode"].ToString().ToLower())
                                                {
                                                    var tple = new Tuple<string, BankBooking>("Menifest prefix '" + s.Pbag + "' at sr # " + s.Sr + " is not valid.", null);
                                                    return Json(tple, JsonRequestBehavior.AllowGet);
                                                }
                                            }
                                        }
                                        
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

                                    s.Station_Id = d_cityid;
                                    // s.FileId = FileId;
                                    bankdata.Add(s);


                                }



                            }


                        }



                        bankdata = bankdata.OrderBy(x => x.Sr).ToList();

                        var r1 = "";
                        BankBooking r2 = null;

                        //var fileid = cd.SaveBulkFileData(bankdata, excelFile.FileName, d_cityid, excelFile.ContentLength);                        
                        ////if file uploaded successfully fill static loaded data.
                        //if (fileid > 0)
                        //{

                        //    Session["loaded_data"] = null;
                        //    Session["loaded_data"] = bankdata;

                        //    string Userid = Session["userId"].ToString();
                        //    var bookingList = bankdata.Where(a => !string.IsNullOrEmpty(a.Cn_Number) && a.User_Id == Userid).ToList();

                        //    r1 = "File Uploaded Successfully";

                        //    //for changing date format
                        //    var od = bankdata[0].ODate;
                        //    DateTime odte = DateTime.ParseExact(od, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        //    bankdata[0].ODate = odte.ToString("yyyy-MM-dd");
                        //    bankdata[0].FileId = fileid;

                        //    r2 = bankdata[0];

                        //}
                        //else
                        //{
                        //    r1 = "File Upload Failed";
                        //}

                        var tuple = new Tuple<string, BankBooking>(r1, r2);
                        return Json(tuple, JsonRequestBehavior.AllowGet);

                    }
                    else
                    {
                        var rs1 = "Please upload valid excel file.";
                        BankBooking rs2 = null;
                        var tuple = new Tuple<string, BankBooking>(rs1, rs2);
                        return Json(tuple, JsonRequestBehavior.AllowGet);
                    }


                }
                else
                {
                    var rs1 = "No file is selected.";
                    BankBooking rs2 = null;
                    var tuple = new Tuple<string, BankBooking>(rs1, rs2);
                    return Json(tuple, JsonRequestBehavior.AllowGet);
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



        public JsonResult getBulkFileDataByFileId(string ClientId, string ODate, string FileId)
        {
            try
            {
                CardHelper cd = new CardHelper();
                //var filedataLoad = cd.getBulkFileData(ClientId, ODate, FileId);

                //if (filedataLoad != null)
                //{

                //    Session["loaded_data"] = null;
                //    Session["loaded_data"] = filedataLoad;

                //    string Userid = Session["userId"].ToString();
                //    //var bookingList = filedataLoad.Where(a => !string.IsNullOrEmpty(a.Cn_Number) && a.User_Id == Userid).ToList();

                //    string rs1 = (filedataLoad.Count > 0) ? "ok" : "No file record found.";
                //    //List<BankBooking> rs2 = bookingList;
                //    List<BankBooking> rs2 = filedataLoad;
                //    var tuple = new Tuple<string, List<BankBooking>>(rs1, rs2);
                //    return Json(tuple, JsonRequestBehavior.AllowGet);
                //}
                //else
                //{
                //    return Json("", JsonRequestBehavior.AllowGet);
                //}
                
                return Json("", JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        //With Data Update
        public ActionResult UpdateBulkBankData(BankBooking bb)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            //string currentUrl = "/ToPay/AddReason";



            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                CardHelper cd = new CardHelper();

                try
                {

                    bb.Station_Id = Session["ctid"].ToString();
                    bb.User_Id = Session["userid"].ToString();

                    var result = false;
                    //var result = cd.UpdateBulkBankBooking(bb);
                    if (result == true)
                    {

                       
                        var tup = new Tuple<bool,BankBooking>(true,bb);
                        return Json(tup, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        var tup = new Tuple<bool, BankBooking>(false, null);
                        return Json(tup, JsonRequestBehavior.AllowGet);
                    }

                }
                catch (Exception ex)
                {
                    var tup = new Tuple<bool, string>(false, ex.Message);
                    return Json(tup, JsonRequestBehavior.AllowGet);
                }

            }

        }



        ////validate cn from book_dispatch before uploading
        //public List<string> ValidateCN(List<string> lst)
        //{
        //    CardHelper cd = new CardHelper();
        //    var cns = cd.getAlreadySavedCN(lst);
        //    return cns;
        //}



        [HttpPost]
        public ActionResult SaveBulkBooking(int fileid)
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
                    CardHelper cd = new CardHelper();

                    var res = cd.SaveBulkBankBooking(fileid);

                    if (res == true)
                    {
                        return Json(true, JsonRequestBehavior.AllowGet);
                    }

                    return Json(false, JsonRequestBehavior.AllowGet);


                }
                catch (Exception ex)
                {
                    return Json(ex.Message.ToString(), JsonRequestBehavior.AllowGet);
                }

            }

        }




        //Bulk AWB Print
        public ActionResult PrintBulkAwb(string FileId)
        {
            BulkBookingHelper ch = new BulkBookingHelper();
            ReportDocument Rd = new ReportDocument();

            var result = ch.getBookingByFileId(FileId);

            foreach (var item in result)
            {
                //QrCodeEncodingOptions options = new QrCodeEncodingOptions();
                //options = new QrCodeEncodingOptions
                //{
                //    DisableECI = true,
                //    CharacterSet = "UTF-8",
                //    Width = 250,
                //    Height = 250,
                //};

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
                           //Sr_No = p.Sr,
                           Customer_Name = p.Customer_Name,
                           Reference_Number = p.Reference_No,
                           Consignee_Address = p.Address,
                           Consignee_Contact = p.Contact_No,
                           //Product_Name = p.Product_Name,
                           //Branch_Code = p.Br_Code,
                           //Br_Name = p.Br_Name,
                           //Br_Address = p.Br_Address,
                           Shipper_Name = p.Client_Id,
                           Shipper_Address = p.Shipper_Address,
                           Shipper_Contact = p.Shipper_Phone,
                           //O_Date = p.ODate,
                           Pcs = p.Pcs,
                           Weight = p.Weight,
                           //Service_Id = p.Shipment_Type_Id,
                           //Cost_Center = p.CostCenter,
                           //Insurance = p.Insurance,
                           //Cell_1 = p.Cell1,
                           //Cell_2 = p.Cell2,
                           //Email = p.Email,
                           Origin = p.Origin,
                           //Destination_Id = p.Destination_Id,
                           Destination = p.Destination,
                           CN_Number = p.Cn_Number.ToString(),
                           Short_CN = p.Cn_Number.Substring(2, 9).ToString(),
                           //Pbag = p.Pbag,
                           Booking_Date = p.Booking_Date,
                           ShipmentType = p.Shipment_Type,
                           Remarks = p.Remarks,
                           Username = p.UserName,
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



        public ActionResult ExportCorrectBulk(string FileId)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            //string currentUrl = "/ExportToExcel/ExportData";

            BulkBookingHelper cd = new BulkBookingHelper();

            if (Session["userId"] != null)
            {
                ExportHelper ek = new ExportHelper();
                ////List<BankBooking> bklist = new List<BankBooking>();

                ////bklist = cd.getExportData(FileId);
                //string ClientId = LoadClientId;
                //string oDate = LoadODate;

                //DataTable bklist = new DataTable();

                var uid = Convert.ToInt32(Session["userId"].ToString());

                var bklist = cd.getBookingByFileId(FileId);

                if (bklist == null)
                {
                    //TempData["Msg"] = "No data found...!";
                    //return RedirectToAction("Index", "BookingDetail");
                    return Json("NoRecord", JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var lst = (from p in bklist
                               select new
                               {
                                   //Sr_No = p.Sr,
                                   Customer_Name = p.Customer_Name,
                                   Reference_Number = p.Reference_No,
                                   Address = p.Address,
                                   Contact_No = p.Contact_No,
                                   Product_Name = p.Product_Name,
                                   Branch_Code = p.Br_Code,
                                   Br_Name = p.Br_Name,
                                   Br_Address = p.Br_Address,
                                   Client_Id = p.Client_Id,
                                   O_Date = p.ODate,
                                   Pcs = p.Pcs,
                                   Weight = p.Weight,
                                   Service_Id = p.Shipment_Type_Id,
                                   Cost_Center = p.CostCenter,
                                   Insurance = p.Insurance,
                                   Cell_1 = p.Cell1,
                                   Cell_2 = p.Cell2,
                                   Email = p.Email,
                                   Destination_Id = p.Destination_Id,
                                   Remarks = p.Remarks,
                                   Consignment_No = p.Cn_Number.ToString(),
                                   Pbag = p.Pbag
                               }).ToList();

                    GridView gv = new GridView();

                    if (true) //file type
                    {
                        Response.ClearContent();
                        gv.DataSource = lst;
                        gv.DataBind();
                        Response.Buffer = true;
                        Response.AddHeader("content-disposition", "attachment; filename=BulkBankData.xls");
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


                    return File("BulkBankData.xls", "application/ms-excel");
                }


            }
            else
            {
                return RedirectToAction("Login", "Users");
            }

        }



        public ActionResult ExportErrorBulk(string FileId)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            //string currentUrl = "/ExportToExcel/ExportData";

            BulkBookingHelper cd = new BulkBookingHelper();

            if (Session["userId"] != null)
            {
                ExportHelper ek = new ExportHelper();
                List<BankBooking> bklist = new List<BankBooking>();

                ////bklist = cd.getExportData(FileId);
                //string ClientId = LoadClientId;
                //string oDate = LoadODate;

                //DataTable bklist = new DataTable();

                var uid = Convert.ToInt32(Session["userId"].ToString());

              
                //bklist = cd.getErrorBulkByFileId(FileId);

                if (bklist == null)
                {
                    //TempData["Msg"] = "No data found...!";
                    //return RedirectToAction("Index", "BookingDetail");
                    return Json("NoRecord", JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var lst = (from p in bklist
                               select new
                               {
                                   Sr_No = p.Sr,
                                   Customer_Name = p.Customer_Name,
                                   Reference_Number = p.Reference_No,
                                   Address = p.Address,
                                   Contact_No = p.Contact_No,
                                   Product_Name = p.Product_Name,
                                   Branch_Code = p.Br_Code,
                                   Br_Name = p.Br_Name,
                                   Br_Address = p.Br_Address,
                                   Client_Id = p.Client_Id,
                                   O_Date = p.ODate,
                                   Pcs = p.Pcs,
                                   Weight = p.Weight,
                                   Service_Id = p.Shipment_Type_Id,
                                   Cost_Center = p.CostCenter,
                                   Insurance = p.Insurance,
                                   Cell_1 = p.Cell1,
                                   Cell_2 = p.Cell2,
                                   Email = p.Email,
                                   Destination_Id = p.Destination_Id,
                                   Remarks = p.Remarks,
                                   Consignment_No = p.Cn_Number.ToString(),
                                   Pbag = p.Pbag
                               }).ToList();

                    GridView gv = new GridView();

                    if (true) //file type
                    {
                        Response.ClearContent();
                        gv.DataSource = lst;
                        gv.DataBind();
                        Response.Buffer = true;
                        Response.AddHeader("content-disposition", "attachment; filename=BulkBankData.xls");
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


                    return File("BulkBankData.xls", "application/ms-excel");
                }


            }
            else
            {
                return RedirectToAction("Login", "Users");
            }

        }





        public ActionResult ExportUsedBulk(string FileId)
        {
            //List<Role> lstPerms = ViewBag.lstPerms;
            //string currentUrl = "/ExportToExcel/ExportData";

            BulkBookingHelper cd = new BulkBookingHelper();

            if (Session["userId"] != null)
            {
                ExportHelper ek = new ExportHelper();

                var uid = Convert.ToInt32(Session["userId"].ToString());

                //var bklist = cd.getUsedBulkByFileId(FileId);

                //if (bklist == null)
                //{
                //    //TempData["Msg"] = "No data found...!";
                //    //return RedirectToAction("Index", "BookingDetail");
                //    return Json("NoRecord", JsonRequestBehavior.AllowGet);
                //}
                //else
                //{
                //    var lst = (from p in bklist
                //               select new
                //               {
                //                   Sr_No = p.Sr,
                //                   Customer_Name = p.Customer_Name,
                //                   Reference_Number = p.Reference_No,
                //                   Address = p.Address,
                //                   Contact_No = p.Contact_No,
                //                   Product_Name = p.Product_Name,
                //                   Branch_Code = p.Br_Code,
                //                   Br_Name = p.Br_Name,
                //                   Br_Address = p.Br_Address,
                //                   Client_Id = p.Client_Id,
                //                   O_Date = p.ODate,
                //                   Pcs = p.Pcs,
                //                   Weight = p.Weight,
                //                   Service_Id = p.Shipment_Type_Id,
                //                   Cost_Center = p.CostCenter,
                //                   Insurance = p.Insurance,
                //                   Cell_1 = p.Cell1,
                //                   Cell_2 = p.Cell2,
                //                   Email = p.Email,
                //                   Destination_Id = p.Destination_Id,
                //                   Remarks = p.Remarks,
                //                   Consignment_No = p.Cn_Number.ToString(),
                //                   Pbag = p.Pbag
                //               }).ToList();

                //    GridView gv = new GridView();

                //    if (true) //file type
                //    {
                //        Response.ClearContent();
                //        gv.DataSource = lst;
                //        gv.DataBind();
                //        Response.Buffer = true;
                //        Response.AddHeader("content-disposition", "attachment; filename=BulkBankData.xls");
                //        Response.ContentType = "application/ms-excel";
                //        Response.Charset = "";
                //        StringWriter sw = new StringWriter();
                //        HtmlTextWriter htw = new HtmlTextWriter(sw);
                //        gv.HeaderRow.Style.Add("background-color", "#ffd11a"); //header color
                //        gv.HeaderRow.Style.Add("height", "50px"); //header color
                //        gv.RowStyle.HorizontalAlign = HorizontalAlign.Center;
                //        //gv.AlternatingRowStyle.BackColor = System.Drawing.Color.LightGray;
                //        gv.RenderControl(htw);
                //        string style = @"<style> td { mso-number-format:\@;} </style>";
                //        Response.Write(style);
                //        Response.Write(sw.ToString());
                //        Response.Flush();
                //        Response.End();

                //    }
                //    else
                //    {

                //    }


                //    return File("BulkBankData.xls", "application/ms-excel");
                //}

                return File("BulkBankData.xls", "application/ms-excel"); 

            }
            else
            {
                return RedirectToAction("Login", "Users");
            }

        }


        #endregion
    }
}