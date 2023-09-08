using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.infrastructure.Models
{
    public class BookingCountModel
    {
        public DateTime BookingDate { get; set; }
        public string ClientId { get; set; }
        public string StationId { get; set; }
        public int BookingCount { get; set; }
    }
}
