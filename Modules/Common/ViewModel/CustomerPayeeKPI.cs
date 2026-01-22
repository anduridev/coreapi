namespace Core.API.Modules.Common.ViewModel
{
    public class CustomerPayeeKPI
    {
        public int? TotalPayeeCount { get; set; }
        public int? TotalPayeeSubmittedCount { get; set; }
        public int? TotalPayeeApprovedCount { get; set; }
        public int? TotalPayeeRejectedCount { get; set; }
    }
}
