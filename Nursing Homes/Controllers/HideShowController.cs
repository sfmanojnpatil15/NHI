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
    public class HideShowController : Controller
    {
        //
        // GET: /HideShow/

        public ActionResult pv1()
        {
            ViewBag.Message = "This is pv1 and im visible";

            return PartialView();
        }
        public ActionResult pv2()
        {
            ViewBag.Message = "This is pv2";

            return PartialView();
        }

        public ActionResult Index()
        {
            return View();
        }

        //
        // GET: /HideShow/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /HideShow/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /HideShow/Create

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
        // GET: /HideShow/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /HideShow/Edit/5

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
        // GET: /HideShow/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /HideShow/Delete/5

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
