using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class CNTrackingModel
    {
        public string CN_NUMBER { get; set; }
        public string ORDER_DATE { get; set; }
        public string ORDER_TIME { get; set; }
        public string ARVL_DATE { get; set; }
        public string ARVL_TIME { get; set; }
        public string STATUS { get; set; }
        public string COUR_ID { get; set; }
        public string cour_name { get; set; }
        public string RECEIVER_NAME { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string CurrentDestination { get; set; }
        public int pcs { get; set; }
        public int weight { get; set; }
        public string lcsstatus { get; set; }
    }
}
