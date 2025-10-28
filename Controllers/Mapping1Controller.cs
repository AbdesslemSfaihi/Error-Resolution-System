using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using InternshipMonitoringProject.Models;

namespace InternshipMonitoringProject.Controllers
{
    public class Mapping1Controller : Controller
    {
        private Monitoring_InternshipEntities1 db = new Monitoring_InternshipEntities1();

        // GET: Mapping1
        public ActionResult Index()
        {
            var mapping1 = db.Mapping1.ToList();
            var mapping1ViewModel = mapping1.Select(m => new Mapping1ViewModel
            {
                PriorityID = m.PriorityID,
                PriorityName = m.PriorityName,
                Priority = m.Priority
            });

            return View(mapping1ViewModel);
        }

        // GET: Mapping1/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Mapping1 mapping1 = db.Mapping1.Find(id);
            if (mapping1 == null)
            {
                return HttpNotFound();
            }
            return View(mapping1);
        }

        // GET: Mapping1/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Mapping1/Create
        // Pour vous protéger des attaques par survalidation, activez les propriétés spécifiques auxquelles vous souhaitez vous lier. Pour 
        // plus de détails, consultez https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "PriorityID,PriorityName,Priority")] Mapping1 mapping1)
        {
            if (ModelState.IsValid)
            {
                db.Mapping1.Add(mapping1);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(mapping1);
        }

        // GET: Mapping1/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Mapping1 mapping1 = db.Mapping1.Find(id);
            if (mapping1 == null)
            {
                return HttpNotFound();
            }
            return View(mapping1);
        }

        // POST: Mapping1/Edit/5
        // Pour vous protéger des attaques par survalidation, activez les propriétés spécifiques auxquelles vous souhaitez vous lier. Pour 
        // plus de détails, consultez https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "PriorityID,PriorityName,Priority")] Mapping1 mapping1)
        {
            if (ModelState.IsValid)
            {
                db.Entry(mapping1).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(mapping1);
        }

        // GET: Mapping1/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Mapping1 mapping1 = db.Mapping1.Find(id);
            if (mapping1 == null)
            {
                return HttpNotFound();
            }
            return View(mapping1);
        }

        // POST: Mapping1/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            Mapping1 mapping1 = db.Mapping1.Find(id);
            db.Mapping1.Remove(mapping1);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
