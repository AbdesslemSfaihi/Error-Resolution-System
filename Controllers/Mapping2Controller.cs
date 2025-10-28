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
    public class Mapping2Controller : Controller
    {
        private Monitoring_InternshipEntities1 db = new Monitoring_InternshipEntities1();

        public ActionResult Index()
        {
            var mapping2 = db.Mapping2.ToList();
            var mapping2ViewModel = mapping2.Select(m => new Mapping2ViewModel
            {
                DevoloperID = m.DevoloperID,
                Name = m.Name
            });

            return View(mapping2ViewModel);
        }

        // GET: Mapping2/Edit/5
        public ActionResult Edit(int? DevoloperID)
        {
            if (DevoloperID == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var developer = db.Mapping2.FirstOrDefault(d => d.DevoloperID == DevoloperID);

            if (developer == null)
            {
                return HttpNotFound();
            }

            return View(developer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "DevoloperID,Name")] Mapping2ViewModel developerViewModel)
        {
            if (ModelState.IsValid)
            {
                // Retrieve the developer from the database based on the given devoloperID
                var developer = db.Mapping2.Find(developerViewModel.DevoloperID);

                if (developer == null)
                {
                    // If the developer is not found, return a not found response or redirect to an error page
                    return HttpNotFound();
                }

                // Update the developer's name
                developer.Name = developerViewModel.Name;

                // Save the changes to the database
                db.SaveChanges();

                // Redirect back to the Index view after successful edit
                return RedirectToAction("Index");
            }

            // If the model state is not valid, return the view with the updated model
            return View(developerViewModel);
        }






        // GET: Mapping2/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Mapping2 mapping2 = db.Mapping2.Find(id);
            if (mapping2 == null)
            {
                return HttpNotFound();
            }
            return View(mapping2);
        }

        // GET: Mapping2/CreateDeveloper
        public ActionResult CreateDeveloper()
        {
            var developerViewModel = new Mapping2ViewModel();
            return View("Create", developerViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Mapping2ViewModel newDeveloper)
        {
            if (ModelState.IsValid)
            {
                // Create a new Mapping2 entity and map the properties
                var developerEntity = new Mapping2
                {
                    DevoloperID = newDeveloper.DevoloperID,
                    Name = newDeveloper.Name
                };

                // Add the new developer entity to the database
                db.Mapping2.Add(developerEntity);
                db.SaveChanges();

                // Redirect to the Index action after successful addition
                return RedirectToAction("Index");
            }

            // If the model state is not valid, return the view with the updated model
            return View(newDeveloper);
        }












        // GET: Mapping2/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Mapping2 mapping2 = db.Mapping2.Find(id);
            if (mapping2 == null)
            {
                return HttpNotFound();
            }
            return View(mapping2);
        }

        // POST: Mapping2/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Mapping2 mapping2 = db.Mapping2.Find(id);
            db.Mapping2.Remove(mapping2);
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
