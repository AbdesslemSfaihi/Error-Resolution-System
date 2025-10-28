using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using InternshipMonitoringProject.Models;
using Newtonsoft.Json;
using OpenAI_API;
using OpenAI_API.Completions;
using Telerik.SvgIcons;

namespace InternshipMonitoringProject.Controllers
{
    public class ErrorsController : Controller
    {
        private Monitoring_InternshipEntities1 db = new Monitoring_InternshipEntities1();


        private const string GptApiUrl = "https://api.openai.com/v1/completions";
        private static readonly string GptApiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");


        [HttpPost]
        public async Task<ActionResult> GetGptSolution(int id)
        {
            try
            {
                var errorRecord = db.Errors.Find(id);
                if (errorRecord == null)
                {
                    return Content("Error: Error not found in the database.");
                }

                string error = errorRecord.Error;

                using (var httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {GptApiKey}");
                    string model = "text-davinci-003";
                    var requestBody = new
                    {
                        model = model,
                        prompt = error,
                        max_tokens = 200,
                        temperature = 0.5
                    };

                    var response = await httpClient.PostAsJsonAsync(GptApiUrl, requestBody);
                    response.EnsureSuccessStatusCode();

                    var responseContent = await response.Content.ReadAsStringAsync();
                    dynamic jsonResponse = Newtonsoft.Json.JsonConvert.DeserializeObject(responseContent);

                    string gptSolution = jsonResponse.choices[0].text;

                    errorRecord.GPT_Solution = gptSolution;
                    db.SaveChanges();

                    return Content(gptSolution);
                }
            }
            catch (Exception ex)
            {
                return Content("Error: " + ex.Message);
            }
        }

        // GET: Errors
        public ActionResult Index(string developer)
        {
            var errors = db.Errors
                .Include(e => e.Mapping1)
                .Include(e => e.Mapping2)
                .Include(e => e.Status)
                .AsQueryable();

            if (!string.IsNullOrEmpty(developer))
            {
                // Apply the filter to show errors only for the selected developer
                errors = errors.Where(e => e.Mapping2.Name == developer);
            }

            // Execute the query and get the list of Errors
            var errorList = errors.ToList();

            var errorsViewModel = errors.Select(e => new ErrorsViewModel
            {
                UniqueID = e.UniqueID,
                Error = e.Error,
                SQL_DB_Name = e.SQL_DB_Name,
                Source = e.Source,
                SQL_Server_Name = e.SQL_Server_Name,
                Description = e.Description,
                URL = e.URL,
                Controller = e.Controller,
                ErrorDateTime = e.ErrorDateTime,
                Priority = e.Priority,
                Resolved = e.Resolved,
                ResolvedDateTime = e.ResolvedDateTime,
                Mapping1Priority = e.Mapping1.Priority,
                Mapping2Name = e.Mapping2.Name,
                ErrorsStatus = e.Status.Status1,
                GPT_Solution = e.GPT_Solution

            })
                .ToList();
            ViewBag.SelectedDeveloper = developer;


            return View(errorsViewModel);
        }


        public ActionResult Index1(string developer)
        {
            var errors = db.Errors
                .Include(e => e.Mapping1)
                .Include(e => e.Mapping2)
                .Include(e => e.Status)
                .AsQueryable();

            if (!string.IsNullOrEmpty(developer))
            {
                // Calculate the DateTime for one month ago
                DateTime oneMonthAgo = DateTime.Now.AddMonths(-1);

                // Apply the filter to show errors only for the selected developer
                errors = errors.Where(e => e.Mapping2.Name.Equals(developer, StringComparison.OrdinalIgnoreCase) &&
                                           e.ResolvedDateTime > oneMonthAgo);
            }

            // Execute the query and get the list of Errors
            var errorList = errors.ToList();

            var errorsViewModel = errorList.Select(e => new ErrorsViewModel
            {
                UniqueID = e.UniqueID,
                Error = e.Error,
                SQL_DB_Name = e.SQL_DB_Name,
                Source = e.Source,
                SQL_Server_Name = e.SQL_Server_Name,
                ResolvedDateTime = e.ResolvedDateTime,
            })
            .ToList();

            ViewBag.SelectedDeveloper = developer;

            return View(errorsViewModel);
        }





        public ActionResult Index2(string priority)
        {
            var errors = db.Errors
                .Include(e => e.Mapping1)
                .Include(e => e.Mapping2)
                .Include(e => e.Status)
                .AsQueryable();

            if (!string.IsNullOrEmpty(priority))
            {
                // Apply the filter to show errors only for the selected priority
                errors = errors.Where(e => e.Mapping1.PriorityName == priority);
            }

            // Execute the query and get the list of Errors
            var errorList = errors.ToList();

            var errorsViewModel = errors.Select(e => new ErrorsViewModel
            {
                UniqueID = e.UniqueID,
                Error = e.Error,
                SQL_DB_Name = e.SQL_DB_Name,
                Source = e.Source,
                SQL_Server_Name = e.SQL_Server_Name,
                ResolvedDateTime = e.ResolvedDateTime,
                ErrorsStatus = e.Status.Status1,
                Priority = e.Priority,
            }).ToList();

            ViewBag.SelectedPriority = priority; // Pass the selected priority to the view

            return View(errorsViewModel);
        }






        public ActionResult GetData()
        {
            var errors = db.Errors.ToList();
            var data = errors.Select(e => new { UniqueID = e.UniqueID, Priority = e.Priority });

            return Json(data, JsonRequestBehavior.AllowGet);
        }


        // GET: Errors/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Errors errors = db.Errors.Find(id);
            if (errors == null)
            {
                return HttpNotFound();
            }
            return View(errors);
        }

        // GET: Errors/Create
        public ActionResult Create()
        {
            // Populate the ViewBag with the necessary data for dropdown lists
            ViewBag.Developer_Resolver_ID = new SelectList(db.Mapping2, "DevoloperID", "Name");
            ViewBag.Priority = new SelectList(db.Mapping1, "Priority", "PriorityName");

            // Create an instance of the ErrorsCreationViewModel and pass it to the view
            var model = new ErrorsCreationViewModel();
            return View(model);
        }

        // POST: Errors/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ErrorsCreationViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Map the properties from the ErrorsCreationViewModel to the Errors model
                var errors = new Errors
                {
                    Error = model.Error,
                    SQL_DB_Name = model.SQL_DB_Name,
                    // Map other properties as needed
                };

                // Save the new error record to the database
                db.Errors.Add(errors);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            // If the ModelState is not valid, repopulate the dropdown lists and return the view with validation errors
            ViewBag.Developer_Resolver_ID = new SelectList(db.Mapping2, "DevoloperID", "Name");
            ViewBag.Priority = new SelectList(db.Mapping1, "Priority", "PriorityName");

            return View(model);
        }


        // GET: Errors/Edit/5
        public ActionResult Edit(int id)
        {
            // Retrieve the Errors object from the database based on the given id
            Errors errors = db.Errors.Find(id);

            if (errors == null)
            {
                return HttpNotFound();
            }

            // Populate the ViewBag.PriorityList with priority options
            ViewBag.PriorityList = new SelectList(new[]
            {
        new { Value = "H", Text = "High" },
        new { Value = "M", Text = "Medium" },
        new { Value = "L", Text = "Low" }
    }, "Value", "Text", errors.Priority);

            // Retrieve the list of resolvers from the database and populate the ViewBag.ResolverList

            var resolvers = db.Errors.Select(r => new { Value = r.Developer_Resolver_ID, Text = r.Mapping2.Name }).Distinct().ToList();
            ViewBag.ResolverList = new SelectList(resolvers, "Value", "Text", errors.Developer_Resolver_ID);


            return View(errors);
        }

        // POST: Errors/Edit/5
        // Pour vous protéger des attaques par survalidation, activez les propriétés spécifiques auxquelles vous souhaitez vous lier. Pour 
        // plus de détails, consultez https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Errors model)
        {
            if (ModelState.IsValid)
            {
                string errorText = model.Error;
                //string gptSolution = GetGPTSolution(errorText);
                //model.GPT_Solution = gptSolution;

                using (var db = new Monitoring_InternshipEntities1()) // Replace Monitoring_InternshipEntities1 with your actual database context
                {
                    // Retrieve the existing model from the database based on the model's UniqueID
                    var existingModel = db.Errors.Find(model.UniqueID);

                    if (existingModel != null)
                    {
                        // Update only the desired properties
                        existingModel.Priority = model.Priority;
                        existingModel.Developer_Resolver_ID = model.Developer_Resolver_ID;
                        existingModel.Resolved = model.Resolved;

                        db.SaveChanges();
                    }
                }

                return RedirectToAction("../Home/Index");
            }

            // If the model state is not valid, return the model back to the view for correction
            return View(model);
        }






        // GET: Errors/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Errors errors = db.Errors.Find(id);
            if (errors == null)
            {
                return HttpNotFound();
            }
            return View(errors);
        }

        // POST: Errors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Errors errors = db.Errors.Find(id);
            db.Errors.Remove(errors);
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