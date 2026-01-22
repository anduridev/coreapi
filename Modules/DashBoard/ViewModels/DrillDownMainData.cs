using System.Collections.Generic;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class ExperienceBlade
    {
        public string? Heading { get; set; }
        public List<KPI> Kpis { get; set; }
        public List<DrillDownMainData> ExperienceChart { get; set; }
    }
    public class MovementBlade
    {
        public string? Heading { get; set; }
        public List<DrillDownMainData> MovementChart { get; set; }
    }
    public class YearsLookup
    {
        public string? Name { get; set; }
    }
    public class DrillDownMainData
    {
        public string? name { get; set; }
        public string? color { get; set; }
        public List<DualAxisSeriesData> data { get; set; }
    }
    public class DualAxisSeriesData
    {
        public string? name { get; set; }
        public double y { get; set; }
        public string? color { get; set; }
    }

    public class KPI
    {
        public string? Name { get; set; }
        public string? Value{ get; set; }
        public string? Icon { get; set; }
    }
}
