using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class BankTracking
    {
        public BankBooking  Booking { get; set; }
        public List<Track> Tracklist { get; set; }
    }


    public class Track
    {
        public string Cn_Number { get; set; }
        public string DateTime { get; set; }
        public string Status { get; set; }
        public string Remakrs { get; set; }
        public string VanCourier { get; set; }
        public string Bag { get; set; }
        public int Pcs { get; set; }
        public double Weight { get; set; }
        public int Sr { get; set; }

    }
}
