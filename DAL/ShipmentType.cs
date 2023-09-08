using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ShipmentType
    {
        public int shipment_code_id { get; set; }
        public string shipment_type { get; set; }
        public string code { get; set; }
        public string geo_area_type { get; set; }
        public string units { get; set; }
        public bool additional_kg_box { get; set; }
        public bool local_rates_apply { get; set; }
        public string rate_calculation { get; set; }
        public bool min_kg { get; set; }
    }
}
