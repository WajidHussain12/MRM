using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class Country
    {
        public int country_id { get; set; }
        public int user_id { get; set; }
        public string Currency { get; set; }
        public string CurrencySymbol { get; set; }
        public string country_name { get; set; }

    }
}
