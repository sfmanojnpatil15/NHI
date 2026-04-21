using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nursing_Homes.Controllers
{
    public class AccessRightsController : Controller
    {
        //
        // GET: /AccessRights/

        public ActionResult Index()
        {
            return View();
        }

        //
        // GET: /AccessRights/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /AccessRights/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /AccessRights/Create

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
        // GET: /AccessRights/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /AccessRights/Edit/5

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
        // GET: /AccessRights/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /AccessRights/Delete/5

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
