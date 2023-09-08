using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class COD
    {
        public string srno { get; set; }
        public DateTime dlvry_dateTime { get; set; }
        public string deliver_date { get; set; }
        public string deliver_time { get; set; }
        public string cod_deliver_datetime { get; set; }
        public string CN_NUMBER { get; set; }
        public string status { get; set; }
        public string receiver_name { get; set; }
        public string id { get; set; }
        public string rel { get; set; }
        public string relation { get; set; }
        public string R_Code { get; set; }
        public string reason { get; set; }
        public string receiver_relation { get; set; }
        public int cod_amount_recv { get; set; }
        public DateTime? cod_dateTime { get; set; }
        public string cod_receive_date { get; set; }
        public string cod_receive_time { get; set; }
        public string cod_recv_datetime { get; set; }
        public string deposit_slip_no { get; set; }
        public string user { get; set; }
        public string user_id { get; set; }
        public string user_city { get; set; }
        public string activity { get; set; }
    }

    public class CodStatus 
    {
        public string deliver_date { get; set; }
        public string deliver_time { get; set; }
        public string status { get; set; }
        public string CN_NUMBER { get; set; }
        public string receiver_name { get; set; }
        public string receiver_relation { get; set; }
        public string cod_amount_recv { get; set; }
        public string deposit_slip_no { get; set; }
        public string user_id { get; set; }
        public string user { get; set; }
        public string user_city { get; set; }
        public string cod_receive_date { get; set; }
        public string cod_receive_time { get; set; }
        public List<string> CNs { get; set; }
    }




}
