using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace InternshipMonitoringProject.Models
{
    public class ErrorsCreationViewModel
    {
        public int UniqueID { get; set; }
        public string Error { get; set; }
        public string SQL_DB_Name { get; set; }
        public string Source { get; set; }
        public string SQL_Server_Name { get; set; }
        public string Description { get; set; }
        public string URL { get; set; }
        public string Controller { get; set; }
        public Nullable<System.DateTime> ErrorDateTime { get; set; }
        public string Priority { get; set; }
        public string Resolved { get; set; }
        public Nullable<System.DateTime> ResolvedDateTime { get; set; }
        public Nullable<int> Developer_Resolver_ID { get; set; }
        

    }
}