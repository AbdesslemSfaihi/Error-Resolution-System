using InternshipMonitoringProject.Models;
using Kendo.Mvc.Extensions;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Kendo.Mvc.UI;
using System;
using System.Data;
using System.Data.SqlClient;
using Hangfire;
using Microsoft.AspNet.SignalR;

namespace InternshipMonitoringProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly EmailService emailService;
        public HomeController()
        {
            emailService = new EmailService();
        }
        private Monitoring_InternshipEntities1 db = new Monitoring_InternshipEntities1();

        public ActionResult Index(string developer)
        {
            DateTime startDate = DateTime.Now.AddMonths(-1);
            DateTime endDate = DateTime.Now;

            var pieChartData = GetPieChartData(endDate, startDate, developer);
            var stackedColumnChartData = GetStackedColumnChartData().ToList();

            var viewModel = new ErrorsViewModel
            {
                PieChartData = pieChartData,
                StackedColumnChartData = stackedColumnChartData,
                ErrorsData = GetErrorsData(developer) 
            };

             int unresolvedHighPriorityErrorCount = GetErrorsPriorityHighUnresolved();
    ViewBag.UnresolvedHighPriorityErrorCount = unresolvedHighPriorityErrorCount;



            return View(viewModel);
        }


        private List<ErrorsViewModel> GetErrorsData(string developerName = null)
        {
            IQueryable<Errors> errorsQuery = db.Errors;

            if (!string.IsNullOrEmpty(developerName))
            {
                // show errors only for the selected developer
                errorsQuery = errorsQuery.Where(e => e.Mapping2.Name == developerName);
            }

            var errorList = errorsQuery.ToList();

            var errorsViewModelList = errorList.Select(e => new ErrorsViewModel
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
                Mapping1Priority = e.Mapping1?.Priority, 
                Mapping2Name = e.Mapping2?.Name, 
                ErrorsStatus = e.Status?.Status1, 
                GPT_Solution = e.GPT_Solution
            }).ToList();

            return errorsViewModelList;
        }


        private List<ErrorsViewModel> GetPieChartData(DateTime startDate, DateTime endDate, string developerName = null) // Set developerName to null by default
        {
            // Get the date one month ago from the current date
            DateTime oneMonthAgo = DateTime.Now.AddMonths(-1);

            string query = @"
        SELECT m.Name AS DeveloperName, COUNT(e.[Developer Resolver ID]) AS ResolvedErrorsCount
        FROM Mapping2 m
        LEFT JOIN Errors e ON m.DevoloperID = e.[Developer Resolver ID]
        WHERE e.Resolved = 'Y' AND e.[Developer Resolver ID] IS NOT NULL";

            if (!string.IsNullOrEmpty(developerName))
            {
                query += " AND m.Name = @DeveloperName";
            }

            query += " AND e.ResolvedDateTime >= @oneMonthAgo GROUP BY m.Name";

            SqlParameter parameter = new SqlParameter("@oneMonthAgo", SqlDbType.DateTime);
            parameter.Value = oneMonthAgo;

            SqlParameter developerParam = null;
            if (!string.IsNullOrEmpty(developerName))
            {
                developerParam = new SqlParameter("@DeveloperName", SqlDbType.NVarChar);
                developerParam.Value = developerName;
            }

            List<ErrorsViewModel> dataForPieChart;

            if (developerParam != null)
            {
                dataForPieChart = db.Database.SqlQuery<ErrorsViewModel>(query, developerParam, parameter).ToList();
            }
            else
            {
                dataForPieChart = db.Database.SqlQuery<ErrorsViewModel>(query, parameter).ToList();
            }

            return dataForPieChart;
        }


        public ActionResult Index1(string developerName)
        {
            var startDate = DateTime.Now.AddMonths(-1);
            var endDate = DateTime.Now;
            var pieChartData = GetPieChartData(endDate, startDate, developerName);
            var stackedColumnChartData = GetStackedColumnChartData().ToList();

            var viewModel = new CombinedChartViewModel
            {
                PieChartData = pieChartData,
                StackedColumnChartData = stackedColumnChartData
            };

            return View("Index", viewModel);
        }



        public bool CheckAndSendUnresolvedErrorsEmail()
        {
            var unresolvedHighErrorsCount = GetErrorsPriorityHighUnresolved();

            if (unresolvedHighErrorsCount <= 2)
            {
                return false;
            }

            try
            {
                // Send email to developers
                var subject = "Unresolved Errors Notification";
                var body = $"There are {unresolvedHighErrorsCount} unresolved errors with high priority in the system. Please take appropriate action.";
                emailService.SendEmail("abdesslemsfaihi@gmail.com", subject, body);

                // Notify clients using SignalR
                var notificationHubContext = GlobalHost.ConnectionManager.GetHubContext<NotificationHub>();
                notificationHubContext.Clients.All.displayNotification("An email notification has been sent.");

                return true;
            }
            catch (Exception ex)
            {
                // Handle email sending error if needed
                return false;
            }
        }



        private int GetErrorsPriorityHighUnresolved()
        {
            return db.Errors.Count(e => e.Priority == "H" && e.Resolved == "N");
        }

        
        
        

        private List<ErrorsViewModel> GetStackedColumnChartData()
        {
            
            var stackedColumnChartCounts = db.Errors
                .GroupBy(e => e.Priority)
                .Select(g => new ErrorsViewModel
                {
                    Priority = g.Key,
                    ResolvedCount = g.Count(e => e.Resolved == "Y"),
                    UnresolvedCount = g.Count(e => e.Resolved == "N")
                })
                .ToList();

            
            var mappingData = db.Mapping1.ToList();

            var joinData = stackedColumnChartCounts
                .Join(mappingData,
                    e => e.Priority,
                    m => m.Priority,
                    (e, m) => new ErrorsViewModel
                    {
                        Priority = e.Priority,
                        PriorityName = m.PriorityName,
                        ResolvedCount = e.ResolvedCount,
                        UnresolvedCount = e.UnresolvedCount,
                    })
                .ToList();

            var joinedData = joinData.OrderBy(e => e.PriorityOrder).ToList();

            return joinedData;
        }
    }
}
