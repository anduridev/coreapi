using Core.API.Modules.AML.Models;
using Newtonsoft.Json;
using RestSharp;

namespace Core.API.Modules.AML.Services
{
    public class AmlService : IRiskscoreService
    {
        //private ILogger _logger;
        private IConfiguration _configuration;
        private static string serverUrl;
        private static string accessId;
        private static string accessKey;
        public AmlService(/*ILogger logger,*/ IConfiguration configuration)
        {
            // _logger = logger;
            _configuration = configuration;
            serverUrl = configuration["AML:ServerUrl"];
            accessId = configuration["AML:AccessId"];
            accessKey = configuration["AML:AccessKey"];
        }


        public RiskscoreResponseDto AddressVerification(string asset, string address)
        {
            RiskscoreResponseDto responseDto = new();
            string method = "/";
            string hash = address;
            string input = $"{hash}:{accessKey}:{accessId}";
            asset = (asset.ToLower() == "trc-20") ? "TRX" : (asset.ToLower() == "erc-20" || asset.ToLower() == "polygon") ? "MATIC" : asset;

            RestResponse response = AMLPostAsync(null, hash, null, method, input, asset, null);
            FillIResponsetoDto(responseDto, response);
            return responseDto;
        }


        private static void FillIResponsetoDto(RiskscoreResponseDto responseDto, RestResponse response)
        {
            var responseData = JsonConvert.DeserializeObject<AmlResponseRoot>(response.Content);
            responseDto.Provider = "AMLBot";
            if (responseData.result == true && responseData.data != null)
            {
                responseDto.Riskscore = responseData.data.riskscore;
                responseDto.Uid = responseData.data.uid;
                responseDto.Status = responseData.data.status;
                responseDto.Count = responseData.balance;
                responseDto.PdfReport = responseData.data.pdfReport;
                responseDto.Json = JsonConvert.SerializeObject(response.Content);
            }
            else
            {
                responseDto.Status = responseData.data.status;
                responseDto.Uid = responseData.data.uid;
                responseDto.Description = responseData.description;
                responseDto.Json = JsonConvert.SerializeObject(response.Content);
            }
        }


        public RiskscoreResponseDto TransactionVerification(string address, string hash, string direction)
        {
            RiskscoreResponseDto responseDto = new();
            string method = "/";
            string input = $"{hash}:{accessKey}:{accessId}";
            RestResponse response = AMLPostAsync(address, hash, direction, method, input, null, null);
            FillIResponsetoDto(responseDto, response);
            return responseDto;
        }


        private RestResponse AMLPostAsync(string address, string hash, string direction, string method, string input, string asset, string uid)
        {
            var signature = CreateMD5(input);

            var client = new RestClient(serverUrl + method);
            var request = new RestRequest("", Method.Post);
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            request.AddParameter("accessId", accessId);
            if (uid != null)
                request.AddParameter("uid", uid);
            if (hash != null)
                request.AddParameter("hash", hash);
            if (asset != null)
                request.AddParameter("asset", asset);
            if (address != null)
                request.AddParameter("address", address);
            request.AddParameter("token", signature);
            if (direction != null)
                request.AddParameter("direction", direction);
            var response = client.Execute(request);
            return response;
        }


        public string CreateMD5(string input)
        {
            // Use input string to calculate MD5 hash
            using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                //return Convert.ToHexString(hashBytes); // .NET 5 +
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }


        public RiskscoreResponseDto Recheck(string uid)
        {
            RiskscoreResponseDto responseDto = new();
            string method = "/recheck";
            string input = $"{uid}:{accessKey}:{accessId}";
            RestResponse response = AMLPostAsync(null, null, null, method, input, null, uid);
            FillIResponsetoDto(responseDto, response);
            return responseDto;
        }
    }

}
