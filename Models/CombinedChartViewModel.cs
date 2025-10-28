using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace InternshipMonitoringProject.Models
{
    public class CombinedChartViewModel
    {
        public List<ErrorsViewModel> PieChartData { get; set; }
        public List<ErrorsViewModel> StackedColumnChartData { get; set; }

        /*public List<ErrorsViewModel> PieChartDataForLastMonth()
        {
            // Calculate the date one month ago from today
            var lastMonth = DateTime.Now.AddMonths(-1);

            // Filter the data based on the resolved date
            return PieChartData
                .Where(e => e.ResolvedDateTime != null && DateTime.ParseExact(e.ResolvedDateTime, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture) >= lastMonth)
                .ToList();
        }*/

    }

}