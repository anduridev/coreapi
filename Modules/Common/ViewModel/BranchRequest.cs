using Newtonsoft.Json;

namespace Core.API.Modules.Common.ViewModel
{
    public class BranchRequest
    {
        public string? country { get; set; }
        public string? bank_code { get; set; }
    }
    public class Branches
    {
        [JsonProperty("code")]
        public string? Code { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

    }

    public class BranchVM
    {
        [JsonProperty("code")]
        public string? BranchCode { get; set; }

        [JsonProperty("name")]
        public string? BranchName { get; set; }

    }

    public class ApiResponse<T>
    {
        public T? data { get; set; }
    }
}
