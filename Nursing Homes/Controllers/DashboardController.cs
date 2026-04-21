using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using Nursing_Homes.Repository;

namespace Nursing_Homes.Controllers
{
    [SessionExpireFilter]
    public class DashboardController : Controller
    {
        //
        // GET: /Dashboard/

        public DashboardController()
        {
            CommomController objCommom = new CommomController();
            objCommom.CheckWebServiceSession();
        }

        public ActionResult Index()
        {

            return View();
        }

        public ActionResult Dashboard(int companyid)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            try
            {
                #region Payment Status.
                //MvcApplication.LogonWebService();

                //DataSet ds = DataAccess.getDataWithFieldList("Company", " comp_companyid = '" + companyid + "'", "comp_companyid,comp_allowPayment,comp_InvoiceByGroup", "");
                DataTable dtcompany = new DataTable();

                string _Query = " Select comp_allowPayment,ISNULL(comp_InvoiceByGroup,'N')comp_InvoiceByGroup,ISNULL(comp_isgroupcompany,'N')comp_isgroupcompany From Company(Nolock) Where comp_companyid = " + companyid;
                //todo
                //string _Query = "Select isnull(comp_groupcompany,0)comp_groupcompany,comp_name,comp_membershipstatus,comp_stage,ISNULL(comp_isgroupcompany,'N')comp_isgroupcompany,comp_companyid,comp_InvoiceByGroup,comp_nursinghomename";
                //_Query += " From Company(Nolock) Where comp_companyid=" + companyid;
                dtcompany = MvcApplication.GetDataTable(_Query);
                //DataSet ds = DataAccess.getDataWithFieldList("Company", " comp_companyid = '" + companyid + "'", "comp_companyid,comp_allowPayment,comp_InvoiceByGroup", "");

                if (dtcompany.Rows.Count > 0)
                {
                    #region Loop
                    foreach (DataRow RowData in dtcompany.Rows)
                    {
                        if (dtcompany.Rows[0]["comp_allowPayment"].ToString().ToLower() == "y")
                        {
                            ViewBag.AllowPayments = "y";
                            Session["AllowPayments"] = "y";
                        }
                        else if (dtcompany.Rows[0]["comp_allowPayment"].ToString().ToLower() == "n")
                        {
                            ViewBag.AllowPayments = "n";
                            Session["AllowPayments"] = "n";
                        }
                        else
                        {
                            ViewBag.AllowPayments = "y";
                            Session["AllowPayments"] = "y";
                        }
                    }
                    #endregion

                    //RK:05M2018:Display Membership Amount.
                    #region Display Membership Amount. 
                    
                    if (Convert.ToString(dtcompany.Rows[0]["comp_InvoiceByGroup"]) == "Y")
                    {
                        double dblMembershipAmt = 0;
                        HomeController objHome = new HomeController();
                        dblMembershipAmt = objHome._DisplayMembershipAmount(companyid);
                        if (dblMembershipAmt > 0)
                            Session["Status"] = "Payment is Pending - Membership Fee = € " + " " + dblMembershipAmt + " Click here to Make Payment ";
                    }
                    #endregion
                }
                else
                {
                    ViewBag.AllowPayments = "y";
                    Session["AllowPayments"] = "y";
                }
                //foreach (DataRow RowData in ds.Tables[0].Rows)
                //{
                //    if (!String.IsNullOrEmpty(ds.Tables[0].Rows[0]["InvoiceByGroup"].ToString()))
                //    {
                //        if (ds.Tables[0].Rows[0]["InvoiceByGroup"].ToString().ToLower() == "group")
                //        {
                //            ViewBag.AllowPayments = "y";
                //            Session["AllowPayments"] = "y";
                //        }
                //        else if (ds.Tables[0].Rows[0]["InvoiceByGroup"].ToString().ToLower() == "nursing home")
                //        {
                //            ViewBag.AllowPayments = "n";
                //            Session["AllowPayments"] = "n";
                //        }
                //        else
                //        {
                //            ViewBag.AllowPayments = "y";
                //            Session["AllowPayments"] = "y";
                //        }
                //    }
                //    else
                //    {
                //        ViewBag.AllowPayments = "y";
                //        Session["AllowPayments"] = "y";
                //    }
                //}

                dtcompany.Clear();
                #endregion
            }
            catch (Exception ex)
            {

            }

            return View();
        }

    }
}
