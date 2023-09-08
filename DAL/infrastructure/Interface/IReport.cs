using DAL.infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.infrastructure.Interface
{
    public interface IReport
    {
        Task<List<ReportDashboadModel>> GetDashboardReport(string fromDate, string ToDate, string CentralId);
        Task<List<ReportDashboadModel>> GetDashboardReportAccount(string fromDate, string ToDate, string AccountId,string CityId);
        Task<List<ReportDashboadSummaryModel>> GetDashboardReportSummary(string fromDate, string ToDate, string CentralId);

        Task<List<ReportDashboadAccountWiseSummaryModel>> ReportDashboadAccountWiseSummary(string fromDate, string ToDate, string AccountId, string CityId);

        Task<List<ReportDashboadSummaryModel>> GetDashboardAccountReportSummary(string fromDate, string ToDate, string AccountId, string CityId);

        Task<List<BookingCountModel>> GetDashboardAccountCount(string fromDate, string ToDate, string AccountId, string CityId);

        Task<List<BookingCountModel>> GetDashboardCentralCount(string fromDate, string CentralId);

        Task<List<BookingGraphModel>> BookingGraph(string fromDate, string CentralId);

        Task<List<DeliveryStatusWiseModel>> CentralWiseDeliveryStatus(string fromDate, string ToDate, string CentralId);

        Task<List<DeliveryStatusWiseModel>> AccountWiseDeliveryStatus(string fromDate, string ToDate, string AccountId, string CityId);


        Task<List<BookingGraphModel>> BookingGraphDateRange(string fromDate, string ToDate, string CentralId);

        Task<List<BookingCountModel>> GetDashboardFromDateandTodate(string fromDate, string ToDate, string CentralId);


        Task<List<BookingGraphModel>> BookingGraphAccountWise(string fromDate, string ToDate, string AccountId, string CityId);

        Task<List<ReportDashboadAccountWiseSummaryModel>> ReportDashboadMultipleAccountWiseSummary(string fromDate, string ToDate, List<string> AccountId, string CityId);

        Task<List<BookingGraphModel>> BookingGraphAccountWise(string fromDate, string toDate, List<string> accountId, string cityId);

        Task<List<ReportDashboadModel>> GetDashboardReportAccount(string fromDate, string ToDate, List<string> accountId, string CityId);

        Task<List<DeliveryStatusWiseModel>> AccountWiseDeliveryStatus(string fromDate, string toDate, List<string> accountId, string cityId);

    }
}
