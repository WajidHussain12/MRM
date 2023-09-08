using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class NatureType
    {
        public int Value { get; set; }
        public string Text { get; set; }
    }
    public class GetStatus
    {
        public int Value { get; set; }
        public string Text { get; set; }
    }
    public class CMSIssueTypes
    {
        public int Value { get; set; }
        public string Text { get; set; }
        public string Remarks { get; set; }

    }
    public class IssueType
    {
        public string IssueName { get; set; }
        public string CityType { get; set; }
        public string Assignation { get; set; }
        public int UserID { get; set; }
    }

    public class NatureIssueTypes
    {
        public int NatureType { get; set; }
        public List<CMSIssueTypes> CMSIssueTypes { get; set; }
    }
    public class RequiredCity
    {
        public string CN { get; set; }
        public string Origin { get; set; }
        public int? OriginID { get; set; }
        public int? DestinationID { get; set; }
        public string Destination { get; set; }
        public DateTime? BookingDate { get; set; }
        public DateTime? LastActivityDate { get; set; }
        public string CurrentCity { get; set; }
        public int? CurrentCityID { get; set; }
        public string CurrentStatus { get; set; }
    }


    public class Datum
    {
        public string message { get; set; }
        public string cnNumber { get; set; }
        public string ticketID { get; set; }
    }

    public class Root
    {
        public string status { get; set; }
        public string error { get; set; }
        public List<Datum> data { get; set; }
    }

}
