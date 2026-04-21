using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nursing_Homes.Controllers
{
    public class MyEventsController : Controller
    {
        //
        // GET: /MyEvents/

        public ActionResult Index()
        {
            return View();
        }

        //
        // GET: /MyEvents/Details/5

        public ActionResult Details(int companyid)
        {
            return View();
        }

        //
        // GET: /MyEvents/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /MyEvents/Create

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
        // GET: /MyEvents/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /MyEvents/Edit/5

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
        // GET: /MyEvents/Delete/5

        public ActionResult Delete(int companyid)
        {
            return View();
        }

        //
        // POST: /MyEvents/Delete/5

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
