using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nursing_Homes.Models;
using Nursing_Homes.CRMWebService;
using System.Data;
using Nursing_Homes.Repository;

namespace Nursing_Homes.Controllers
{
   [SessionExpireFilter]
    public class MyRecruitmentController : Controller
    {
        //
        // GET: /MyRecruitment/

        public ActionResult Index()
        {
            return View();
        }

        //
        // GET: /MyRecruitment/Details/5

        public ActionResult Details(int companyid)
        {
            return View();
        }

        //
        // GET: /MyRecruitment/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /MyRecruitment/Create

        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /MyRecruitment/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /MyRecruitment/Edit/5

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /MyRecruitment/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /MyRecruitment/Delete/5

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
