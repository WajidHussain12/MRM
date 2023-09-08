using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ShipperAdviseGridModel
    {
        public int SNo {get; set;}
        public string CN {get; set;}
        public int BookingId { get; set; }
        public string Mobile {get; set;}
        public string BookingDate {get; set;}
        public string Consignee { get; set;}
        public string Address {get; set;}
        public int OriginId { get; set; }
        public string Origin {get; set;}
        public int DestinationId { get; set; }
        public string Destination {get; set;}
        public string Status {get; set;}
        public string StatusDate {get; set;}
        public string Reason {get; set;}
        public int ShipmentTypeId { get; set; }
        public int IsuueTypeId { get; set; }
        public string Pcs { get; set; }
        public string Weight { get; set; }
    }
    public class ShipperAdviseUpdateModel
    {
        
        public int BookingId { get; set; }
        public string Address { get; set; }
        public string Action { get; set; }
        public int Ticket { get; set; }
    }

}
