using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class PbagModels
    {
        public string CN { get; set; }
        public string StationId { get; set; }
        public string Origin { get; set; }
        public string DestinationId { get; set; }
        public string Destination { get; set; }
        public string Weight { get; set; }
        public string Pieces { get; set; }
        public DateTime BookingDate { get; set; }
        public DateTime ActivityDate { get; set; }
        public string Pbag { get; set; }



    }
}
