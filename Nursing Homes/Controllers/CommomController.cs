using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nursing_Homes.Repository;
using System.Data;

namespace Nursing_Homes.Controllers
{
    [SessionExpireFilter]
    public class CommomController : Controller
    {
        //
        // GET: /Commom/

        public void CheckWebServiceSession()
        {
            
            
        }

        public ActionResult CheckWebServiceSession(string sSessionID)
        {
            //bool IsValid = false;

            //DataSet ds = DataAccess.Search("company", "comp_companyid in (select top 1 comp_companyid from company)");

            //if (ds.Tables.Count > 0)
            //{
            //    IsValid = true;
            //    return Redirect(Request.UrlReferrer.ToString());
            //}
            //else
            //{
            //    IsValid = false;
            //    MvcApplication.LogOffWebService();

            //    return RedirectToAction("Login", "Home");
            //}

            return View();
        }

        public ActionResult Index()
        {
            return View();
        }
    }
}
