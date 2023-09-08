using DAL;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace TopayClient.Controllers
{
    public class ReportsController : Controller
    {
        // GET: /Report/
        public ActionResult Topay()
        {
            return View();
        }

        public ActionResult SMSLog()
        {
            return View();
        }
        
        public ActionResult getSMSLogReport(string date_from, string date_to, string type)
        {
            try
            {
                ReportHelper report = new ReportHelper();
                var response = report.getSMSLogReport(date_from, date_to, type);
                //string cns = "";
                if(response.Count != 0)
                {
                    //foreach (var cn in response)
                    //{
                    //    cns += "'"+cn.cn_number + "',";
                    //}
                    //cns = cns.Remove(cns.Length - 1, 1);
                    //var bookinginfo = report.getCNBookinginfo(cns);
                    //var data = from a in bookinginfo
                    //           join b in response
                    //           on a.Cn_Number equals b.cn_number
                    //           into groups from dataALL in groups.DefaultIfEmpty()
                    //           select (new { a.Booking_Date, dataALL.CLIENT,dataALL.cn_number,dataALL.DispatchDate,dataALL.DispatchTime,dataALL.FIleUploadDateTime,dataALL.MessageStatus,dataALL.MessageDateTime,dataALL.MobileNumber,dataALL.ReferenceNumber,dataALL.SMS_Type });
                    //var data = from a in response
                    //           join b in bookinginfo
                    //           on a.cn_number equals b.Cn_Number
                    //           into groups
                    //           from allData in groups.DefaultIfEmpty()
                    //           select (new { a.CLIENT, a.cn_number, a.ReferenceNumber, a.DispatchDate, a.DispatchTime, a.FIleUploadDateTime, a.MessageDateTime, a.MessageStatus, a.MobileNumber, a.SMS_Type, allData.Booking_Date });
                    var rptnamebooking = "SMSLogReport.xlsx";
                    ExcelPackage excel = new ExcelPackage();
                    var workSheet = excel.Workbook.Worksheets.Add("Sheet1");
                    var memoryStream = new MemoryStream();
                    var range = workSheet.Cells[1, 1].LoadFromCollection(response, true);
                    excel.SaveAs(memoryStream);
                    excel.Dispose();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;  filename=" + rptnamebooking);
                    memoryStream.WriteTo(Response.OutputStream);
                    memoryStream.Dispose();
                    Response.Flush();
                    Response.End();
                    return File("SMSLogReport.xls", "application/ms-excel");
                }
                else
                {
                    return Content("No Data Found");
                }
                
            }
            catch(Exception ex)
            {
                return null;
            }
            
        }

    }
}