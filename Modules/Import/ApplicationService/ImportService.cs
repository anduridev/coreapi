using System.Data;
using System.Data.SqlTypes;
using System.Net;
using System.Text.RegularExpressions;
using Azure.Messaging.ServiceBus;
using ExcelDataReader;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;
using NeoBankContainers.Services.Core.API.Modules.Common.Infra;
using NeoBankContainers.Services.Core.API.Modules.Common.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Import.Context;
using NeoBankContainers.Services.Core.API.Modules.Import.Entities;
using NeoBankContainers.Services.Core.API.Modules.Import.Infra;
using NeoBankContainers.Services.Core.API.Modules.Import.ViewModels;
using Newtonsoft.Json;
using OfficeOpenXml;
using Yellowblock.Utils;
using Yellowblock.Utils.Infrastructure.Exceptions;
using ILogger = Serilog.ILogger;

namespace NeoBankContainers.Services.Core.API.Modules.Import.ApplicationService
{
    public class ImportService : IImportService
    {
        private readonly ILogger _logger;
        private readonly ImportsContext _importsContext;
        private readonly IConfiguration _configuration;

        public ImportService(ILogger logger, ImportsContext importsContext, IConfiguration configuration)
        {
            _logger = logger;
            _importsContext = importsContext;
            _configuration = configuration;
        }

        #region Raju

        public async Task<List<ImportDetails>> Imports()
        {
                _logger.Information(ImportConstants.ImportKExecutionStartedInService);

                var import = await _importsContext.importEntities.Select(x => new ImportDetails()
                {
                    Id = x.Id,
                    FilePath = x.FilePath,
                    TotalCount = x.TotalCount,
                    FailedCount = x.FailedCount,
                    UploadedBy = x.CreatedBy,
                    State = x.State,
                    //Remarks = x.Remarks,
                    UploadDate = x.CreatedDate,
                    Type = x.Type
                }).OrderByDescending(a => a.UploadDate).ToListAsync();

            _logger.Information(ImportConstants.ImportKExecutionCompletedInService);
                return import;
            
        }

        public async Task<string> ImportDowanLoad(Guid id, string state)
        {
                _logger.Information(ImportConstants.ImportKExecutionStartedInService);
            if (!string.Equals(state, "failed", StringComparison.OrdinalIgnoreCase))
            {
                throw new DomainException("Invalid State, please provide 'Failed' as the state.");
            }
            var impdetails = _importsContext.importDetailsEntities.FirstOrDefault(x => x.ImportId == id);
                if (impdetails == null)
                    throw new DomainException("InvalidImportId,Please Provide Valid Import Id");
            if (string.IsNullOrWhiteSpace(impdetails.Type))
                throw new DomainException("Import type is missing, cannot proceed with Excel update.");

            DataTable dataTable = RetrieveDataFromPostgres(id);
                _logger.Information(ImportConstants.ImportsDowanLoadCompletedInService);
                return await UpdateExcelData(dataTable, impdetails.Type);
           
        }

        public DataTable RetrieveDataFromPostgres(Guid? id)
        {
                DataTable dataTable = new DataTable();
                string connectionString = CommonConnection.DBConnection;
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT * FROM [Import].[ImportDetails] WHERE [ImportId] = @ImportId AND [State] = 'Failed'";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ImportId", id);

                        using (var adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }

                return dataTable;
           
        }

        #endregion Raju

        #region ImportExcel

        public async Task<string> ImportExcel(ViewModels.Import importUserVm)
        {
            using (HttpClient httpClient = new HttpClient())
            {
                string connectionString = CommonConnection.DBConnection;
                ValidateImportInput(importUserVm);

                HttpResponseMessage response = await httpClient.GetAsync(importUserVm.Url);
                if (response.IsSuccessStatusCode)
                {
                    DataSet dataSet;
                    DataTable table;

                    System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

                    using (Stream stream = await response.Content.ReadAsStreamAsync())
                    {
                        ReadExcelSheet(out dataSet, out table, stream);

                        DataRow? heading = table.AsEnumerable().FirstOrDefault();
                        if (heading == null)
                            throw new DomainException("Invalid Column Names");
                        ValidateColumns(importUserVm, heading);

                        table.Columns.Add("State", typeof(string));
                        table.Columns.Add("Remarks", typeof(string));

                        DateTime creationTime = DateTime.UtcNow;
                        var refId = Guid.NewGuid();

                        ImportMasterData(importUserVm, creationTime, refId, connectionString);

                        int? failedcount = 0;
                        int? totalcount = 0;

                        if (string.Equals(importUserVm.Type, "user registration", StringComparison.OrdinalIgnoreCase))
                        {
                            (failedcount, totalcount) = await ProcessUserRegistration(connectionString, table, refId, failedcount, totalcount);
                        }
                        else if (string.Equals(importUserVm.Type, "pin details", StringComparison.OrdinalIgnoreCase))
                        {
                            ProcessPinDetails(connectionString, table, refId, ref failedcount, ref totalcount);
                        }
                        else
                        {
                            throw new DomainException("Unsupported import type");
                        }

                        var import = _importsContext.importEntities.Where(c => c.Id == refId).FirstOrDefault();
                        if (import != null)
                        {
                            import.FailedCount = failedcount;
                            import.TotalCount = totalcount;
                            import.State = "Completed";
                            _importsContext.importEntities.Update(import);
                            await _importsContext.SaveChangesAsync();
                        }
                    }
                }
                return "Upload SuccessFully";
            }
        }

        private void ProcessPinDetails(string connectionString, DataTable table, Guid refId, ref int? failedcount, ref int? totalcount)
        {
            var productsEntities = _importsContext.productsEntities.AsQueryable();

            var membernumbers = _importsContext.importDetailsEntities
                .Where(c => c.Type!.ToLower() == "pin details" && c.State!.ToLower() == "completed")
                .Select(c => new ImportMemberDto()
                {
                    MemberNumber = c.MemberNumber,
                    ProgramId = c.ProgramId.ToString()
                })
                .ToList();

            foreach (DataRow row in table.AsEnumerable().Skip(1))
            {
                string? remarks = null;
                remarks = ImportPinValidations(row, remarks ?? string.Empty, productsEntities, membernumbers);

                if (remarks == null)
                {
                    row.ItemArray[0] = row.ItemArray[0]?.ToString()?.Trim() ?? string.Empty;
                    row.ItemArray[1] = row.ItemArray[1]?.ToString()?.Trim() ?? string.Empty;
                    row.ItemArray[2] = row.ItemArray[2]?.ToString()?.Trim() ?? string.Empty;

                    row["State"] = "Completed";

                    var memberNumber = new ImportMemberDto()
                    {
                        MemberNumber = row.ItemArray[1]?.ToString()?.Trim() ?? string.Empty,
                        ProgramId = row.ItemArray[0]?.ToString()?.Trim() ?? string.Empty,
                    };

                    membernumbers.Add(memberNumber);
                    totalcount += 1;
                }
                else
                {
                    remarks = remarks.Trim(';');
                    row["State"] = "Failed";
                    failedcount += 1;
                    totalcount += 1;
                }
                row["Remarks"] = remarks ?? string.Empty;
            }

            SavePinImportDetails(connectionString, table, refId);
        }

        private async Task<(int? failedcount, int? totalcount)> ProcessUserRegistration(string connectionString, DataTable table, Guid refId, int? failedcount, int? totalcount)
        {
            var users = _importsContext.AspNetUsersEntities.AsQueryable();

            var configQuery = EnvConfiguration.GetENVConfiguration.config
                .Where(c => c.Name == CommonConstants.RegistrationProcess)
                .Select(c => c.ValueorJson)
                .FirstOrDefault();

            bool isAddressMandatory = false;

            if (!string.IsNullOrWhiteSpace(configQuery))
            {
                var res = JsonConvert.DeserializeObject<RegistrationProcess>(configQuery);
                if (res != null)
                {
                    isAddressMandatory = res.IsAddressRequiredWhileSignup;
                }
            }

            foreach (DataRow row in table.AsEnumerable().Skip(1))
            {
                string? remarks = null;
                remarks = ImportValidations(users, row, remarks ?? string.Empty, isAddressMandatory);

                if (remarks == null)
                {
                    row.ItemArray[0] = row.ItemArray[0]?.ToString()?.Trim() ?? string.Empty;
                    row.ItemArray[1] = row.ItemArray[1]?.ToString()?.Trim() ?? string.Empty;
                    row.ItemArray[2] = row.ItemArray[2]?.ToString()?.Trim() ?? string.Empty;
                    row.ItemArray[3] = row.ItemArray[3]?.ToString()?.Trim() ?? string.Empty;
                    row.ItemArray[4] = row.ItemArray[4]?.ToString()?.Trim() ?? string.Empty;
                    row.ItemArray[5] = row.ItemArray[5]?.ToString()?.Trim() ?? string.Empty;
                    row.ItemArray[6] = row.ItemArray[6]?.ToString()?.Trim() ?? string.Empty;
                    row.ItemArray[7] = row.ItemArray[7]?.ToString()?.Trim() ?? string.Empty;
                    row.ItemArray[8] = row.ItemArray[8]?.ToString()?.Trim() ?? string.Empty;
                    row.ItemArray[9] = row.ItemArray[9]?.ToString()?.Trim() ?? string.Empty;
                    row.ItemArray[10] = row.ItemArray[10]?.ToString()?.Trim() ?? string.Empty;
                    row.ItemArray[11] = row.ItemArray[11]?.ToString()?.Trim() ?? string.Empty;

                    row["State"] = "Completed";
                    totalcount += 1;
                }
                else
                {
                    remarks = remarks.Trim(';');
                    row["State"] = "Failed";
                    failedcount += 1;
                    totalcount += 1;
                }
                row["Remarks"] = remarks ?? string.Empty;
            }

            SaveImportAndImportDetails(connectionString, table, refId);

            UpdateImportMasterState(connectionString, refId, failedcount, totalcount);

            #region Servicebus code

            var publisher = _configuration.GetSection("CustomerImportExcel:ServiceBusPublisher").Value;
            var topic = _configuration.GetSection("CustomerImportExcel:ServiceBusTopic").Value;

            if (publisher != null && topic != null)
            {
                SBPublisher sender = new SBPublisher(_configuration, _logger, publisher, topic);
                await sender.SendMessage(refId);
            }

            #endregion Servicebus code
            return (failedcount, totalcount);
        }

        private static void ValidateColumns(ViewModels.Import importUserVm, DataRow heading)
        {
            List<string> excelColumnNames = heading.ItemArray
                                        .Where(name => name != null && !string.Equals(name.ToString(), "Remarks", StringComparison.OrdinalIgnoreCase))
                                        .Select(name => Convert.ToString(name)?.Trim() ?? string.Empty)
                                        .ToList();

            List<string> columnNames = new List<string>();

            if (string.Equals(importUserVm.Type, "pin details", StringComparison.OrdinalIgnoreCase))
            {
                columnNames = new List<string> { "ProgramId", "MemberNumber", "Pin" };
            }
            else if (string.Equals(importUserVm.Type, "user registration", StringComparison.OrdinalIgnoreCase))
            {
                columnNames = new List<string>
                    {
                        "First Name", "Last Name", "User Name", "Email", "Phone Code", "Phone Number",
                        "Country", "AddressLine1", "Town", "City", "State", "PostalCode"
                    };
            }
            else
            {
                throw new DomainException("Unsupported import type");
            }

            if (excelColumnNames.Except(columnNames).Any())
                throw new DomainException("Invalid Column Names");
        }

        private static void ReadExcelSheet(out DataSet dataSet, out DataTable table, Stream stream)
        {
            IExcelDataReader reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
            dataSet = reader.AsDataSet();
            table = dataSet.Tables[0];
        }

        private static void ValidateImportInput(ViewModels.Import importUserVm)
        {
            if (string.IsNullOrWhiteSpace(importUserVm.Url))
                throw new DomainException("Import URL is required.");

            string fileExtension = Path.GetExtension(importUserVm.Url);

            if (!string.Equals(fileExtension, ".xlsx", StringComparison.OrdinalIgnoreCase))
                throw new DomainException("Invalid file format, Please upload xlsx file");
        }

        public bool IsValidEmail(string email)
        {
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            Regex regex = new Regex(pattern);
            return regex.IsMatch(email);
        }

        #endregion ImportExcel

        #region private methods

        private async Task<string> UpdateExcelData(DataTable dataTable, string type)
        {
            bool isUserRegistration, isPinDetails;
            string blobUrls;
            ValidateExcelUpdateParameters(type, out isUserRegistration, out isPinDetails, out blobUrls);

            string filenamePrefix = isUserRegistration ? "Customers_" : "PinDetailes_";
            string filename = GenerateFilename(filenamePrefix);
            string secureTempDirectory = CreateSecureTempDirectory();

            string filepath = Path.Combine(secureTempDirectory, filename);

            byte[] excelData;
            using (var httpClient = new HttpClient())
            {
                excelData = await httpClient.GetByteArrayAsync(blobUrls);
            }

            using (var stream = new MemoryStream(excelData))
            {
                ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

                using (var package = new ExcelPackage(stream))
                {
                    var worksheet = package.Workbook.Worksheets.FirstOrDefault();
                    if (worksheet == null)
                        throw new InvalidOperationException("Excel file does not contain any worksheets.");

                    ClearWorksheet(worksheet);

                    int rowIdx = 2;

                    if (isUserRegistration)
                    {
                        FillUserRegistration(dataTable, worksheet, rowIdx);
                    }
                    else if (isPinDetails)
                    {
                        FillPinDetails(dataTable, worksheet, rowIdx);
                    }

                    _logger.Information($"Generated Excel filename: {filename}");
                    package.SaveAs(new FileInfo(filepath));
                }
            }

            string blobUrl = await UploadToBlobAsync(filename, filepath);
            TryDeleteTempFiles(secureTempDirectory, filepath);

            return blobUrl;
        }

        private void ValidateExcelUpdateParameters(string type, out bool isUserRegistration, out bool isPinDetails, out string blobUrls)
        {
            isUserRegistration = string.Equals(type, "user registration", StringComparison.OrdinalIgnoreCase);
            isPinDetails = string.Equals(type, "pin details", StringComparison.OrdinalIgnoreCase);
            if (!isUserRegistration && !isPinDetails)
                throw new ArgumentException($"Unsupported type: {type}");

            blobUrls = isUserRegistration
                ? _configuration.GetRequiredSection("DownLoadImportFormat").Value!
                : _configuration.GetRequiredSection("DownloadPinDetailsExcel").Value!;
            if (string.IsNullOrWhiteSpace(blobUrls))
                throw new ArgumentException("Blob URL configuration is missing or empty.");
        }

        private void TryDeleteTempFiles(string secureTempDirectory, string filepath)
        {
            try
            {
                File.Delete(filepath);
                Directory.Delete(secureTempDirectory);
            }
            catch
            {
                _logger.Warning($"Failed to delete temp files in {secureTempDirectory}");
            }
        }

        private static async Task<string> UploadToBlobAsync(string filename, string filepath)
        {
            CloudStorageAccount storageAccount = CloudStorageAccount.Parse(CommonConnection.StorageAccount);
            CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();
            CloudBlobContainer container = blobClient.GetContainerReference(CommonConnection.ContainerName);
            await container.CreateIfNotExistsAsync();

            CloudBlockBlob blob = container.GetBlockBlobReference(filename);
            using (var fileStream = new FileStream(filepath, FileMode.Open, FileAccess.Read))
            {
                await blob.UploadFromStreamAsync(fileStream);
            }

            string blobUrl = blob.Uri.ToString();
            return blobUrl;
        }

        private static void FillPinDetails(DataTable dataTable, ExcelWorksheet worksheet, int rowIdx)
        {
            foreach (DataRow dataRow in dataTable.Rows)
            {
                var programId = dataRow.Field<Guid?>("ProgramId")?.ToString() ?? string.Empty;
                worksheet.Cells[rowIdx, 1].Value = programId;
                worksheet.Cells[rowIdx, 2].Value = dataRow.Field<string>("MemberNumber") ?? string.Empty;
                worksheet.Cells[rowIdx, 3].Value = dataRow.Field<string>("Pin") ?? string.Empty;
                worksheet.Cells[rowIdx, 4].Value = dataRow.Field<string>("Remarks") ?? string.Empty;
                rowIdx++;
            }

        }

        private static void FillUserRegistration(DataTable dataTable, ExcelWorksheet worksheet, int rowIdx)
        {
            foreach (DataRow dataRow in dataTable.Rows)
            {
                worksheet.Cells[rowIdx, 1].Value = dataRow.Field<string>("FirstName") ?? string.Empty;
                worksheet.Cells[rowIdx, 2].Value = dataRow.Field<string>("LastName") ?? string.Empty;
                worksheet.Cells[rowIdx, 3].Value = dataRow.Field<string>("UserName") ?? string.Empty;
                worksheet.Cells[rowIdx, 4].Value = dataRow.Field<string>("Email") ?? string.Empty;
                worksheet.Cells[rowIdx, 5].Value = dataRow.Field<string>("PhoneCode") ?? string.Empty;
                worksheet.Cells[rowIdx, 6].Value = dataRow.Field<string>("PhoneNumber") ?? string.Empty;
                worksheet.Cells[rowIdx, 7].Value = dataRow.Field<string>("Country") ?? string.Empty;
                worksheet.Cells[rowIdx, 8].Value = dataRow.Field<string>("AddressLine1") ?? string.Empty;
                worksheet.Cells[rowIdx, 9].Value = dataRow.Field<string>("Town") ?? string.Empty;
                worksheet.Cells[rowIdx, 10].Value = dataRow.Field<string>("City") ?? string.Empty;
                worksheet.Cells[rowIdx, 11].Value = dataRow.Field<string>("CustomerState") ?? string.Empty;
                worksheet.Cells[rowIdx, 12].Value = dataRow.Field<string>("PostalCode") ?? string.Empty;
                worksheet.Cells[rowIdx, 13].Value = dataRow.Field<string>("Remarks") ?? string.Empty;
                rowIdx++;
            }

        }

        private static void ClearWorksheet(ExcelWorksheet worksheet)
        {
            for (int row = worksheet.Dimension.Start.Row + 1; row <= worksheet.Dimension.End.Row; row++)
            {
                for (int col = worksheet.Dimension.Start.Column; col <= worksheet.Dimension.End.Column; col++)
                {
                    worksheet.Cells[row, col].Value = null;
                }
            }
        }

        private static string CreateSecureTempDirectory()
        {
            string secureTempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Directory.CreateDirectory(secureTempDirectory);

            var directoryInfo = new DirectoryInfo(secureTempDirectory);
            directoryInfo.Attributes = FileAttributes.Directory | FileAttributes.Hidden;
            return secureTempDirectory;
        }

        private static string GenerateFilename(string filenamePrefix)
        {
            string ticksString = DateTime.Now.Ticks.ToString();
            string ticksSuffix = ticksString.Length > 9 ? ticksString.Remove(1, 8) : ticksString;
            string filename = $"{filenamePrefix}{ticksSuffix}.xlsx";
            return filename;
        }

        private static void SavePinImportDetails(string connectionString, DataTable table, Guid refId)
        {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    DataTable newTable = new DataTable();
                    newTable.Columns.Add("Id", typeof(Guid));
                    newTable.Columns.Add("RefId", typeof(Guid));
                    newTable.Columns.Add("Column0", typeof(string));
                    newTable.Columns.Add("Column1", typeof(string));
                    newTable.Columns.Add("BussinessName", typeof(string));
                    newTable.Columns.Add("Column2", typeof(string));
                    newTable.Columns.Add("Column3", typeof(string));
                    newTable.Columns.Add("Column4", typeof(string));
                    newTable.Columns.Add("Country", typeof(string));
                    newTable.Columns.Add("IsBussiness", typeof(string));
                    newTable.Columns.Add("Remarks", typeof(string));
                    newTable.Columns.Add("State", typeof(string));
                    newTable.Columns.Add("SystemRemarks", typeof(string));
                    newTable.Columns.Add("PhoneCode", typeof(string));
                    newTable.Columns.Add("AddressLine1", typeof(string));
                    newTable.Columns.Add("Town", typeof(string));
                    newTable.Columns.Add("City", typeof(string));
                    newTable.Columns.Add("CustomerState", typeof(string));
                    newTable.Columns.Add("PostalCode", typeof(string));
                    newTable.Columns.Add("ProgramId", typeof(Guid));
                    newTable.Columns.Add("MemberNumber", typeof(string));
                    newTable.Columns.Add("Pin", typeof(string));
                    newTable.Columns.Add("Type", typeof(string));

                    foreach (DataRow row in table.AsEnumerable().Skip(1))
                    {
                        DataRow newRow = newTable.NewRow();
                        newRow["Id"] = Guid.NewGuid();
                        newRow["RefId"] = refId;
                        newRow["Column0"] = null;
                        newRow["Column1"] = null;
                        newRow["BussinessName"] = null;
                        newRow["Column2"] = null;
                        newRow["Column3"] = null;
                        newRow["Column4"] = null;
                        newRow["IsBussiness"] = false;
                        newRow["Remarks"] = row["Remarks"];
                        newRow["State"] = row["State"];
                        newRow["PhoneCode"] = null;
                        newRow["SystemRemarks"] = null;
                        newRow["Country"] = null;
                        newRow["AddressLine1"] = null;
                        newRow["Town"] = null;
                        newRow["City"] = null;
                        newRow["CustomerState"] = null;
                        newRow["PostalCode"] = null;
                    Guid programId = Guid.Empty;
                    if (row["Column0"] != DBNull.Value && Guid.TryParse(row["Column0"].ToString(), out Guid parsedId))
                    {
                        programId = parsedId;
                    }
                    newRow["ProgramId"] = programId;
                    newRow["MemberNumber"] = row["Column1"];
                        newRow["Pin"] = row["Column2"];
                        newRow["Type"] = "Pin Details";
                        newTable.Rows.Add(newRow);
                    }

                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                    {
                        bulkCopy.DestinationTableName = "Import.ImportDetails";
                        bulkCopy.WriteToServer(newTable);
                    }
                    connection.Close();
                }
            
        }

       
        private static string ImportPinValidations(DataRow row, string remarks, IQueryable<ProductsEntity>? productsEntities, List<ImportMemberDto> membernumbers)
        {
            string programId = GetSafeValue(row);
            string memberNumber = row.ItemArray.Length > 1 ? row.ItemArray[1]?.ToString()?.Trim() ?? string.Empty : string.Empty;
            string pin = row.ItemArray.Length > 2 ? row.ItemArray[2]?.ToString()?.Trim() ?? string.Empty : string.Empty;

            remarks = IsInvalidProgramId(remarks, productsEntities, programId);
            remarks = IsDuplicateMember(remarks, membernumbers, programId, memberNumber);
            remarks = IsInvalidpin(remarks, pin);

            return remarks;
        }

        private static string IsInvalidpin(string remarks, string pin)
        {
            if (string.IsNullOrEmpty(pin))
            {
                if (string.IsNullOrWhiteSpace(remarks))
                    remarks = "Pin is Mandatory";
                else
                    remarks += "; Pin is Mandatory";
            }
            else if (!pin.All(char.IsDigit))
            {
                if (string.IsNullOrWhiteSpace(remarks))
                    remarks = "Invalid Pin";
                else
                    remarks += "; Invalid Pin";
            }

            return remarks;
        }

        private static string IsDuplicateMember(string remarks, List<ImportMemberDto> membernumbers, string programId, string memberNumber)
        {
            if (string.IsNullOrEmpty(memberNumber))
            {
                remarks = AddMissingMemberNumberRemark(remarks);
            }
            else
            {
                remarks = AddInvalidMemberNumberRemark(remarks, memberNumber);
                remarks = AddDuplicateMemberRemark(remarks, membernumbers, programId, memberNumber);
            }

            return remarks;
        }

        private static string AddDuplicateMemberRemark(string remarks, List<ImportMemberDto> membernumbers, string programId, string memberNumber)
        {
            if (!string.IsNullOrEmpty(programId) && membernumbers != null)
            {
                bool exists = membernumbers.Any(c =>
                    string.Equals(c.ProgramId, programId, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(c.MemberNumber, memberNumber, StringComparison.OrdinalIgnoreCase));

                if (exists)
                {
                    if (string.IsNullOrWhiteSpace(remarks))
                        remarks = "MemberNumber Already exist";
                    else
                        remarks += "; MemberNumber Already exist";
                }
            }

            return remarks;
        }

        private static string AddInvalidMemberNumberRemark(string remarks, string memberNumber)
        {
            if (!memberNumber.All(char.IsDigit))
            {
                if (string.IsNullOrWhiteSpace(remarks))
                    remarks = "Invalid MemberNumber";
                else
                    remarks += "; Invalid MemberNumber";
            }

            return remarks;
        }

        private static string AddMissingMemberNumberRemark(string remarks)
        {
            if (string.IsNullOrWhiteSpace(remarks))
                remarks = "MemberNumber is Mandatory";
            else
                remarks += "; MemberNumber is Mandatory";
            return remarks;
        }

        private static string IsInvalidProgramId(string remarks, IQueryable<ProductsEntity>? productsEntities, string programId)
        {
            if (string.IsNullOrEmpty(programId))
            {
                if (string.IsNullOrWhiteSpace(remarks))
                    remarks = "ProgramId is Mandatory";
                else
                    remarks += "; ProgramId is Mandatory";
            }
            else
            {
                bool isValidProgramId = productsEntities != null && productsEntities.Any(c =>
                    !string.IsNullOrEmpty(c.ProviderId) &&
                    string.Equals(c.ProviderId, programId, StringComparison.OrdinalIgnoreCase));

                if (!isValidProgramId)
                {
                    if (string.IsNullOrWhiteSpace(remarks))
                        remarks = "Invalid ProgramId";
                    else
                        remarks += "; Invalid ProgramId";
                }
            }

            return remarks;
        }

        private static string GetSafeValue(DataRow row)
        {
            return row.ItemArray.Length > 0 ? row.ItemArray[0]?.ToString()?.Trim() ?? string.Empty : string.Empty;
        }

        private void ImportMasterData(ViewModels.Import importEmployees, DateTime creationTime, Guid refId, string connectionString)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO Import.Import VALUES(@id, @filePath, @fileName, @totalCount, @failedCount,  @state, @remarks, @creatdBy,@createdDate,@Type)", conn))
                {
                    cmd.Parameters.AddWithValue("@id", refId);
                    cmd.Parameters.AddWithValue("@filePath", importEmployees.Url);
                    cmd.Parameters.AddWithValue("@fileName", importEmployees.FileName);
                    cmd.Parameters.AddWithValue("@totalCount", 0);
                    cmd.Parameters.AddWithValue("@failedCount", 0);
                    cmd.Parameters.AddWithValue("@creatdBy", importEmployees.CreatedBy);
                    cmd.Parameters.AddWithValue("@state", "In Progress");
                    cmd.Parameters.AddWithValue("@remarks", DBNull.Value);
                    cmd.Parameters.AddWithValue("@createdDate", creationTime);
                    cmd.Parameters.AddWithValue("@Type", importEmployees.Type);
                    cmd.ExecuteNonQuery();
                }

                conn.Close();
                _logger.Information("Insert Into Import Table Execution Completed");
            }
        }

        private string ImportValidations(IQueryable<AspNetUsersEntity> users, DataRow row, string remarks, bool isAddressMandatory)
        {
            string GetStringSafe(int index) =>
                   (row.ItemArray.Length > index ? row.ItemArray[index]?.ToString()?.Trim() : null) ?? string.Empty;


            string firstName = GetStringSafe(0);
            string lastName = GetStringSafe(1);
            string userName = GetStringSafe(2);
            string email = GetStringSafe(3);
            string phoneCode = GetStringSafe(4);
            string phoneNumber = GetStringSafe(5);
            string country = GetStringSafe(6);
            string town = GetStringSafe(8);
            string city = GetStringSafe(9);
            string state = GetStringSafe(10);
            string postalCode = GetStringSafe(11);

            if (string.IsNullOrEmpty(firstName))
                remarks = string.Join("; ", remarks, "First Name is Mandatory");

            if (string.IsNullOrEmpty(lastName))
                remarks = string.Join("; ", remarks, "Last Name is Mandatory");

            remarks = ValidateUserName(users, remarks, userName);
            remarks = ValidateEmail(users, remarks, email);
            remarks = ValidatePhoneNumber(remarks, phoneCode, phoneNumber);

            remarks = ValidateCountry(remarks, country);

            if (isAddressMandatory)
            {
                if (string.IsNullOrEmpty(GetStringSafe(7)))
                {
                    remarks = string.Join("; ", remarks, "AddressLine1 is Mandatory");
                }

                remarks = ValidateTown(remarks, town);
                remarks = ValidateAddress(remarks, city, state, postalCode);
            }

            return remarks;
        }

        private static string ValidateAddress(string remarks, string city, string state, string postalCode)
        {
            if (string.IsNullOrEmpty(city))
            {
                remarks = string.Join("; ", remarks, "City is Mandatory");
            }

            if (string.IsNullOrEmpty(state))
            {
                remarks = string.Join("; ", remarks, "State is Mandatory");
            }

            if (string.IsNullOrEmpty(postalCode))
            {
                remarks = string.Join("; ", remarks, "PostalCode is Mandatory");
            }

            return remarks;
        }

        private string ValidateTown(string remarks, string town)
        {
            if (string.IsNullOrEmpty(town))
            {
                remarks = string.Join("; ", remarks, "Town is Mandatory");
            }
            else if (!_importsContext.towns.Any(t => string.Equals(t.Town, town, StringComparison.OrdinalIgnoreCase)))
            {
                remarks = string.Join("; ", remarks, "Invalid Town");
            }

            return remarks;
        }

        private string ValidateCountry(string remarks, string country)
        {
            if (string.IsNullOrEmpty(country))
            {
                remarks = string.Join("; ", remarks, "Country is Mandatory");
            }
            else if (!_importsContext.countries.Any(c => string.Equals(c.Name, country, StringComparison.OrdinalIgnoreCase)))
            {
                remarks = string.Join("; ", remarks, "Invalid Country");
            }

            return remarks;
        }

        private static string ValidatePhoneNumber(string remarks, string phoneCode, string phoneNumber)
        {
            if (string.IsNullOrEmpty(phoneNumber))
            {
                remarks = string.Join("; ", remarks, "Phone Number is Mandatory");
            }
            else if (phoneNumber.Any(char.IsLetter))
            {
                remarks = string.Join("; ", remarks, "Invalid Phone Number");
            }

            if (string.IsNullOrEmpty(phoneCode))
            {
                remarks = string.Join("; ", remarks, "Phone Code is Mandatory");
            }

            return remarks;
        }

        private string ValidateEmail(IQueryable<AspNetUsersEntity> users, string remarks, string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                remarks = string.Join("; ", remarks, "Email is Mandatory");
            }
            else if (users != null && users.Any(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)))
            {
                remarks = string.Join("; ", remarks, "Email already exists");
            }
            else if (!IsValidEmail(email))
            {
                remarks = string.Join("; ", remarks, "Invalid Email");
            }

            return remarks;
        }

        private static string ValidateUserName(IQueryable<AspNetUsersEntity> users, string remarks, string userName)
        {
            if (string.IsNullOrEmpty(userName))
            {
                remarks = string.Join("; ", remarks, "UserName is Mandatory");
            }
            else if (users != null && users.Any(u => string.Equals(u.UserName, userName, StringComparison.OrdinalIgnoreCase)))
            {
                remarks = string.Join("; ", remarks, "UserName already exists");
            }

            return remarks;
        }

        private static void SaveImportAndImportDetails(string connectionString, DataTable table, Guid refId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                DataTable newTable = new DataTable();
                newTable.Columns.Add("Id", typeof(Guid));
                newTable.Columns.Add("RefId", typeof(Guid));
                newTable.Columns.Add("Column0", typeof(string));
                newTable.Columns.Add("Column1", typeof(string));
                newTable.Columns.Add("BussinessName", typeof(string));
                newTable.Columns.Add("Column2", typeof(string));
                newTable.Columns.Add("Column3", typeof(string));
                newTable.Columns.Add("Column4", typeof(string));
                newTable.Columns.Add("Country", typeof(string));
                newTable.Columns.Add("IsBussiness", typeof(string));
                newTable.Columns.Add("Remarks", typeof(string));
                newTable.Columns.Add("State", typeof(string));
                newTable.Columns.Add("SystemRemarks", typeof(string));
                newTable.Columns.Add("PhoneCode", typeof(string));
                newTable.Columns.Add("AddressLine1", typeof(string));
                newTable.Columns.Add("Town", typeof(string));
                newTable.Columns.Add("City", typeof(string));
                newTable.Columns.Add("CustomerState", typeof(string));
                newTable.Columns.Add("PostalCode", typeof(string));
                newTable.Columns.Add("ProgramId", typeof(Guid));
                newTable.Columns.Add("MemberNumber", typeof(string));
                newTable.Columns.Add("Pin", typeof(string));
                newTable.Columns.Add("Type", typeof(string));
                foreach (DataRow row in table.AsEnumerable().Skip(1))
                {
                    DataRow newRow = newTable.NewRow();
                    newRow["Id"] = Guid.NewGuid();
                    newRow["RefId"] = refId;
                    newRow["Column0"] = row["Column0"];
                    newRow["Column1"] = row["Column1"];
                    newRow["BussinessName"] = null;
                    newRow["Column2"] = row["Column2"];
                    newRow["Column3"] = row["Column3"];
                    newRow["Column4"] = row["Column5"];
                    newRow["IsBussiness"] = false;
                    newRow["Remarks"] = row["Remarks"];
                    newRow["State"] = row["State"];
                    newRow["PhoneCode"] = row["Column4"];
                    newRow["SystemRemarks"] = null;
                    newRow["Country"] = row["Column6"];
                    newRow["AddressLine1"] = row["Column7"];
                    newRow["Town"] = row["Column8"];
                    newRow["City"] = row["Column9"];
                    newRow["CustomerState"] = row["Column10"];
                    newRow["PostalCode"] = row["Column11"];
                    newRow["ProgramId"] = Guid.Empty;
                    newRow["MemberNumber"] = null;
                    newRow["Pin"] = null;
                    newRow["Type"] = "User Registration";
                    newTable.Rows.Add(newRow);
                }

                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                {
                    bulkCopy.DestinationTableName = "Import.ImportDetails";
                    bulkCopy.WriteToServer(newTable);
                }
                connection.Close();
            }
        }

        private static void UpdateImportMasterState(string connectionString, Guid refId, int? failedcount, int? totalcount)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                    conn.Open();

                    string importUpdateQuery = $"UPDATE Import.Import SET State='Completed',FailedCount=@FailedCount,TotalCount=@TotalCount WHERE Id=@RefId";
                    using (SqlCommand cmd = new SqlCommand(importUpdateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@FailedCount", failedcount);
                        cmd.Parameters.AddWithValue("@TotalCount", totalcount);
                        cmd.Parameters.AddWithValue("@RefId", refId);
                        cmd.ExecuteNonQuery();
                    }
                
            }
        }

        #endregion private methods

    }
}