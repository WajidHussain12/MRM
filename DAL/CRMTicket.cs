using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace DAL
{
    public class CRMTicket
    {
        public string CN { get; set; }
        public int LastStatus { get; set; }
        public DateTime LastUpdatedOn { get; set; }
        public int LastUpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public string AssignedUser { get; set; }
        public string LastRemarks { get; set; }
        public int? IssueType { get; set; }
        public string IssueTypeName { get; set; }
        public bool IsActive { get; set; }
        public bool IsClosed { get; set; }
        public string ServiceType { get; set; }
        public int TicketId { get; set; }
        public int cityid { get; set; }
        public string TicketCode { get; set; }
        public int CurrentStatus { get; set; }
        public string CurrentStatusName { get; set; }
        public string CurrentRemarks { get; set; }
        public string DocPath { get; set; }
        public HttpPostedFileBase DocFile { get; set; }
        public List<string> DocType { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string BookingDate { get; set; }
        public string Weight { get; set; }
        public string Pieces { get; set; }
        public string Shipper { get; set; }
        public string ShipperContact { get; set; }
        public string ShipperAddress { get; set; }
        public string Consignee { get; set; }
        public string ConsigneeContact { get; set; }
        public string ConsigneeAddress { get; set; }
        public string Content { get; set; }
        public int Priority { get; set; }
        public string ComplaintName { get; set; }
        public string ComplaintContact { get; set; }
        public int ProductType { get; set; }
        public int Service { get; set; }
        public int Nature { get; set; }
        public int? ClaimType { get; set; }
        public int? InformationType { get; set; }
        public int? RequestType { get; set; }
        public string Comments { get; set; }
        public bool IsSendSMS { get; set; }
        public bool IsInvalidTicket { get; set; }
        public int AssignedToId { get; set; }
        public bool IsCreditCN { get; set; }
        public bool IsValid { get; set; }
        public int BackOffBy { get; set; }
        public string Color { get; set; }
        public string FColor { get; set; }
        public DateTime? ClosingDate { get; set; }
        public List<string> Base64Attachment { get; set; }
        public bool IsApi { get; set; }
        public bool IsNotifyToCustomer { get; set; }
        public int PickupReasonId { get; set; }
        public int Via { get; set; } = 1;

        // - new added
        public string originId { get; set; }
        public string destinationId { get; set; }
        public string CODAmount { get; set; }
        public bool IsVisible { get; set; }
        public string AccountCity { get; set; }
        public string AccountCityID { get; set; }
        public string AccountCode { get; set; }
        public string AccountName { get; set; }
    }
}
