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
    public class MyQueriesController : Controller
    {
        //
        // GET: /MyQueries/

        public ActionResult Index()
        {
            return View();
        }

        //
        // GET: /MyQueries/Details/5

        public ActionResult Details(int companyid)
        {
            return View();
        }

        //
        // GET: /MyQueries/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /MyQueries/Create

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
        // GET: /MyQueries/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /MyQueries/Edit/5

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
        // GET: /MyQueries/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /MyQueries/Delete/5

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
