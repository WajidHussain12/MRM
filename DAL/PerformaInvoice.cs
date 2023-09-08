using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class PerformaInvoice
    {
        public string hawbno { get; set; }
        public string cn_number { get; set; }
        public int pieces { get; set; }
        public double chargeweight { get; set; }
        public double shipment_value { get; set; }
        public string departuredate { get; set; }
        public string ShipperName { get; set; }
        public string OriginCountry { get; set; }
        public string ShipperAddress { get; set; }
        public string ShipperCityTown { get; set; }
        public string ShipperPhone { get; set; }
        public string ConsigneeName { get; set; }
        public string ConsigneeAddress { get; set; }
        public string ConsigneePhone1 { get; set; }
        public string ConsigneePhone2 { get; set; }
        public string destinationCountry { get; set; }
        public string product { get; set; }
        public string DestinationCity { get; set; }
        public string CNICNO { get; set; }
        public double custom_value { get; set; }
    }
    public class PerformaInvoiceDetails
    {
        public string CN { get; set; }
        public string item { get; set; }
        public int qty { get; set; }
        public double unitvalue { get; set; }
        public double subtoalvalue { get; set; }
        public string manufacturecountry { get; set; }
    }
    public class ItemsListDetails
    {
        public int SNO { get; set; }
        public string Description { get; set; }
        public double Weight { get; set; }
        public int Quantity { get; set; }
        public int BoxNo { get; set; }
    }
}
