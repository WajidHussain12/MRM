using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class BankBranch
    {

        public string  Branch_Code { get; set; }
        public string Branch_Name { get; set; }
        public string City_Id { get; set; }
        public string Branch_Address { get; set; }
        public string Contact { get; set; }

    }


    public class BankReasons
    {

        public int Id { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        
    }
}
