using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;
using nClam;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Yellowblock.Utils;
using Yellowblock.Utils.Infrastructure.Exceptions;

namespace NeoBankContainers.Services.Core.API.Controllers.Common
{
    [Route("api")]
    public class UploadController : Controller
    {
        private readonly IConfiguration _Configuration;

        public UploadController(IConfiguration Configuration)
        {
            _Configuration = Configuration;
        }
       
        [HttpPost("v1/uploadfile")]
        public async Task<ActionResult> UploadFile()
        {
            try
            {
                #region form data file
                var httpRequest = Request.Form;
                List<string> obj = new();
                foreach (var file in httpRequest.Files)
                {


                    if (file.FileName.Split('.').Length - 1 > 1)
                        throw new DomainException("Files with double extensions are not allowed.");

                    var videoformatelist = ".mp4,.mov,.wmv,.avi,.avchd,.flv,.f4v,.swf,.mkv,.webm,.html5,.mpeg-2".Split(',').ToList();

                    string fileExtension = Path.GetExtension(file.FileName);

                    if (file.Length > 25000000 && videoformatelist.Contains(fileExtension.ToLower()))
                    {
                        throw new DomainException("File size must not exceed 25MB");
                    }

                    if (CommonConnection.IsFileScannerEnabled == "true")
                    {
                        await ScanningFile(file);
                    }

                    string fileName = Path.GetFileNameWithoutExtension(file.FileName);
                    fileName = Regex.Replace(fileName, @"[^a-zA-Z0-9_-]", "");
                    string uniqueFileName = $"{fileName + "_" + DateTime.UtcNow.Ticks}{fileExtension}";

                    Stream stream = file.OpenReadStream();
                    if (!uniqueFileName.EndsWith(fileExtension))
                    {
                        uniqueFileName += fileExtension;
                    }
                    CloudStorageAccount storageAccount = CloudStorageAccount.Parse(CommonConnection.StorageAccount);
                    CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();
                    CloudBlobContainer container = blobClient.GetContainerReference(CommonConnection.ContainerName);
                    CloudBlockBlob blockBlobReference = container.GetBlockBlobReference(uniqueFileName);
                    using (MemoryStream memoryStream = new())
                    {
                        await blockBlobReference.UploadFromStreamAsync(stream);
                    }

                    obj.Add(blockBlobReference.Uri.AbsoluteUri);
                }
                #endregion
                return Ok(obj);

            }
            catch (DomainException ex)
            {
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                throw new ExchangeSystemException(ex.Message);
            }
        }

        [HttpPost("v1/uploadprofile")]
        public async Task<ActionResult> UploadProfile()
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            try
            {
                #region form data file
                Validation(customerId);
                var httpRequest = Request.Form;
                List<string> obj = new();

                foreach (var file in httpRequest.Files)
                {
                    if (CommonConnection.IsFileScannerEnabled == "true")
                    {
                        await ScanningFile(file);
                    }
                    string fileExtension = ValidateFile(file);
                    CloudBlockBlob blockBlobReference = await UploadFileToBlob(file, fileExtension);
                    obj.Add(blockBlobReference.Uri.AbsoluteUri);
                  
                }
                 UpdateCustomerProfile(customerId, obj);
                #endregion
                return Ok(obj);

            }
            catch (DomainException ex)
            {
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                throw new ExchangeSystemException(ex.Message);
            }
        }

        private static void Validation(Guid customerId)
        {
            if (customerId == Guid.Empty)
            {
                throw new DomainException("Something went wrong");
            }
        }

        private async Task<CloudBlockBlob> UploadFileToBlob(IFormFile file, string fileExtension)
        {
            if (CommonConnection.IsFileScannerEnabled == "true")
            {
                await ScanningFile(file);
            }
            string fileName = file.FileName;
            Stream stream = file.OpenReadStream();
            if (!fileName.EndsWith(fileExtension))
            {
                fileName += fileExtension;
            }
            CloudStorageAccount storageAccount = CloudStorageAccount.Parse(CommonConnection.StorageAccount);
            CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();
            CloudBlobContainer container = blobClient.GetContainerReference(CommonConnection.ContainerName);
            CloudBlockBlob blockBlobReference = container.GetBlockBlobReference(fileName);
            using (MemoryStream memoryStream = new())
            {
                await blockBlobReference.UploadFromStreamAsync(stream);
            }

            return blockBlobReference;
        }

        private static string ValidateFile(IFormFile file)
        {
            if (file.FileName.Split('.').Length - 1 > 1)
                throw new DomainException("Invalid file. Only JPG, JPEG, PNG formats are allowed. Double extensions are not supported.");

            var videoformatelist = ".mp4,.mov,.wmv,.avi,.avchd,.flv,.f4v,.swf,.mkv,.webm,.html5,.mpeg-2".Split(',').ToList();

            string fileExtension = Path.GetExtension(file.FileName);

            if (file.Length > 25000000 && videoformatelist.Contains(fileExtension.ToLower()))
            {
                throw new DomainException("File size must not exceed 25MB");
            }

            return fileExtension;
        }

        private static void UpdateCustomerProfile(Guid customerId, List<string> obj)
        {
            var profiledata = obj.FirstOrDefault();
            using (SqlConnection connection = new SqlConnection(CommonConnection.DBConnection))
            {
                string query = "Update Member.Customer set ProfilePic = '" + profiledata + "',ReferralLogo='" + profiledata + "' where Id =  '" + customerId + "'";
                SqlCommand cmd = new SqlCommand(query, connection);
                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();
            }
        }

        public class UploadedFile
        {
            public Guid Id { get; set; }
            public string FileName { get; set; }
            public long FileSize { get; set; }
        }

      
        [HttpPost("v1/casesuploadfile")]
        public async Task<ActionResult<UploadedFile>> CasesUploadFile()
        {
            try
            {
                UploadedFile uploadedFile = new UploadedFile();
                var actionResult = await UploadFile();
                if (actionResult is OkObjectResult okResult)
                {
                    var actionResultData = okResult.Value as List<string>;
                    string uploadedFileUrl = actionResultData.First();

                    var fileSegments = uploadedFileUrl.Split('/');
                    string fileName = fileSegments.Last();

                    uploadedFile.Id = Guid.NewGuid();
                    uploadedFile.FileName = fileName;

                    using (SqlConnection connection = new SqlConnection(CommonConnection.DBConnection))
                    {
                        string query = "INSERT INTO Support.DocRepository (Id, ScreenName, TableName, Url, FileName, BlobFileName,CreatedDate) " +
                                       "VALUES (@Id, @ScreenName, @TableName, @Url, @FileName, @BlobFileName, @CreatedDate)";

                        SqlCommand cmd = new SqlCommand(query, connection);
                        cmd.Parameters.AddWithValue("@Id", uploadedFile.Id);
                        cmd.Parameters.AddWithValue("@ScreenName", "Cases");
                        cmd.Parameters.AddWithValue("@TableName", "Support.DocRepository");
                        cmd.Parameters.AddWithValue("@Url", uploadedFileUrl);
                        cmd.Parameters.AddWithValue("@FileName", fileName);
                        cmd.Parameters.AddWithValue("@BlobFileName", fileName);
                        cmd.Parameters.AddWithValue("@CreatedDate", DateTime.UtcNow);

                        connection.Open();
                        cmd.ExecuteNonQuery();
                        connection.Close();
                    }
                }
                return Ok(uploadedFile);
            }
            catch (DomainException ex)
            {
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                throw new ExchangeSystemException(ex.Message);
            }
        }









        public class ImageBytesUpload
        {
            public string ImageBytes { get; set; }
        }

        [HttpPost]
        [Route("v1/BytesToImageConveter")]
        public async Task<ActionResult> BytesToImageConveter([FromBody] ImageBytesUpload imageBytesUpload)
        {
            try
            {
                List<string> obj = new();

                string fileName = Guid.NewGuid().ToString() + "sign.jpg";

                byte[] imageBytes = Convert.FromBase64String(imageBytesUpload.ImageBytes);

                MemoryStream stream = new MemoryStream(imageBytes);

                CloudStorageAccount storageAccount = CloudStorageAccount.Parse(CommonConnection.StorageAccount);
                CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();
                CloudBlobContainer container = blobClient.GetContainerReference(CommonConnection.ContainerName);
                CloudBlockBlob blockBlobReference = container.GetBlockBlobReference(fileName);
                using (MemoryStream memoryStream = new())
                {
                    await blockBlobReference.UploadFromStreamAsync(stream);
                }

                obj.Add(blockBlobReference.Uri.AbsoluteUri);
                return Ok(obj);

            }
            catch (DomainException ex)
            {
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                throw new ExchangeSystemException(ex.Message);
            }
        }




        private async Task<IActionResult> ScanningFile(IFormFile file)
        {

            var ms = new MemoryStream();
            file.OpenReadStream().CopyTo(ms);
            byte[] fileBytes = ms.ToArray();

            try
            {
                var clam = new ClamClient(_Configuration.GetSection("ClamAV:ClamAVServerUrl").Value,
                                          Convert.ToInt32(_Configuration.GetSection("ClamAV:ClamAVServerPort").Value));
                var scanResult = await clam.SendAndScanFileAsync(fileBytes);
                switch (scanResult.Result)
                {
                    case ClamScanResults.Clean:
                        break;
                    case ClamScanResults.VirusDetected:
                        var infectedFiles = scanResult.InfectedFiles.FirstOrDefault();
                        if (infectedFiles != null)
                        {
                            throw new DomainException("Virus Found! Virus name: {1}, '" + infectedFiles.VirusName + "'");
                        }
                        break;

                    case ClamScanResults.Error:
                        throw new DomainException("An error occured while scaning the file! ScanResult: {1}, '" + scanResult.RawResult + "'");

                    case ClamScanResults.Unknown:
                        throw new DomainException("Unknown scan result while scaning the file! ScanResult: {0}, '" + scanResult.RawResult + "'");

                }
            }
            catch (DomainException ex)
            {
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                throw new ExchangeSystemException(ex.Message);
            }
            return RedirectToAction("Index");
        }



        
        [HttpPost("v1/payoutfiatuploadfile")]
        public async Task<ActionResult<UploadedFile>> PayoutFiatUploadFile()
        {
            try
            {
                var httpRequest = Request.Form;
                if (httpRequest.Files.Count == 0)
                {
                    throw new DomainException("No files uploaded.");
                }

                var file = httpRequest.Files[0];
                if (file.FileName.Split('.').Length - 1 > 1)
                {
                    throw new DomainException("File does not allow double extensions.");
                }

                var videoFormats = new[] { ".mp4", ".mov", ".wmv", ".avi", ".avchd", ".flv", ".f4v", ".swf", ".mkv", ".webm", ".html5", ".mpeg-2" };
                string fileExtension = Path.GetExtension(file.FileName).ToLower();

                if (file.Length > 25_000_000 && videoFormats.Contains(fileExtension))
                {
                    throw new DomainException("File size must not exceed 25MB for video formats.");
                }

                if (CommonConnection.IsFileScannerEnabled == "true")
                {
                    await ScanningFile(file);
                }

                string fileName = file.FileName.EndsWith(fileExtension, StringComparison.OrdinalIgnoreCase)
                    ? file.FileName
                    : $"{file.FileName}{fileExtension}";

                string uploadedFileUrl;
                using (var stream = file.OpenReadStream())
                {
                    CloudStorageAccount storageAccount = CloudStorageAccount.Parse(CommonConnection.StorageAccount);
                    CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();
                    CloudBlobContainer container = blobClient.GetContainerReference(CommonConnection.ContainerName);
                    CloudBlockBlob blockBlob = container.GetBlockBlobReference(fileName);

                    await blockBlob.UploadFromStreamAsync(stream);
                    uploadedFileUrl = blockBlob.Uri.AbsoluteUri;
                }

                UploadedFile uploadedFile = new()
                {
                    Id = Guid.NewGuid(),
                    FileName = fileName
                };

                using (SqlConnection connection = new(CommonConnection.DBConnection))
                {
                    string query = @"
                INSERT INTO Support.DocRepository 
                (Id, ScreenName, TableName, Url, FileName, BlobFileName, CreatedDate) 
                VALUES 
                (@Id, @ScreenName, @TableName, @Url, @FileName, @BlobFileName, @CreatedDate)";

                    using SqlCommand cmd = new(query, connection);
                    cmd.Parameters.AddWithValue("@Id", uploadedFile.Id);
                    cmd.Parameters.AddWithValue("@ScreenName", "PayOutFiat");
                    cmd.Parameters.AddWithValue("@TableName", "Support.DocRepository");
                    cmd.Parameters.AddWithValue("@Url", uploadedFileUrl);
                    cmd.Parameters.AddWithValue("@FileName", fileName);
                    cmd.Parameters.AddWithValue("@BlobFileName", fileName);
                    cmd.Parameters.AddWithValue("@CreatedDate", DateTime.UtcNow);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                uploadedFile.FileName = uploadedFileUrl;
                return Ok(new { uploadedFile.Id, FileUrl = uploadedFileUrl });
            }
            catch (DomainException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = ex.Message });
            }
        }

    }

}