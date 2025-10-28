using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InternshipMonitoringProject.Models
{
    public class ErrorsViewModel
    {
        public int UniqueID { get; set; }
        public string Error { get; set; }
        public string SQL_DB_Name { get; set; }
        public string Source { get; set; }
        public string SQL_Server_Name { get; set; }
        public string Description { get; set; }
        public string URL { get; set; }
        public string Controller { get; set; }
        public DateTime? ErrorDateTime { get; set; }
        public string Priority { get; set; }
        public string Resolved { get; set; }
        public DateTime? ResolvedDateTime { get; set; }
        public string Mapping1Priority { get; set; }
        public string PriorityName { get; set; }
        public string Mapping2Name { get; set; }
        public string DeveloperName { get; set; }
        public int PriorityID { get; set; }
        public int PriorityOrder { get; set; }
        public int ErrorCount { get; set; }
        public int ResolvedCount { get; set; }
        public int UnresolvedCount { get; set; }
        public int DeveloperResolverID { get; set; }
        public int ResolvedErrorsCount { get; set; }
        public List<ErrorsViewModel> PieChartData { get; set; }
        public List<ErrorsViewModel> StackedColumnChartData { get; set; }
        public Nullable<int> Error_Status { get; set; }
        public string ErrorsStatus { get; set; }
        public string GPT_Solution { get; set; }
        public List<ErrorsViewModel> ErrorsData { get; set; }
        public CombinedChartViewModel ChartData { get; set; }

    }
}