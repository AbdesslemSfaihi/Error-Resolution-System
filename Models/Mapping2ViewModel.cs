using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InternshipMonitoringProject.Models
{
    public class Mapping2ViewModel
    {
        public int DevoloperID { get; set; }
        public string Name { get; set; }
        public List<Mapping2> Developers { get; set; }
    }
}