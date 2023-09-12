using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class CurrentBillingDateInforamation
    {
        public int MONTH { get; set; }
        public int YEAR { get; set; }

        public DateTime DATE { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdateDate { get; set; }

        public int statuss { get; set; }

        public string Currentyearandmonth { get; set; }


    }
}
