using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class SMS
    {
        public string ConsignemtNo { get; set; }
        public string ShipperPhone { get; set; }
        public string ShipperName { get; set; }
        public string ConsigneeName { get; set; }
        public string ConsigneePhone { get; set; }
        public string error { get; set; }
        public string Station_Id { get; set; }
        public string User_Id { get; set; }
        //newly added
        //shipper_name, shipper_phone, consignee_name, consignee_phone, cn_number, is_send_book, rcdate, is_send_deliver, dvdate, activity, bkg_sms_to_consignee, dlv_sms_to_consignee, bkg_sms_to_shipper, dlv_sms_to_shipper
        public bool Bkg_sms_to_consignee { get; set; }
        public bool Bkg_sms_to_shipper { get; set; }
        public bool Dlv_sms_to_consignee { get; set; }
        public bool Dlv_sms_to_shipper { get; set; }

    }

    public class SMSClientUploaded
    {
        public string ConsignemtNo { get; set; }
        public bool SaveStatus { get; set; }
        public string ErrorMessage { get; set; }

    }
}
