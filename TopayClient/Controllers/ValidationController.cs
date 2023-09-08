using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace TopayClient.Controllers
{
    public class ValidationController : Controller
    {

        public ActionResult isUserAvailable(string user)
        {
            UsersHelper u = new UsersHelper();
            var userlst = u.getListUsers().ToList();
            var result = userlst.Where(x => x.Username.ToLower() == user.ToLower()).FirstOrDefault();
            //var usr = !userlst.Any(x => x.Username.ToLower() == reg_user.ToLower());
            bool usr;
            if (result != null)
            {
                usr = false;
            }
            else
            {
                usr = true;
            }
            return Json(usr, JsonRequestBehavior.AllowGet);
        }


        public ActionResult isEmailAvailable(string email)
        {
            UsersHelper u = new UsersHelper();
            var userlst = u.getListUsers().ToList();

            var e = !userlst.Any(x => x.Email == email);
            return Json(e, JsonRequestBehavior.AllowGet);
        }

        public ActionResult isEmpNumAvailable(string empNum)
        {
            UsersHelper u = new UsersHelper();
            var userlst = u.getListUsers().ToList();

            var emp = !userlst.Any(x => x.User_Emp_num == Convert.ToInt32(empNum));
            return Json(emp, JsonRequestBehavior.AllowGet);
        }

        public ActionResult isCNValid(string cn)
        {
            //TopayHelper t = new TopayHelper();
            //var cn_num = t.isCNAvailable(cn).ToList();
            //var cnum = !cn_num.Any(x => x.CN_Number == cn);
            if (cn.Length > 11 || cn.Length < 11)
            {
                return Json("CN is not correct", JsonRequestBehavior.AllowGet);
            }
            if (!Regex.IsMatch(cn.ToString(), "^[A-Za-z]{2}[0-9]{9}$"))
            {
                return Json("CN is not in proper format", JsonRequestBehavior.AllowGet);
            }
            
            return Json(true, JsonRequestBehavior.AllowGet);  //returns bool result
            
        }

	}
}