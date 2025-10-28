using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InternshipMonitoringProject.Models
{
    public class CombinedViewModel
    {
        public List<ErrorsViewModel> ErrorsData { get; set; }
        public CombinedChartViewModel ChartData { get; set; }
        public List<ErrorsViewModel> PieChartData { get; set; }
        public List<ErrorsViewModel> StackedColumnChartData { get; set; }
    }
}