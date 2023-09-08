using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class Role
    {
        public string User_Name { get; set; }
        public string City_Name { get; set; }
        public string Role_Id { get; set; }
        public string Role_Desc { get; set; }
        public string Group_By { get; set; }
        public string Permission_Id { get; set; }
        public string App_Id { get; set; }
        public string App_Name { get; set; }
        public string User_Id { get; set; }
        public string City_Id { get; set; }
        public string MainMenu { get; set; }
        public string Url { get; set; }
        public List<Urls> MenuUrls { get; set; }
        public List<SubMenus> SubMenusOne { get; set; }
    }

    public class Urls
    {
        public string Url { get; set; }
    }

    public class SubMenus
    {
        public string SubMenu { get; set; }
    }
}
