using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using DAL;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ZXing;

namespace TopayClient.Controllers
{
    public class BankReportsController : Controller
    {
        CardHelper cd = new CardHelper();

        public JsonResult getMRMReportColumns()
        {
            try
            {
                var data = cd.getMrmReportColumns();

                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public ActionResult getCities()
        {
            //var cityList = cd.getAllCities();
            //return Json(cityList, JsonRequestBehavior.AllowGet);
            var cityList = (List<City>)Session["user_cities"];
            return Json(cityList, JsonRequestBehavior.AllowGet);
        }

        //
        // GET: /BankReports/
        public ActionResult BulkPod()
        {
            if (Session["userid"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                var cityList = cd.getAllCities();
                ViewBag.Cities = new SelectList(cityList, "CityId", "City_name");

                return View();
            }
        }

        public ActionResult ExportBulkPodReport(string clnt_id, string station_id, string start_dt, string end_dt)
        {
            CardHelper rpt = new CardHelper();
            var bulk_lst = rpt.BulkPodReport(clnt_id.PadLeft(6, '0'), station_id.PadLeft(5, '0'), start_dt, end_dt);
       
            if (bulk_lst.Count > 0)
            {
                //Filter CN NUmber for online
                var cn_list = bulk_lst.Select(x => x.cn_number).ToList();

                //Creating comma seprated string of cn numbers
                string cns = string.Join(",", cn_list.Select(s => "'" + s + "'"));

                //Get POD from online
                var online_pod = rpt.GetBulkPodOnline(cns);

                //Fill online result in Bulk POD Report
                if (online_pod.Count > 0)
                {
                    foreach (var item in online_pod)
                    {
                        bulk_lst.Where(x => x.cn_number == item.cn_number).FirstOrDefault().arvl_date = item.arvl_date;
                        bulk_lst.Where(x => x.cn_number == item.cn_number).FirstOrDefault().arvl_origin = item.arvl_origin;
                        bulk_lst.Where(x => x.cn_number == item.cn_number).FirstOrDefault().origin = item.origin;
                        bulk_lst.Where(x => x.cn_number == item.cn_number).FirstOrDefault().arvl_dest = item.arvl_dest;
                        bulk_lst.Where(x => x.cn_number == item.cn_number).FirstOrDefault().destination = item.destination;
                        bulk_lst.Where(x => x.cn_number == item.cn_number).FirstOrDefault().cour_date = item.cour_date;
                        bulk_lst.Where(x => x.cn_number == item.cn_number).FirstOrDefault().pcs = item.pcs;
                        bulk_lst.Where(x => x.cn_number == item.cn_number).FirstOrDefault().weight = item.weight;
                        bulk_lst.Where(x => x.cn_number == item.cn_number).FirstOrDefault().delivery_date = item.delivery_date;
                        bulk_lst.Where(x => x.cn_number == item.cn_number).FirstOrDefault().delivery_time = item.delivery_time;
                        bulk_lst.Where(x => x.cn_number == item.cn_number).FirstOrDefault().receiver_name = item.receiver_name;
                        bulk_lst.Where(x => x.cn_number == item.cn_number).FirstOrDefault().relation = item.relation;
                        bulk_lst.Where(x => x.cn_number == item.cn_number).FirstOrDefault().cnic_no = item.cnic_no;
                        bulk_lst.Where(x => x.cn_number == item.cn_number).FirstOrDefault().remarks = item.remarks;
                        bulk_lst.Where(x => x.cn_number == item.cn_number).FirstOrDefault().bh_remarks = item.bh_remarks;
                    }
                }


                using (ExcelPackage pck = new ExcelPackage())
                {
                    //Create the worksheet
                    ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Sheet1");
                    ws.DefaultRowHeight = 20;
                    ////Load the datatable into the sheet, starting from cell A1. Print the column names on row 1
                    //ws.Cells["A1"].LoadFromDataTable(tbl, true);

                    var bulk_pod_report = bulk_lst.Select(x => new
                    {
                        x.client_id,
                        x.cn_number,
                        x.booking_date,
                        x.customer_name,
                        x.reference_no,
                        x.product_name,
                        x.arvl_date,
                        x.cour_date,
                        x.delivery_date,
                        x.delivery_time,
                        x.status,
                        x.receiver_name,
                        x.relation,
                        x.cnic_no,
                        x.remarks,
                        //x.van,
                        //x.bag_no,
                        x.origin,
                        x.destination,
                        x.pcs,
                        x.weight,
                        x.activity_date,
                        x.bh_remarks
                    }).ToList();

                    ws.Cells.LoadFromCollection(bulk_pod_report, true);

                    ws.Row(1).Height = 20;
                    //Format the header for column 1-3
                    using (ExcelRange header = ws.Cells["A1:W1"])
                    {
                        header.Style.Font.Bold = true;
                        header.Style.Fill.PatternType = ExcelFillStyle.Solid;                      //Set Pattern for the background to Solid
                        header.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(245, 184, 74));
                        header.Style.Font.Color.SetColor(Color.Black);
                        header.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        header.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        header.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    }
                    ws.Cells.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left; // Aligmnet is left
                    ws.Cells.AutoFitColumns();

                    using (var memoryStream = new MemoryStream())
                    {
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        Response.AddHeader("content-disposition", "attachment; filename=BulkPod.xlsx");
                        pck.SaveAs(memoryStream);
                        memoryStream.WriteTo(Response.OutputStream);
                        Response.Flush();
                        Response.End();
                    }
                    return File("BulkPod.xls", "application/ms-excel");


                }
            }
            else
            {
                return Json("No Record Found.", JsonRequestBehavior.AllowGet);
            }

        }


        // GET: /BankReports/
        public ActionResult ReturnReason()
        {
            if (Session["userid"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                return View();
            }
        }

        public ActionResult ExportReturnReasonReport(string clnt_id, string cour_id, string return_dt)
        {
            CardHelper rpt = new CardHelper();

            /**** Crystal report start******/
            //string result = "";
            //var lst = (from p in rpt.ReturnReasonReport(clnt_id.PadLeft(6, '0'), cour_id.PadLeft(5, '0'), return_dt)
            //           select new
            //           {
            //               CN_Number = p.cn_number,
            //               Customer_Name = p.customer_name,
            //               Reason = p.reason,
            //               Status = p.status
            //           }).ToList();

            //ReportDocument Rd = null;
            //if (lst.Count > 0)
            //{
            //    try
            //    {
            //        Rd = new ReportDocument();
            //        Rd.Load(Path.Combine(Server.MapPath("~/Report/"), "ReturnReason.rpt"));
            //        Rd.SetDataSource(lst);
            //        Rd.ExportToHttpResponse(ExportFormatType.ExcelWorkbook, System.Web.HttpContext.Current.Response, false, "ReturnReasonReport");
            //        Rd.Close();
            //        //Stream stream = Rd.ExportToStream(ExportFormatType.PortableDocFormat);
            //        return Json(true, JsonRequestBehavior.AllowGet);
            //    }
            //    catch (Exception ex)
            //    {
            //        Rd.Close();
            //        //throw ex;
            //        return Json(ex.Message, JsonRequestBehavior.AllowGet);
            //    }
            //}
            //else
            //{
            //    return Json("No Record Found.", JsonRequestBehavior.AllowGet);
            //}
            /**** Crystal report End******/

            var lst = rpt.ReturnReasonReport(clnt_id.PadLeft(6, '0'), cour_id.PadLeft(5, '0'), return_dt);

            if (lst.Count > 0)
            {
                             
                using (ExcelPackage pck = new ExcelPackage())
                {
                    //Create the worksheet
                    ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Sheet1");
                    ws.DefaultRowHeight = 20;
                    ////Load the datatable into the sheet, starting from cell A1. Print the column names on row 1
                    //ws.Cells["A1"].LoadFromDataTable(tbl, true);

                    var bulk_reason_report = lst.Select(x => new
                    {
                        CN_Number = x.cn_number,
                        Customer_Name = x.customer_name,
                        Booking_Date = x.booking_date,
                        Return_Date = x.reasondate,
                        Reason = x.reason,
                        Status = x.status
                    }).ToList();

                    ws.Cells.LoadFromCollection(bulk_reason_report, true);

                    ws.Row(1).Height = 20;
                    //Format the header for column 1-3
                    using (ExcelRange header = ws.Cells["A1:F1"])
                    {
                        header.Style.Font.Bold = true;
                        header.Style.Fill.PatternType = ExcelFillStyle.Solid;                      //Set Pattern for the background to Solid
                        header.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(245, 184, 74));
                        header.Style.Font.Color.SetColor(Color.Black);
                        header.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        header.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        header.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    }
                    ws.Cells.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left; // Aligmnet is left
                    ws.Cells.AutoFitColumns();

                    using (var memoryStream = new MemoryStream())
                    {
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        Response.AddHeader("content-disposition", "attachment; filename=ReturnReasonReport.xlsx");
                        pck.SaveAs(memoryStream);
                        memoryStream.WriteTo(Response.OutputStream);
                        Response.Flush();
                        Response.End();
                    }
                    return File("ReturnReasonReport.xls", "application/ms-excel");
                }
            }
            else
            {
                return Json("No Record Found.", JsonRequestBehavior.AllowGet);
            }


        }


        //Booking Reports
        public ActionResult BookingPrints()
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            return View();
        }

        public ActionResult EShipBookingPrints()
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            return View();
        }

        //ESHIP Booking Slips
        public ActionResult EShipBookingSlips(string FilterBy, string BookingDate, string ClientId, string CnFrom, string CnTo)
        {
            CardHelper ch = new CardHelper();
            ReportDocument Rd = new ReportDocument();
            List<Client> lstclient;
            
            if (FilterBy == "2")
            {
                if (Session["user_clients"].ToString() != "ALL")
                {
                    lstclient = (List<Client>)Session["user_clients"];
                    lstclient = lstclient.Where(x => x.Clnt_Id == ClientId.PadLeft(6, '0')).ToList();
                    if (!lstclient.Any())
                    {
                        ViewBag.Error = "Client Not Assign";
                        return Json("Client Not Assign", JsonRequestBehavior.AllowGet);
                    }
                }
            }
            
                var result = ch.getEShipBookingByClientIdOrCNRange(FilterBy, BookingDate, ClientId, CnFrom, CnTo);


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
                        item.QrCode = byteImage;
                    }

                }
            if (Session["user_clients"].ToString() != "ALL")
            {
                lstclient = (List<Client>)Session["user_clients"];
                result = result.Where(x => lstclient.Select(c => Convert.ToInt32(c.Clnt_Id)).Contains(Convert.ToInt32(x.Client_Id))).ToList();
            }
                var lst = (from p in result
                           select new
                           {
                               Customer_Name = p.Customer_Name == "null" ? "" :p.Customer_Name,
                               Consignee_Address = p.Address == "null" ? "" : p.Address,
                               Consignee_Contact = p.Contact_No == "null" ? "" : p.Contact_No,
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
                               Br_Name = p.Br_Name,
                               Br_Code = p.Br_Code,
                               Br_Address = p.Br_Address,
                               p.QrCode,
                               sales_tax_code = p.sales_tax_code,
                               sales_tax_percentage = p.sales_tax_percentage,
                               sales_tax_reg = p.sales_tax_reg,
                               sales_tax_reg_no = p.sales_tax_reg_no,
                               booking_time = p.booking_time,
                               Insurance = p.Insurance,
                               Cour_Id = p.Cour_Id
                           }).ToList().OrderBy(x => x.CN_Number).ToList();
                try
                {
                    if (lst.Count > 0)
                    {

                        Rd.Load(Path.Combine(Server.MapPath("~/Report/"), "EShipBookingSlipCredit.rpt"));
                        Rd.SetDataSource(lst);
                        Rd.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "EShipBookingSlips");
                        Rd.Close();
                        return Json(true, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        ViewBag.Error = "No Data Found";
                        return Json("No Data Found", JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {
                    //throw ex;
                    Rd.Close();
                    ViewBag.Error = ex.Message;
                    return View();
                }
            

        }

        //Booking Slips
        public ActionResult BookingSlips(string FilterBy, string BookingDate, string ClientId, string CnFrom, string CnTo)
        {
            CardHelper ch = new CardHelper();
            ReportDocument Rd = new ReportDocument();
            var result = ch.getBookingByClientIdOrCNRange(FilterBy, BookingDate, ClientId, CnFrom, CnTo).OrderBy(z => z.Cn_Number); ;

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
                           Br_Name=p.Br_Name,
                           Br_Code=p.Br_Code,
                           Br_Address=p.Br_Address,
                           Product_Name=p.Product_Name,
                           //Barcode = "*"+p.Cn_Number+"*",
                           p.QrCode,
                           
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
                    //return Json("No data found..!", JsonRequestBehavior.AllowGet);
                    ViewBag.Error = "No data found";
                    return View();
                }
            }
            catch (Exception ex)
            {
                //throw ex;
                Rd.Close();
                ViewBag.Error = ex.Message;
                return View();
            }

        }



        //Bank Stickers
        public ActionResult BankStickers(string FilterBy, string BookingDate, string ClientId, string CnFrom, string CnTo)
        {
            CardHelper ch = new CardHelper();
            ReportDocument Rd = new ReportDocument();

            var result = ch.getBookingByClientIdOrCNRange(FilterBy, BookingDate, ClientId, CnFrom, CnTo).OrderBy(z=> z.Cn_Number);


            //var studentsInAscOrder = result.OrderBy(s => s.Cn_Number);

            //var orderByResults = from s in result
            //                     orderby s.Cn_Number, s.Short_CN
            //                    select new { s.Customer_Name,s.Cn_Number, s.Short_CN,s.Destination,s.Pcs,s.Multiple_Pcs,s.Weight,s.Br_Address,s.Br_Code,s.Br_Name };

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
                        bk2.Br_Address = item.Br_Address;
                        bk2.Br_Code = item.Br_Code;
                        bk2.Br_Name = item.Br_Name;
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
                    bk1.Br_Address = item.Br_Address;
                    bk1.Br_Code = item.Br_Code;
                    bk1.Br_Name = item.Br_Name;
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


            //var orderByDescendingResult = from s in studentList
            //       orderby s.StudentName descending
            //       select s;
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
                    ViewBag.Error = "No data found";
                    //return Json("No data found..!", JsonRequestBehavior.AllowGet);
                    return View();
                }
            }
            catch (Exception ex)
            {
                //throw ex;
                Rd.Close();
                ViewBag.Error = ex.Message;
                return View();
                //return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }

        }




        //MRM Booking Reports
        public ActionResult MRMEShipBooking()
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            return View();
        }
        public ActionResult MRMBooking()
        {
            if (Session["userId"] == null)
            {                           
                return RedirectToAction("Login", "Users");
            }
            return View();
        }




        //Pouch Report
        public ActionResult PouchReport()
        {
            if (Session["userid"] == null)
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                return View();
            }
        }




    }
}