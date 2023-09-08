using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    //public class BankFileUpload
    //{
    //   // CUSTOMER NAME	REFERENCE NO.	ADDRESS	CONTACT #	PRODUCT NAME
    //    public string  Customer_Name { get; set; }
    //    public string Reference_No { get; set; }
    //    public string Address { get; set; }
    //    public string Contact_No { get; set; }
    //    public string Product_Name { get; set; }
    //    public string Station_Id { get; set; }
    //    public long  FileId { get; set; }
    //    public bool IsUsed { get; set; }
    //    public string error { get; set; }

    //}
    public class BankFileInfo
    {
        public int FileId { get; set; }
        public string File_Name { get; set; }
        public string Station_Id { get; set; }
        public long  FileLength { get; set; }

    }
   
}
