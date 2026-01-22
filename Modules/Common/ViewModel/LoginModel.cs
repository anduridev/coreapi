namespace Core.API.Modules.Common.ViewModel
{
    public class LoginModel
    {
        public string log_id { get; set; }
        public Data data { get; set; }
    }
    public class Data
    {
        public DateTime date { get; set; }
        public string type { get; set; }
        public string connection { get; set; }
        public string connection_id { get; set; }
        public string client_id { get; set; }
        public string client_name { get; set; }
        public string ip { get; set; }
        public string user_agent { get; set; }
        public string hostname { get; set; }
        public string user_id { get; set; }
        public string user_name { get; set; }
        public string strategy { get; set; }
        public string strategy_type { get; set; }
        public string environment_name { get; set; }
        public string log_id { get; set; }
        public string tenant_name { get; set; }
    }
}
