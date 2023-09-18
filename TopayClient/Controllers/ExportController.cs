using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using DAL;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TopayClient.Controllers
{
    public class ExportController : Controller
    {
        List<string> globalParam  = null;

        public ExportController()
        {
            globalParam = new List<string>();
            
            globalParam.Add("filter");
            globalParam.Add("filter_by");
            globalParam.Add("search");
            globalParam.Add("date_from");
            globalParam.Add("date_to");
        }


        string filter = ""; 
        string filter_by = ""; 
        string search = "";
        string date_from = "";
        string date_to = "";

        /*** Export topay request ***/
        public ActionResult TopayRequest(string filter, string filter_by, string search, string date_from, string date_to)
        {
            var roleid = Session["roleid"].ToString();
            var cityid = Session["ctid"].ToString();

            TopayHelper t = new TopayHelper();

            var lst = t.getAllTopayRequests(filter, filter_by, search, date_from, date_to).ToList();

            List<int> ct_ids = (List<int>)Session["cityId"];

            lst = lst.Where(x => ct_ids.Contains(Convert.ToInt32(x.Req_FromCity)) || ct_ids.Contains(Convert.ToInt32(x.Req_ToCity))).ToList();

            //if (roleid != "9")
            //{
            //    //user city only
            //    lst = lst.Where(x => x.From_Cityid == cityid || x.To_Cityid == cityid).ToList();
            //}

            if (lst.Count == 0)
            {
                ////TempData["Msg"] = "No data found...!";
                return Json("NoData",JsonRequestBehavior.AllowGet);
            }
            else
            {
                var excelresult = lst.Select(x => new
                {
                    Request_Id = x.Req_Id,
                    From_City = x.From_City,                  
                    To_City = x.To_City,
                    Client_Name = x.Client_Name,
                    Pickup_Address = x.PickUp_Address,
                    Delivery_Address = x.Delivery_Address,
                    Shipment = x.Shipment_Type,
                    Remarks = x.Remarks,
                    Reason = x.Reason,
                    Status = x.Status,
                    Activity_Date = x.Activity_Date,
                    Activity_Time = x.Activity_Time,                    
                }).ToList();

                GridView gv = new GridView();

                Response.ClearContent();
                gv.DataSource = excelresult;
                gv.DataBind();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", "attachment; filename=TopayRequests.xls");
                Response.ContentType = "application/ms-excel";
                Response.Charset = "";
                StringWriter sw = new StringWriter();
                HtmlTextWriter htw = new HtmlTextWriter(sw);
                gv.HeaderRow.Style.Add("background-color", "#ffd11a"); //header color
                gv.HeaderRow.Style.Add("height", "50px"); //header color
                gv.RowStyle.HorizontalAlign = HorizontalAlign.Center;
                //gv.AlternatingRowStyle.BackColor = System.Drawing.Color.LightGray;
                gv.RenderControl(htw);
                Response.Output.Write(sw.ToString());
                Response.Flush();
                Response.End();

                //// using EPPlus library 
                //using (ExcelPackage pck = new ExcelPackage())
                //{
                //    //Create the worksheet
                //    ExcelWorksheet ws = pck.Workbook.Worksheets.Add("TopayRequestDetail");
                //    ws.DefaultRowHeight = 20;

                //    ////Load the datatable into the sheet, starting from cell A1. Print the column names on row 1
                //    //ws.Cells["A1"].LoadFromDataTable(tbl, true);
                //    ws.Cells.LoadFromCollection(excelresult, true);

                //    ws.Row(1).Height = 30;
                //    //Format the header for column 1-3
                //    using (ExcelRange header = ws.Cells["A1:J1"])
                //    {
                //        header.Style.Font.Bold = true;
                //        header.Style.Fill.PatternType = ExcelFillStyle.Solid;                      //Set Pattern for the background to Solid
                //        header.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(245, 184, 74));
                //        header.Style.Font.Color.SetColor(Color.Black);
                //        header.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                //        header.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                //        header.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                //    }
                //    ws.Cells.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left; // Aligmnet is left
                //    ws.Cells.AutoFitColumns();
          
                //    using (var memoryStream = new MemoryStream())
                //    {
                //        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                //        Response.AddHeader("content-disposition", "attachment; filename=TopayRequestDetail.xlsx");
                //        pck.SaveAs(memoryStream);
                //        memoryStream.WriteTo(Response.OutputStream);
                //        Response.Flush();
                //        Response.End();                        
                //    }

                    
                //}

                return File("TopayRequests.xls", "application/ms-excel");
            }
            

        }


        public ActionResult ExportParam(string filter, string filter_by, string search, string date_from, string date_to)
        {
            filter = filter;
            filter_by = filter_by;
            search = search;
            date_from = date_from;
            date_to = date_to;
            return Json("", JsonRequestBehavior.AllowGet);
        }


        /*** Export topay billing ***/
        public ActionResult TopayBilling(string filter, string filter_by, string search, string date_from, string date_to, string type)
        {
            var roleid = Session["roleid"].ToString();
            var cityid = Session["ctid"].ToString();

            TopayHelper t = new TopayHelper();

            List<ToPay> toPay = new List<ToPay>();

            var lst = toPay;
            if (type=="2")
            {
                lst = t.getTopayBillingList(filter, filter_by, search, date_from, date_to).ToList();
            }

            if (type=="4")
            {
                lst = t.getTopayBillingListCnNumberWise(filter_by, search).ToList();
                
            }
            List<int> ct_ids = (List<int>)Session["cityId"];
            lst = lst.Where(x => ct_ids.Contains(Convert.ToInt32(x.Pickup_Cityid))).ToList();

            //if (roleid != "9")
            //{
            //    //user city only
            //    lst = lst.Where(x => x.From_Cityid == cityid || x.To_Cityid == cityid).ToList();
            //}

            if (lst.Count == 0)
            {
                ////TempData["Msg"] = "No data found...!";
                return Json("NoData", JsonRequestBehavior.AllowGet);
            }
            else
            {
                var excelresult = lst.Select(x => new
                {
                    CN_Number = x.CN_Number,
                    From_City = x.From_City,
                    Pickup_City = x.Station,
                    To_City = x.Destination,
                    Client_Name = x.Client_Name,
                    //Pickup_Address = x.PickUp_Address,
                    //Delivery_Address = x.Delivery_Address,
                    Pieces = x.No_Of_Pieces,
                    Weight = x.Weight,
                    Billing_Date = x.Billing_Date,
                    Billing_Time = x.Billing_Time,
                    Shipment = x.Shipment_Type,
                    //Remarks = x.Remarks,
                    //Reason = x.Reason,
                    //Status = x.Status,
                    //Activity_Date = x.Activity_Date,
                    //Activity_Time = x.Activity_Time,
                    Pickup_Address = x.PickUp_Address,
                    Delivery_Address = x.Delivery_Address
                }).ToList();

                GridView gv = new GridView();

                Response.ClearContent();
                gv.DataSource = excelresult;
                gv.DataBind();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", "attachment; filename=TopayRequests.xls");
                Response.ContentType = "application/ms-excel";
                Response.Charset = "";
                StringWriter sw = new StringWriter();
                HtmlTextWriter htw = new HtmlTextWriter(sw);
                gv.HeaderRow.Style.Add("background-color", "#ffd11a"); //header color
                gv.HeaderRow.Style.Add("height", "50px"); //header color
                gv.RowStyle.HorizontalAlign = HorizontalAlign.Center;
                //gv.AlternatingRowStyle.BackColor = System.Drawing.Color.LightGray;
                gv.RenderControl(htw);
                Response.Output.Write(sw.ToString());
                Response.Flush();
                Response.End();

                return File("TopayRequests.xls", "application/ms-excel");
            }


        }



        /*** Export Pending topay request ***/
        public ActionResult PendingTopayRequest(string filter, string filter_by, string search, string date_from, string date_to)
        {
            var roleid = Session["roleid"].ToString();
            var cityid = Session["ctid"].ToString();

            TopayHelper t = new TopayHelper();
           
            var lst = t.getPendingTopayList(filter, filter_by, search).ToList();
            List<int> ct_ids = (List<int>)Session["cityId"];
            lst = lst.Where(x => ct_ids.Contains(Convert.ToInt32(x.Req_FromCity)) || ct_ids.Contains(Convert.ToInt32(x.Req_ToCity))).ToList();

            if (lst.Count == 0)
            {
                ////TempData["Msg"] = "No data found...!";
                return Json("NoData", JsonRequestBehavior.AllowGet);
            }
            else
            {
                var excelresult = lst.Select(x => new
                {
                    From_City = x.From_City,
                    To_City = x.To_City,
                    Modify_Date = x.Modify_Date,
                    Pending_Reason = x.Reason,
                    Create_Date = x.Create_Date +" "+x.Create_Time
                }).ToList();

                GridView gv = new GridView();

                Response.ClearContent();
                gv.DataSource = excelresult;
                gv.DataBind();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", "attachment; filename=PendingRequests.xls");
                Response.ContentType = "application/ms-excel";
                Response.Charset = "";
                StringWriter sw = new StringWriter();
                HtmlTextWriter htw = new HtmlTextWriter(sw);
                gv.HeaderRow.Style.Add("background-color", "#ffd11a"); //header color
                gv.HeaderRow.Style.Add("height", "50px"); //header color
                gv.RowStyle.HorizontalAlign = HorizontalAlign.Center;
                //gv.AlternatingRowStyle.BackColor = System.Drawing.Color.LightGray;
                gv.RenderControl(htw);
                Response.Output.Write(sw.ToString());
                Response.Flush();
                Response.End();
                return File("PendingRequests.xls", "application/ms-excel");
            }


        }



        /*** Export cod status ***/
        public ActionResult CodStatus(string filter, string filterby, string search, string date_from, string date_to)
        {
            var roleid = Session["roleid"].ToString();
            var cityid = Session["ctid"].ToString();

            CODHelper c = new CODHelper();

            var lst = c.exportCod(filter, filterby, search, date_from, date_to);

            //if (roleid != "9")
            //{
            //    //logged user list only
            //    lst = lst.Where(x => x.From_Cityid == cityid).ToList();
            //}

            if (lst.Count == 0)
            {
                //TempData["Msg"] = "No data found...!";
                return Json("NoData", JsonRequestBehavior.AllowGet);
            }
            else
            {
                var excelresult = lst.Select(x => new
                {
                    x.CN_NUMBER,
                    x.deliver_date,
                    x.deliver_time,
                    x.status,
                    x.receiver_name,
                    x.relation,
                    x.cod_amount_recv,
                    x.deposit_slip_no,
                    x.cod_receive_date,
                    x.cod_receive_time,
                    //x.DestinationCity,               
                    x.user,
                    x.user_city,
                    x.activity,
                }).ToList();

                GridView gv = new GridView();

                Response.ClearContent();
                gv.DataSource = excelresult;
                gv.DataBind();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", "attachment; filename=CodDetail.xls");
                Response.ContentType = "application/ms-excel";
                Response.Charset = "";
                StringWriter sw = new StringWriter();
                HtmlTextWriter htw = new HtmlTextWriter(sw);
                gv.HeaderRow.Style.Add("background-color", "#ffd11a"); //header color
                gv.HeaderRow.Style.Add("height", "50px"); //header color
                gv.RowStyle.HorizontalAlign = HorizontalAlign.Center;
                //gv.AlternatingRowStyle.BackColor = System.Drawing.Color.LightGray;
                gv.RenderControl(htw);
                Response.Output.Write(sw.ToString());
                Response.Flush();
                Response.End();

            }

            return File("CodDetail.xls", "application/ms-excel");
        }





        //private void DumpExcel(string headerRows, string fileName,string )
        //{
        //    using (ExcelPackage pck = new ExcelPackage())
        //    {
        //        //Create the worksheet
        //        ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Demo");

        //        ////Load the datatable into the sheet, starting from cell A1. Print the column names on row 1
        //        //ws.Cells["A1"].LoadFromDataTable(tbl, true);
        //        ws.Cells.LoadFromCollection(tbl, true);

        //        ////Format the header for column 1-3
        //        //using (ExcelRange rng = ws.Cells["A1:C1"])
        //        //{
        //        //    rng.Style.Font.Bold = true;
        //        //    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;                      //Set Pattern for the background to Solid
        //        //    rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(79, 129, 189));  //Set color to dark blue
        //        //    rng.Style.Font.Color.SetColor(Color.White);
        //        //}

        //        ////Example how to Format Column 1 as numeric 
        //        //using (ExcelRange col = ws.Cells[2, 1, 2 + tbl.Rows.Count, 1])
        //        //{
        //        //    col.Style.Numberformat.Format = "#,##0.00";
        //        //    col.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
        //        //}

        //        //Write it back to the client
        //        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        //        Response.AddHeader("content-disposition", "attachment;  filename=ExcelDemo.xlsx");
        //        Response.BinaryWrite(pck.GetAsByteArray());
        //    }
        //}


    }
}