using Azure.Storage.Blobs;
using Core.API.Modules.AML.Models;
using Core.API.Modules.Common.ViewModel;
using Core.API.Modules.Customer.ViewModels;
using Core.API.Modules.Kyc.Entites;
using Core.API.Modules.Kyc.Entities;
using Core.API.Modules.Kyc.ViewModel;
using Core.API.Modules.Memberships.ViewModel;
using Core.API.Modules.Transaction.View_Model;
using Google.Rpc;
using k8s;
using Kendo.Mvc.Extensions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Controllers.Common;
using NeoBankContainers.Services.Core.API.Modules.Common.Infra;
using NeoBankContainers.Services.Core.API.Modules.Common.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Customer.Context;
using NeoBankContainers.Services.Core.API.Modules.Customer.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.Kyc.Context;
using NeoBankContainers.Services.Core.API.Modules.Kyc.Entites;
using NeoBankContainers.Services.Core.API.Modules.Kyc.Entities;
using NeoBankContainers.Services.Core.API.Modules.Kyc.Infra;
using NeoBankContainers.Services.Core.API.Modules.Kyc.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Modules.Transaction.View_Model;

//using NeoBankContainers.Services.Core.API.Modules.Modules.Transaction.View_Model;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Context;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Infra;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Context;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Infra;
using Nethereum.ABI.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Ocsp;
using RestSharp;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Bmp;
using SixLabors.ImageSharp.Formats.Gif;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;




using System.Data;
using System.Globalization;

//using System.Drawing;
//using System.Drawing.Imaging;
using System.IO.Compression;
using System.Management;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Yellowblock.OtherParties.ViewModels;
using Yellowblock.Utils;
using Yellowblock.Utils.Infrastructure.Exceptions;
using static Yellowblock.Utils.CoinApiGeckoCache;
using static Yellowblock.Utils.ComissionCalculation;
using BankDetails = Core.API.Modules.Kyc.ViewModel.BankDetails;
using ILogger = Serilog.ILogger;
using WithdrawalGas = NeoBankContainers.Services.Core.API.Modules.Modules.Transaction.View_Model.WithdrawalGas;

namespace NeoBankContainers.Services.Core.API.Modules.Kyc.AppilicationService
{
    public class KycAppilicationService : IKycAppilicationService
    {
        private readonly KycContext _kycContext;
        private readonly ILogger _logger;
        private readonly IConfiguration _configuration;
        private static readonly string SUMSUB_SECRET_KEY = CommonConnection.SUMSUB_SECRET_KEY;
        private static readonly string SUMSUB_APP_TOKEN = CommonConnection.SUMSUB_APP_TOKEN;
        private static readonly string SUMSUB_TEST_BASE_URL = CommonConnection.SUMSUB_TEST_BASE_URL;

        public KycAppilicationService(KycContext kycContext, IConfiguration configuration, ILogger logger)
        {
            _kycContext = kycContext;
            _logger = logger;
            _configuration = configuration;
        }


        private readonly AuditLogInsertion _auditLogInsertion = new();
        readonly EmailClient emailClient = new();
        private readonly AuditlogInfo _auditlogInfo = new();
        private readonly NewCommissionCalculation _newCommissionCalculation = new();
        #region Used

        public async Task<string> SaveKYC(KycDetails kyc, Guid customerId)
        {
            _logger.Verbose(LoggerMessages.SaveKyc_Execution_Started_In_Service, kyc);
            _logger.Debug(LoggerMessages.SaveKyc_Retrieved, kyc);
            DecrptUpdateKyc(kyc);

            var userDetails = await (from customer in _kycContext.membershipEntities
                                     from profile in _kycContext.UserProfiles.Where(u => u.ExternalUserId == customer.Id || u.ExternalUserId == customer.UserId).DefaultIfEmpty()
                                     where customer.Id == customerId
                                     select new { customer, profile }).FirstOrDefaultAsync();


            if (userDetails != null)
            {
                if (userDetails.customer.Role == "Employee" && userDetails.customer.KYCState == null)
                {
                    userDetails.customer.KYCState = "Submitted";
                }
                var customerData = userDetails.customer;
                customerData.FirstName = kyc.FirstName;
                customerData.LastName = kyc.LastName;
                customerData.FullName = customerData.FirstName + " " + customerData.LastName;
                customerData.Email = kyc.Email;
                customerData.PhoneNo = kyc.PhoneNo;
                customerData.PhoneCode = kyc.PhoneCode;
                customerData.Gender = kyc.Gender;
                _kycContext.membershipEntities.Update(customerData);

                var address = await _kycContext.AddressEntities.Where(x => x.CustomerId == customerId).FirstOrDefaultAsync();
                if (userDetails.profile == null)
                {
                    UserProfile userProfile = new();
                    userProfile = FillInsertUserProfileDetails(kyc, userDetails.customer, userProfile);
                    _kycContext.UserProfiles.Add(userProfile);

                    if (kyc.AddressDetails != null && address == null)
                    {
                        AddressEntity addressEntity = new();
                        FillInsertAddressDetails(kyc, customerId, addressEntity);
                        _kycContext.AddressEntities.Add(addressEntity);
                    }
                }
                else
                {
                    var profileDetails = userDetails.profile;
                    profileDetails = FillUpdateKycUserProfile(kyc, profileDetails);
                    _kycContext.UserProfiles.Update(profileDetails);
                    //var address = await _kycContext.AddressEntities.Where(x => x.CustomerId == customerId).FirstOrDefaultAsync();
                    if (kyc.AddressDetails != null && address != null)
                    {
                        address.State = kyc.AddressDetails.State;
                        address.City = kyc.AddressDetails.City;
                        address.AddressLine1 = kyc.AddressDetails.Line1;
                        address.AddressLine2 = kyc.AddressDetails.Line2;
                        address.PostalCode = kyc.AddressDetails.PostalCode;
                        //  address.PhoneCode = AesEncryptDecrypt.DecryptString(kyc.AddressDetails.PhoneCode);
                        // address.PhoneNumber = AesEncryptDecrypt.DecryptString(kyc.AddressDetails.PhoneNumber);
                        // address.Email = AesEncryptDecrypt.DecryptString(kyc.AddressDetails.Email);

                        _kycContext.AddressEntities.Update(address);
                    }
                }


                var applicationName = EnvConfiguration.GetENVConfiguration.config.Where(c => c.Name == "Application Name").Select(c => c.ValueorJson).FirstOrDefault();


                await _kycContext.SaveChangesAsync();
                _ = Task.Run(() => _auditlogInfo.AuditlogEvent(customerId, KycConstants.KYC, kyc.Metadata ?? string.Empty, _logger, _configuration));
            }

            _logger.Information(LoggerMessages.SaveKYB_Execution_Completed_In_Service);
            return KycConstants.CustomerKycDetails;
        }

        private static void FillInsertAddressDetails(KycDetails kyc, Guid customerId, AddressEntity addressEntity)
        {
            addressEntity.Id = Guid.NewGuid();
            addressEntity.CustomerId = customerId;
            addressEntity.Country = kyc.AddressDetails?.Country;
            addressEntity.State = kyc.AddressDetails?.State;
            addressEntity.City = kyc.AddressDetails?.City;
            addressEntity.AddressLine1 = kyc.AddressDetails?.Line1;
            addressEntity.AddressLine2 = kyc.AddressDetails?.Line2;
            addressEntity.PostalCode = kyc.AddressDetails?.PostalCode;
            //  addressEntity.PhoneNumber = AesEncryptDecrypt.DecryptString(kyc.AddressDetails?.PhoneNumber);
            //   addressEntity.Email = AesEncryptDecrypt.DecryptString(kyc.AddressDetails?.Email);
            addressEntity.IsDefault = true;
            addressEntity.CreatedDate = DateTime.UtcNow;
            addressEntity.ModifiedDate = null;
            addressEntity.ModifiedBy = null;
            addressEntity.CreatedBy = kyc.FirstName;
            // addressEntity.PhoneCode = AesEncryptDecrypt.DecryptString(kyc.AddressDetails.PhoneCode);
            addressEntity.IsDummyAddress = false;
            addressEntity.KycId = null;
            addressEntity.AddressType = null;
            addressEntity.FavoriteName = kyc.FirstName;
            addressEntity.AddressType = KycConstants.ResidentialAddress;
        }

        public static bool IsBase64(string base64)
        {
            if (string.IsNullOrWhiteSpace(base64)) return false;

            Convert.FromBase64String(base64);
            return true;
        }

        public async Task<KycDetails> UpdateKYC(KycDetails kyc)
        {
            _logger.Verbose(LoggerMessages.UpdateKyc_Execution_Completed_In_Service, kyc);
            _logger.Debug(LoggerMessages.Validating_UpdateKyc, kyc);

            DecrptUpdateKyc(kyc);

            var userDetails = await _kycContext.UserProfiles
                .Where(x => x.Id == kyc.Id)
                .FirstOrDefaultAsync();

            if (userDetails != null)
            {
                userDetails = FillUpdateKycDetails(kyc, userDetails);

                var customer = await _kycContext.membershipEntities
                    .Where(x => x.UserId == userDetails.ExternalUserId || x.Id == userDetails.ExternalUserId)
                    .FirstOrDefaultAsync();

                if (customer != null)
                {
                    var customerAddress = await _kycContext.AddressEntities
                        .Where(x => x.CustomerId == customer.Id && x.IsDefault == true)
                        .FirstOrDefaultAsync();
                    if (customerAddress != null)
                    {
                        if (kyc.AddressDetails != null && customerAddress != null)
                        {
                            customerAddress.State = kyc.AddressDetails.State;
                            customerAddress.City = kyc.AddressDetails.City;
                            customerAddress.AddressLine1 = kyc.AddressDetails.Line1;
                            customerAddress.AddressLine2 = kyc.AddressDetails.Line2;
                            customerAddress.PostalCode = kyc.AddressDetails.PostalCode;
                            _kycContext.AddressEntities.Update(customerAddress);
                        }


                    }

                    customer.FirstName = kyc.FirstName;
                    customer.LastName = kyc.LastName;
                    customer.FullName = customer.FirstName + " " + customer.LastName;
                    customer.DOB = kyc.Dob;
                    customer.Gender = kyc.Gender;
                    customer.CreatedDate = DateTime.UtcNow;

                    var registrationJson = GetConfiguration("Registration Process");
                    var res = JsonConvert.DeserializeObject<RegistrationProcess>(registrationJson);

                    if (res != null && res.kycType == "Manual" && customer.KYCState == "Approved")
                    {
                        customer.KYCState = "Pending";
                    }

                    _kycContext.membershipEntities.Update(customer);
                }

                userDetails.CreatedDate = DateTime.UtcNow;
                _kycContext.UserProfiles.Update(userDetails);

                await _kycContext.SaveChangesAsync();
            }

            _logger.Information(LoggerMessages.UpdateKyc_Execution_Completed_In_Service, kyc);
            EncryptUpdateKyc(kyc);

            return kyc;
        }

        private static void DecrptUpdateKyc(KycDetails kyc)
        {
            if (kyc == null)
                return;

            if (kyc.AddressDetails != null)
            {
                kyc.Email = !string.IsNullOrEmpty(kyc.Email) ? AesEncryptDecrypt.DecryptString(kyc.Email) : null;
                kyc.PhoneNo = !string.IsNullOrEmpty(kyc.PhoneNo) ? AesEncryptDecrypt.DecryptString(kyc.PhoneNo) : null;
                kyc.PhoneCode = !string.IsNullOrEmpty(kyc.PhoneCode) ? AesEncryptDecrypt.DecryptString(kyc.PhoneCode) : null;
                kyc.AddressDetails.PostalCode = !string.IsNullOrEmpty(kyc.AddressDetails.PostalCode) ? AesEncryptDecrypt.DecryptString(kyc.AddressDetails.PostalCode) : null;
            }

            kyc.DocNumber = !string.IsNullOrEmpty(kyc.DocNumber) ? AesEncryptDecrypt.DecryptString(kyc.DocNumber) : null;
        }


        private static void EncryptUpdateKyc(KycDetails kyc)
        {
            //if (kyc.AddressDetails != null)
            //{
            //    kyc.AddressDetails.Email = kyc.AddressDetails.Email != null ? AesEncryptDecrypt.EncryptString(kyc.AddressDetails.Email) : null;
            //    kyc.AddressDetails.PhoneNumber = kyc.AddressDetails.PhoneNumber != null ? AesEncryptDecrypt.EncryptString(kyc.AddressDetails.PhoneNumber) : null;
            //    kyc.AddressDetails.PhoneCode = kyc.AddressDetails.PhoneCode != null ? AesEncryptDecrypt.EncryptString(kyc.AddressDetails.PhoneCode) : null;
            //    kyc.AddressDetails.PostalCode = kyc.AddressDetails.PostalCode != null ? AesEncryptDecrypt.EncryptString(kyc.AddressDetails.PostalCode) : null;
            //}

            kyc.DocNumber = kyc.DocNumber != null ? AesEncryptDecrypt.EncryptString(kyc.DocNumber) : null;
        }



        public async Task<CustomerKyc> KycDetails(Guid customerId)
        {
            _logger.Verbose(LoggerMessages.KycDetails_Execution_Started_In_Service, customerId);
            _logger.Debug(LoggerMessages.Retrieve_KycDetails_With_Id, customerId);
            CustomerKyc kycDetails = new();
            Addresses addressDetails = new();

            var customer = await _kycContext.membershipEntities
                .Where(x => x.Id == customerId)
                .FirstOrDefaultAsync();
            if (customer != null)
            {
                var userProfile = await _kycContext.UserProfiles
                    .Where(x => x.ExternalUserId == customer.Id || x.ExternalUserId == customer.UserId)
                    .FirstOrDefaultAsync();

                var customerAddress = await _kycContext.AddressEntities
                    .Where(x => x.CustomerId == customer.Id && x.IsDefault == true)
                    .FirstOrDefaultAsync();
                if (!string.Equals(customer.AccountType, KycConstants.Business, StringComparison.OrdinalIgnoreCase))
                {

                    kycDetails = FillKycDetails(kycDetails, userProfile, customer, customerAddress);
                }
            }

            var encrypteddocnumber = EncryptUserEmailAndPhoneNoCodePostelCode(
                kycDetails.DocNumber);


            kycDetails.DocNumber = encrypteddocnumber;

            _logger.Information(LoggerMessages.KycDetails_Execution_Completed);
            return kycDetails;
        }

        public async Task<List<CustomerKycDocument>> SaveKYCDocuments(List<CustomerKycDocument> documents, Guid customerId)
        {
            if (documents == null || documents.Count == 0)
            {
                _logger.Warning("No documents provided for KYC saving.");
                return new List<CustomerKycDocument>();
            }

            _logger.Verbose(LoggerMessages.SaveKycDocments_Execution_Started_In_Service, documents);
            _logger.Debug(LoggerMessages.Validating_SaveKycDocments, documents);

            DecryptCustomerDocumentTypes(documents);

            var customer = await _kycContext.membershipEntities.FirstOrDefaultAsync(x => x.Id == customerId);
            if (customer == null)
            {
                _logger.Warning($"Customer with ID {customerId} not found.");
                return documents;
            }
            var userprofile = await _kycContext.UserProfiles.FirstOrDefaultAsync(x => x.ExternalUserId == customer.UserId || x.ExternalUserId == customer.Id);
            await InsertKycDocumentsAsync(documents, customer, userprofile.DocumentNumber);
            await UpdateKycLevelAsync(customer, 2, KycConstants.Personal);

            await _kycContext.SaveChangesAsync();

            _logger.Information(LoggerMessages.SaveKycDocments_Execution_Completed_In_Service);

            return documents;
        }

        private static void DecryptCustomerDocumentTypes(List<CustomerKycDocument> documents)
        {
            foreach (var doc in documents)
            {
                if (!string.IsNullOrWhiteSpace(doc.DocumentType))
                {
                    doc.DocumentType = AesEncryptDecrypt.DecryptString(doc.DocumentType);
                }
            }
        }
        private async Task InsertKycDocumentsInUpdate(List<KycDocument> documents, CustomerEntity customer, string docNo)
        {
            // ✅ 1) ID Documents (Front/Back/Signature etc.)
            var idTypeDocuments = documents.Select(doc => new CustomerIdTypesEntity
            {
                Id = Guid.NewGuid(),
                UserId = customer.UserId,
                IdType = AesEncryptDecrypt.DecryptString(doc.DocumentType),
                ProfilePicFront = doc.FrontImage,
                HandHoldCardImage = doc.HandHoldingImage,
                BackDocImage = doc.BackDocImage,
                Signature = doc.SingatureImage,
                ProfileImage = null,
                Recorder = 1,
                IsDefault = true,
                IdNumber = doc.Number,
                DocExpiryDate = doc.ExpiryDate,
                DocIssueDate = doc.DocIssueDate,
                DocUploadedDate = DateTime.UtcNow
            })
                .ToList();

            // ✅ 2) Selfie Documents (Only if selfie image exists)
            var selfieDocuments = documents
                .Where(doc => !string.IsNullOrEmpty(doc.SelfieImage))
                .Select(doc => new CustomerIdTypesEntity
                {
                    Id = Guid.NewGuid(),
                    UserId = customer.UserId,
                    IdType = "SELFIE",
                    ProfilePicFront = null,
                    HandHoldCardImage = null,
                    BackDocImage = null,
                    Signature = null,
                    Url = doc.SelfieImage,
                    ProfileImage = doc.SelfieImage,
                    Recorder = 1,
                    IsDefault = true, // Selfie should not be default ID document
                    IdNumber = null,
                    DocExpiryDate = null,
                    DocIssueDate = null,
                    DocUploadedDate = DateTime.UtcNow
                })
                .ToList();

            var allDocuments = idTypeDocuments.Concat(selfieDocuments).ToList();
            await _kycContext.CustomerIdTypesEntities.AddRangeAsync(allDocuments);
        }
        private async Task InsertKycDocumentsAsync(List<CustomerKycDocument> documents, CustomerEntity customer, string docNo)
        {
            // ✅ 1) ID Documents (Front/Back/Signature etc.)
            var idTypeDocuments = documents.Select(doc => new CustomerIdTypesEntity
            {
                Id = Guid.NewGuid(),
                UserId = customer.UserId,
                IdType = doc.DocumentType,
                ProfilePicFront = doc.FrontImage,
                HandHoldCardImage = doc.HandHoldingImage,
                BackDocImage = doc.BackDocImage,
                Signature = doc.SingatureImage,
                ProfileImage = null,
                Recorder = 1,
                IsDefault = true,
                IdNumber = doc.Number,
                DocExpiryDate = doc.ExpiryDate,
                DocIssueDate = doc.DocIssueDate,
                DocUploadedDate = DateTime.UtcNow
            })
                .ToList();

            // ✅ 2) Selfie Documents (Only if selfie image exists)
            var selfieDocuments = documents
                .Where(doc => !string.IsNullOrEmpty(doc.SelfieImage))
                .Select(doc => new CustomerIdTypesEntity
                {
                    Id = Guid.NewGuid(),
                    UserId = customer.UserId,
                    IdType = "SELFIE",
                    ProfilePicFront = null,
                    HandHoldCardImage = null,
                    BackDocImage = null,
                    Signature = null,
                    Url = doc.SelfieImage,
                    ProfileImage = doc.SelfieImage,
                    Recorder = 1,
                    IsDefault = true, // Selfie should not be default ID document
                    IdNumber = null,
                    DocExpiryDate = null,
                    DocIssueDate = null,
                    DocUploadedDate = DateTime.UtcNow
                })
                .ToList();

            var allDocuments = idTypeDocuments.Concat(selfieDocuments).ToList();
            await _kycContext.CustomerIdTypesEntities.AddRangeAsync(allDocuments);
        }

        private async Task UpdateKycLevelAsync(CustomerEntity customer, int stepNo, string accountType)
        {
            // customer.KYCState = KycConstants.Draft;
            customer.CustomerSteps = stepNo;

            var kycLevel = await _kycContext.KYCLevelEntities
                .Where(x => !string.IsNullOrEmpty(x.Type) && x.Type.ToLower() == accountType.ToLower() && x.Level == stepNo)
                .Select(x => x.Name)
                .FirstOrDefaultAsync();

            customer.KycLevel = kycLevel;

            _kycContext.membershipEntities.Update(customer);
        }

        public async Task<List<KycDocument>> GetKycDocDetails(Guid customerId)
        {
            try
            {
                _logger.Verbose(LoggerMessages.KycDocumentDetails_Execution_Started_In_Service, customerId);
                _logger.Debug(LoggerMessages.Retrieve_KycDocumentDetails_With_Id, customerId);
                var kycIdTypes = await (from idTypes in _kycContext.CustomerIdTypesEntities
                                        join customer in _kycContext.membershipEntities
                                            on idTypes.UserId equals customer.UserId
                                        where customer.Id == customerId && idTypes.IsDefault == true
                                        select new KycDocument
                                        {
                                            Id = idTypes.Id,
                                            FrontImage = idTypes.ProfilePicFront,
                                            HandHoldingImage = idTypes.HandHoldCardImage,
                                            BackDocImage = idTypes.BackDocImage,
                                            SingatureImage = idTypes.Signature,
                                            DocumentType = !string.IsNullOrWhiteSpace(idTypes.IdType) ? AesEncryptDecrypt.EncryptString(idTypes.IdType) : null,
                                            SelfieImage = idTypes.ProfileImage,
                                            ExpiryDate = idTypes.DocExpiryDate,
                                            DocIssueDate = idTypes.DocIssueDate,
                                            Number = idTypes.IdNumber
                                        }).ToListAsync();

                _logger.Information(LoggerMessages.KycDocumentDetails_Execution_Completed, kycIdTypes);
                return kycIdTypes ?? new List<KycDocument>();
            }
            catch (Exception)
            {

                throw;
            }

        }

        public async Task<List<KycDocument>> UpdateKYCDocumentsAsync(List<KycDocument> documents, Guid customerId)
        {
            if (documents == null || documents.Count == 0)
            {
                _logger.Warning("No documents provided for update.");
                return new List<KycDocument>();
            }

            _logger.Verbose(LoggerMessages.UpdateKycDocments_Execution_Started_In_Service, documents);
            _logger.Debug(LoggerMessages.UpdateKycDocments_Retrieved, documents);

            //DecryptDocumentTypes(documents);

            //var documentIds = documents.Select(d => d.Id).ToList();
            var customer = await _kycContext.membershipEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();

            var customerIdEntity = await _kycContext.CustomerIdTypesEntities.Where(x => x.UserId == customer.UserId && x.IsDefault == true).ToListAsync();

            if (customerIdEntity.Count > 0)
            {
                _kycContext.CustomerIdTypesEntities.RemoveRange(customerIdEntity);
                await InsertKycDocumentsInUpdate(documents, customer, null);

            }

            var registrationJson = GetConfiguration("Registration Process");
            var res = JsonConvert.DeserializeObject<RegistrationProcess>(registrationJson);

            if (res != null && res.kycType == "Manual" && customer.KYCState == "Approved")
            {
                customer.KYCState = "Pending";
            }
            _kycContext.membershipEntities.Update(customer);

            await _kycContext.SaveChangesAsync();

            _logger.Information(LoggerMessages.UpdateKycDocments_Execution_Completed_In_Service, documents);
            return documents;
        }

        private static void DecryptDocumentTypes(List<KycDocument> documents)
        {
            foreach (var doc in documents)
            {
                if (!string.IsNullOrWhiteSpace(doc.DocumentType))
                {
                    doc.DocumentType = AesEncryptDecrypt.DecryptString(doc.DocumentType);
                }
            }
        }

        private static void UpdateKycDocumentEntity(KycDocument document, CustomerIdTypesEntity customerEntity/*, string docNo*/)
        {
            //if (!string.IsNullOrWhiteSpace(document.DocumentType))
            //{
            //    document.DocumentType = AesEncryptDecrypt.DecryptString(document.DocumentType);
            //}
            customerEntity.IdType = document.DocumentType;
            customerEntity.ProfilePicFront = document.FrontImage;
            customerEntity.HandHoldCardImage = document.HandHoldingImage;
            customerEntity.BackDocImage = document.BackDocImage;
            customerEntity.Signature = document.SingatureImage;
            customerEntity.ProfileImage = document.SelfieImage;
            customerEntity.DocExpiryDate = document.ExpiryDate;
            customerEntity.DocIssueDate = document.DocIssueDate;
            customerEntity.IdNumber = document.Number;
            //customerEntity.IdNumber = docNo;
        }

        public async Task<string> UpdateKYB(KybDetails kyb, Guid customerId)
        {
            _logger.Information(LoggerMessages.UpdateKYB);
            DecryptKybDetails(kyb);
            UserProfile? userDetails = await GetUserDetailsData(customerId);
            if (userDetails != null)
                await UpdateCompanyAndDocuments(kyb, userDetails, customerId);

            var customers = _kycContext.membershipEntities.Where(x => x.Id == customerId).FirstOrDefault();

            var registrationJson = GetConfiguration("Registration Process");
            var res = JsonConvert.DeserializeObject<RegistrationProcess>(registrationJson);

            if (res != null && res.kycType == "Manual" && customers.KYCState == "Approved")
            {
                customers.KYCState = "Pending";
            }
            _kycContext.membershipEntities.Update(customers);
            _kycContext.SaveChanges();
            _logger.Information(LoggerMessages.UpdateKYBCompleted);
            return "Customer kyb details updates successfully";
        }

        private async Task<UserProfile> UpdateCompanyAndDocuments(KybDetails kyb, UserProfile userDetails, Guid customerId)
        {
            userDetails = await UpdateUserAndAddress(kyb, userDetails, customerId);
            CompanyInformation? companyInfo = await _kycContext.CompanyInformation.Where(x => x.UserProfileId == userDetails.Id).FirstOrDefaultAsync();
            if (companyInfo != null)
            {
                UpdateCompanyInfo(kyb, companyInfo);
                HandleDocumentUpdates(kyb, userDetails, customerId, companyInfo.Id);
            }
            return userDetails;
        }

        private void HandleDocumentUpdates(KybDetails kyb, UserProfile userDetails, Guid customerId, Guid typeid)
        {
            var customerData = _kycContext.membershipEntities.Where(x => x.Id == customerId).FirstOrDefault();
            var customerIds = _kycContext.CustomerIdTypesEntities.Where(x => x.UserId == userDetails.ExternalUserId || x.UserId == customerData.UserId).OrderBy(x => x.Recorder).ToList();
            if (kyb.Documents != null)
            {
                foreach (var doc in kyb.Documents)
                {
                    if (doc.RecordStatus != null)
                    {
                        HandleAddDocument(userDetails, customerIds, doc, customerData.UserId, typeid);
                    }
                }
            }
        }

        private void HandleAddDocument(UserProfile userDetails, List<CustomerIdTypesEntity> customerIds, KybDocs doc, Guid userId, Guid? typeid)
        {
            if (string.Equals(doc.RecordStatus, KycConstants.Added, StringComparison.OrdinalIgnoreCase))
            {
                CustomerIdTypesEntity ids = new CustomerIdTypesEntity()
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    IdType = doc.DocType,
                    Url = doc.Url,
                    Recorder = doc.Recorder,
                    IsDefault = true,
                    DocExpiryDate = doc.ExpiryDate,
                    IdNumber = doc.Number,
                    TypeId = typeid
                };
                _kycContext.CustomerIdTypesEntities.Add(ids);
            }
            else if (string.Equals(doc.RecordStatus, KycConstants.Deleted, StringComparison.OrdinalIgnoreCase))
            {
                HandleDeletedDocument(customerIds, doc);
            }
            else if (string.Equals(doc.RecordStatus, KycConstants.Modified, StringComparison.OrdinalIgnoreCase))
            {
                HandleModifiedDocument(customerIds, doc);
            }
        }

        private void HandleModifiedDocument(List<CustomerIdTypesEntity> customerIds, KybDocs doc)
        {
            var customerDoc = customerIds.FirstOrDefault(x => x.Id == doc.Id);
            if (customerDoc != null)
            {
                customerDoc.IdType = doc.DocType;
                customerDoc.Url = doc.Url;
                customerDoc.Recorder = doc.Recorder;
                customerDoc.DocExpiryDate = doc.ExpiryDate;
                customerDoc.IdNumber = doc.Number;
                _kycContext.CustomerIdTypesEntities.Update(customerDoc);
            }
        }

        private void HandleDeletedDocument(List<CustomerIdTypesEntity> customerIds, KybDocs doc)
        {
            var documents = customerIds.FirstOrDefault(x => x.Id == doc.Id);
            if (documents != null)
            {
                _kycContext.CustomerIdTypesEntities.Remove(documents);
            }
        }

        private void UpdateCompanyInfo(KybDetails kyb, CompanyInformation companyInfo)
        {
            FillUpdateCompanyInfoDetails(kyb, companyInfo);
            _kycContext.CompanyInformation.Update(companyInfo);
        }

        private async Task<UserProfile> UpdateUserAndAddress(KybDetails kyb, UserProfile userDetails, Guid customerId)
        {
            var customer = await _kycContext.membershipEntities
 .Where(x => x.Id == customerId)
 .FirstOrDefaultAsync();

            userDetails = UpdateKybUserProfileDetails(kyb, userDetails);
            _kycContext.UserProfiles.Update(userDetails);

            //if (customer != null)
            //{
            //    var customerAddress = await _kycContext.AddressEntities
            //        .Where(x => x.CustomerId == customer.Id && x.IsDefault == true)
            //        .FirstOrDefaultAsync();

            //    if (customerAddress != null)
            //    {
            //        if (kyb.AddressDetails != null)
            //        {
            //            customerAddress = FillUpdateAddressEntityToModel(kyb.AddressDetails, customer, customerAddress);
            //        }
            //        _kycContext.AddressEntities.Update(customerAddress);
            //    }
            //    else
            //    {
            //        var address = new AddressEntity();
            //        if (kyb.AddressDetails != null)
            //        {
            //            address = FillKybAddressEntityToModel(kyb.AddressDetails, customer, address);
            //        }
            //        _kycContext.AddressEntities.Add(address);
            //    }
            //}

            return userDetails;
        }

        private async Task<UserProfile?> GetUserDetailsData(Guid customerId)
        {
            return await (from customer in _kycContext.membershipEntities
                          from user in _kycContext.UserProfiles.Where(u => u.ExternalUserId == customer.Id || u.ExternalUserId == customer.UserId).DefaultIfEmpty()
                          where customer.Id == customerId
                          select user).FirstOrDefaultAsync();
        }

        public async Task<CompanyKyb> KybDetails(Guid customerId)
        {
            try
            {


                _logger.Verbose(LoggerMessages.KybDetails_Execution_Started_In_Service, customerId);
                _logger.Debug(LoggerMessages.Retrieve_KybDetails_With_Id, customerId);
                CompanyKyb kybDetails = new();
                //  Addresses addressDetails = new();
                var customer = await _kycContext.membershipEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();
                if (customer != null && string.Equals(customer.AccountType, KycConstants.Business, StringComparison.OrdinalIgnoreCase))
                {
                    var userProfile = await _kycContext.UserProfiles.Where(x => x.ExternalUserId == customer.Id || x.ExternalUserId == customer.UserId).FirstOrDefaultAsync();
                    if (userProfile != null)
                    {

                        var companyDetails = await _kycContext.CompanyInformation.Where(x => x.UserProfileId == userProfile.Id && x.IsDefault == true).FirstOrDefaultAsync();
                        if (companyDetails != null)
                        {
                            FillKybProfileDetails(kybDetails, userProfile, companyDetails, customer);


                            List<KybDocuments> kybDocs = await (from ids in _kycContext.CustomerIdTypesEntities
                                                                where ids.TypeId == companyDetails.Id && ids.IsDefault == true
                                                                select new KybDocuments
                                                                {
                                                                    Id = ids.Id,
                                                                    DocType = ids.IdType,
                                                                    Url = ids.Url ?? ids.ProfilePicFront ?? ids.ProfileImage,
                                                                    Recorder = ids.Recorder
                                                                }).OrderBy(x => x.Recorder).ToListAsync();
                            kybDetails.kybDocs = kybDocs;
                        }


                    }
                    else
                    {
                        if (userProfile != null)
                        {
                            var companyDetails = await _kycContext.CompanyInformation.FirstOrDefaultAsync(x => x.UserProfileId == userProfile.Id);
                            if (companyDetails != null)
                            {
                                FillKybProfileDetails(kybDetails, userProfile, companyDetails, customer);
                            }
                        }

                    }
                }

                var encryptedRegistrationNumber = EncryptUserKybDetails(

                    kybDetails.RegistrationNumber
                );


                kybDetails.RegistrationNumber = encryptedRegistrationNumber;

                _logger.Information(LoggerMessages.KybDetails_Execution_Completed);
                return kybDetails;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public async Task<bool> UpdateKYCDetails(Guid customerId)
        {
            _logger.Verbose(LoggerMessages.UpdateKycState_Execution_Started_In_Service, customerId);
            _logger.Debug(LoggerMessages.Retrieve_UpdateKycState_With_Id, customerId);

            var customerDetails = await _kycContext.membershipEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();
            if (customerDetails != null)
            {
                var Type = customerDetails.AccountType?.ToLower() == "business" ? "KYB" : "KYC";
                var kycState = customerDetails.KYCState?.ToUpper();

                if (kycState == KycConstants.Draft.ToUpper())
                {
                    customerDetails.KYCState = KycConstants.Submitted;
                }
                else if (kycState == KycConstants.Rejected.ToUpper())
                {
                    customerDetails.KYCState = KycConstants.Submitted;
                    customerDetails.KycRemarks = null;
                }
                else if (kycState == null)
                {
                    customerDetails.KYCState = KycConstants.Submitted;
                    await Nofitications.SendNofitications(
                         customerDetails.Id,
                         Type,
                         $"Your {Type} verification has been submitted successfully. You will be notified once it is approved.",
                         "KYC/KYB", "Customer"
                     );
                }

                _kycContext.membershipEntities.Update(customerDetails);
                await _kycContext.SaveChangesAsync();
            }


            _logger.Information(LoggerMessages.UpdateKycState_Execution_Completed);
            return true;
        }

        public async Task<List<CompanyOfficial>> SaveUboDetails(List<CompanyOfficial> ubos, string type, Guid customerId)
        {
            _logger.Verbose(LoggerMessages.SaveUboDetails_Execution_Started_In_Service, ubos);
            _logger.Debug(LoggerMessages.SaveUboDetails_Retrieved, ubos);

            if (ubos == null || ubos.Count == 0)
            {
                _logger.Warning(LoggerMessages.No_UBO_details_saving);
                return new List<CompanyOfficial>();
            }

            DecryptSaveUboDetails(ubos);

            var customer = await (from customers in _kycContext.membershipEntities
                                  from userprofile in _kycContext.UserProfiles
                                  where customers.Id == userprofile.ExternalUserId
                                        || customers.UserId == userprofile.ExternalUserId
                                  join companyInfo in _kycContext.CompanyInformation on userprofile.Id equals companyInfo.UserProfileId
                                  where customers.Id == customerId
                                  select new { customers, companyInfo }).FirstOrDefaultAsync();

            if (customer?.companyInfo == null)
            {
                _logger.Warning(LoggerMessages.No_company_information_found, customerId);
                return ubos;
            }

            var companyBeneficiaries = new List<CompanyBeneficiaries>();
            var customerIdTypesList = new List<CustomerIdTypesEntity>();

            foreach (var ubo in ubos.Where(a => !string.IsNullOrWhiteSpace(a.RecordStatus)))
            {
                if (string.Equals(ubo.RecordStatus, KycConstants.Added, StringComparison.OrdinalIgnoreCase))
                {
                    var beneficiary = FillInsertCompanyBeneficiaries(customer.companyInfo.Id, ubo, new CompanyBeneficiaries(), type);
                    companyBeneficiaries.Add(beneficiary);

                    if (ubo.DocDetails != null)
                    {
                        var customerIdType = FillDocDetailsModelToCustomerIdTypeEntity(ubo, beneficiary, new CustomerIdTypesEntity());
                        customerIdType.UserId = customer.customers.UserId;
                        customerIdType.TypeId = beneficiary.Id;
                        customerIdType.DocUploadedDate = DateTime.UtcNow;
                        customerIdTypesList.Add(customerIdType);
                    }
                }
            }

            if (companyBeneficiaries.Count > 0)
                await _kycContext.CompanyBeneficiaries.AddRangeAsync(companyBeneficiaries);

            if (customerIdTypesList.Count > 0)
                await _kycContext.CustomerIdTypesEntities.AddRangeAsync(customerIdTypesList);

            int customerSteps = string.Equals(type, KycConstants.Ubo, StringComparison.OrdinalIgnoreCase) ? 2 : 3;

            var customerEntity = FillUpdateKycLevel(customer.customers, customerSteps, KycConstants.Business);
            _kycContext.membershipEntities.Update(customerEntity);

            await _kycContext.SaveChangesAsync();

            _logger.Information(LoggerMessages.SaveUboDetails_Execution_Completed_In_Service);

            return ubos;
        }


        private static void DecryptSaveUboDetails(List<CompanyOfficial> ubos)
        {

            foreach (var ubo in ubos)
            {
                ubo.Email = !string.IsNullOrWhiteSpace(ubo.Email) ? AesEncryptDecrypt.DecryptString(ubo.Email) : null;
                ubo.PhoneCode = !string.IsNullOrWhiteSpace(ubo.PhoneCode) ? AesEncryptDecrypt.DecryptString(ubo.PhoneCode) : null;
                ubo.PhoneNumber = !string.IsNullOrWhiteSpace(ubo.PhoneNumber) ? AesEncryptDecrypt.DecryptString(ubo.PhoneNumber) : null;
                ubo.RegistrationNumber = !string.IsNullOrWhiteSpace(ubo.RegistrationNumber) ? AesEncryptDecrypt.DecryptString(ubo.RegistrationNumber) : null;
                if (ubo.DocDetails != null)
                {
                    ubo.DocDetails.Number = !string.IsNullOrWhiteSpace(ubo.DocDetails.Number) ? AesEncryptDecrypt.DecryptString(ubo.DocDetails.Number) : null;
                }
            }
        }

        public async Task<List<CompanyOfficial>> UpdateUboDetails(List<CompanyOfficial> uboDetails, string type, Guid customerId)
        {
            _logger.Verbose(LoggerMessages.UpdateUboDetails_Execution_Started_In_Service, uboDetails);
            _logger.Debug(LoggerMessages.Validating_UpdateUboDetails, uboDetails);

            if (uboDetails == null || uboDetails.Count == 0)
            {
                _logger.Warning(LoggerMessages.No_UBO_details);
                return new List<CompanyOfficial>();
            }

            DecryptSaveUboDetails(uboDetails);

            var customerdata = _kycContext.membershipEntities.FirstOrDefault(x => x.Id == customerId);

            var customer = await (from customers in _kycContext.membershipEntities
                                  from userprofile in _kycContext.UserProfiles
                                  where customers.Id == userprofile.ExternalUserId
                                        || customers.UserId == userprofile.ExternalUserId
                                  join companyInfo in _kycContext.CompanyInformation on userprofile.Id equals companyInfo.UserProfileId
                                  where customers.Id == customerId
                                  select new { companyInfo }).FirstOrDefaultAsync();

            if (customer?.companyInfo == null)
            {
                _logger.Warning(LoggerMessages.No_company_information_found, customerId);
                return uboDetails;
            }

            var companyBeneficiaries = await _kycContext.CompanyBeneficiaries
                                                        .Where(x => x.CompanyInfoId == customer.companyInfo.Id)
                                                        .ToListAsync();

            var newBeneficiaries = new List<CompanyBeneficiaries>();
            var newIdTypes = new List<CustomerIdTypesEntity>();

            foreach (var ubo in uboDetails)
            {
                if (string.IsNullOrWhiteSpace(ubo.RecordStatus))
                    continue;

                switch (ubo.RecordStatus.Trim().ToLower())
                {
                    case var status when status == KycConstants.Added.ToLower():
                        var beneficiary = FillInsertBeneficiaryDetails(type, customer.companyInfo.Id, ubo, new CompanyBeneficiaries());
                        newBeneficiaries.Add(beneficiary);

                        if (ubo.DocDetails != null)
                        {

                            var idType = new CustomerIdTypesEntity();
                            FillInsertCustomerIdTypes(ubo, idType, beneficiary);
                            idType.TypeId = beneficiary.Id;
                            newIdTypes.Add(idType);
                        }
                        break;

                    case var status when status == KycConstants.Deleted.ToLower():
                        await HandleAddedUboDelete(companyBeneficiaries, ubo);
                        break;

                    case var status when status == KycConstants.Modified.ToLower():
                        await HandleAddedUboModified(type, companyBeneficiaries, ubo);
                        break;
                }
            }

            if (newBeneficiaries.Count > 0)
                await _kycContext.CompanyBeneficiaries.AddRangeAsync(newBeneficiaries);

            if (newIdTypes.Count > 0)
                await _kycContext.CustomerIdTypesEntities.AddRangeAsync(newIdTypes);

            var customerEntity = _kycContext.membershipEntities.Where(x => x.Id == customerId).FirstOrDefault();

            var registrationJson = GetConfiguration("Registration Process");
            var res = JsonConvert.DeserializeObject<RegistrationProcess>(registrationJson);

            if (res != null && res.kycType == "Manual" && customerEntity.KYCState == "Approved")
            {
                customerEntity.KYCState = "Pending";
            }
            _kycContext.membershipEntities.Update(customerEntity);
            await _kycContext.SaveChangesAsync();

            _logger.Information(LoggerMessages.UpdateUboDetails_Execution_Completed_In_Service);

            return uboDetails;
        }
        private async Task HandleAddedUboModified(string type, List<CompanyBeneficiaries> companyBeneficiars, CompanyOfficial ubos)
        {
            var beneficiary = companyBeneficiars.FirstOrDefault(x => x.Id == ubos.Id);
            if (beneficiary != null)
            {
                beneficiary = FillUpdateBeneficiaryDetails(type, ubos, beneficiary);
                _kycContext.CompanyBeneficiaries.Update(beneficiary);
            }
            if (ubos.DocDetails != null)
            {
                var customerIdTypes = await _kycContext.CustomerIdTypesEntities.Where(x => x.Id == ubos.DocDetails.Id).FirstOrDefaultAsync();
                if (customerIdTypes != null)
                {
                    FillUpdateCustomerIdTypes(ubos, customerIdTypes);
                    _kycContext.CustomerIdTypesEntities.Update(customerIdTypes);
                }
                else
                {
                    CustomerIdTypesEntity idTypes = new();
                    if (ubos.DocDetails != null && beneficiary != null)
                    {
                        FillInsertCustomerIdTypes(ubos, idTypes, beneficiary);
                    }
                }
            }
        }

        private async Task HandleAddedUboDelete(List<CompanyBeneficiaries> companyBeneficiars, CompanyOfficial ubos)
        {
            var beneficiary = companyBeneficiars.FirstOrDefault(x => x.Id == ubos.Id);
            if (beneficiary != null)
            {
                _kycContext.CompanyBeneficiaries.Remove(beneficiary);
            }
            if (ubos.DocDetails != null)
            {
                var customerIdTypes = await _kycContext.CustomerIdTypesEntities.Where(x => x.Id == ubos.DocDetails.Id).FirstOrDefaultAsync();
                if (customerIdTypes != null)
                {
                    _kycContext.CustomerIdTypesEntities.Remove(customerIdTypes);
                }
            }
        }

        public IQueryable<Ubo> GetCompanyUboDetails(Guid customerId, string type)
        {
            _logger.Verbose(LoggerMessages.UboDetails_Execution_Started_In_Service, customerId, type);
            _logger.Debug(LoggerMessages.Retrieve_UboDetails_With_Id, customerId);

            var rawData = (from customer in _kycContext.membershipEntities
                           from userprofile in _kycContext.UserProfiles
                           where (customer.Id == userprofile.ExternalUserId || customer.UserId == userprofile.ExternalUserId)
                                 && customer.Id == customerId

                           join companyInfo in _kycContext.CompanyInformation.Where(x => x.IsDefault == true)
                               on userprofile.Id equals companyInfo.UserProfileId into companyJoin
                           from companyInfo in companyJoin.DefaultIfEmpty()

                           join uboDetails in _kycContext.CompanyBeneficiaries
                               on companyInfo.Id equals uboDetails.CompanyInfoId into uboJoin
                           from uboDetails in uboJoin.DefaultIfEmpty()

                           join idType in _kycContext.CustomerIdTypesEntities
                               on uboDetails.Id equals idType.TypeId into idTypeJoin
                           from idType in idTypeJoin.DefaultIfEmpty()

                           select new { uboDetails, idType })
      .AsEnumerable() // Switch to in-memory for complex predicate
      .Where(x => x.uboDetails != null &&
                x.uboDetails.Type.ToLower() == type.ToLower())//&&
                                                              //x.idType != null &&
                                                              //string.Equals(x.idType.IdType, "PASSPORT", StringComparison.OrdinalIgnoreCase))
      .ToList();



            var ubos = rawData
                .Select(x => MapToUbo(x.uboDetails, x.idType))
                .OrderBy(x => x.CreatedDate)
                .AsQueryable();

            _logger.Information(LoggerMessages.UboDetails_Execution_Completed);
            return ubos;
        }

        private static Ubo MapToUbo(CompanyBeneficiaries ubo, CustomerIdTypesEntity idType)
        {
            return new Ubo
            {
                Id = ubo.Id,
                FirstName = ubo.FirstName,
                LastName = ubo.LastName,
                MiddleName = ubo.MiddleName,
                Dob = !string.Equals(ubo.SubType, KycConstants.Company, StringComparison.OrdinalIgnoreCase) && ubo.Dob != null
                      ? ubo.Dob : null,
                PhoneNumber = ubo.PhoneNo != null ? AesEncryptDecrypt.EncryptString(ubo.PhoneNo) : null,
                UboPosition = ubo.SubType,
                CreatedDate = ubo.CreatedDate,
                PhoneCode = ubo.PhoneCode != null ? AesEncryptDecrypt.EncryptString(ubo.PhoneCode) : null,
                PositionWithCompany = ubo.BeneficairyType,
                Email = ubo.Email != null ? AesEncryptDecrypt.EncryptString(ubo.Email) : null,
                Country = ubo.Country,
                CompanyName = ubo.CompanyName,
                RegistrationNumber = ubo.RegistrationNumber != null ? AesEncryptDecrypt.EncryptString(ubo.RegistrationNumber) : null,
                DateOfRegistration = string.Equals(ubo.SubType, KycConstants.Company, StringComparison.OrdinalIgnoreCase) && ubo.Dob != null
                      ? ubo.Dob : null,
                Note = ubo.Remarks,
                ShareHolderPercentage = ubo.ShareHolderPercentage,
                DocDetails = new UboDocDetails
                {
                    Id = idType?.Id ?? Guid.Empty,
                    FrontImage = idType?.ProfilePicFront,
                    Type = idType?.IdType,
                    Number = idType?.IdNumber != null ? AesEncryptDecrypt.EncryptString(idType.IdNumber) : null,
                    ExpiryDate = idType?.DocExpiryDate,
                    BackImage = idType?.ProfilePicBack,
                    ProfileImage = idType?.ProfileImage
                }
            };
        }


        public async Task<ViewModel.Kyc> CustomerKycInfomation(Guid customerId)
        {
            _logger.Verbose(LoggerMessages.KycDetails_Execution_Started_In_Service, customerId);
            _logger.Verbose(LoggerMessages.Retrieve_KycDetails_With_Id, customerId);
            ViewModel.Kyc customerKyc = new();
            customerKyc.CustomerKycDetails = await KycDetails(customerId);
            customerKyc.KycDocInfo = await GetKycDocDetails(customerId);
            await GetQuestionaries(customerId, customerKyc);
            _logger.Information(LoggerMessages.CustomerKycKybDetailsCompleted);
            _logger.Information(LoggerMessages.KycDetails_Execution_Completed);
            return customerKyc ?? new ViewModel.Kyc();
        }

        public async Task<IQueryable<KycSummary>> KycorKybDetails(Guid customerId)
        {

            var registrationJson = GetConfiguration("Registration Process");
            var res = JsonConvert.DeserializeObject<RegistrationProcess>(registrationJson);

            var type = res.kycType;

            List<KycSummary> result = new List<KycSummary>();

            var customer = _kycContext.membershipEntities.FirstOrDefault(a => a.Id == customerId);
            if (customer == null)
                return result.AsQueryable();

            var walletsList = _kycContext.CustomerWalletEntities
                .Where(cw => (cw.Type.ToLower() == "banks" || cw.Type.ToLower() == "cards") && cw.CustomerId == customerId)
                .ToList();

            // Banks
            var banks = walletsList
                .Where(cw => cw.Type.Equals("Banks", StringComparison.OrdinalIgnoreCase))
                .GroupBy(cw => cw.CustomerId)
                .Select(g => g.First())
                .Select(cw => new KycSummary
                {
                    Id = cw.Id,
                    Provider = cw.Type,
                    Date = cw.CreatedDate,
                    Status = cw.BankStatus,
                    ProductId = cw.ProductId ?? Guid.Empty,
                    CardName = "Banks"
                })
                .ToList();

            result.AddRange(banks);

            // Cards
            var cards = walletsList
                .Where(cw => cw.Type.Equals("Cards", StringComparison.OrdinalIgnoreCase))
                .Select(cw => new KycSummary
                {
                    Id = cw.Id,
                    CardName = cw.ProductName,
                    Provider = "Cards",
                    Date = cw.CreatedDate,
                    Status = cw.BankStatus,
                    ProductId = cw.ProductId ?? Guid.Empty
                })
                .ToList();

            result.AddRange(cards);

            if (customer.AccountType.Equals("personal", StringComparison.OrdinalIgnoreCase))
            {
                // Payments
                var details = _kycContext.CustomerIdTypesEntities
                    .Where(cw => (cw.ProductType.ToLower() == "payments" || cw.ProductType.ToLower() == "avenia") && cw.UserId == customer.UserId).OrderByDescending(a => a.DocUploadedDate).FirstOrDefault();
                if (details != null)
                {
                    result.Add(new KycSummary
                    {
                        Id = details.Id,
                        Provider = "Payments",
                        Date = details.DocUploadedDate,
                        CardName = "Payments"
                    });
                }

                // Sumsub
                var sumsub = _kycContext.CustomerIdTypesEntities
                    .Where(cw => cw.IsDefault == true && cw.UserId == customer.UserId).FirstOrDefault();

                if (sumsub != null)
                {
                    result.Add(new KycSummary
                    {
                        Id = sumsub.Id,
                        Provider = type,
                        Date = sumsub.DocUploadedDate,
                        CardName = "Kyc"
                    });
                }
            }
            else
            {
                // Company Payments
                var details = (from kycuserprofile in _kycContext.UserProfiles
                               join companyInfo in _kycContext.CompanyInformation
                                   on kycuserprofile.Id equals companyInfo.UserProfileId
                               where (kycuserprofile.ExternalUserId == customerId || kycuserprofile.ExternalUserId == customer.UserId)
                                     && companyInfo.Type.ToLower() == "payments"
                               select companyInfo).OrderByDescending(a => a.CreatedDate).FirstOrDefault();

                if (details != null)
                {
                    result.Add(new KycSummary
                    {
                        Id = details.Id,
                        Provider = "Payments",
                        Date = details.CreatedDate,
                        CardName = "Payments"
                    });
                }

                // Company Sumsub
                var sumsub = (from kycuserprofile in _kycContext.UserProfiles
                              join companyInfo in _kycContext.CompanyInformation
                                  on kycuserprofile.Id equals companyInfo.UserProfileId
                              where (kycuserprofile.ExternalUserId == customerId || kycuserprofile.ExternalUserId == customer.UserId)
                                    && companyInfo.IsDefault == true
                              select companyInfo).FirstOrDefault();

                if (sumsub != null)
                {
                    result.Add(new KycSummary
                    {
                        Id = sumsub.Id,
                        Provider = type,
                        Date = sumsub.CreatedDate,
                        CardName = "Kyb"
                    });
                }
            }

            return result.AsQueryable();
        }

        public async Task<Kyb> CompanyKybDetails(Guid customerId)
        {
            _logger.Verbose(LoggerMessages.KybDetails_Execution_Started_In_Service, customerId);
            _logger.Verbose(LoggerMessages.Retrieve_KybDetails_With_Id);
            Kyb kyb = new();
            kyb.BusinessCustomerDetails = await KybDetails(customerId);
            var ubos = GetCompanyUboDetails(customerId, KycConstants.Ubo);
            var directors = GetCompanyUboDetails(customerId, KycConstants.Director);
            var shareholder = GetCompanyUboDetails(customerId, KycConstants.Shareholder);
            var representative = GetCompanyUboDetails(customerId, KycConstants.Representative);
            await GetKybQuestionaries(customerId, kyb);
            //kyb.Ubos = ubos.Where(x => x.DocDetails!=null&& x.DocDetails.Type != null && x.DocDetails.Type.ToLower() == "PASSPORT".ToLower() || x.DocDetails.Type.ToLower() == "National ID".ToLower() || x.DocDetails.Type == null).ToList();
            //kyb.Directors = directors.Where(x => x.DocDetails != null && x.DocDetails.Type != null && x.DocDetails.Type.ToLower() == "PASSPORT".ToLower() || x.DocDetails.Type.ToLower() == "National ID".ToLower()|| x.DocDetails.Type == null).ToList();
            //kyb.Shareholder = shareholder.Where(x => x.DocDetails != null && x.DocDetails.Type != null && x.DocDetails.Type.ToLower() == "PASSPORT".ToLower() || x.DocDetails.Type.ToLower() == "National ID".ToLower() || x.DocDetails.Type == null).ToList();
            //kyb.Representative = representative.Where(x => x.DocDetails != null && x.DocDetails.Type != null && x.DocDetails.Type.ToLower() == "PASSPORT".ToLower() || x.DocDetails.Type.ToLower() == "National ID".ToLower() || x.DocDetails.Type == null).ToList();


            kyb.Ubos = ubos
    .Where(x =>
        x.DocDetails != null &&
        (
            (x.DocDetails.Type != null && x.DocDetails.Type.ToLower() == "PASSPORT".ToLower()) ||
            (x.DocDetails.Type != null && x.DocDetails.Type.ToLower() == "national id")
        )
        || x.DocDetails == null || x.DocDetails.Type == null
    )
    .ToList();

            kyb.Directors = directors
                .Where(x =>
                    x.DocDetails != null &&
                    (
                        (x.DocDetails.Type != null && x.DocDetails.Type.ToLower() == "PASSPORT".ToLower()) ||
                        (x.DocDetails.Type != null && x.DocDetails.Type.ToLower() == "national id")
                    )
                    || x.DocDetails == null || x.DocDetails.Type == null
                )
                .ToList();

            kyb.Shareholder = shareholder
                .Where(x =>
                    x.DocDetails != null &&
                    (
                        (x.DocDetails.Type != null && x.DocDetails.Type.ToLower() == "PASSPORT".ToLower()) ||
                        (x.DocDetails.Type != null && x.DocDetails.Type.ToLower() == "national id")
                    )
                    || x.DocDetails == null || x.DocDetails.Type == null
                )
                .ToList();

            kyb.Representative = representative
                .Where(x =>
                    x.DocDetails != null &&
                    (
                        (x.DocDetails.Type != null && x.DocDetails.Type.ToLower() == "PASSPORT".ToLower()) ||
                        (x.DocDetails.Type != null && x.DocDetails.Type.ToLower() == "national id")
                    )
                    || x.DocDetails == null || x.DocDetails.Type == null
                )
                .ToList();


            _logger.Information(LoggerMessages.CustomerKycKybDetailsCompleted);
            var accountType = await _kycContext.membershipEntities.Where(x => x.Id == customerId).Select(x => x.AccountType).FirstOrDefaultAsync();
            accountType = accountType?.ToLower();
            _logger.Information(LoggerMessages.KybDetails_Execution_Completed);
            return kyb ?? new Kyb();
        }
        private async Task GetQuestionaries(Guid customerId, ViewModel.Kyc customerKyc)
        {
            var metadata = await _kycContext.metadataEntities.Where(m => m.TypeId == customerId && m.Type == "Customer").OrderByDescending(m => m.CreatedDate).FirstOrDefaultAsync();

            if (metadata != null && !string.IsNullOrEmpty(metadata.Data))
            {
                var questionaries = JsonConvert.DeserializeObject<List<SimplifiedQuestionSection>>(metadata.Data);
                if (questionaries != null)
                {
                    customerKyc.Questionaries = questionaries;
                }
            }
        }
        private async Task GetKybQuestionaries(Guid customerId, ViewModel.Kyb customerKyb)
        {
            var metadata = await _kycContext.metadataEntities.Where(m => m.TypeId == customerId && m.Type == "Customer").OrderByDescending(m => m.CreatedDate).FirstOrDefaultAsync();

            if (metadata != null && !string.IsNullOrEmpty(metadata.Data))
            {
                var questionaries = JsonConvert.DeserializeObject<List<SimplifiedQuestionSection>>(metadata.Data);
                if (questionaries != null)
                {
                    customerKyb.Questionaries = questionaries;
                }
            }
        }
        public async Task<bool> CustomerType(Guid customerId)
        {
            _logger.Information(LoggerMessages.CustomerType);
            string businessType = KycConstants.Business.ToLower();
            var isBusiness = await _kycContext.membershipEntities.Where(x => x.Id == customerId && x.AccountType != null && x.AccountType.ToLower() == businessType).AnyAsync();
            _logger.Information(LoggerMessages.CustomerTypeCompleted);
            return isBusiness;
        }

        public async Task<string> UpdateKYCState(KycStateUpdate kYCState, Guid customerId)
        {
            _logger.Verbose(LoggerMessages.UpdateKYCState_Execution_Started_In_Service, kYCState);
            _logger.Debug(LoggerMessages.Validating_UpdateKYCState, kYCState);

            var customer = await _kycContext.membershipEntities.FirstOrDefaultAsync(x => x.Id == customerId);
            string? emprole = customer.Role;

            var aspuser = _kycContext.AspNetUsersEntities.Where(k => k.Id == customer.UserId.ToString()).FirstOrDefault();

            if (customer == null)
            {
                _logger.Warning("Customer not found with ID: {CustomerId}", customerId);
                return "Customer not found.";
            }

            if (kYCState.KycState == "Approved")
            {
                bool? isEmailVerified = aspuser.EmailConfirmed;
                bool? isPhoneVerified = aspuser.PhoneNumberConfirmed;

                if (isEmailVerified != true && isPhoneVerified != true)
                    throw new DomainException("Email and Phone not verified");
                if (isEmailVerified != true)
                    throw new DomainException("Email not verified");
                if (isPhoneVerified != true)
                    throw new DomainException("Phone not verified");
            }
            customer.KYCState = kYCState.KycState;
            customer.Remarks = kYCState.Remarks;


            var Type = customer.AccountType?.ToLower() == "business" ? "KYB" : "KYC";
            await _kycContext.SaveChangesAsync();


            switch (kYCState.KycState)
            {
                case "Pending":
                    await Nofitications.SendNofitications(
                          customer.Id,
                          Type,
                          $"Your {Type} verification is currently pending. You will be notified once it is approved.",
                          "KYC/KYB", "Customer");
                    EmailNotifications.NotificationServiceBus(customer.Id, customer.UserId, Type, Type, customer.KYCState, _configuration, _logger);


                    break;
                case "Approved":
                    await Nofitications.SendNofitications(
                           customer.Id,
                           Type,
                           $"Your {Type} verification has been successfully approved.",
                           "KYC/KYB", "Customer");
                    EmailNotifications.NotificationServiceBus(customer.Id, customer.UserId, Type, Type, customer.KYCState, _configuration, _logger);


                    break;
                case "Rejected":
                    await Nofitications.SendNofitications(
                            customer.Id,
                            Type,
                            $"Unfortunately, your {Type} verification has been rejected.Please Contact Support Team.",
                            "KYC/KYB", "Customer");
                    EmailNotifications.NotificationServiceBus(customer.Id, customer.UserId, Type, Type, customer.KYCState, _configuration, _logger);


                    break;
            }


            var registrationProcess = GetConfiguration("Registration Process");
            var req = JsonConvert.DeserializeObject<RegistrationProcess>(registrationProcess);
            bool? IsCustAdminApproval = req.IsCustAdminApproval;
            bool? IsApprovalRequireWhileSignup = req.IsApprovalRequireWhileSignup;
            bool? Isintialkyc = req.IsInitialKycRequired;
            if (IsCustAdminApproval == false&& kYCState.KycState == "Approved")
            {
                customer.PooledAccount = CommonConnection.PooledAccount != null ? CommonConnection.PooledAccount : null;
                customer.Theme = CommonConnection.AppTheme != null ? CommonConnection.AppTheme : null;
                customer.State = CommonConstants.Approved;
                customer.ModifiedDate = DateTime.UtcNow;
                await AutoApprovalHistory(customer);

            }

            await _kycContext.SaveChangesAsync();
            await Task.Delay(1000);
            await CustomerApprovals(customer, IsCustAdminApproval, Isintialkyc, emprole, IsApprovalRequireWhileSignup);
            await EmployeeApprvals(customer, emprole);
            await _auditLogInsertion.InsertAuditLog(customer.Id, KycConstants.KYC, KycConstants.Statechange, "", "", kYCState.Metadata, JsonConvert.SerializeObject(kYCState), "Kyc completed", customer.Id, _logger, _configuration);
            MestaProviders? mestaProviders = string.IsNullOrWhiteSpace(CommonConnection.IsMestaProvider) ? null : JsonConvert.DeserializeObject<MestaProviders>(CommonConnection.IsMestaProvider);


            if (kYCState.KycState == "Approved" &&
                mestaProviders?.IsMestaProvider == true &&
                string.Equals(customer.AccountType, KycConstants.Business, StringComparison.OrdinalIgnoreCase) &&
                string.IsNullOrEmpty(customer.SenderId))
            {
                try
                {
                    await _auditLogInsertion.InsertAuditLog(customerId, "Mesta", "Sender Creation", "Started", "", "", "", "Mesta sender creation process started");
                    await MestaSenderCreation(customer);
                    await _auditLogInsertion.InsertAuditLog(customerId, "Mesta", "Sender Creation", "Completed", "", "", "", "Mesta sender creation completed successfully");
                }
                catch (Exception ex)
                {
                    await _auditLogInsertion.InsertAuditLog(customerId, "Mesta", "Sender Creation", "Failed", "", "", ex.Message, "Mesta sender creation failed: " + ex.Message);
                    _logger.Error(ex, "Mesta sender creation failed for CustomerId: {CustomerId}", customerId);
                }
            }


            //service bus code 


            //var serviceBusClient = _configuration.GetSection("cards:ServiceBusPublisher").Value;
            //var serviceBusTopic = _configuration.GetSection("cards:ServiceBusTopic").Value;
            //if (serviceBusClient != null && serviceBusTopic != null)
            //{
            //    SBPublisher sender = new SBPublisher(_configuration, _logger, serviceBusClient, serviceBusTopic);
            //    await sender.SendMessage(customerId);
            //}
            var applicationName = EnvConfiguration.GetENVConfiguration.config.Where(c => c.Name == "Application Name").Select(c => c.ValueorJson).FirstOrDefault();
            //if (applicationName != null && applicationName.ToLower() == CommonConstants.MLM.ToLower())
            //{
            //    if (customer.KYCState.ToLower() == CommonConstants.Approved.ToLower())
            //    {
            //        var commissionMaster = await _kycContext.CommissionsMasters.Where(x => x.Name.ToLower() == CommonConstants.Shopper.ToLower()).FirstOrDefaultAsync();
            //        if (customer.CommissionMasterId != null && (commissionMaster != null && customer.CommissionMasterId != commissionMaster.Id))
            //        {
            //            var id = _configuration.GetSection("CustomerKycStateUpdate:ServiceBusPublisher").Value;
            //            await using var client = new ServiceBusClient(_configuration.GetSection("CustomerKycStateUpdate:ServiceBusPublisher").Value);
            //            var sender = client.CreateSender(_configuration.GetSection("CustomerKycStateUpdate:ServiceBusQueue").Value);
            //            var message = new ServiceBusMessage(customerId.ToString())
            //            {
            //                SessionId = Guid.NewGuid().ToString()
            //            };
            //            await sender.SendMessageAsync(message);
            //        }
            //    }
            //}
            if (customer != null)
            {
                if (kYCState.KycState == "Approved" && customer?.Role?.ToLower() == "employee")
                {
                    Verification verification = new Verification();
                    verification.CustomerId = customer.Id;
                    verification.IsRegister = true;
                    SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("KycVerification:ServiceBusPublisher").Value, _configuration.GetSection("KycVerification:ServiceBusTopic").Value);
                    await sender.SendMessage(verification);
                    await Nofitications.SendNofitications(customer.Id, Type, "Please log out and log in back to access additional features", KycConstants.Customer, "Customer");
                }
            }
            _logger.Information(LoggerMessages.UpdateKYCState_Execution_Completed_In_Service);
            return KycConstants.KycStateUpdatedSuccessfully;
        }

        #endregion Used

        #region Private Methods


        private async Task MestaSenderCreation(CustomerEntity customers)
        {
            MestaProviders? mestaProvider = string.IsNullOrWhiteSpace(CommonConnection.IsMestaProvider) ? null : JsonConvert.DeserializeObject<MestaProviders>(CommonConnection.IsMestaProvider);

            if (mestaProvider != null && mestaProvider.IsMestaProvider == true)
            {
                var serviceBusClient = _configuration.GetSection("MestaSenderCreation:ServiceBusPublisher").Value;
                var serviceBusTopic = _configuration.GetSection("MestaSenderCreation:ServiceBusTopic").Value;

                if (serviceBusClient != null && serviceBusTopic != null)
                {
                    SBPublisher sender = new SBPublisher(_configuration, _logger, serviceBusClient, serviceBusTopic);
                    await sender.SendMessage(customers.Id);
                }
            }
        }

        private static string? EncryptUserKybDetails(string? registrationNumber)
        {
            return registrationNumber != null
                ? AesEncryptDecrypt.EncryptString(registrationNumber)
                : null;
        }

        private static string? EncryptUserEmailAndPhoneNoCodePostelCode(string? DocNumber)
        {
            return DocNumber != null
                ? AesEncryptDecrypt.EncryptString(DocNumber)
                : null;
        }
        //   private static (/*string? Email, string? PhoneCode, string? PhoneNumber, string? PostalCode,*/ string? RegistrationNumber)
        //EncryptUserKybDetails(/*string? email, string? phoneCode, string? phoneNumber, string? postalCode, */string? registrationNumber)
        //   {
        //       //email = email != null ? AesEncryptDecrypt.EncryptString(email) : null;
        //       //phoneCode = phoneCode != null ? AesEncryptDecrypt.EncryptString(phoneCode) : null;
        //       //phoneNumber = phoneNumber != null ? AesEncryptDecrypt.EncryptString(phoneNumber) : null;
        //       //postalCode = postalCode != null ? AesEncryptDecrypt.EncryptString(postalCode) : null;
        //       registrationNumber = registrationNumber != null ? AesEncryptDecrypt.EncryptString(registrationNumber) : null;
        //       return (/*email, phoneCode, phoneNumber, postalCode,*/ registrationNumber);
        //   }


        // private static (/*string? Email, string? PhoneCode, string? PhoneNumber, string? PostalCode,*/ string? DocNumber)
        //EncryptUserEmailAndPhoneNoCodePostelCode(/*string? email, string? phoneCode, string? phoneNumber, string? postalCode,*/ string? docNumber)
        // {
        //     //email = !string.IsNullOrEmpty(email) ? AesEncryptDecrypt.EncryptString(email) : null;
        //     //phoneCode = !string.IsNullOrEmpty(phoneCode) ? AesEncryptDecrypt.EncryptString(phoneCode) : null;
        //     //phoneNumber = !string.IsNullOrEmpty(phoneNumber) ? AesEncryptDecrypt.EncryptString(phoneNumber) : null;
        //     //postalCode = !string.IsNullOrEmpty(postalCode) ? AesEncryptDecrypt.EncryptString(postalCode) : null;
        //     docNumber = !string.IsNullOrEmpty(docNumber) ? AesEncryptDecrypt.EncryptString(docNumber) : null;

        //     return (/*email, phoneCode, phoneNumber, postalCode,*/ docNumber);
        // }

        private CustomerEntity FillUpdateKycLevel(CustomerEntity customer, int stepNo, string accountType)
        {
            //  customer.KYCState = KycConstants.Draft;
            customer.CustomerSteps = stepNo;
            var kycLevel = _kycContext.KYCLevelEntities.Where(x => !string.IsNullOrEmpty(x.Type) && x.Type.ToLower() == accountType.ToLower() && x.Level == stepNo).Select(x => x.Name).FirstOrDefault();
            customer.KycLevel = kycLevel;
            return customer;
        }

        private static UserProfile FillUpdateKycUserProfile(KycDetails kyc, UserProfile userDetails)
        {
            // Validate document expiry date
            if (kyc.DocExpireDate.HasValue && kyc.DocExpireDate <= DateTime.UtcNow)
            {
                throw new DomainException("Please upload a valid, unexpired document.");
            }

            // Validate age requirement (must be at least 18 years old)
            var today = DateTime.UtcNow.Date;
            var minDob = today.AddYears(-18);
            if (kyc.Dob == null || kyc.Dob > minDob)
            {
                throw new DomainException("You must be at least 18 years old to complete verification.");
            }

            userDetails.FirstName = kyc.FirstName;
            userDetails.LastName = kyc.LastName;
            userDetails.Gender = kyc.Gender;
            userDetails.DOB = kyc.Dob;
            userDetails.DocExpireDate = kyc.DocExpireDate;
            userDetails.DocumentNumber = kyc.DocNumber;
            userDetails.IdIssuingCountry = kyc.IdIssuingCountry;

            return userDetails;
        }

        private static UserProfile FillInsertUserProfileDetails(KycDetails kyc, CustomerEntity customer, UserProfile userProfile)
        {
            // Validate document expiry date
            if (kyc.DocExpireDate.HasValue && kyc.DocExpireDate <= DateTime.UtcNow)
            {
                throw new DomainException("Please upload a valid, unexpired document.");
            }

            // Validate age requirement (must be at least 18 years old)
            var today = DateTime.UtcNow.Date;
            var minDob = today.AddYears(-18);
            if (kyc.Dob == null || kyc.Dob > minDob)
            {
                throw new DomainException("You must be at least 18 years old to complete verification.");
            }

            userProfile.Id = Guid.NewGuid();
            userProfile.ExternalUserId = customer.UserId;
            userProfile.FirstName = kyc.FirstName;
            userProfile.LastName = kyc.LastName;
            userProfile.Gender = kyc.Gender;
            userProfile.DOB = kyc.Dob;
            userProfile.DocExpireDate = kyc.DocExpireDate;
            userProfile.DocumentNumber = kyc.DocNumber;
            userProfile.CreatedDate = DateTime.UtcNow;
            userProfile.IdIssuingCountry = kyc.IdIssuingCountry;

            return userProfile;
        }

        private static void AddressValidations(Addresses address)
        {
            if (address == null)
                throw new ArgumentNullException(nameof(address), "Address cannot be null.");

            if (string.IsNullOrWhiteSpace(address.Country))
                throw new DomainException("Country is required.");

            if (string.IsNullOrWhiteSpace(address.State))
                throw new DomainException("State is required.");

            if (string.IsNullOrWhiteSpace(address.City))
                throw new DomainException("City is required.");

            if (string.IsNullOrWhiteSpace(address.Line1))
                throw new DomainException("Address Line 1 is required.");

            if (string.IsNullOrWhiteSpace(address.PostalCode))
                throw new DomainException("Postal Code is required.");

            if (string.IsNullOrWhiteSpace(address.PhoneNumber))
                throw new DomainException("Phone Number is required.");

            if (string.IsNullOrWhiteSpace(address.Email))
                throw new DomainException("Email is required.");

            // Email format validation
            if (!IsValidEmail(address.Email))
                throw new DomainException("Email format is invalid.");
        }
        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private static UserProfile FillUpdateKycDetails(KycDetails kyc, UserProfile userDetails)
        {
            userDetails.FirstName = kyc.FirstName;
            userDetails.LastName = kyc.LastName;
            userDetails.Gender = kyc.Gender;
            userDetails.DOB = kyc.Dob;
            userDetails.DocExpireDate = kyc.DocExpireDate;
            userDetails.DocumentNumber = kyc.DocNumber;
            userDetails.IdIssuingCountry = kyc.IdIssuingCountry;
            return userDetails;
        }
        private static CustomerKyc FillKycDetails(CustomerKyc kycDetails, UserProfile userProfile, CustomerEntity customer, AddressEntity customerAddress)
        {
            if (userProfile != null)
            {
                kycDetails.Id = userProfile.Id;
                kycDetails.FirstName = !string.IsNullOrWhiteSpace(userProfile.FirstName) ? userProfile.FirstName : customer.FirstName;
                kycDetails.LastName = !string.IsNullOrWhiteSpace(userProfile.LastName) ? userProfile.LastName : customer.LastName;
                kycDetails.Gender = !string.IsNullOrWhiteSpace(userProfile.Gender) ? userProfile.Gender : customer.Gender;
                kycDetails.Dob = userProfile.DOB ?? customer.DOB;
                kycDetails.DocExpireDate = userProfile.DocExpireDate;
                kycDetails.DocNumber = userProfile.DocumentNumber;
                kycDetails.KycCreatedDate = userProfile.CreatedDate;
                kycDetails.IdIssuingCountry = userProfile.IdIssuingCountry;
                kycDetails.PhoneCode = AesEncryptDecrypt.EncryptString(customer.PhoneCode);
                kycDetails.PhoneNo = AesEncryptDecrypt.EncryptString(customer.PhoneNo);
                kycDetails.Email = AesEncryptDecrypt.EncryptString(customer.Email);
                if (customerAddress != null)
                {
                    kycDetails.AddressDetails = new Addresses
                    {
                        Line1 = customerAddress.AddressLine1,
                        Line2 = customerAddress.AddressLine2,
                        State = customerAddress.State,
                        PostalCode = AesEncryptDecrypt.EncryptString(customerAddress.PostalCode),
                        //PhoneCode = AesEncryptDecrypt.EncryptString(customerAddress.PhoneCode),
                        // PhoneNumber = AesEncryptDecrypt.EncryptString(customerAddress.PhoneNumber),
                        //  Email = AesEncryptDecrypt.EncryptString(customerAddress.Email),
                        Country = customerAddress.Country,
                        City = customerAddress.City,
                        FavoriteName = customerAddress.FavoriteName,
                    };
                }
                kycDetails.KycRemarks = customer.KycRemarks;
                kycDetails.KycState = customer.KYCState;
            }
            else
            {
                kycDetails.FirstName = customer.FirstName;
                kycDetails.LastName = customer.LastName;
                kycDetails.Gender = customer.Gender;
                kycDetails.Dob = customer.DOB;
                kycDetails.PhoneCode = AesEncryptDecrypt.EncryptString(customer.PhoneCode);
                kycDetails.PhoneNo = AesEncryptDecrypt.EncryptString(customer.PhoneNo);
                kycDetails.IdIssuingCountry = customer.PhoneNo;
                kycDetails.Country = customer.Country;
                kycDetails.Email = AesEncryptDecrypt.EncryptString(customer.Email);
                kycDetails.KycRemarks = customer.KycRemarks;
                kycDetails.KycState = customer.KYCState;
            }
            return kycDetails;
        }

        private static Addresses FillPersonalCustomerAddress(Addresses addressDetailDto, AddressEntity customerAddress, CustomerEntity customer)
        {
            if (customerAddress != null)
            {
                addressDetailDto.Id = customerAddress.Id;
                addressDetailDto.Line1 = customerAddress.AddressLine1;
                addressDetailDto.Line2 = customerAddress.AddressLine2;
                addressDetailDto.City = customerAddress.City;
                addressDetailDto.State = customerAddress.State;
                addressDetailDto.PostalCode = customerAddress.PostalCode;
                //addressDetailDto.Town = customerAddress.Town;
                addressDetailDto.FavoriteName = customerAddress.FavoriteName;
                addressDetailDto.Country = !string.IsNullOrWhiteSpace(customerAddress.Country) ? customerAddress.Country : customer.Country;
                addressDetailDto.PhoneNumber = !string.IsNullOrWhiteSpace(customerAddress.PhoneNumber) ? customerAddress.PhoneNumber : customer.PhoneNo;
                addressDetailDto.PhoneCode = !string.IsNullOrWhiteSpace(customerAddress.PhoneCode) ? customerAddress.PhoneCode : customer.PhoneCode;
                addressDetailDto.Email = !string.IsNullOrWhiteSpace(customerAddress.Email) ? customerAddress.Email : customer.Email;
            }
            else
            {

                addressDetailDto.FavoriteName = customer.FullName;
                addressDetailDto.Country = customer.Country;
                addressDetailDto.PhoneNumber = customer.PhoneNo;
                addressDetailDto.PhoneCode = customer.PhoneCode;
                addressDetailDto.Email = customer.Email;
            }
            return addressDetailDto;
        }

        public async Task<KybDetails> SaveKYB(KybDetails kyb, Guid customerId)
        {
            _logger.Verbose(LoggerMessages.SaveKyb_Execution_Started_In_Service, kyb);
            _logger.Debug(LoggerMessages.SaveKyb_Retrieved, kyb);

            DecryptKybDetails(kyb);

            var userDetails = await GetUserDetails(customerId);
            if (userDetails == null)
            {
                _logger.Warning("User details not found for customer: {CustomerId}", customerId);
                return kyb;
            }

            var (customer, profile) = userDetails.Value;
            var userProfileId = await HandleUserProfileAsync(kyb, (customer, profile));

            if (userProfileId != Guid.Empty)
            {
                await HandleCompanyInfo(kyb, userProfileId);
                HandleDocuments(kyb, customer.UserId);
                UpdateKycLevel(customer);
            }

            await _kycContext.SaveChangesAsync();
            _ = Task.Run(() => _auditlogInfo.AuditlogEvent(customerId, KycConstants.KYB, kyb.Metadata ?? string.Empty, _logger, _configuration));
            _logger.Information(LoggerMessages.SaveKyb_Execution_Completed_In_Service);
            return kyb;
        }

        private async Task<(CustomerEntity customer, UserProfile profile)?> GetUserDetails(Guid customerId)
        {
            var result = await (from customer in _kycContext.membershipEntities
                                join user in _kycContext.UserProfiles
                                    on customer.UserId equals user.ExternalUserId into userGroup
                                from profile in userGroup.DefaultIfEmpty()
                                where customer.Id == customerId
                                select new { customer, profile })
                         .FirstOrDefaultAsync();

            return result == null ? null : (result.customer, result.profile);
        }


        private async Task<Guid> HandleUserProfileAsync(KybDetails kyb, (CustomerEntity customer, UserProfile profile) userDetails)
        {
            if (userDetails.profile == null)
            {
                var userProfile = FillInsertKybUserProfilesDetails(kyb, userDetails.customer, new UserProfile());
                _kycContext.UserProfiles.Add(userProfile);
                await _kycContext.SaveChangesAsync();
                return userProfile.Id;
            }
            else
            {
                userDetails.profile.FullName = kyb.CompanyName;
                userDetails.profile.Country = kyb.Country;
                _kycContext.UserProfiles.Update(userDetails.profile);
                return userDetails.profile.Id;
            }
        }

        public async Task HandleCompanyInfo(KybDetails kyb, Guid userProfileId)
        {
            var company = FillKybCompanyEntity(kyb, userProfileId, new CompanyInformation());
            _kycContext.CompanyInformation.Add(company);
            await _kycContext.SaveChangesAsync();
            kyb.Id = company.Id;
        }




        private void HandleDocuments(KybDetails kyb, Guid userId)
        {
            if (kyb.Documents == null) return;

            var documentsToAdd = kyb.Documents
               .Where(doc => !string.IsNullOrEmpty(doc.RecordStatus) &&
                             string.Equals(doc.RecordStatus, KycConstants.Added, StringComparison.OrdinalIgnoreCase))
               .Select(doc => new CustomerIdTypesEntity
               {
                   Id = Guid.NewGuid(),
                   UserId = userId,
                   IdType = doc.DocType,
                   Url = doc.Url,
                   Recorder = doc.Recorder,
                   IsDefault = true,
                   DocExpiryDate = doc.ExpiryDate,
                   IdNumber = doc.Number,
                   TypeId = kyb.Id,
                   DocUploadedDate = DateTime.UtcNow
               }).ToList();

            _kycContext.CustomerIdTypesEntities.AddRange(documentsToAdd);
        }


        private void UpdateKycLevel(CustomerEntity customer)
        {
            FillUpdateKycLevel(customer, 1, KycConstants.Business);
            _kycContext.membershipEntities.Update(customer);
        }

        private static void DecryptKybDetails(KybDetails kyb)
        {
            if (kyb == null) return;

            kyb.RegistrationNumber = kyb.RegistrationNumber != null ? AesEncryptDecrypt.DecryptString(kyb.RegistrationNumber) : null;
        }

        private static UserProfile FillInsertKybUserProfilesDetails(KybDetails kyb, CustomerEntity customer, UserProfile userProfile)
        {
            userProfile.Id = Guid.NewGuid();
            userProfile.ExternalUserId = customer.Id;
            userProfile.FullName = kyb.CompanyName;
            userProfile.Country = kyb.Country;
            userProfile.CreatedDate = DateTime.UtcNow;
            return userProfile;
        }

        private static CompanyInformation FillKybCompanyEntity(KybDetails kyb, Guid userProfileId, CompanyInformation company)
        {
            company.Id = Guid.NewGuid();
            company.UserProfileId = userProfileId;
            company.Name = kyb.CompanyName;
            company.RegistrationNumber = kyb.RegistrationNumber;
            company.DateofIncorporation = kyb.DateOfRegistration;
            company.Country = kyb.Country;
            company.CreatedDate = DateTime.UtcNow;
            company.Website = kyb.Website;
            company.Street = kyb.Street;
            company.State = kyb.State;
            company.BuildingNumber = kyb.BuildingNumber;
            company.Town = kyb.Town;
            company.PostCode = kyb.PostCode;
            company.FlatNumber = kyb.FlatNumber;
            company.IsDefault = true;
            company.Line2 = kyb.Line2;

            return company;
        }

        private static AddressEntity FillKybAddressEntityToModel(Addresses addressDetailDto, CustomerEntity customer, AddressEntity customerAddress)
        {
            customerAddress.Id = Guid.NewGuid();
            customerAddress.CustomerId = customer.Id;
            //customerAddress.FirstName = addressDetailDto.FirstName;
            //customerAddress.LastName = addressDetailDto.LastName;
            customerAddress.FavoriteName = addressDetailDto.FavoriteName;
            customerAddress.Country = addressDetailDto.Country;
            customerAddress.State = addressDetailDto.State;
            customerAddress.City = addressDetailDto.City;
            //customerAddress.Town = addressDetailDto.Town;
            customerAddress.AddressLine1 = addressDetailDto.Line1;
            customerAddress.AddressLine2 = addressDetailDto.Line2;
            customerAddress.PostalCode = addressDetailDto.PostalCode;
            customerAddress.PhoneNumber = addressDetailDto.PhoneNumber;
            customerAddress.PhoneCode = addressDetailDto.PhoneCode;
            customerAddress.Email = addressDetailDto.Email;
            customerAddress.IsDefault = true;
            customerAddress.CreatedDate = DateTime.UtcNow;
            customerAddress.CreatedBy = customer.FullName;
            customerAddress.IsDummyAddress = false;
            return customerAddress;
        }

        private static AddressEntity FillUpdateAddressEntityToModel(Addresses addressDetailDto, CustomerEntity customer, AddressEntity customerAddress)
        {
            //customerAddress.FirstName = addressDetailDto.FirstName;
            //customerAddress.LastName = addressDetailDto.LastName;
            customerAddress.FavoriteName = addressDetailDto.FavoriteName;
            customerAddress.Country = addressDetailDto.Country;
            customerAddress.State = addressDetailDto.State;
            customerAddress.City = addressDetailDto.City;
            //customerAddress.Town = addressDetailDto.Town;
            customerAddress.AddressLine1 = addressDetailDto.Line1;
            customerAddress.AddressLine2 = addressDetailDto.Line2;
            customerAddress.PostalCode = addressDetailDto.PostalCode;
            customerAddress.PhoneNumber = addressDetailDto.PhoneNumber;
            customerAddress.PhoneCode = addressDetailDto.PhoneCode;
            customerAddress.Email = addressDetailDto.Email;
            //customerAddress.LastName = addressDetailDto.LastName;
            customerAddress.ModifiedDate = DateTime.UtcNow;
            customerAddress.ModifiedBy = customer.FullName;
            customerAddress.IsDefault = true;
            customerAddress.IsDummyAddress = false;
            return customerAddress;
        }

        private static void FillUpdateCompanyInfoDetails(KybDetails kyb, CompanyInformation companyInfo)
        {
            companyInfo.Name = kyb.CompanyName;
            companyInfo.RegistrationNumber = kyb.RegistrationNumber;
            companyInfo.DateofIncorporation = kyb.DateOfRegistration;
            companyInfo.Country = kyb.Country;
            companyInfo.CreatedDate = DateTime.UtcNow;
            companyInfo.Website = kyb.Website;
            companyInfo.Street = kyb.Street;
            companyInfo.State = kyb.State;
            companyInfo.BuildingNumber = kyb.BuildingNumber;
            companyInfo.Town = kyb.Town;
            companyInfo.PostCode = kyb.PostCode;
            companyInfo.FlatNumber = kyb.FlatNumber;
            companyInfo.IsDefault = true;
        }

        private static UserProfile UpdateKybUserProfileDetails(KybDetails kyb, UserProfile userDetails)
        {
            userDetails.FullName = kyb.CompanyName;
            userDetails.Country = kyb.Country;
            return userDetails;
        }

        private static Addresses FillAddressEntity2KybModel(Addresses addressDetails, AddressEntity customerAddress)
        {
            addressDetails.Id = customerAddress.Id;
            //addressDetails.FirstName = customerAddress.FirstName;
            //addressDetails.LastName = customerAddress.LastName;
            addressDetails.FavoriteName = customerAddress.FavoriteName;
            addressDetails.Country = customerAddress.Country;
            addressDetails.State = customerAddress.State;
            addressDetails.City = customerAddress.City;
            addressDetails.Line1 = customerAddress.AddressLine1;
            addressDetails.Line2 = customerAddress.AddressLine2;
            addressDetails.PostalCode = customerAddress.PostalCode;
            addressDetails.PhoneNumber = customerAddress.PhoneNumber;
            addressDetails.PhoneCode = customerAddress.PhoneCode;
            addressDetails.Email = customerAddress.Email;
            //addressDetails.Town = customerAddress.Town;
            return addressDetails;
        }

        private static void FillKybProfileDetails(CompanyKyb kybDetails, UserProfile userProfile, CompanyInformation? companyDetails, CustomerEntity customer)
        {
            kybDetails.Id = userProfile.Id;
            kybDetails.CompanyName = userProfile.FullName ?? customer.BusinessName;
            kybDetails.RegistrationNumber = companyDetails?.RegistrationNumber;
            kybDetails.DateOfRegistration = companyDetails?.DateofIncorporation ?? customer.IncorporationDate;
            kybDetails.Country = companyDetails.Country;
            kybDetails.Website = companyDetails?.Website;
            kybDetails.CreatedDate = companyDetails.CreatedDate;
            kybDetails.Street = companyDetails?.Street;
            kybDetails.State = companyDetails?.State;
            kybDetails.BuildingNumber = companyDetails?.BuildingNumber;
            kybDetails.Town = companyDetails?.Town;
            kybDetails.FlatNumber = companyDetails?.FlatNumber;
            kybDetails.IsDefault = true;
            kybDetails.PostCode = companyDetails.PostCode;
            kybDetails.Line2 = companyDetails.Line2;
            kybDetails.KycState = customer.KYCState;
            kybDetails.KycRemarks = customer.KycRemarks;
        }

        private static CustomerIdTypesEntity FillDocDetailsModelToCustomerIdTypeEntity(CompanyOfficial ubo, CompanyBeneficiaries beneficiaries, CustomerIdTypesEntity customerIdTypesEntity)
        {
            customerIdTypesEntity.Id = Guid.NewGuid();
            customerIdTypesEntity.TypeId = beneficiaries.Id;
            customerIdTypesEntity.IdType = ubo.DocDetails?.Type;
            customerIdTypesEntity.IdNumber = ubo.DocDetails?.Number;
            customerIdTypesEntity.Recorder = 1;
            customerIdTypesEntity.ProfilePicFront = ubo.DocDetails?.FrontImage;
            customerIdTypesEntity.ProfilePicBack = ubo.DocDetails?.BackImage;
            customerIdTypesEntity.DocExpiryDate = ubo.DocDetails?.ExpiryDate;
            return customerIdTypesEntity;
        }

        private static CompanyBeneficiaries FillInsertCompanyBeneficiaries(Guid companyInfoId, CompanyOfficial ubo, CompanyBeneficiaries beneficiaries, string type)
        {
            beneficiaries.Id = Guid.NewGuid();
            beneficiaries.CompanyInfoId = companyInfoId;
            beneficiaries.FirstName = ubo.Firstname;
            beneficiaries.LastName = ubo.Lastname;
            beneficiaries.MiddleName = ubo.MiddleName;
            if (ubo.Dob != null)
            {
                beneficiaries.Dob = ubo.Dob;
            }
            else if (ubo.DateOfRegistration != null)
            {
                beneficiaries.Dob = ubo.DateOfRegistration;
            }
            else
            {
                beneficiaries.Dob = null;
            }
            beneficiaries.PhoneNo = ubo.PhoneNumber;
            beneficiaries.Type = type;
            beneficiaries.SubType = ubo.UboPosition;
            beneficiaries.CreatedDate = DateTime.UtcNow;
            beneficiaries.PhoneCode = ubo.PhoneCode;
            beneficiaries.BeneficairyType = ubo.PositionWithCompany;
            beneficiaries.Email = ubo.Email;
            beneficiaries.CompanyName = ubo.CompanyName;
            beneficiaries.RegistrationNumber = ubo.RegistrationNumber;
            beneficiaries.Country = ubo.Country;
            beneficiaries.Remarks = ubo.Note;
            beneficiaries.ShareHolderPercentage = ubo.ShareHolderPercentage;
            return beneficiaries;
        }

        private void FillInsertCustomerIdTypes(CompanyOfficial ubos, CustomerIdTypesEntity customerIdTypes, CompanyBeneficiaries beneficiaries)
        {
            customerIdTypes.Id = Guid.NewGuid();
            customerIdTypes.TypeId = beneficiaries.Id;
            customerIdTypes.ProfilePicFront = ubos.DocDetails?.FrontImage;
            customerIdTypes.ProfilePicBack = ubos.DocDetails?.BackImage;
            customerIdTypes.IdType = ubos.DocDetails?.Type;
            customerIdTypes.IdNumber = ubos.DocDetails?.Number;
            customerIdTypes.DocExpiryDate = ubos.DocDetails?.ExpiryDate;
            customerIdTypes.Recorder = 1;
            _kycContext.CustomerIdTypesEntities.Add(customerIdTypes);
        }


        private void FillUBOInsertCustomerIdTypes(UboDocDetails docDetail, CustomerIdTypesEntity customerIdTypes, CompanyBeneficiaries beneficiaries, Guid userId)
        {
            if (docDetail == null)
                return;

            // Optional: skip empty/invalid docs
            if (string.IsNullOrWhiteSpace(docDetail.Type) && string.IsNullOrWhiteSpace(docDetail.Number))
                return;

            var customerIdType = new CustomerIdTypesEntity
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                TypeId = beneficiaries.Id,
                IdType = docDetail.Type?.Trim(),
                IdNumber = docDetail.Number?.Trim(),
                ProfilePicFront = docDetail.FrontImage,
                ProfilePicBack = docDetail.BackImage,
                DocExpiryDate = docDetail.ExpiryDate,
                Recorder = 1
            };

            _kycContext.CustomerIdTypesEntities.Add(customerIdType);
        }

        private static void FillUpdateCustomerIdTypes(CompanyOfficial ubos, CustomerIdTypesEntity customerIdTypes)
        {
            customerIdTypes.ProfilePicFront = ubos.DocDetails?.FrontImage;
            customerIdTypes.ProfilePicBack = ubos.DocDetails?.BackImage;
            customerIdTypes.IdType = ubos.DocDetails?.Type;
            customerIdTypes.IdNumber = ubos.DocDetails?.Number;
            customerIdTypes.DocExpiryDate = ubos.DocDetails?.ExpiryDate;
        }

        private static CompanyBeneficiaries FillUpdateBeneficiaryDetails(string type, CompanyOfficial ubos, CompanyBeneficiaries beneficiary)
        {
            beneficiary.FirstName = ubos.Firstname;
            beneficiary.LastName = ubos.Lastname;
            beneficiary.MiddleName = ubos.MiddleName;
            if (ubos.Dob != null)
            {
                beneficiary.Dob = ubos.Dob;
            }
            else if (ubos.DateOfRegistration != null)
            {
                beneficiary.Dob = ubos.DateOfRegistration;
            }
            else
            {
                beneficiary.Dob = null;
            }
            beneficiary.PhoneNo = ubos.PhoneNumber;
            beneficiary.PhoneCode = ubos.PhoneCode;
            beneficiary.Type = type;
            beneficiary.SubType = ubos.UboPosition;
            beneficiary.ShareHolderPercentage = ubos.ShareHolderPercentage;
            beneficiary.Remarks = ubos.Note;
            beneficiary.CreatedDate = DateTime.UtcNow;
            beneficiary.PhoneCode = ubos.PhoneCode;
            beneficiary.BeneficairyType = ubos.PositionWithCompany;
            beneficiary.Email = ubos.Email;
            beneficiary.CompanyName = ubos.CompanyName;
            beneficiary.RegistrationNumber = ubos.RegistrationNumber;
            beneficiary.Country = ubos.Country;
            beneficiary.ShareHolderPercentage = ubos.ShareHolderPercentage;
            return beneficiary;
        }

        private static CompanyBeneficiaries FillInsertBeneficiaryDetails(string type, Guid companyInfoId, CompanyOfficial ubos, CompanyBeneficiaries beneficiaries)
        {
            beneficiaries.Id = Guid.NewGuid();
            beneficiaries.CompanyInfoId = companyInfoId;
            beneficiaries.FirstName = ubos.Firstname;
            beneficiaries.LastName = ubos.Lastname;
            beneficiaries.MiddleName = ubos.MiddleName;
            if (ubos.Dob != null)
            {
                beneficiaries.Dob = ubos.Dob;
            }
            else if (ubos.DateOfRegistration != null)
            {
                beneficiaries.Dob = ubos.DateOfRegistration;
            }
            else
            {
                beneficiaries.Dob = null;
            }
            beneficiaries.PhoneNo = ubos.PhoneNumber;
            beneficiaries.Type = type;
            beneficiaries.SubType = ubos.UboPosition;
            beneficiaries.CreatedDate = DateTime.UtcNow;
            beneficiaries.PhoneCode = ubos.PhoneCode;
            beneficiaries.BeneficairyType = ubos.PositionWithCompany;
            beneficiaries.Email = ubos.Email;
            beneficiaries.CompanyName = ubos.CompanyName;
            beneficiaries.RegistrationNumber = ubos.RegistrationNumber;
            beneficiaries.Country = ubos.Country;
            beneficiaries.Remarks = ubos.Note;
            beneficiaries.ShareHolderPercentage = ubos.ShareHolderPercentage;
            return beneficiaries;
        }



        #endregion Private Methods

        public Task<string> createsender(Sender sender)
        {
            if (sender == null || sender.CustomerId == Guid.Empty)
                return Task.FromResult("Invalid sender data or customerId.");

            return Task.FromResult("Sender created successfully.");
        }

        #region sumsub
        public async Task MemberKycVerification(SumsubViewModel sumsub)
        {
            try
            {

                SqlConnection sqlConnection = new SqlConnection(CommonConnection.DBConnection);

                Guid Id = Guid.Parse(sumsub.ExternalUserId);
                var membership = await _kycContext.membershipEntities.Where(a => a.Id == Id).FirstOrDefaultAsync();

                var envConfigs = EnvConfiguration.GetENVConfiguration.config.Where(c => c.Name == "Sum Sub").ToDictionary(c => c.Name, c => c.ValueorJson);
                var sumSubValue = envConfigs.GetValueOrDefault("Sum Sub");

                string levelname = null;
                string? kyc = null;
                string? kyb = null;
                if (!string.IsNullOrEmpty(sumSubValue))
                {
                    var kycAndKybJson = JsonConvert.DeserializeObject<Dictionary<string, string>>(sumSubValue);

                    kyc = kycAndKybJson.GetValueOrDefault("kyc");
                    kyb = kycAndKybJson.GetValueOrDefault("kyb");
                }


                (levelname, var productsData, bool isPOA) = await ProdcutsData(membership, sumsub.LevelName);

                if (isPOA)
                {
                    if (CommonConnection.AppName == CommonConstants.AppName)
                    {


                        var bankProductIds = productsData
                            .Select(x => (Guid?)x.Id)
                            .ToList();

                        var customerBankWallets = await _kycContext.CustomerWalletEntities
                            .Where(a => a.CustomerId == membership.Id &&
                                        a.Type == CommonConstants.Banks &&
                                        bankProductIds.Contains(a.ProductId))
                            .ToListAsync();


                        if (customerBankWallets.Any(w =>
                            w.KycState != null && w.KycState.ToLower() == "approved"))
                            return;


                        if (levelname.ToLower() != sumsub.LevelName.ToLower())
                            return;


                        if (sumsub.Type.ToLower() == "applicantpending" || sumsub.Type.ToLower() == "applicantonhold")
                        {
                            UpdateWalletState(customerBankWallets, "Pending");
                            await _kycContext.SaveChangesAsync();
                            return;
                        }


                        if (sumsub.Type.ToLower() == "applicantreviewed" || sumsub.Type.ToLower() == "applicantworkflowcompleted")
                        {
                            var review = sumsub.ReviewResult;

                            if (review?.ReviewAnswer?.ToLower() == "green" && sumsub.ReviewStatus.ToLower() == "completed")
                            {
                                bool flowControl = await PoaDocumnets(sumsub, membership);
                                if (!flowControl)
                                    return;

                                string poaDetails = FillPOAData(sumsub.ApplicantId);
                                await POAAddress(membership, poaDetails);

                                UpdateWalletState(customerBankWallets, "Approved");
                                await _kycContext.SaveChangesAsync();
                                return;
                            }
                            if (review?.ReviewAnswer?.ToLower() == "red" && membership != null)
                            {
                                UpdateWalletState(customerBankWallets, "Rejected");
                                await _kycContext.SaveChangesAsync();
                                return;
                            }
                        }
                    }
                }


                //if (kyc.ToLower() == sumsub.LevelName.ToLower() || kyb.ToLower() == sumsub.LevelName.ToLower())
                else
                {
                    await Task.Delay(5000);
                    if (sumsub.Type.ToLower() == "applicantcreated")
                    {
                        Guid externalId = Guid.Parse(sumsub.ExternalUserId);
                        var customerData = await _kycContext.membershipEntities.Where(a => a.Id == externalId).FirstOrDefaultAsync();
                        if (customerData != null && string.IsNullOrEmpty(customerData.KYCState))
                        {
                            var status = string.Empty;
                            customerData.KYCState = "Init";
                            var Type = customerData.AccountType?.ToLower() == "business" ? "KYB" : "KYC";

                            // User History
                            //await SaveStatusHistory(customerData, $"{Type} {CommonConstants.Submitted}", CommonConstants.Registered, CommonConstants.Customer);

                            //KYCANDKYB History
                            await SaveStatusHistory(customerData, $"{Type} Process Started", CommonConstants.Init, "KYC/KYB");

                            _kycContext.membershipEntities.Update(customerData);

                            await _kycContext.SaveChangesAsync();

                            EmailNotifications.NotificationServiceBus(customerData.Id, customerData.UserId, Type, Type, customerData.KYCState, _configuration, _logger);
                        }
                    }

                    else if (sumsub.Type.ToLower() == "applicantpending" || sumsub.Type.ToLower() == "applicantonhold")
                    {
                        Guid externalId = Guid.Parse(sumsub.ExternalUserId);
                        var customerData = await _kycContext.membershipEntities.Where(a => a.Id == externalId).FirstOrDefaultAsync();

                        if (customerData != null && customerData.KYCState.ToUpper() == "SUBMITTED" || customerData.KYCState.ToUpper() == "INIT" || customerData.KYCState.ToUpper() == "REJECTED")
                        {
                            var status = customerData.KYCState;
                            customerData.KYCState = "Pending";
                            _kycContext.membershipEntities.Update(customerData);
                            var Type = customerData.AccountType?.ToLower() == "business" ? "KYB" : "KYC";
                            // User History
                            //await SaveStatusHistory(customerData, $"{Type} {CommonConstants.Pending}", CommonConstants.Registered, CommonConstants.Customer);
                            //KYCANDKYB History
                            await SaveStatusHistory(customerData, $"{Type} Process Pending", CommonConstants.Pending, "KYC/KYB");


                            await Nofitications.SendNofitications(customerData.Id, Type, $"Your {Type} verification is currently pending. You will be notified once it is approved", "KYC/KYB", "Customer");
                            EmailNotifications.NotificationServiceBus(customerData.Id, customerData.UserId, Type, Type, customerData.KYCState, _configuration, _logger);
                        }
                    }

                    else if (sumsub.Type.ToLower() == "applicantreviewed")
                    {
                        await Task.Delay(5000);
                        Guid externalId = Guid.Parse(sumsub.ExternalUserId);
                        var customerData = await _kycContext.membershipEntities.Where(a => a.Id == externalId).FirstOrDefaultAsync();
                        UserModel model = new UserModel();
                        string? emprole = customerData.Role;
                        var Type = customerData.AccountType?.ToLower() == "business" ? "KYB" : "KYC";
                        var registrationProcess = GetConfiguration("Registration Process");
                        var req = JsonConvert.DeserializeObject<RegistrationProcess>(registrationProcess);
                        bool? IsCustAdminApproval = req.IsCustAdminApproval;
                        bool? isintilakyc = req.IsInitialKycRequired;
                        bool? isApprovalRequireWhileSignup = req?.IsApprovalRequireWhileSignup ?? false;
                        if (customerData.KYCState != null && customerData.KYCState.ToLower() != "approved" && (customerData.KYCState.ToLower() != "rejected" || string.IsNullOrEmpty(customerData.ReKYC) || customerData.ReKYC.ToLower() == "reapply"))
                        {
                            if (sumsub.ReviewResult != null && sumsub.ReviewResult.ReviewAnswer?.ToUpper() == "GREEN" && sumsub.ReviewStatus.ToUpper() == "COMPLETED")
                            {
                                if (customerData != null && customerData.KYCState.ToUpper() == "PENDING" || customerData.KYCState.ToUpper() == "REJECTED")
                                {
                                    Fillmembershipentity2model(sumsub, customerData, model);

                                    #region SumSubVerification

                                    _logger.Information(CommonConstants.GetUserDetailsByUserId_Execution_Started);
                                    await GetUserDetailsByUserId(model, customerData);
                                    _logger.Information(CommonConstants.GetUserDetailsByUserId_Execution_Completed);
                                    var status = customerData.KYCState;
                                    customerData.KYCState = CommonConstants.Approved;
                                    customerData.ReKYC = null;
                                    customerData.KycRemarks = null;
                                    _kycContext.membershipEntities.Update(customerData);
                                    // User History
                                    //  await SaveStatusHistory(customerData, $"{Type} {CommonConstants.Approved}", CommonConstants.Approval_In_Progress, CommonConstants.Customer);
                                    //KYCANDKYB History
                                    await SaveStatusHistory(customerData, $"{Type} Process Completed", CommonConstants.Approved, "KYC/KYB");


                                    if (IsCustAdminApproval == false)
                                    {
                                        customerData.PooledAccount = CommonConnection.PooledAccount != null ? CommonConnection.PooledAccount : null;
                                        customerData.Theme = CommonConnection.AppTheme != null ? CommonConnection.AppTheme : null;
                                        customerData.State = CommonConstants.Approved;
                                        customerData.ModifiedDate = DateTime.UtcNow;
                                        await AutoApprovalHistory(customerData);
                                    }
                                    #endregion SumSubVerification

                                    if (customerData.Role.ToLower() == "employee")
                                    {
                                        customerData.Role = "Personal";
                                    }
                                    _kycContext.membershipEntities.Update(customerData);

                                    EmailNotifications.NotificationServiceBus(customerData.Id, customerData.UserId, Type, Type, customerData.KYCState, _configuration, _logger);

                                }
                                UpdateActivityStatus(sqlConnection, "Success", "SumSub Applicant Verification Completed", customerData.Id, "Onboarding", "SumSub");
                                await _kycContext.SaveChangesAsync();


                                if (emprole.ToLower() == "employee")
                                {
                                    await Nofitications.SendNofitications(customerData.Id, Type, $"Your {Type} verification has been approved. You can now apply for cards, make payments, and use your wallets. Please log out and log back in to access these features.", "KYC/KYB", "Customer");
                                }
                                else
                                {
                                    await Nofitications.SendNofitications(customerData.Id, Type, $"Your {Type} verification has been successfully approved.", "KYC/KYB", "Customer");
                                }
                                await CustomerApprovals(customerData, IsCustAdminApproval, isintilakyc, emprole, isApprovalRequireWhileSignup);

                                await EmployeeApprvals(customerData, emprole);
                            }
                        }
                        if (sumsub.ReviewResult != null && sumsub.ReviewResult.ReviewAnswer?.ToUpper() == "RED" && customerData != null)
                        {
                            var status = customerData.KYCState;
                            customerData.KYCState = CommonConstants.Rejected;
                            if (sumsub.ReviewResult.reviewRejectType.ToLower() == "retry" || sumsub.ReviewResult.reviewRejectType.ToLower() == "final")
                            {
                                customerData.ReKYC = "ReApply";
                                customerData.KycRemarks = $"{sumsub.ReviewResult.ModerationComment} {sumsub.ReviewResult.ClientComment}".Trim();
                            }
                            _kycContext.membershipEntities.Update(customerData);
                            //     await SaveStatusHistory(customerData, $"{Type} Rejected", CommonConstants.Approval_In_Progress, "Customer");

                            await SaveStatusHistory(customerData, $"{Type} Process Rejected", CommonConstants.Rejected, "KYC/KYB");

                            UpdateActivityStatus(sqlConnection, "Failed", "SumSub Applicant Verification Rejected", customerData.Id, "Onboarding", "SumSub");

                            await _kycContext.SaveChangesAsync();

                            await Nofitications.SendNofitications(customerData.Id, Type, $"Unfortunately, your {Type} verification has been rejected.Please Contact Support Team.", "KYC/KYB", "Customer");
                            EmailNotifications.NotificationServiceBus(customerData.Id, customerData.UserId, Type, Type, customerData.KYCState, _configuration, _logger);

                        }
                    }

                    else if (sumsub.Type.ToLower() == "applicantkytonhold")
                    {
                        Guid KytDataTxnId = Guid.Parse(sumsub.KytDataTxnId);
                        var txndata = await _kycContext.TransactionEntities.Where(x => x.Id == KytDataTxnId).FirstOrDefaultAsync();

                        var payee = await _kycContext.payeeEntities.Where(x => x.Id == txndata.PayReceiveABId).FirstOrDefaultAsync();

                        if (sumsub.ReviewStatus.ToLower() == "onhold")
                        {
                            var applicantData = new
                            {
                                applicantParticipant = new
                                {
                                    type = payee.AccountType,
                                    fullName = $"{payee.FirstName} {payee.LastName}"
                                }
                            };

                            var apiResponse = await KYTTravelRuleOwnership(sumsub.KytTxnId, applicantData);
                            string json = await apiResponse.Content.ReadAsStringAsync();
                            var ownershipData = JsonConvert.DeserializeObject<Openpaiddetails.TravelRuleOwnershipResponse>(json);
                        }


                        if (txndata != null && txndata.AMLStatus.ToLower() == "pending")
                        {
                            txndata.AdminState = "Pending";
                            txndata.State = "Pending";
                            txndata.AMLStatus = "Pending";
                            _kycContext.TransactionEntities.Update(txndata);
                            _kycContext.SaveChanges();
                        }
                    }

                    else if (sumsub.Type.ToLower() == "applicantkyttxnreviewed" || sumsub.Type.ToLower() == "applicantkyttxnapproved")
                    {
                        Guid KytDataTxnId = Guid.Parse(sumsub.KytDataTxnId);
                        var txndata = await _kycContext.TransactionEntities.Where(x => x.Id == KytDataTxnId).FirstOrDefaultAsync();

                        var payee = await _kycContext.payeeEntities.Where(x => x.Id == KytDataTxnId).FirstOrDefaultAsync();

                        if (txndata != null && (txndata.AMLStatus == null || txndata.AMLStatus.ToLower() != "approved"))
                        {

                            var customer = await _kycContext.membershipEntities.FirstOrDefaultAsync(x => x.Id == txndata.CustomerId);
                            var wallet = await _kycContext.CustomerWalletEntities.FirstOrDefaultAsync(x => x.Id == txndata.CustomerWalletId);
                            if (sumsub.ReviewResult != null && sumsub.ReviewResult.ReviewAnswer?.ToUpper() == "GREEN" && sumsub.ReviewStatus.ToUpper() == "COMPLETED")
                            {
                                HttpResponseMessage responses = await KYTSumsubScore(sumsub.KytTxnId);

                                if (!responses.IsSuccessStatusCode)
                                {
                                    string responseContent = await responses.Content.ReadAsStringAsync();
                                    _logger.Error($"Error in SumsubSubmitTransaction: {responseContent}");

                                }
                                else
                                {
                                    var obj = ContentToString(responses.Content);
                                    SumsubSubmitTransaction sumsubSubmitTransaction = JsonConvert.DeserializeObject<SumsubSubmitTransaction>(obj);
                                    var riskscore = sumsubSubmitTransaction;
                                    var exchangewallet = await _kycContext.CustomerWalletEntities.Where(x => x.Id == txndata.CustomerWalletId).FirstOrDefaultAsync();
                                    var product = await _kycContext.ProductsEntities.Where(x => x.Id == exchangewallet.ProductId).FirstOrDefaultAsync();

                                    var adminAprrovals = _kycContext.TenantConfigurationEntities.Where(x => x.Name == "TransactionApproval").Select(x => x.ValueOrJson).FirstOrDefault();
                                    var tenantConfigurationData = JsonConvert.DeserializeObject<TenentConfigurationViewModel>(adminAprrovals);
                                    await BankAdminApprovals(txndata, riskscore, tenantConfigurationData);

                                    await PooledAccountsApprovals(txndata, riskscore, tenantConfigurationData, product);

                                    if (txndata.TxType.ToLower() == "deposit" && txndata.TxSource.ToLower() != "banks" && product.Type.ToLower() != "pooledfiat")
                                    {
                                        await DepositWithdrawAdminApprovals(sumsub, txndata, riskscore, tenantConfigurationData);
                                        var minLimit = await _kycContext.commissionEntities.Where(a => a.Currency == wallet.Currency && a.ProductId == wallet.ProductId && a.Action.ToUpper() == "DEPOSITCRYPTO").Select(a => a.MinLimit ?? 0).FirstOrDefaultAsync();
                                        if (txndata.Volume > minLimit)
                                        {
                                            await WalletAmountAdded(txndata);
                                            var IsNativeCoin = await _kycContext.WalletConfigurations.Where(a => a.WalletCode == wallet.Currency && a.Network == wallet.Network).Select(a => a.IsNativeCoin).FirstOrDefaultAsync();
                                            KYTCryptoSweeping(txndata, customer, wallet, IsNativeCoin);
                                            WithdrawalGas withdrawalGas = new WithdrawalGas
                                            {
                                                ValutId = customer?.VaultAccountId,
                                                WalletAddress = wallet.AccNoOrCryptoAddress,
                                                NetWork = txndata.Network,
                                                TransactionId = txndata.Id
                                            };
                                            if (txndata.Amount >= 0 && IsNativeCoin != true)
                                            {
                                                await FillFisrtTimeDepositGas(withdrawalGas);
                                            }
                                        }
                                        await customerLevelBonusServiceBus(txndata);
                                        await Nofitications.SendNofitications(txndata.CustomerId ?? Guid.Empty, txndata.TXActionType, $"Your {txndata.TxType.ToLower()} of {SetCrypto(txndata.Amount ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {txndata.TxWallet} {TransactionConstants.IsApproved}", TransactionConstants.Exchange, CommonConstants.Customer);
                                        EmailNotifications.NotificationServiceBus(txndata.Id, txndata.CustomerId.Value, "transaction", "DepositCrypto", txndata.State, _configuration, _logger);
                                    }
                                    if (txndata.TxType.ToLower() == "withdraw" && txndata.TxSource.ToLower() != "banks" && product.Type.ToLower() != "pooledfiat")
                                    {
                                        List<AdminSweepAddress> adminSweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration);
                                        var collectionVault = adminSweepAddresses.FirstOrDefault(a => a.AddressType == "WithdrawVault" && a.Coin.ToUpper() == wallet.Currency.ToUpper() && a.NetWork == wallet.Network);

                                        WithdrawalGas Gas = new WithdrawalGas();

                                        Gas.ValutId = collectionVault.VaultId;
                                        Gas.WalletAddress = collectionVault.Address;
                                        Gas.NetWork = collectionVault.NetWork;
                                        Gas.TransactionId = txndata.Id;

                                        await withdrawfillgas(Gas);

                                        if (riskscore.score != null)
                                        {
                                            txndata.KytTxnId = sumsub.KytTxnId;
                                            txndata.RiskScore = riskscore.score;
                                        }
                                        //if (txndata.TxSource.ToLower() != "banks")
                                        //{
                                        //    txndata.AdminState = "Approved";
                                        //    txndata.State = "Approved";
                                        //}
                                        txndata.AMLStatus = "Approved";
                                        txndata.AMLProvider = "Sumsub";
                                        _kycContext.TransactionEntities.Update(txndata);
                                        _kycContext.SaveChanges();
                                    }
                                    InsertRegeMetadata(txndata.TxRef, txndata.Id, txndata.TxType, sumsub, sumsub.ReviewResult.ReviewAnswer, riskscore);

                                    await _kycContext.SaveChangesAsync();
                                }
                            }
                        }

                        if (payee != null && payee.AMLStatus.ToLower() != "approved")
                        {
                            if (sumsub.ReviewResult != null && sumsub.ReviewResult.ReviewAnswer?.ToUpper() == "GREEN" && sumsub.ReviewStatus.ToUpper() == "COMPLETED")
                            {
                                if (sumsub.ReviewResult != null && sumsub.ReviewResult.ReviewAnswer?.ToUpper() == "GREEN" && sumsub.ReviewStatus.ToUpper() == "COMPLETED")
                                {
                                    HttpResponseMessage responses = await KYTSumsubScore(sumsub.KytTxnId);

                                    if (!responses.IsSuccessStatusCode)
                                    {
                                        string responseContent = await responses.Content.ReadAsStringAsync();
                                        _logger.Error($"Error in SumsubSubmitTransaction: {responseContent}");

                                    }
                                    else
                                    {
                                        var obj = ContentToString(responses.Content);
                                        SumsubSubmitTransaction sumsubSubmitTransaction = JsonConvert.DeserializeObject<SumsubSubmitTransaction>(obj);
                                        var riskscore = sumsubSubmitTransaction;
                                        var adminAprrovals = _kycContext.TenantConfigurationEntities.Where(x => x.Name == "TransactionApproval").Select(x => x.ValueOrJson).FirstOrDefault();
                                        var tenantConfigurationData = JsonConvert.DeserializeObject<TenentConfigurationViewModel>(adminAprrovals);

                                        var paycrypto = tenantConfigurationData.payee_crypto_requires_admin_approval;

                                        if (paycrypto != "true")
                                        {
                                            payee.WhiteListState = "Approved";
                                        }

                                        payee.Status = RecordStatus.Active;
                                        payee.AMLStatus = "Approved";
                                        payee.Riskscore = riskscore.score;
                                        payee.AMLProvider = "Sumsub";
                                        _kycContext.payeeEntities.Update(payee);

                                        InsertRegeMetadata(payee.AccNoorWalletAddress, payee.Id, "Payee", sumsub, sumsub.ReviewResult.ReviewAnswer, riskscore);

                                        await _kycContext.SaveChangesAsync();
                                    }
                                }
                            }
                        }
                    }

                    else if (sumsub.Type.ToLower() == "applicantkyttxnrejected")
                    {
                        Guid KytDataTxnId = Guid.Parse(sumsub.KytDataTxnId);
                        var txndata = await _kycContext.TransactionEntities.Where(x => x.Id == KytDataTxnId).FirstOrDefaultAsync();
                        var payee = await _kycContext.payeeEntities.Where(x => x.Id == KytDataTxnId).FirstOrDefaultAsync();

                        if (txndata != null && (txndata.AMLStatus == null || txndata.AMLStatus.ToLower() == "pending" || txndata.AMLStatus.ToLower() == "approved"))
                        {
                            if (sumsub.ReviewResult != null && sumsub.ReviewResult.ReviewAnswer?.ToUpper() == "RED")
                            {
                                HttpResponseMessage responses = await KYTSumsubScore(sumsub.KytTxnId);

                                if (!responses.IsSuccessStatusCode)
                                {
                                    string responseContent = await responses.Content.ReadAsStringAsync();
                                    _logger.Error($"Error in SumsubSubmitTransaction: {responseContent}");

                                }
                                else
                                {
                                    var obj = ContentToString(responses.Content);
                                    SumsubSubmitTransaction sumsubSubmitTransaction = JsonConvert.DeserializeObject<SumsubSubmitTransaction>(obj);
                                    var riskscore = sumsubSubmitTransaction;

                                    if (riskscore.score != null)
                                    {
                                        txndata.KytTxnId = sumsub.KytTxnId;
                                        txndata.RiskScore = riskscore.score;
                                    }
                                    txndata.AdminState = "Pending";
                                    txndata.State = "Pending";
                                    txndata.AMLStatus = "Rejected";
                                    txndata.AMLProvider = "Sumsub";
                                    _kycContext.TransactionEntities.Update(txndata);
                                    InsertRegeMetadata(txndata.TxRef, txndata.Id, txndata.TxType, sumsub, sumsub.ReviewResult.ReviewAnswer, riskscore);
                                    _kycContext.SaveChanges();
                                }
                            }

                        }

                        if (txndata != null && (txndata.AMLStatus == null || txndata.AMLStatus.ToLower() != "approved"))
                        {
                            if (sumsub.ReviewResult != null && sumsub.ReviewResult.ReviewAnswer?.ToUpper() == "RED")
                            {
                                HttpResponseMessage responses = await KYTSumsubScore(sumsub.KytTxnId);

                                if (!responses.IsSuccessStatusCode)
                                {
                                    string responseContent = await responses.Content.ReadAsStringAsync();
                                    _logger.Error($"Error in SumsubSubmitTransaction: {responseContent}");

                                }
                                else
                                {
                                    var obj = ContentToString(responses.Content);
                                    SumsubSubmitTransaction sumsubSubmitTransaction = JsonConvert.DeserializeObject<SumsubSubmitTransaction>(obj);
                                    var riskscore = sumsubSubmitTransaction;
                                    payee.RejectReason = "TravelRule Rejected";
                                    payee.AMLStatus = "Rejected";
                                    payee.Riskscore = riskscore.score;
                                    payee.AMLProvider = "Sumsub";
                                    _kycContext.payeeEntities.Update(payee);

                                    InsertRegeMetadata(payee.AccNoorWalletAddress, payee.Id, "Payee", sumsub, sumsub.ReviewResult.ReviewAnswer, riskscore);

                                    _kycContext.SaveChanges();
                                }
                            }
                        }
                    }
                }
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.SumSub };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.SumSub };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        private async Task customerLevelBonusServiceBus(TransactionEntity txndata)
        {
            decimal? referralamount = txndata.TotalReferelAmount ?? 0;
            if (txndata.ReferenceLevels != null && referralamount > 0 && txndata.State.ToLower() == "approved" && txndata.AdminState.ToLower() == "approved")
            {
                var json = string.Empty;
                CustomerLevelBonusDto customerLevelBonus = new();
                try
                {
                    customerLevelBonus.TransactionId = txndata.Id;
                    customerLevelBonus.CustomerId = txndata.CustomerId.Value;

                    json = JsonConvert.SerializeObject(customerLevelBonus);
                    _logger.Information(WalletLoggers.CustomerLevelBonus_Request_Object, json);

                    SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("CustomerLevelBonus:ServiceBusPublisher").Value, _configuration.GetSection("CustomerLevelBonus:ServiceBusTopic").Value);

                    await senders.SendMessage(customerLevelBonus);
                }
                catch
                {
                    _logger.Error(WalletLoggers.CustomerLevelBonusDto_Service_Bus_Failed, json);
                }
            }
        }

        private async Task PooledAccountsApprovals(TransactionEntity txndata, SumsubSubmitTransaction riskscore, TenentConfigurationViewModel? tenantConfigurationData, ProductsEntity products)
        {
            if (txndata.TxType.ToLower() == "deposit" && txndata.TxSubType.ToLower() == "fiat" && products.Type.ToLower() == "pooledfiat")
            {
                decimal amount = txndata.Amount.Value;
                FiatApprovals? approvaladminconfiguration = JsonConvert.DeserializeObject<FiatApprovals>(CommonConnection.AdminApprovals);

                var FiatDepositAdminApprovalRequired = approvaladminconfiguration.IsFiatDepositAdminApprovalRequired;
                if (FiatDepositAdminApprovalRequired != true)
                {
                    txndata.AdminState = "Approved";
                    txndata.State = "Approved";

                    await WalletsDepositFiatAmountsAdding(txndata);

                    await Nofitications.SendNofitications(txndata.CustomerId ?? Guid.Empty, WalletConstant.DepositFiat, $"Your deposit of {amount.ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {txndata.TxWallet} " + (txndata.State?.ToLower() == "pending" ? "is pending" : txndata.State?.ToLower() == "approved" ? "has been approved." : "has been rejected."), WalletConstant.Exchange, "");
                    EmailNotifications.NotificationServiceBus(txndata.Id, txndata.CustomerId.Value, "DepositFiat", "DepositFiat", txndata.State, _configuration, _logger);
                }
                txndata.AMLStatus = "Approved";
                txndata.AMLProvider = "Sumsub";
                txndata.RiskScore = riskscore.score;
                txndata.KytTxnId = riskscore.id;
                _kycContext.TransactionEntities.Update(txndata);
                await _kycContext.SaveChangesAsync();
                await customerLevelBonusServiceBus(txndata);
            }

            if (txndata.TxType.ToLower() == "withdraw" && txndata.TxSubType.ToLower() == "fiat" && products.Type.ToLower() == "pooledfiat")
            {
                decimal amount = txndata.Amount.Value;
                FiatApprovals? approvaladminconfiguration = JsonConvert.DeserializeObject<FiatApprovals>(CommonConnection.AdminApprovals);

                var FiatWithdrawAdminApprovalRequired = approvaladminconfiguration.IsFiatWithdrawAdminApprovalRequired;
                if (FiatWithdrawAdminApprovalRequired != true)
                {
                    txndata.AdminState = "Approved";
                    txndata.State = "Approved";

                    //   await WalletsWithdrawFiat(txndata);
                    await Nofitications.SendNofitications(txndata.CustomerId.Value, WalletConstant.WithdrawFiat, "Your " + txndata.TxType.ToLower() + " of " + SetFiat(txndata.Volume ?? 0).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + " " + txndata.TxWallet + " " + WalletConstant.IsApproved, WalletConstant.Exchange, CommonConstants.Customer);
                    EmailNotifications.NotificationServiceBus(txndata.Id, txndata.CustomerId.Value, "Transaction", "WithdrawFiat", txndata.State, _configuration, _logger);

                }
                txndata.AMLStatus = "Approved";
                txndata.AMLProvider = "Sumsub";
                txndata.RiskScore = riskscore.score;
                txndata.KytTxnId = riskscore.id;
                _kycContext.TransactionEntities.Update(txndata);
                _kycContext.SaveChanges();
                await customerLevelBonusServiceBus(txndata);
            }
        }

        private async Task WalletsWithdrawFiat(TransactionEntity txndata)
        {
            CustomerWalletEntity customerWallet = await _kycContext.CustomerWalletEntities.Where(a => a.CustomerId == txndata.CustomerId && a.Id == txndata.CustomerWalletId).FirstOrDefaultAsync();

            CustomerWalletMaster customerWalletMaster = await _kycContext.customerWalletMasters.Where(a => a.Id == customerWallet.WalletId).FirstOrDefaultAsync();

            if (customerWalletMaster != null)
            {
                customerWalletMaster.Available -= txndata.Volume;
                _kycContext.customerWalletMasters.Update(customerWalletMaster);
            }
            if (customerWallet != null)
            {
                customerWallet.Amount -= txndata.Volume;
                _kycContext.CustomerWalletEntities.Update(customerWallet);
            }
        }

        private async Task WalletsDepositFiatAmountsAdding(TransactionEntity txndata)
        {
            if (txndata.TxType.ToLower() == "deposit" && txndata.TxSubType.ToLower() == "fiat" && txndata.TxSource.ToLower() == "wallets")
            {
                var customerWallet = await _kycContext.CustomerWalletEntities.FirstOrDefaultAsync(x => x.CustomerId == txndata.CustomerId && x.Id == txndata.CustomerWalletId && x.Currency == txndata.TxWallet);

                if (customerWallet != null)
                {
                    customerWallet.Amount += txndata.Amount;

                    var customerWalletMaster = await _kycContext.customerWalletMasters.FirstOrDefaultAsync(x => x.Id == customerWallet.WalletId);

                    if (customerWalletMaster != null)
                    {
                        customerWalletMaster.Available += txndata.Amount;
                        _kycContext.customerWalletMasters.Update(customerWalletMaster);
                    }
                    _kycContext.CustomerWalletEntities.Update(customerWallet);
                }
                if (CommonConnection.IsCommonFiatWallets == "true" && customerWallet.Type.ToLower() == "banks" && txndata.TxSubType.ToLower() == "fiat" && txndata.TxSource.ToLower() == "banks")
                {

                    var exchangeWalletList = await _kycContext.CustomerWalletEntities
                        .Where(x => x.Id != txndata.CustomerWalletId && x.Currency == txndata.TxWallet && x.CustomerId == txndata.CustomerId && x.Type.ToLower() == "exchange")
                        .ToListAsync();
                    List<CustomerWalletEntity> customerWalletEntityLst = new();
                    List<CustomerWalletMaster> customerWalletMasterEntityLst = new();
                    if (exchangeWalletList.Any())
                    {
                        foreach (var wallet in exchangeWalletList)
                        {
                            wallet.Amount = (wallet.Amount ?? 0) + txndata.Amount;
                            customerWalletEntityLst.Add(wallet);
                        }
                        _kycContext.CustomerWalletEntities.UpdateRange(customerWalletEntityLst);

                    }
                }
                if (txndata.TxDate != null)
                {
                    txndata.TxDate = DateTime.UtcNow;
                }
                else
                {
                    txndata.TxDate = DateTime.UtcNow;
                }
            }
        }


        public static decimal SetCrypto(decimal value)
        {
            if (value.ToString().Contains('.'))
            {
                string v1 = value.ToString().Split('.')[0];
                string v2 = value.ToString().Split('.')[1];
                v2 = v2.Length > 4 ? v2.Remove(4) : v2;
                value = Convert.ToDecimal(v1 + "." + v2);
            }
            return value;
        }
        private async Task PersonalDefalutAddress(CustomerEntity membershipDataEntity, UserData userData)
        {
            if (CommonConnection.IsKycKybDefaultAddress == "true")
            {
                var addr = userData?.FixedInfo?.addresses?.FirstOrDefault();
                if (addr != null)
                {
                    try
                    {
                        AddressEntity address = new AddressEntity
                        {
                            Id = Guid.NewGuid(),
                            CustomerId = userData.ExternalUserId,
                            PostalCode = addr.postCode ?? string.Empty,
                            State = addr.State ?? string.Empty,
                            AddressLine1 = addr.street ?? string.Empty,
                            AddressLine2 = addr.subStreet ?? string.Empty,
                            City = addr.town ?? string.Empty,
                            Country = await GetCountryNameFromCodeAsync(addr.Country ?? string.Empty),
                            CreatedDate = DateTime.UtcNow,
                            AddressType = "Registered Address",
                            //Email = membershipDataEntity.Email,
                            //PhoneNumber = membershipDataEntity.PhoneNo,
                            //PhoneCode = membershipDataEntity.PhoneCode,
                            CreatedBy = membershipDataEntity.UserName,
                            IsDefault = true,
                            IsDummyAddress = false,
                            FavoriteName = membershipDataEntity.FullName
                        };

                        _kycContext.AddressEntities.Add(address);
                        await _kycContext.SaveChangesAsync();
                    }
                    catch
                    {
                        // log if needed
                    }
                }
            }
        }
        private void UpdateWalletState(List<CustomerWalletEntity> wallets, string state)
        {
            foreach (var wallet in wallets)
            {
                wallet.KycState = state;
                _kycContext.CustomerWalletEntities.Update(wallet);
            }
        }
        private async Task<(string levelname, List<ProductsEntity>? productsData, bool isPOA)> ProdcutsData(CustomerEntity? membership, string levelname)
        {
            bool isPOA = false;
            var productsData = await _kycContext.ProductsEntities
        .Where(x => x.AppName == CommonConstants.Banks)
        .ToListAsync();

            if (productsData != null && productsData.Any())
            {
                foreach (var product in productsData)
                {
                    if (!string.IsNullOrWhiteSpace(product.KycRequirements))
                    {
                        var allConfigs = JsonConvert.DeserializeObject<List<KycRequirementConfig>>(product.KycRequirements) ?? new();
                        var config = allConfigs
                            .FirstOrDefault(c =>
                                c.AccountType == membership.AccountType &&
                                !string.IsNullOrWhiteSpace(c.Requirements)
                            );

                        if (config != null)
                        {
                            if (string.Equals(levelname, config.Requirements, StringComparison.OrdinalIgnoreCase))
                            {
                                isPOA = true;
                            }
                            else
                            {
                                isPOA = false;
                            }

                            break;
                        }
                    }
                }
            }

            return (levelname, productsData, isPOA);
        }

        private async Task<bool> PoaDocumnets(SumsubViewModel sumsub, CustomerEntity customerData)
        {
            var userprofile = await _kycContext.UserProfiles.Where(x => x.ApplicantId == sumsub.ApplicantId).FirstOrDefaultAsync();
            if (userprofile != null)
            {
                DocumentDetails documentDetails = null;
                string insepetionid;
                var response = await SendGetAsync($"/resources/applicants/{userprofile.ApplicantId}/one");
                if (response.StatusCode == HttpStatusCode.OK && response.Content != null)
                {
                    var obj = ContentToString(response.Content);
                    documentDetails = JsonConvert.DeserializeObject<DocumentDetails>(obj) ?? new DocumentDetails();

                }

                Proofs proofs = new();
                proofs = DocumentsData(documentDetails.id);

                string? type = null;
                long? imagesId = 0;
                string? profileImage = null;
                string? PassportImage = null;
                string? FileType = null;
                var idsData = _kycContext.CustomerIdTypesEntities.Where(x => x.UserId == customerData.UserId).FirstOrDefault();
                List<string> images = new List<string>();

                var residence = proofs.PROOF_OF_RESIDENCE;

                if (residence != null && residence.imageIds != null && residence.imageIds.Any())
                {
                    // Determine ID Type
                    var idType = string.IsNullOrWhiteSpace(residence.idDocType)
                        ? "PROOF_OF_RESIDENCE"
                        : residence.idDocType;

                    var validBlobs = new List<(int imageId, BlobDetails blob)>();

                    foreach (var imageId in residence.imageIds)
                    {
                        var blob = FillIdentityImagesData(documentDetails.inspectionId, imageId, idType);

                        if (blob != null && !string.IsNullOrWhiteSpace(blob.CompressedFile))
                        {
                            validBlobs.Add((imageId, blob));
                        }
                    }


                    if (!validBlobs.Any())
                        return false;


                    var frontBlob = validBlobs.First().blob.CompressedFile;


                    string? backBlob = validBlobs.Count > 1 ? validBlobs[1].blob.CompressedFile : null;

                    var row = new CustomerIdTypesEntity
                    {
                        Id = Guid.NewGuid(),
                        UserId = customerData.UserId,
                        IdType = KybDocumentUtils.GetDocumentNameByCode(idType),
                        ImageId = validBlobs.First().imageId,
                        Recorder = await NextRecorderAsync(customerData.UserId, idType),
                        IsDefault = true,
                        ProfilePicFront = frontBlob,
                        ProfileImage = null,
                        DocUploadedDate = DateTime.UtcNow
                    };


                    var rawNumber = documentDetails.info?.idDocs?.Select(x => x.number).FirstOrDefault();
                    if (!string.IsNullOrWhiteSpace(rawNumber))
                    {
                        var tokens = rawNumber.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                        row.IdNumber = tokens.Length > 0 ? tokens[^1] : rawNumber;
                    }


                    var validUntilStr = documentDetails.info?.idDocs?.Select(x => x.validUntil).FirstOrDefault();
                    if (DateTime.TryParse(validUntilStr, out var expiry))
                    {
                        row.DocExpiryDate = expiry;
                    }


                    bool isPersonal = customerData.AccountType?.Equals("personal", StringComparison.OrdinalIgnoreCase) ?? false;

                    if (!string.IsNullOrWhiteSpace(backBlob))
                    {
                        if (isPersonal)
                            row.BackDocImage = backBlob;
                        else
                            row.ProfilePicBack = backBlob;
                    }
                    bool exists = _kycContext.CustomerIdTypesEntities
                        .Any(x => x.UserId == customerData.UserId &&
                                  x.IdType.ToLower() == idType.ToLower());

                    if (!exists)
                    {
                        _kycContext.CustomerIdTypesEntities.Add(row);
                        await _kycContext.SaveChangesAsync();
                    }
                }

            }

            return true;
        }

        private async Task AutoApprovalHistory(CustomerEntity customerData)
        {
            var saveStatusHistory = new StatusHistory
            {
                ID = Guid.NewGuid(),
                TypeId = customerData.Id,
                Type = "Customer",
                CreatedDate = DateTime.UtcNow,
                SubType = "Customer",
                CreatedBy = "System",
                Status = CommonConstants.Approval_In_Progress,
                FromStatus = CommonConstants.Approved,
                CustomerSubStatus = customerData.State,
            };
            _kycContext.statusHistories.Add(saveStatusHistory);
            await _kycContext.SaveChangesAsync();
        }

        private async Task EmployeeApprvals(CustomerEntity customerData, string emprole)
        {
            if (string.IsNullOrEmpty(customerData.VaultAccountId) && customerData.KYCState.ToLower() == "approved" && emprole.ToLower() == "employee" && customerData.Role.ToLower() == "personal")
            {
                try
                {
                    Verification verification = new Verification();
                    verification.CustomerId = customerData.Id;
                    verification.IsRegister = true;
                    SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("KycVerification:ServiceBusPublisher").Value, _configuration.GetSection("KycVerification:ServiceBusTopic").Value);
                    await sender.SendMessage(verification);
                }
                catch (Exception ex)
                {
                    _logger.Error("Customer Wallets Creation Service Bus failed", ex.Message);
                }
            }
        }

        private async Task CustomerApprovals(CustomerEntity customerData, bool? IsCustAdminApproval, bool? Isintialkyc, string? emprole, bool? isApprovalRequireWhileSignup)
        {
            try
            {

                if (IsCustAdminApproval == false && customerData.State.ToLower() == "approved" && emprole.ToLower() != "employee" && isApprovalRequireWhileSignup == true)
                {
                    Verification verification = new Verification();
                    verification.CustomerId = customerData.Id;
                    verification.IsRegister = true;
                    SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("KycVerification:ServiceBusPublisher").Value, _configuration.GetSection("KycVerification:ServiceBusTopic").Value);
                    await sender.SendMessage(verification);
                    if (Isintialkyc == true)
                    {
                        await Nofitications.SendNofitications(customerData.Id, "Customer", $"Your Account verification has been successfully approved.", "Account", "Customer");
                        EmailNotifications.NotificationServiceBus(customerData.Id, customerData.Id, KycConstants.Customer, KycConstants.Customer, CommonConstants.Approved, _configuration, _logger);
                    }
                }
            }
            catch
            {
                _logger.Error("Customer Wallets Creation Service Bus failed", customerData);
            }
        }

        private async Task DepositWithdrawAdminApprovals(SumsubViewModel sumsub, TransactionEntity txndata, SumsubSubmitTransaction? riskscore, TenentConfigurationViewModel? tenantConfigurationData)
        {
            if (txndata.TxSource.ToLower() != "banks")
            {
                if (riskscore.score != null)
                {
                    txndata.KytTxnId = sumsub.KytTxnId;
                    txndata.RiskScore = riskscore.score;
                }
                if (txndata.TxSource.ToLower() != "banks")
                {
                    txndata.AdminState = "Approved";
                    txndata.State = "Approved";
                }
                txndata.AMLStatus = "Approved";
                txndata.AMLProvider = "Sumsub";
                _kycContext.TransactionEntities.Update(txndata);
                _kycContext.SaveChanges();
            }
        }

        private async Task BankAdminApprovals(TransactionEntity txndata, SumsubSubmitTransaction riskscore, TenentConfigurationViewModel? tenantConfigurationData)
        {
            if (txndata.TxType.ToLower() == "deposit" && txndata.TxSource.ToLower() == "banks")
            {
                var bankDepositFiatRequiresAdminApproval = tenantConfigurationData.bank_deposit_fiat_requires_admin_approval;
                if (bankDepositFiatRequiresAdminApproval != "true")
                {
                    txndata.AdminState = "Approved";
                    txndata.State = "Approved";
                    await BankDepositWalletAmountadded(txndata);
                }
                txndata.AMLStatus = "Approved";
                txndata.AMLProvider = "Sumsub";
                txndata.RiskScore = riskscore.score;
                txndata.KytTxnId = riskscore.id;
                _kycContext.TransactionEntities.Update(txndata);
                await _kycContext.SaveChangesAsync();
                await customerLevelBonusServiceBus(txndata);
                var amount = Convert.ToDecimal(txndata.Amount);
                await Nofitications.SendNofitications(txndata.CustomerId ?? Guid.Empty, "Bank Deposit Fiat", $"Your deposit request for {amount.ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {txndata.TxWallet} " + (txndata.State?.ToLower() == "pending" ? "is pending" : txndata.State?.ToLower() == "approved" ? "has been approved. The amount has been credited to your wallet." : "has been rejected."), WalletConstant.Exchange, "");
                EmailNotifications.NotificationServiceBus(txndata.Id, txndata.CustomerId.Value, CommonConstants.BankDepositFiat, CommonConstants.BankDepositFiat, CommonConstants.Approved, _configuration, _logger);

            }
            if (txndata.TxType.ToLower() == "withdraw" && txndata.TxSource.ToLower() == "banks")
            {
                var bankWithdrawFiatRequiresAdminApproval = tenantConfigurationData.bank_withdraw_fiat_requires_admin_approval;
                if (bankWithdrawFiatRequiresAdminApproval != "true")
                {


                    var customerWalletDetails = await _kycContext.CustomerWalletEntities.FirstOrDefaultAsync(x => x.CustomerId == txndata.CustomerId && x.Id == txndata.CustomerWalletId && x.Currency == txndata.TxWallet);
                    var product = await _kycContext.ProductsEntities.FirstOrDefaultAsync(a => a.Id == customerWalletDetails.ProductId);
                    var payee = await _kycContext.payeeEntities.FirstOrDefaultAsync(x => x.CustomerId == txndata.CustomerId && x.Id == txndata.PayReceiveABId);
                    await OpenpayWithdrawFillMethod(txndata.CustomerId.Value, customerWalletDetails, product, txndata, payee);
                    txndata.AdminState = "Approved";
                    txndata.State = "Pending";
                    //Nofitications.SendNofitications(txndata.CustomerId.Value, "Withdraw", $"Your withdrawal of {SetFiat(txndata.Volume ?? 0.0m)} {txndata.TxWallet} has been successfully processed.", "Bank");
                    //EmailNotifications.NotificationServiceBus(txndata.Id, txndata.CustomerId.Value, "WithdrawFiat", "WithdrawFiat", CommonConstants.Approved, _configuration, _logger);
                }
                txndata.AMLStatus = "Approved";
                txndata.AMLProvider = "Sumsub";
                txndata.RiskScore = riskscore.score;
                txndata.KytTxnId = riskscore.id;
                _kycContext.TransactionEntities.Update(txndata);
                _kycContext.SaveChanges();
                await customerLevelBonusServiceBus(txndata);
            }
        }

        private async Task OpenpayWithdrawFillMethod(Guid customerId, CustomerWalletEntity? customerWalletDetails, ProductsEntity? productsEntity, TransactionEntity transactions, PayeeEntity? payeeDetails)
        {
            if (productsEntity.Provider.ToLower() == "openpayd")
            {
                var paymentTypes = transactions.TxWallet.ToLower() == productsEntity.Code.ToLower() ? transactions.TxWallet : null;
                var providercustomers = await _kycContext.providerCustomers.Where(x => x.CustomerId == customerId).FirstOrDefaultAsync();
                OpenpaydTransferVM transferVM = new OpenpaydTransferVM
                {
                    AccountId = customerWalletDetails.BankVAId,
                    Amount = SetFiat(transactions.Amount.Value).ToString(),
                    Description = "Checking",
                    ContactId = Guid.NewGuid().ToString(),
                    BankType = productsEntity.Provider,
                    Currency = productsEntity.Code
                };
                transferVM.AccountHolderId = providercustomers.ReferenceId;
                OpenpaydBeneficiary beneficiary = new OpenpaydBeneficiary();
                beneficiary.customerType = payeeDetails.AccountType != null ? (payeeDetails.AccountType.ToLower() == "INDIVIDUAL".ToLower()) ? "INDIVIDUAL" : "BUSINESS" : null;

                beneficiary.companyName = beneficiary.customerType.ToUpper() == "BUSINESS".ToUpper() ? payeeDetails.BeneficiaryName.Trim() : null;
                beneficiary.firstName = beneficiary.customerType.ToUpper() == "INDIVIDUAL" ? payeeDetails.FirstName.Trim() : null;
                beneficiary.lastName = beneficiary.customerType.ToUpper() == "INDIVIDUAL" ? payeeDetails.LastName.Trim() : null;
                var counrycode = await _kycContext.countryEntities.Where(x => x.Name.ToLower() == payeeDetails.BankCountry.ToLower()).Select(x => x.IsoTwo).FirstOrDefaultAsync();
                beneficiary.beneficiaryCountry = counrycode ?? "UK";
                beneficiary.bankAccountCountry = counrycode ?? "GB";
                beneficiary.beneficiaryAddressLine = payeeDetails.BankAddress;
                beneficiary.beneficiaryState = payeeDetails.State;
                beneficiary.beneficiaryCity = payeeDetails.City;
                beneficiary.companyName = payeeDetails.BankName;
                beneficiary.beneficiaryPostalCode = payeeDetails.PostalCode;
                beneficiary.iban = payeeDetails.IBAN;
                beneficiary.bic = payeeDetails.BIC;
                beneficiary.accountNumber = payeeDetails.AccNoorWalletAddress;


                if (payeeDetails.WalletCode.ToLower() == "gbp".ToLower() && !string.IsNullOrEmpty(payeeDetails.SwiftRouteBICNumber))
                {
                    RoutingCodes routingCodes = new RoutingCodes();
                    routingCodes.SORT_CODE = payeeDetails.SwiftRouteBICNumber;
                    beneficiary.routingCodes = routingCodes;
                }
                transferVM.beneficiary = beneficiary;
                TransferRespModel transactionsData = new TransferRespModel();
                FillValidationsInTransfer(transferVM);
                var TransferPayload = JsonConvert.SerializeObject(transferVM);
                var individualResponse = IntegrationPostAync(TransferPayload, "bank/OpenpaydWithdrawal");

                if (individualResponse.IsSuccessStatusCode)
                {
                    string jsonString = individualResponse.Content;
                    var res = JsonConvert.DeserializeObject<KrakenResponse>(jsonString);

                    var model = JsonConvert.DeserializeObject<OpenpaidTransactionResponse>(res.ResponseJson);
                    if (model?.TransactionId != null)
                    {
                        transactions.TransactionReferenceId = model.TransactionId;

                    }
                }
                //var result = individualResponse.Content.ToString();
            }
        }

        public static decimal SetFiat(decimal value)
        {
            if (value.ToString().Contains('.'))
            {
                string v1 = value.ToString().Split('.')[0];
                string v2 = value.ToString().Split('.')[1];
                v2 = v2.Length > 2 ? v2.Remove(2) : v2;
                value = Convert.ToDecimal(v1 + "." + v2);
            }
            return value;
        }
        private static RestResponse IntegrationPostAync(string payload, string method)
        {
            RestClient client = new RestClient($"{CommonConnection.IntegrationURL}{method}");
            RestRequest request = new RestRequest();
            request.Method = Method.Post;
            request.AddHeader("Content-Type", "application/json");
            request.AddParameter("application/json", payload, ParameterType.RequestBody);
            var response = client.Execute(request);
            return response;
        }
        private void FillValidationsInTransfer(OpenpaydTransferVM model)
        {
            if (decimal.Parse(model.Amount) == 0)
            {
                throw new DomainException("Amount must not be zero");
            }
        }
        private async Task BankDepositWalletAmountadded(TransactionEntity txndata)
        {
            var adminAprrovals = _kycContext.TenantConfigurationEntities.Where(x => x.Name == "TransactionApproval").Select(x => x.ValueOrJson).FirstOrDefault();
            var tenantConfigurationData = JsonConvert.DeserializeObject<TenentConfigurationViewModel>(adminAprrovals);
            var vaultWithdrawDepositRequiresAdminApproval = tenantConfigurationData.bank_deposit_fiat_requires_admin_approval;

            if (vaultWithdrawDepositRequiresAdminApproval != "true")
            {
                var customerwallet = await _kycContext.CustomerWalletEntities.FirstOrDefaultAsync(x => x.Id == txndata.CustomerWalletId);
                var bankAccountMaster = await _kycContext.customerWalletMasters.FirstOrDefaultAsync(x => x.Id == customerwallet.WalletId);
                if (bankAccountMaster != null)
                {
                    bankAccountMaster.Available = bankAccountMaster.Available + Convert.ToDecimal(txndata.Amount);
                    _kycContext.customerWalletMasters.Update(bankAccountMaster);
                }
                customerwallet.Amount = customerwallet.Amount + Convert.ToDecimal(txndata.Amount);
                _kycContext.CustomerWalletEntities.Update(customerwallet);
                if (CommonConnection.IsCommonFiatWallets == "true")
                {

                    var exchangeWalletList = _kycContext.CustomerWalletEntities
                        .Where(x => x.Id != customerwallet.Id && x.Currency == customerwallet.Currency && x.CustomerId == customerwallet.CustomerId && x.Type.ToLower() == "exchange")
                    .ToList();

                    List<CustomerWalletEntity> customerWalletEntityLst = new();
                    List<CustomerWalletMaster> customerWalletMasterEntityLst = new();
                    if (exchangeWalletList.Any())
                    {
                        foreach (var wallets in exchangeWalletList)
                        {
                            wallets.Amount = (wallets.Amount ?? 0) + Convert.ToDecimal(txndata.Amount);
                            customerWalletEntityLst.Add(wallets);
                        }
                        _kycContext.CustomerWalletEntities.UpdateRange(customerWalletEntityLst);
                    }
                }
            }
        }

        private void KYTCryptoSweeping(TransactionEntity? txndata, CustomerEntity? customer, CustomerWalletEntity? wallet, bool? IsNativeCoin)
        {
            var transactionMinimumFee = JsonConvert.DeserializeObject<List<MinimumTransactionFee>>(CommonConnection.TransactionMinimumFee);
            var depositCryptoMinimum = transactionMinimumFee.Where(a => a.TransactionType == "DepositCryptoMinFee").FirstOrDefault();
            if (Convert.ToDecimal(depositCryptoMinimum.Value) <= Convert.ToDecimal(txndata.Amount))
            {
                List<AdminSweepAddress> adminSweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration);

                var sweepAddress = adminSweepAddresses.Where(a => a.AddressType == "CardCollectionVault" && a.Coin.ToUpper() == txndata.TxWallet.ToUpper() && a.NetWork == txndata.Network).FirstOrDefault();

                CryptoSweepingEntity cryptoSweepingEntity = new();
                cryptoSweepingEntity.Id = Guid.NewGuid();
                cryptoSweepingEntity.CustomerId = txndata.CustomerId;
                cryptoSweepingEntity.TransactionId = txndata.Id;
                cryptoSweepingEntity.Amount = IsNativeCoin != null && IsNativeCoin == true ? Convert.ToDecimal(txndata.Volume - Convert.ToDecimal(sweepAddress.NativeGasAmount)) : Convert.ToDecimal(txndata.Volume); ;
                cryptoSweepingEntity.SourceVaultAccountId = customer?.VaultAccountId;
                cryptoSweepingEntity.SourceAddress = wallet.AccNoOrCryptoAddress;
                cryptoSweepingEntity.DestinationAddress = sweepAddress.Address;
                cryptoSweepingEntity.DestinationVaultId = sweepAddress.VaultId;
                cryptoSweepingEntity.WalletCode = txndata.TxWallet;
                cryptoSweepingEntity.Network = txndata.Network;
                cryptoSweepingEntity.CoinNetworkId = sweepAddress.NetworkId;
                cryptoSweepingEntity.State = "Submitted";
                cryptoSweepingEntity.CreatedDate = DateTime.UtcNow;
                cryptoSweepingEntity.CreatedBy = txndata.CreatedBy;
                cryptoSweepingEntity.IsGasFilled = IsNativeCoin != null && IsNativeCoin == true ? true : false;
                cryptoSweepingEntity.Remarks = "Sweeping from " + cryptoSweepingEntity.SourceVaultAccountId + " to " + cryptoSweepingEntity.DestinationAddress;

                _kycContext.cryptoSweepingEntities.Add(cryptoSweepingEntity);
            }
        }

        private void InsertRegeMetadata(string addressOrHash, Guid id, string docType, SumsubViewModel response, string status, SumsubSubmitTransaction riskscore)
        {
            string cleanedJson;

            try
            {
                if (riskscore != null)
                {
                    cleanedJson = JsonConvert.SerializeObject(riskscore);
                }
                else
                {
                    cleanedJson = JsonConvert.SerializeObject(response);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Failed to serialize Sumsub response or risk score.");
                cleanedJson = JsonConvert.SerializeObject(response);
            }
            RegMetadataEntity regMetadataEntity = new RegMetadataEntity()
            {
                Id = Guid.NewGuid(),
                DocId = id,
                DocType = docType,
                AddressorHash = addressOrHash,
                ProviderId = response.KytTxnId,
                Provider = "SumSub",
                State = status,
                Riskscore = riskscore.score,
                ResponseJson = cleanedJson,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = "System"
            };
            _kycContext.RegMetadataEntities.Add(regMetadataEntity);
        }

        private async Task<CustomerWalletMaster> WalletAmountAdded(TransactionEntity transaction)
        {
            //var wallet = await _kycContext.CustomerWalletEntities.FirstOrDefaultAsync(x => x.Id == transaction.CustomerWalletId);
            //if (wallet != null)
            //{
            var walletMaster = await _kycContext.customerWalletMasters.FirstOrDefaultAsync(x => x.Id == transaction.CustomerWalletMasterId);
            if (walletMaster != null)
            {
                walletMaster.Available += transaction.Amount;
                _kycContext.customerWalletMasters.Update(walletMaster);

                //wallet.Amount += transaction.Amount;
                //_kycContext.CustomerWalletEntities.Update(wallet);
            }
            //}

            return walletMaster;
        }


        private async Task FillFisrtTimeDepositGas(WithdrawalGas withdrawalGas)
        {

            SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("fillgasfee:ServiceBusPublisher").Value, _configuration.GetSection("fillgasfee:ServiceBusTopic").Value);
            await sender.SendMessage(withdrawalGas);
        }


        public async Task<HttpResponseMessage> KYTSumsubScore(string kytTxnId)
        {
            using (HttpClient client = new HttpClient())
            {
                string baseUrl = CommonConnection.SUMSUB_TEST_BASE_URL.TrimEnd('/') + "/";
                string url = $"{baseUrl}resources/kyt/txns/{kytTxnId}/one";

                _logger.Information("Constructed URL: {Url}", url);

                var request = new HttpRequestMessage(HttpMethod.Get, url);
                client.DefaultRequestHeaders.Add("X-App-Token", CommonConnection.SUMSUB_APP_TOKEN);

                long ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                string pathOnly = new Uri(url).PathAndQuery;
                string signature = CreateSignature(ts, HttpMethod.Get, pathOnly, null);

                client.DefaultRequestHeaders.Add("X-App-Access-Sig", signature);
                client.DefaultRequestHeaders.Add("X-App-Access-Ts", ts.ToString());

                HttpResponseMessage response = await client.SendAsync(request);
                string responseData = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.Error("Failed request. Status code: {StatusCode}. Response: {ResponseData}",
                        response.StatusCode, responseData);
                }
                else
                {
                    _logger.Information("Response data: {ResponseData}", responseData);
                }

                return response;
            }
        }


        private async Task SaveStatusHistory(CustomerEntity? customerData, string remarks, string state, string subtype)
        {


            var saveStatusHistory = new StatusHistory
            {
                ID = Guid.NewGuid(),
                TypeId = customerData.Id,
                Type = subtype == "Customer" ? "Customer" : "KYC/KYB",
                CreatedDate = DateTime.UtcNow,
                Remarks = remarks,
                SubType = subtype,
                CreatedBy = "System"
            };

            if (subtype == "KYC/KYB")
            {
                saveStatusHistory.Status = customerData.KYCState;
                saveStatusHistory.FromStatus = state;
                saveStatusHistory.CustomerSubStatus = customerData.KYCState;
            }
            else
            {
                saveStatusHistory.Status = customerData.State;
                saveStatusHistory.FromStatus = state;
                saveStatusHistory.CustomerSubStatus = customerData.State;

            }

            _kycContext.statusHistories.Add(saveStatusHistory);
            await _kycContext.SaveChangesAsync();
        }

        public string GetConfiguration(string type)
        {
            var configQuery = EnvConfiguration.GetENVConfiguration.config.Where(c => c.Name == type).Select(c => c.ValueorJson).FirstOrDefault();
            return configQuery ?? string.Empty;
        }

        private static void Fillmembershipentity2model(SumsubViewModel sumsub, CustomerEntity membershipEntity, UserModel model)
        {
            model.ExternalUserId = sumsub.ExternalUserId.ToString().ToLower();
            model.Email = membershipEntity.Email;
            model.UserName = membershipEntity.UserName;
            model.CustomerId = membershipEntity.Id;
            model.FullName = membershipEntity.FirstName;
        }

        private async Task<UserData> GetUserDetailsByUserId(UserModel userModel, CustomerEntity membershipDataEntity)
        {
            await Task.Delay(2000);
            var data = await SendGets($"/resources/applicants/-;externalUserId={userModel.ExternalUserId.ToLower()}/one", userModel.Type, membershipDataEntity);
            if (data != null)
            {

                var applicantId = await _kycContext.UserProfiles.Where(x => x.ExternalUserId == membershipDataEntity.Id).Select(a => a.ApplicantId).FirstOrDefaultAsync();
                if (applicantId != null)
                {
                    if (membershipDataEntity.AccountType == "Personal")
                    {
                        _logger.Information(CommonConstants.PersonalIdTypes_Execution_Started);
                        await PersonalIdTypes(membershipDataEntity, data, applicantId);
                        _logger.Information(CommonConstants.PersonalIdTypes_Execution_Completed);
                    }
                    else
                    {
                        _logger.Information(CommonConstants.BussinessIdTypes_Execution_Started);
                        await BussinessIdTypes(membershipDataEntity, data, applicantId);
                        _logger.Information(CommonConstants.BussinessIdTypes_Execution_Completed);
                    }
                }

            }
            return data;
        }

        private async Task PersonalIdTypes(CustomerEntity membershipDataEntity, UserData? data, string applicantId)
        {
            DocumentDetails documentDetails = null;
            string insepetionid;
            var response = await SendGetAsync($"/resources/applicants/{applicantId}/one");
            if (response.StatusCode == HttpStatusCode.OK && response.Content != null)
            {
                var obj = ContentToString(response.Content);
                documentDetails = JsonConvert.DeserializeObject<DocumentDetails>(obj) ?? new DocumentDetails();

            }

            Proofs proofs = new();
            proofs = DocumentsData(documentDetails.id);

            string? type = null;
            long? imagesId = 0;
            string? profileImage = null;
            string? PassportImage = null;
            string? FileType = null;
            var idsData = _kycContext.CustomerIdTypesEntities.Where(x => x.UserId == membershipDataEntity.UserId).FirstOrDefault();
            List<string> images = new List<string>();

            if (idsData != null)
            {
                await ClearDefaultAsync(idsData.Id, idsData?.IdType);

                await _kycContext.SaveChangesAsync();

                string? frontImg = null;
                string? backImg = null;
                int? firstImageId = null;

                if (proofs.IDENTITY?.imageIds != null && proofs.IDENTITY.imageIds.Any())
                {
                    var identityIdType = string.IsNullOrWhiteSpace(proofs.IDENTITY.idDocType)
                        ? "IDENTITY"
                        : (proofs.IDENTITY.idDocType == "ID_CARD" ? "National ID" : proofs.IDENTITY.idDocType);


                    var validIdentityBlobs = new List<(int imageId, BlobDetails blob)>();
                    foreach (var imageId in proofs.IDENTITY.imageIds)
                    {
                        var blob = FillIdentityImagesData(documentDetails.inspectionId, imageId, identityIdType);
                        if (blob != null && !string.IsNullOrEmpty(blob.CompressedFile))
                        {
                            firstImageId ??= imageId;
                            validIdentityBlobs.Add((imageId, blob));
                        }
                    }

                    if (validIdentityBlobs.Count > 0)
                    {
                        frontImg = validIdentityBlobs[0].blob.CompressedFile;
                        if (validIdentityBlobs.Count > 1)
                            backImg = validIdentityBlobs[1].blob.CompressedFile;


                        var identityRow = new CustomerIdTypesEntity
                        {
                            Id = Guid.NewGuid(),
                            UserId = membershipDataEntity.UserId,
                            IdType = KybDocumentUtils.GetDocumentNameByCode(identityIdType),
                            ImageId = firstImageId,
                            Recorder = await NextRecorderAsync(membershipDataEntity.UserId, identityIdType),
                            IsDefault = true,
                            ProfilePicFront = frontImg,
                            ProfileImage = null,
                            DocUploadedDate = DateTime.UtcNow
                        };


                        var rawNumber = documentDetails.info?.idDocs?.Select(x => x.number).FirstOrDefault();
                        if (!string.IsNullOrWhiteSpace(rawNumber))
                        {
                            var tokens = rawNumber.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                            identityRow.IdNumber = tokens.Length > 0 ? tokens[^1] : rawNumber;
                        }


                        var validUntilStr = documentDetails.info?.idDocs?.Select(x => x.validUntil).FirstOrDefault();
                        if (DateTime.TryParse(validUntilStr, out var expiryDate))
                        {
                            identityRow.DocExpiryDate = expiryDate;
                        }


                        var isPersonal = string.Equals(membershipDataEntity.AccountType, "personal", StringComparison.OrdinalIgnoreCase);
                        if (!string.IsNullOrEmpty(backImg))
                        {
                            if (isPersonal)
                                identityRow.BackDocImage = backImg;
                            else
                                identityRow.ProfilePicBack = backImg;
                        }

                        bool exists = _kycContext.CustomerIdTypesEntities
        .Any(x => x.UserId == membershipDataEntity.UserId &&
                  x.IdType.ToLower() == identityIdType.ToLower());

                        if (!exists)
                        {
                            _kycContext.CustomerIdTypesEntities.Add(identityRow);
                        }
                    }
                }


                if (proofs.SELFIE?.imageIds != null && proofs.SELFIE.imageIds.Any())
                {

                    foreach (var imageId in proofs.SELFIE.imageIds)
                    {
                        var blob = FillSelfieData(data.inspectionId, imageId);
                        if (blob == null || string.IsNullOrEmpty(blob.CompressedFile))
                            continue;

                        var selfieRow = new CustomerIdTypesEntity
                        {
                            Id = Guid.NewGuid(),
                            UserId = membershipDataEntity.UserId,
                            IdType = "SELFIE",
                            ImageId = imageId,
                            Recorder = await NextRecorderAsync(membershipDataEntity.UserId, "SELFIE"),
                            ProfileImage = blob.CompressedFile,
                            ProfilePicFront = null,
                            IsDefault = true,
                            DocUploadedDate = DateTime.UtcNow
                        };

                        _kycContext.CustomerIdTypesEntities.Add(selfieRow);
                        break;
                    }
                }

                await _kycContext.SaveChangesAsync();
            }



            if (idsData == null)
            {
                var nowRecorder = 1;


                string? frontImg = null;
                string? backImg = null;
                int? firstImageId = null;

                if (proofs.IDENTITY?.imageIds != null && proofs.IDENTITY.imageIds.Any())
                {
                    var identityIdType = string.IsNullOrWhiteSpace(proofs.IDENTITY.idDocType)
                        ? "IDENTITY"
                        : (proofs.IDENTITY.idDocType == "ID_CARD" ? "National ID" : proofs.IDENTITY.idDocType);


                    var validIdentityBlobs = new List<(int imageId, BlobDetails blob)>();

                    foreach (var imageId in proofs.IDENTITY.imageIds)
                    {
                        var blob = FillIdentityImagesData(documentDetails.inspectionId, imageId, identityIdType);
                        if (blob != null && !string.IsNullOrEmpty(blob.CompressedFile))
                        {
                            firstImageId ??= imageId;
                            validIdentityBlobs.Add((imageId, blob));
                        }
                    }

                    if (validIdentityBlobs.Count > 0)
                    {
                        frontImg = validIdentityBlobs[0].blob.CompressedFile;
                        if (validIdentityBlobs.Count > 1)
                            backImg = validIdentityBlobs[1].blob.CompressedFile;


                        var identityRow = new CustomerIdTypesEntity
                        {
                            Id = Guid.NewGuid(),
                            UserId = membershipDataEntity.UserId,
                            IdType = KybDocumentUtils.GetDocumentNameByCode(identityIdType),
                            ImageId = firstImageId,
                            Recorder = nowRecorder,
                            IsDefault = true,
                            ProfilePicFront = frontImg,
                            ProfileImage = null,
                            DocUploadedDate = DateTime.UtcNow
                        };


                        var rawNumber = documentDetails.info?.idDocs?.Select(x => x.number).FirstOrDefault();
                        if (!string.IsNullOrWhiteSpace(rawNumber))
                        {
                            var tokens = rawNumber.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                            identityRow.IdNumber = tokens.Length > 0 ? tokens[^1] : rawNumber;
                        }


                        var validUntilStr = documentDetails.info?.idDocs?.Select(x => x.validUntil).FirstOrDefault();
                        if (DateTime.TryParse(validUntilStr, out var expiryDate))
                        {
                            identityRow.DocExpiryDate = expiryDate;
                        }


                        var isPersonal = string.Equals(membershipDataEntity.AccountType, "personal", StringComparison.OrdinalIgnoreCase);
                        if (!string.IsNullOrEmpty(backImg))
                        {
                            if (isPersonal)
                                identityRow.BackDocImage = backImg;
                            else
                                identityRow.ProfilePicBack = backImg;
                        }
                        bool exists = _kycContext.CustomerIdTypesEntities
      .Any(x => x.UserId == membershipDataEntity.UserId &&
                x.IdType.ToLower() == identityIdType.ToLower());

                        if (!exists)
                        {
                            _kycContext.CustomerIdTypesEntities.Add(identityRow);
                        }
                    }
                }


                if (proofs.SELFIE?.imageIds != null && proofs.SELFIE.imageIds.Any())
                {

                    foreach (var imageId in proofs.SELFIE.imageIds)
                    {
                        var blob = FillSelfieData(data.inspectionId, imageId);
                        if (blob == null || string.IsNullOrEmpty(blob.CompressedFile))
                            continue;

                        var selfieRow = new CustomerIdTypesEntity
                        {
                            Id = Guid.NewGuid(),
                            UserId = membershipDataEntity.UserId,
                            IdType = "SELFIE",
                            ImageId = imageId,
                            Recorder = 1,
                            ProfileImage = blob.CompressedFile,
                            ProfilePicFront = null,
                            IsDefault = true,
                            DocUploadedDate = DateTime.UtcNow
                        };

                        _kycContext.CustomerIdTypesEntities.Add(selfieRow);
                        break;
                    }
                }

                await _kycContext.SaveChangesAsync();
            }


        }

        private Task<int> ClearDefaultAsync(Guid userId, string? idType)
        {
            const string sql = @"
        UPDATE kyc.CustomerIdTypes
        SET IsDefault = 0
        WHERE UserId = @UserId
          AND IdType = @IdType
          AND IsDefault = 1;";

            return _kycContext.Database.ExecuteSqlRawAsync(
                sql,
                new SqlParameter("@UserId", userId),
                new SqlParameter("@IdType", idType)
            );
        }

        private async Task<int> NextRecorderAsync(Guid userId, string idType)
        {
            var last = await _kycContext.CustomerIdTypesEntities
                .Where(x => x.UserId == userId && x.IdType == idType)
                .MaxAsync(x => (int?)x.Recorder) ?? 0;
            return last + 1;
        }

        private Task<int> ClearDefaultAsync1(Guid userId, string? idType, Guid typeid)
        {
            const string sql = @"
        UPDATE kyc.CustomerIdTypes
        SET IsDefault = 0
        WHERE UserId = @UserId
          AND IdType = @IdType
          AND IsDefault = 1;";

            return _kycContext.Database.ExecuteSqlRawAsync(
                sql,
                new SqlParameter("@UserId", userId),
                new SqlParameter("@IdType", idType)
            );
        }

        private async Task<int> NextRecorderAsync1(Guid userId, string idType, Guid typeid)
        {
            var last = await _kycContext.CustomerIdTypesEntities
                .Where(x => x.UserId == userId && x.IdType == idType)
                .MaxAsync(x => (int?)x.Recorder) ?? 0;
            return last + 1;
        }

        private async Task BenificariesPersonalIdTypes(CustomerEntity membershipDataEntity, UserData? data, string applicantId)
        {
            var recorder = 1;
            var response = await SendGetAsync($"/resources/applicants/{applicantId}/one");
            if (response.StatusCode != HttpStatusCode.OK || response.Content == null)
                return;

            var obj = ContentToString(response.Content);
            var documentDetails = JsonConvert.DeserializeObject<DocumentDetails>(obj);
            if (documentDetails == null) return;


            var proofs = DocumentsData(documentDetails.id);
            if (proofs == null) return;


            string? rawNumber = documentDetails.info?.idDocs?.FirstOrDefault()?.number;
            string? idNumber = null;
            if (!string.IsNullOrWhiteSpace(rawNumber))
            {
                var parts = rawNumber.Split('-');
                idNumber = parts.Length > 1 ? parts[1] : rawNumber;
                idNumber = idNumber?.Trim();
            }

            DateTime? expiry = null;
            var validUntilStr = documentDetails.info?.idDocs?.FirstOrDefault()?.validUntil;
            if (DateTime.TryParse(validUntilStr, out var dt)) expiry = dt;

            var userId = membershipDataEntity.UserId;

            Guid userid = await _kycContext.UserProfiles.Where(x => x.ExternalUserId == membershipDataEntity.Id).Select(x => x.Id).FirstOrDefaultAsync();
            Guid companyid = await _kycContext.CompanyInformation.Where(x => x.UserProfileId == userid).Select(x => x.Id).FirstOrDefaultAsync();
            Guid benificaryid = await _kycContext.CompanyBeneficiaries.Where(x => x.CompanyInfoId == companyid).Select(x => x.Id).FirstOrDefaultAsync();

            var idsdata = await _kycContext.CustomerIdTypesEntities.Where(x => x.UserId == userId && x.TypeId == data.BenificaryTypeId).ToListAsync();
            idsdata = idsdata.Any() ? idsdata : null;
            if (idsdata != null)
            {


                if (proofs.IDENTITY?.imageIds != null && proofs.IDENTITY.imageIds.Any())
                {
                    var idType = string.IsNullOrWhiteSpace(proofs.IDENTITY.idDocType)
                        ? "IDENTITY"
                        : (proofs.IDENTITY.idDocType == "ID_CARD" ? "National ID" : proofs.IDENTITY.idDocType);


                    var imageIds = proofs.IDENTITY.imageIds.ToList();

                    string? front = null;
                    string? back = null;


                    var frontBlob = FillIdentityImagesData(documentDetails.inspectionId, imageIds[0], idType);
                    if (frontBlob != null && !string.IsNullOrEmpty(frontBlob.CompressedFile))
                        front = frontBlob.CompressedFile;


                    if (imageIds.Count > 1)
                    {
                        var backBlob = FillIdentityImagesData(documentDetails.inspectionId, imageIds[1], idType);
                        if (backBlob != null && !string.IsNullOrEmpty(backBlob.CompressedFile))
                            back = backBlob.CompressedFile;
                    }
                    await ClearDefaultAsync1(userId, idType, benificaryid);

                    // ⬇️ Recorder only for THIS record group
                    recorder = await NextRecorderAsync1(userId, idType, benificaryid);

                    UpsertOrMergeIdentityRow(userId: userId, idType: idType, idNumber: idNumber, docExpiryDate: expiry, recorder: recorder, isDefault: true, frontImage: front, backImage: back, isPersonal: string.Equals(membershipDataEntity.AccountType, "personal", StringComparison.OrdinalIgnoreCase), imageId: imageIds[0], benificaryid);
                }


                if (proofs.SELFIE?.imageIds != null && proofs.SELFIE.imageIds.Any())
                {
                    foreach (var imageId in proofs.SELFIE.imageIds)
                    {
                        var blob = FillSelfieData(documentDetails?.inspectionId, imageId);
                        if (blob == null || string.IsNullOrEmpty(blob.CompressedFile))
                            continue;

                        UpsertCustomerIdType(userId: userId, idType: "SELFIE", imageId: imageId, profilePicFront: null, profileImage: blob.CompressedFile, docExpiryDate: null, idNumber: null, benificaryid, recorder: recorder, isDefault: true);
                    }
                }


                await _kycContext.SaveChangesAsync();
            }

            if (idsdata == null)
            {


                if (proofs.IDENTITY?.imageIds != null && proofs.IDENTITY.imageIds.Any())
                {
                    var idType = string.IsNullOrWhiteSpace(proofs.IDENTITY.idDocType)
                        ? "IDENTITY"
                        : (proofs.IDENTITY.idDocType == "ID_CARD" ? "National ID" : proofs.IDENTITY.idDocType);


                    var imageIds = proofs.IDENTITY.imageIds.ToList();

                    string? front = null;
                    string? back = null;


                    var frontBlob = FillIdentityImagesData(documentDetails.inspectionId, imageIds[0], idType);
                    if (frontBlob != null && !string.IsNullOrEmpty(frontBlob.CompressedFile))
                        front = frontBlob.CompressedFile;


                    if (imageIds.Count > 1)
                    {
                        var backBlob = FillIdentityImagesData(documentDetails.inspectionId, imageIds[1], idType);
                        if (backBlob != null && !string.IsNullOrEmpty(backBlob.CompressedFile))
                            back = backBlob.CompressedFile;
                    }

                    UpsertOrMergeIdentityRow(userId: userId, idType: idType, idNumber: idNumber, docExpiryDate: expiry, recorder: recorder, isDefault: true, frontImage: front, backImage: back, isPersonal: string.Equals(membershipDataEntity.AccountType, "personal", StringComparison.OrdinalIgnoreCase), imageId: imageIds[0], data.BenificaryTypeId);
                }


                if (proofs.SELFIE?.imageIds != null && proofs.SELFIE.imageIds.Any())
                {
                    foreach (var imageId in proofs.SELFIE.imageIds)
                    {
                        var blob = FillSelfieData(documentDetails?.inspectionId, imageId);
                        if (blob == null || string.IsNullOrEmpty(blob.CompressedFile))
                            continue;

                        UpsertCustomerIdType(userId: userId, idType: "SELFIE", imageId: imageId, profilePicFront: null, profileImage: blob.CompressedFile, docExpiryDate: null, idNumber: null, data.BenificaryTypeId, recorder: recorder, isDefault: true);
                    }
                }

                await _kycContext.SaveChangesAsync();
            }

        }

        private void UpsertCustomerIdType(Guid userId, string idType, long imageId, string? profilePicFront, string? profileImage, DateTime? docExpiryDate, string? idNumber, Guid? Typeid, int recorder = 1, bool isDefault = true)
        {
            var exists = _kycContext.CustomerIdTypesEntities
                .Any(x => x.TypeId == Typeid);
            if (exists) return;
            var row = new CustomerIdTypesEntity
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                IdType = idType,
                ImageId = imageId,
                Recorder = recorder,
                IsDefault = isDefault,
                ProfilePicFront = profilePicFront,
                ProfileImage = profileImage,
                DocExpiryDate = docExpiryDate,
                IdNumber = idNumber,
                TypeId = Typeid,
                DocUploadedDate = DateTime.UtcNow
            };

            _kycContext.CustomerIdTypesEntities.Add(row);
        }


        private void UpsertOrMergeIdentityRow(Guid userId, string idType, string? idNumber, DateTime? docExpiryDate, int recorder, bool isDefault, string? frontImage, string? backImage, bool isPersonal, long imageId, Guid? Typeid)
        {
            var row = _kycContext.CustomerIdTypesEntities
                .FirstOrDefault(x =>
                    x.TypeId == Typeid);
            if (row == null)
            {
                row = new CustomerIdTypesEntity
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    IdType = idType,
                    IdNumber = idNumber,
                    DocExpiryDate = docExpiryDate,
                    Recorder = recorder,
                    IsDefault = isDefault,
                    ImageId = imageId,
                    TypeId = Typeid,
                    DocUploadedDate = DateTime.UtcNow
                };


                if (!string.IsNullOrEmpty(frontImage))
                    row.ProfilePicFront = frontImage;

                if (!string.IsNullOrEmpty(backImage))
                {
                    if (isPersonal)
                        row.BackDocImage = backImage;
                    else
                        row.ProfilePicBack = backImage;
                }

                _kycContext.CustomerIdTypesEntities.Add(row);
                return;
            }


            if (string.IsNullOrEmpty(row.ProfilePicFront) && !string.IsNullOrEmpty(frontImage))
                row.ProfilePicFront = frontImage;

            if (!string.IsNullOrEmpty(backImage))
            {
                if (isPersonal)
                {
                    if (string.IsNullOrEmpty(row.BackDocImage))
                        row.BackDocImage = backImage;
                }
                else
                {
                    if (string.IsNullOrEmpty(row.ProfilePicBack))
                        row.ProfilePicBack = backImage;
                }
            }


            if (!row.DocExpiryDate.HasValue && docExpiryDate.HasValue)
                row.DocExpiryDate = docExpiryDate;

            if (string.IsNullOrEmpty(row.IdNumber) && !string.IsNullOrEmpty(idNumber))
                row.IdNumber = idNumber;


            if (row.ImageId == 0)
                row.ImageId = imageId;
        }



        private async Task BussinessIdTypes(CustomerEntity membershipDataEntity, UserData data, string applicantId)
        {
            try
            {
                Rootd proofs = CompanyDocumentsData(data);
                if (proofs?.COMPANY_DOCUMENTS?.reviewResult != null)
                {

                    _logger.Information($"Error processing image ID {data}");



                    _logger.Information($"Found {proofs.COMPANY_DOCUMENTS.imageIds.Count()} image IDs to process");


                    var imageIds = proofs.COMPANY_DOCUMENTS.imageIds.ToList();
                    Guid customerId = await _kycContext.membershipEntities.Where(x => x.UserId == membershipDataEntity.UserId).Select(x => x.Id).FirstOrDefaultAsync();
                    Guid userId = await _kycContext.UserProfiles.Where(x => x.ExternalUserId == customerId).Select(x => x.Id).FirstOrDefaultAsync();
                    Guid TypeId = await _kycContext.CompanyInformation.Where(x => x.UserProfileId == userId).Select(x => x.Id).FirstOrDefaultAsync();

                    string sql = @"
            UPDATE kyc.CustomerIdTypes
            SET IsDefault = 0
            WHERE TypeId = @TypeId AND IsDefault = 1;
        ";

                    await _kycContext.Database.ExecuteSqlRawAsync(sql,
                        new SqlParameter("@TypeId", TypeId));


                    await _kycContext.SaveChangesAsync();

                    foreach (var imageId in imageIds)
                    {
                        try
                        {
                            await ProcessSingleImage(proofs, data, imageId, membershipDataEntity.UserId);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error processing image ID {imageId}: {ex.Message}");

                            continue;
                        }
                    }


                    await _kycContext.SaveChangesAsync();
                    _logger.Information("All images processed and saved successfully");
                }

            }

            catch
            {
                _logger.Information($"Error in BusinessIdTypes");

            }

        }

        private async Task ProcessSingleImage(Rootd proofs, UserData data, long imageId, Guid userid)
        {

            var imageStatus = proofs.COMPANY_DOCUMENTS.imageStatuses?.FirstOrDefault(x => x.imageId == imageId);

            if (imageStatus == null)
            {
                Console.WriteLine($"No image status found for Image ID: {imageId}");
                return;
            }

            Console.WriteLine($"Processing Image ID: {imageId}, SubType: {imageStatus.idDocSubType}");

            var imageReviewResult = GetImageReviewResult(proofs, imageId);

            if (imageReviewResult == null || !IsImageApproved(imageReviewResult))
            {
                Console.WriteLine($"Image ID {imageId} not approved or no review result found");
                return;
            }

            // Process the image
            using (Stream stream = CompanySubmittedDocumetData(data.inspectionId, imageId))
            {
                if (stream == null)
                {
                    Console.WriteLine($"No stream data found for Image ID: {imageId}");
                    return;
                }

                using (var memoryStream = new MemoryStream())
                {
                    await stream.CopyToAsync(memoryStream);
                    byte[] fileBytes = memoryStream.ToArray();

                    if (fileBytes.Length == 0)
                    {
                        Console.WriteLine($"Empty file data for Image ID: {imageId}");
                        return;
                    }


                    await UploadAndSaveImage(fileBytes, proofs, data, imageStatus.imageId, imageStatus.idDocSubType, userid);
                }
            }
        }

        private ImageReviewResults GetImageReviewResult(Rootd proofs, long imageId)
        {
            return proofs.COMPANY_DOCUMENTS.imageReviewResults;
        }

        private bool IsImageApproved(ImageReviewResults reviewResult)
        {
            return reviewResult != null;
        }

        private async Task UploadAndSaveImage(byte[] fileBytes, Rootd proofs, UserData data, long imageId, string imageStatus, Guid userid)
        {

            string imageExtension = GetImageExtension(fileBytes);
            string docType = KybDocumentUtils.GetDocumentNameByCode(imageStatus);
            string fileName = $"{docType}_{DateTime.UtcNow.Ticks}.{imageExtension}";
            try
            {
                var connectionString = CommonConnection.StorageAccount;
                BlobClient blobClient = new BlobClient(connectionString, CommonConnection.ContainerName, fileName);

                using var ms = new MemoryStream(fileBytes);
                await blobClient.UploadAsync(ms, overwrite: true);

                Console.WriteLine($"Successfully uploaded {fileName} to blob storage");

                await SaveImageDataToDatabase(data, blobClient.Uri.AbsoluteUri, proofs.COMPANY_DOCUMENTS.idDocType, imageId, imageStatus, userid);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error uploading image {fileName} to blob storage: {ex.Message}");
                throw;
            }
        }

        private string GetImageExtension(byte[] fileBytes)
        {
            if (fileBytes == null || fileBytes.Length < 4)
                return "jpg"; // fallback

            try
            {
                // Quick magic-number checks
                if (fileBytes[0] == 0x25 && fileBytes[1] == 0x50 && fileBytes[2] == 0x44 && fileBytes[3] == 0x46)
                    return "pdf"; // %PDF

                if (fileBytes[0] == 0xFF && fileBytes[1] == 0xD8 && fileBytes[2] == 0xFF)
                    return "jpg";

                if (fileBytes[0] == 0x89 && fileBytes[1] == 0x50 && fileBytes[2] == 0x4E && fileBytes[3] == 0x47)
                    return "png";

                if (fileBytes[0] == 0x47 && fileBytes[1] == 0x49 && fileBytes[2] == 0x46)
                    return "gif";

                if (fileBytes[0] == 0x42 && fileBytes[1] == 0x4D)
                    return "bmp";

                // Fallback: use ImageSharp's DetectFormat (no 'out' parameter)
                using var ms = new MemoryStream(fileBytes);
                ms.Position = 0;
                IImageFormat? format = Image.DetectFormat(ms);

                if (format == null)
                    return "unknown";

                if (format == JpegFormat.Instance)
                    return "jpg";
                if (format == PngFormat.Instance)
                    return "png";
                if (format == GifFormat.Instance)
                    return "gif";
                if (format == BmpFormat.Instance)
                    return "bmp";

                // For other formats return the first registered extension or the format name
                return format.FileExtensions.FirstOrDefault() ?? format.Name ?? "unknown";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetImageExtension] Error: {ex.Message}");
                return "jpg"; // final fallback
            }
        }

        private async Task SaveImageDataToDatabase(UserData data, string blobUri, string documentType, long imageId, string imageStatus, Guid userid)
        {
            try
            {
                Guid customerId = await _kycContext.membershipEntities.Where(x => x.UserId == userid).Select(x => x.Id).FirstOrDefaultAsync();
                Guid userId = await _kycContext.UserProfiles.Where(x => x.ExternalUserId == customerId).Select(x => x.Id).FirstOrDefaultAsync();
                Guid TypeId = await _kycContext.CompanyInformation.Where(x => x.UserProfileId == userId).Select(x => x.Id).FirstOrDefaultAsync();

                var existingRecord = await _kycContext.CustomerIdTypesEntities
               .Where(x => x.UserId == userid && x.TypeId == TypeId)
               .OrderByDescending(x => x.Recorder)
               .FirstOrDefaultAsync();

                if (existingRecord != null)
                {

                    var lastRecorder = await _kycContext.CustomerIdTypesEntities
                             .Where(x => x.UserId == userid)
                             .MaxAsync(x => (int?)x.Recorder) ?? 0;

                    int newRecorder = lastRecorder + 1;
                    CustomerIdTypesEntity customerIds = new CustomerIdTypesEntity();
                    FillResponse2IdTypes(data, blobUri, imageStatus, imageId, customerIds, userid);


                    customerIds.Recorder = newRecorder;
                    customerIds.DocExpiryDate = DateTime.UtcNow;
                    customerIds.TypeId = TypeId;
                    customerIds.DocUploadedDate = DateTime.UtcNow;
                    _kycContext.CustomerIdTypesEntities.Add(customerIds);
                    await _kycContext.SaveChangesAsync();
                    Console.WriteLine($"Added customer ID record for Image ID: {imageId}");
                }
                else
                {
                    var lastRecorder = await _kycContext.CustomerIdTypesEntities
                           .Where(x => x.UserId == userid)
                           .MaxAsync(x => (int?)x.Recorder) ?? 0;

                    int newRecorder = lastRecorder + 1;
                    CustomerIdTypesEntity customerIds = new CustomerIdTypesEntity();
                    FillResponse2IdTypes(data, blobUri, imageStatus, imageId, customerIds, userid);


                    customerIds.Recorder = newRecorder;
                    customerIds.DocExpiryDate = DateTime.UtcNow;
                    customerIds.TypeId = data.TypeId;
                    customerIds.DocUploadedDate = DateTime.UtcNow;
                    _kycContext.CustomerIdTypesEntities.Add(customerIds);
                    await _kycContext.SaveChangesAsync();
                    Console.WriteLine($"Added customer ID record for Image ID: {imageId}");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving to database for Image ID {imageId}: {ex.Message}");
                throw;
            }
        }



        private void FillResponse2IdTypes(UserData data, string imageUri, string type, long imageIds, CustomerIdTypesEntity customerIds, Guid userid)
        {
            customerIds.Id = Guid.NewGuid();
            customerIds.UserId = userid;
            customerIds.IdType = KybDocumentUtils.GetDocumentNameByCode(type);
            customerIds.ImageId = imageIds;
            customerIds.ProfileImage = imageUri;
            customerIds.IsDefault = true;
        }





        public async Task<UserData> SendGets(string url, string type, CustomerEntity membershipDataEntity)
        {
            await Task.Delay(2000);
            UserData userData = new UserData();
            if (membershipDataEntity.AccountType == "Business")
            {
                _logger.Information(CommonConstants.FillBussinessesAccount_Execution_Started);
                userData = await FillBussinessesAccount(url, membershipDataEntity);
                _logger.Information(CommonConstants.FillBussinessesAccount_Execution_Completed);
            }
            else if (membershipDataEntity.AccountType == "Personal")
            {
                _logger.Information(CommonConstants.FillPersonalsAccount_Execution_Started);
                userData = await FillPersonalsAccount(url, membershipDataEntity);
                _logger.Information(CommonConstants.FillPersonalsAccount_Execution_Completed);
            }
            return userData;
        }

        public async Task<UserData> FillBussinessesAccount(string url, CustomerEntity membershipDataEntity)
        {
            UserData userData = new UserData();
            try
            {
                long ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var client = new HttpClient
                {
                    BaseAddress = new Uri(SUMSUB_TEST_BASE_URL)
                };
                client.DefaultRequestHeaders.Add("X-App-Token", SUMSUB_APP_TOKEN);
                client.DefaultRequestHeaders.Add("X-App-Access-Sig", CreateSignature(ts, HttpMethod.Get, url, null));
                client.DefaultRequestHeaders.Add("X-App-Access-Ts", ts.ToString());

                var response = client.GetAsync(url).Result;

                if (!response.IsSuccessStatusCode)
                {
                }
                else
                {

                    string obj = ContentToString(response.Content);



                    userData = JsonConvert.DeserializeObject<UserData>(obj) ?? new UserData();
                    if (userData != null)
                    {
                        var companyType = string.Empty;
                        var industry = string.Empty;
                        var imageidvalue = string.Empty;
                        Guid userProfileId = Guid.Empty;
                        UserProfile userProfile = new UserProfile();
                        var userProfileData = await _kycContext.UserProfiles.Where(x => x.ExternalUserId == userData.ExternalUserId).FirstOrDefaultAsync();
                        string poaDetails = FillPOAData(userData.Id);
                        CompanyInformation companyInformation = new CompanyInformation();
                        if (userProfileData == null)
                        {
                            _logger.Information(CommonConstants.FillPersonalsUserProfile_Execution_Started);
                            userProfile.Id = Guid.NewGuid();
                            FillPersonalsUserProfile(userProfile, userData, membershipDataEntity);
                            userProfile.UserData = obj;
                            userProfile.PoaDetails = poaDetails;
                            userProfile.Gender = userData?.FixedInfo?.Gender == "M" ? "Male" : userData?.FixedInfo?.Gender == "F" ? "Female" : null;
                            _kycContext.Entry(userProfile).State = Microsoft.EntityFrameworkCore.EntityState.Added;
                            _kycContext.UserProfiles.Add(userProfile);
                            await _kycContext.SaveChangesAsync();
                            if (userData.Questionnaires != null && userData.Questionnaires.Any())
                            {
                                var mergedQuestionnaire = await MergeQuestionnaireWithAnswersAsync(userData);
                                var simplifiedSections = userData.Questionnaires
                                                         .Select(q => new
                                                         {
                                                             Items = q.Sections?
                                                                      .SelectMany(s => s.Value.Items ?? new Dictionary<string, QuestionAnswer>())
                                                                      .Select(i => new
                                                                      {
                                                                          Title = i.Key,
                                                                          Value = i.Value?.Value
                                                                      })
                                                                      .ToList()
                                                         }).ToList();
                                var jsonData = JsonConvert.SerializeObject(simplifiedSections, Formatting.Indented);
                                var metadata = new MetadataEntity
                                {
                                    Id = Guid.NewGuid(),
                                    Type = "Customer",
                                    TypeId = userData.ExternalUserId,
                                    Data = jsonData,
                                    CreatedDate = DateTime.UtcNow
                                };
                                _kycContext.metadataEntities.Add(metadata);
                                await _kycContext.SaveChangesAsync();

                                companyType = simplifiedSections
                                       .SelectMany(s => s.Items)
                                       .FirstOrDefault(i => i.Title.Equals("companyType", StringComparison.OrdinalIgnoreCase))?.Value;

                                industry = simplifiedSections
                                   .SelectMany(s => s.Items)
                                   .FirstOrDefault(i => i.Title.Equals("compayIndustry", StringComparison.OrdinalIgnoreCase))?.Value;

                                imageidvalue = simplifiedSections
                                    .SelectMany(s => s.Items)
                                    .FirstOrDefault(i => i.Title.Equals("companyFileDemo", StringComparison.OrdinalIgnoreCase))?.Value;
                            }
                            userProfileId = userProfile.Id;
                            userData.imageidvalue = imageidvalue;
                            await DefalutAddress(userData, membershipDataEntity);
                            _logger.Information(CommonConstants.FillPersonalsUserProfile_Execution_Completed);
                            if (userData.FixedInfo != null && userData.FixedInfo.CompanyInfo != null && userData.FixedInfo.CompanyInfo.companyName != null)
                            {
                                _logger.Information(CommonConstants.FillCompanyInfomation_Execution_Started);
                                companyInformation.Id = Guid.NewGuid();
                                companyInformation.ApplicantId = userData.Id;
                                companyInformation.UserProfileId = userProfile.Id;
                                await FillCompanyInfomation(companyInformation, userData);
                                companyInformation.CompanyType = companyType;
                                companyInformation.Industry = industry;
                                _kycContext.Entry(companyInformation).State = Microsoft.EntityFrameworkCore.EntityState.Added;
                                _kycContext.CompanyInformation.Add(companyInformation);
                                await _kycContext.SaveChangesAsync();
                                _logger.Information(CommonConstants.FillCompanyInfomation_Execution_Completed);
                                var beneficiaries = userData.FixedInfo.CompanyInfo.Beneficiaries;
                                await Task.Delay(5000);
                                if (beneficiaries != null && beneficiaries.Any())
                                {
                                    foreach (var applicant in beneficiaries)
                                    {
                                        if (applicant == null) continue;

                                        var beneficiaryType = DetermineBeneficiaryType(applicant);

                                        var roles = applicant.types?
                                            .Where(r => !string.IsNullOrWhiteSpace(r))
                                            .Select(r => r.Trim())
                                            .Where(r => !string.IsNullOrEmpty(r))
                                            .ToList();


                                        if (roles != null && roles.Count > 1)
                                        {
                                            foreach (var role in roles)
                                            {
                                                _logger.Information($"{CommonConstants.AddCompanyBenificarys_Execution_Started} {role}");
                                                await AddCompanyBenificarys(userData, companyInformation, applicant, role, beneficiaryType);
                                                _logger.Information($"{CommonConstants.AddCompanyBenificarys_Execution_Completed} {role}");


                                                if (!string.IsNullOrWhiteSpace(applicant.applicantId))
                                                {
                                                    _logger.Information($"{CommonConstants.BenificariesPersonalIdTypes_Execution_Started} {role}");
                                                    await BenificariesPersonalIdTypes(
                                                        membershipDataEntity, userData, applicant.applicantId
                                                    );
                                                    await _kycContext.SaveChangesAsync();
                                                    _logger.Information($"{CommonConstants.BenificariesPersonalIdTypes_Execution_Completed} {role}");
                                                }
                                            }
                                        }
                                        else if (applicant.types != null && applicant.types.Any())
                                        {
                                            var originalFirstType = applicant.types.First();
                                            _logger.Information($"{CommonConstants.AddCompanyBenificarys_Execution_Started} {originalFirstType}");
                                            await AddCompanyBenificarys(userData, companyInformation, applicant, originalFirstType, beneficiaryType);
                                            _logger.Information($"{CommonConstants.AddCompanyBenificarys_Execution_Completed} {originalFirstType}");


                                            if (!string.IsNullOrWhiteSpace(applicant.applicantId))
                                            {
                                                _logger.Information($"{CommonConstants.BenificariesPersonalIdTypes_Execution_Started} {originalFirstType}");
                                                await BenificariesPersonalIdTypes(
                                                    membershipDataEntity, userData, applicant.applicantId
                                                );
                                                await _kycContext.SaveChangesAsync();
                                                _logger.Information($"{CommonConstants.BenificariesPersonalIdTypes_Execution_Completed} {originalFirstType}");
                                            }
                                        }
                                    }
                                    await _kycContext.SaveChangesAsync();
                                }
                            }
                        }
                        else
                        {
                            FillPersonalsUserProfile(userProfileData, userData, membershipDataEntity);
                            userProfileData.UserData = obj;
                            userProfileData.PoaDetails = poaDetails;
                            _kycContext.UserProfiles.Update(userProfileData);
                            await _kycContext.SaveChangesAsync();
                            var compnayinfdata = await _kycContext.CompanyInformation.Where(x => x.UserProfileId == userProfileData.Id).FirstOrDefaultAsync();
                            if (compnayinfdata == null)
                            {
                                var Quesmetadata = await _kycContext.metadataEntities.Where(x => x.TypeId == userProfileData.ExternalUserId).FirstOrDefaultAsync();
                                if (Quesmetadata == null)
                                {
                                    if (userData.Questionnaires != null && userData.Questionnaires.Any())
                                    {
                                        var mergedQuestionnaire = await MergeQuestionnaireWithAnswersAsync(userData);
                                        var simplifiedSections = userData.Questionnaires
                                                                 .Select(q => new
                                                                 {
                                                                     Items = q.Sections?
                                                                              .SelectMany(s => s.Value.Items ?? new Dictionary<string, QuestionAnswer>())
                                                                              .Select(i => new
                                                                              {
                                                                                  Title = i.Key,
                                                                                  Value = i.Value?.Value
                                                                              })
                                                                              .ToList()
                                                                 }).ToList();
                                        var jsonData = JsonConvert.SerializeObject(simplifiedSections, Formatting.Indented);
                                        var metadata = new MetadataEntity
                                        {
                                            Id = Guid.NewGuid(),
                                            Type = "Customer",
                                            TypeId = userProfileData.ExternalUserId,
                                            Data = jsonData,
                                            CreatedDate = DateTime.UtcNow
                                        };
                                        _kycContext.metadataEntities.Add(metadata);
                                        await _kycContext.SaveChangesAsync();

                                        companyType = simplifiedSections
                                        .SelectMany(s => s.Items)
                                        .FirstOrDefault(i => i.Title.Equals("companyType", StringComparison.OrdinalIgnoreCase))?.Value;

                                        industry = simplifiedSections
                                           .SelectMany(s => s.Items)
                                           .FirstOrDefault(i => i.Title.Equals("compayIndustry", StringComparison.OrdinalIgnoreCase))?.Value;

                                        imageidvalue = simplifiedSections
                                            .SelectMany(s => s.Items)
                                            .FirstOrDefault(i => i.Title.Equals("companyFileDemo", StringComparison.OrdinalIgnoreCase))?.Value;
                                    }
                                }
                                userProfileId = userProfileData.Id;
                                userData.imageidvalue = imageidvalue;
                                await DefalutAddress(userData, membershipDataEntity);
                                if (userData.FixedInfo != null && userData.FixedInfo.CompanyInfo != null && userData.FixedInfo.CompanyInfo.companyName != null)
                                {
                                    companyInformation.Id = Guid.NewGuid();
                                    companyInformation.ApplicantId = userData.Id;
                                    companyInformation.UserProfileId = userProfileData.Id;
                                    await FillCompanyInfomation(companyInformation, userData);
                                    companyInformation.CompanyType = companyType;
                                    companyInformation.Industry = industry;
                                    _kycContext.Entry(companyInformation).State = Microsoft.EntityFrameworkCore.EntityState.Added;
                                    _kycContext.CompanyInformation.Add(companyInformation);
                                    //_kycContext.SaveChangesAsync().Wait();
                                    await _kycContext.SaveChangesAsync();
                                    var beneficiaries = userData.FixedInfo.CompanyInfo.Beneficiaries;
                                    await Task.Delay(5000);
                                    if (beneficiaries != null && beneficiaries.Any())
                                    {
                                        foreach (var applicant in beneficiaries)
                                        {
                                            if (applicant == null) continue;

                                            var beneficiaryType = DetermineBeneficiaryType(applicant);

                                            var roles = applicant.types?
                                                .Where(r => !string.IsNullOrWhiteSpace(r))
                                                .Select(r => r.Trim())
                                                .Where(r => !string.IsNullOrEmpty(r))
                                                .ToList();


                                            if (roles != null && roles.Count > 1)
                                            {
                                                foreach (var role in roles)
                                                {
                                                    await AddCompanyBenificarys(userData, companyInformation, applicant, role, beneficiaryType);


                                                    if (!string.IsNullOrWhiteSpace(applicant.applicantId))
                                                    {
                                                        await BenificariesPersonalIdTypes(
                                                            membershipDataEntity, userData, applicant.applicantId
                                                        );
                                                        await _kycContext.SaveChangesAsync();
                                                    }
                                                }
                                            }
                                            else if (applicant.types != null && applicant.types.Any())
                                            {
                                                var originalFirstType = applicant.types.First();
                                                await AddCompanyBenificarys(userData, companyInformation, applicant, originalFirstType, beneficiaryType);


                                                if (!string.IsNullOrWhiteSpace(applicant.applicantId))
                                                {
                                                    await BenificariesPersonalIdTypes(
                                                        membershipDataEntity, userData, applicant.applicantId
                                                    );
                                                    await _kycContext.SaveChangesAsync();
                                                    //_kycContext.SaveChangesAsync().Wait();
                                                }
                                            }
                                        }
                                        await _kycContext.SaveChangesAsync();
                                    }
                                }
                            }
                        }
                        userData.UserProfileId = userProfileId == Guid.Empty ? userProfileData?.Id.ToString() : userProfileId.ToString();
                        userData.Obj = obj;
                        userData.TypeId = companyInformation.Id;
                        await _kycContext.SaveChangesAsync();
                    }
                }
            }
            catch
            {

            }
            return userData;
        }

        private async Task DefalutAddress(UserData userData, CustomerEntity membershipDataEntity)
        {
            if (CommonConnection.IsKycKybDefaultAddress == "true")
            {
                if (userData.FixedInfo.CompanyInfo.Address != null)
                {
                    try
                    {
                        AddressEntity address = new();

                        address.Id = Guid.NewGuid();
                        address.CustomerId = userData.ExternalUserId;
                        address.PostalCode = userData.FixedInfo.CompanyInfo.Address?.postCode ?? string.Empty;
                        //address.Town = userData.FixedInfo.CompanyInfo.Address?.town ?? string.Empty;
                        address.State = userData.FixedInfo.CompanyInfo.Address?.state ?? string.Empty;
                        address.AddressLine1 = userData.FixedInfo.CompanyInfo.Address?.street ?? string.Empty;
                        address.IsDefault = true;
                        address.AddressLine2 = userData.FixedInfo.CompanyInfo.Address?.subStreet ?? string.Empty;
                        address.Country = await GetCountryNameFromCodeAsync(userData.FixedInfo.CompanyInfo.Address?.country ?? string.Empty);
                        address.CreatedDate = DateTime.UtcNow;
                        address.AddressType = "Registered Address";
                        //address.Email = membershipDataEntity.Email;
                        //address.PhoneNumber = membershipDataEntity.PhoneNo;
                        //address.PhoneCode = membershipDataEntity.PhoneCode;
                        address.CreatedBy = membershipDataEntity.UserName;
                        address.City = userData.FixedInfo.CompanyInfo.Address?.town ?? string.Empty;
                        address.IsDummyAddress = false;
                        address.FavoriteName = membershipDataEntity.FullName;

                        _kycContext.AddressEntities.Add(address);
                        await _kycContext.SaveChangesAsync();
                    }
                    catch
                    {


                    }

                }
            }
        }

        private static async Task<Questionnaires?> GetQuestionnaireDefinitionAsync(string questionnaireId)
        {
            try
            {

                string url = $"/resources/questionnaires/-;id={questionnaireId}/one";
                long ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                using var client = new HttpClient { BaseAddress = new Uri(SUMSUB_TEST_BASE_URL) };
                client.DefaultRequestHeaders.Add("X-App-Token", SUMSUB_APP_TOKEN);
                client.DefaultRequestHeaders.Add("X-App-Access-Sig", CreateSignature(ts, HttpMethod.Get, url, null));
                client.DefaultRequestHeaders.Add("X-App-Access-Ts", ts.ToString());

                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error fetching questionnaire: {response.StatusCode}");
                    return null;
                }

                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Questionnaires>(json);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<QuestionnaireSaveModel> MergeQuestionnaireWithAnswersAsync(UserData userData)
        {
            if (userData.Questionnaires == null || !userData.Questionnaires.Any())
                throw new Exception("No answers found");

            var questionnaireAnswer = userData.Questionnaires.First();
            if (questionnaireAnswer == null)
                throw new Exception("No answers found");

            var result = new QuestionnaireSaveModel
            {
                QuestionnaireId = questionnaireAnswer.Id,
                Score = questionnaireAnswer.Score
            };

            if (questionnaireAnswer.Sections != null)
            {
                foreach (var sectionKvp in questionnaireAnswer.Sections)
                {
                    var sectionId = sectionKvp.Key;
                    var sectionAnswer = sectionKvp.Value;

                    var sectionSave = new QuestionnaireSectionSave
                    {
                        Name = sectionId,
                        Title = sectionId
                    };

                    if (sectionAnswer.Items != null)
                    {
                        foreach (var itemKvp in sectionAnswer.Items)
                        {
                            sectionSave.Questions.Add(new QuestionItemSave
                            {
                                QuestionId = itemKvp.Key,
                                Question = itemKvp.Key,
                                Answer = itemKvp.Value?.Value,
                                Score = itemKvp.Value?.Score
                            });
                        }
                    }

                    result.Sections.Add(sectionSave);
                }
            }

            return result;
        }

        private async Task AddCompanyBenificarys(UserData userData, CompanyInformation companyInformation, Beneficiaries? applicant, string type, string beneficiaryType)
        {
            var imagesCount = userData.FixedInfo.CompanyInfo.Beneficiaries.Where(x => x.applicantId == applicant.applicantId && x.imageIds != null).Count();

            CompanyBeneficiaries companyBeneficiaries = new CompanyBeneficiaries();
            companyBeneficiaries.Id = Guid.NewGuid();
            companyBeneficiaries.CompanyInfoId = companyInformation.Id;
            companyBeneficiaries.TotalFilesCount = imagesCount;
            companyBeneficiaries.ApplicantId = userData.Id;
            await FillCompanyBeneficiaries(companyBeneficiaries, applicant, type);
            companyBeneficiaries.BeneficairyType = beneficiaryType;
            _kycContext.Entry(companyBeneficiaries).State = Microsoft.EntityFrameworkCore.EntityState.Added;
            _kycContext.CompanyBeneficiaries.Add(companyBeneficiaries);
            userData.BenificaryTypeId = companyBeneficiaries.Id;
        }

        public async Task<UserData> FillPersonalsAccount(string url, CustomerEntity membershipDataEntity)
        {

            UserData userData = new UserData();
            try
            {
                long ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var client = new HttpClient
                {
                    BaseAddress = new Uri(SUMSUB_TEST_BASE_URL)
                };
                client.DefaultRequestHeaders.Add("X-App-Token", SUMSUB_APP_TOKEN);
                client.DefaultRequestHeaders.Add("X-App-Access-Sig", CreateSignature(ts, HttpMethod.Get, url, null));
                client.DefaultRequestHeaders.Add("X-App-Access-Ts", ts.ToString());

                var response = client.GetAsync(url).Result;

                if (!response.IsSuccessStatusCode)
                {
                }
                else
                {
                    var obj = ContentToString(response.Content);

                    userData = JsonConvert.DeserializeObject<UserData>(obj) ?? new UserData();
                    if (userData != null)
                    {
                        Guid userProfileId = Guid.Empty;
                        UserProfile userProfile = new UserProfile();
                        var userProfileData = await _kycContext.UserProfiles.Where(x => x.ExternalUserId == userData.ExternalUserId).FirstOrDefaultAsync();
                        string poaDetails = FillPOAData(userData.Id);
                        if (userProfileData == null)
                        {
                            _logger.Information(CommonConstants.FillPersonalsUserProfile_Execution_Started);
                            userProfile.Id = Guid.NewGuid();
                            FillPersonalsUserProfile(userProfile, userData, membershipDataEntity);
                            userProfile.UserData = obj;
                            userProfile.PoaDetails = poaDetails;
                            userProfile.Gender = userData?.FixedInfo?.Gender == "M" ? "Male" : userData?.FixedInfo?.Gender == "F" ? "Female" : null;
                            _kycContext.Entry(userProfile).State = Microsoft.EntityFrameworkCore.EntityState.Added;
                            _kycContext.UserProfiles.Add(userProfile);
                            _logger.Information(CommonConstants.FillPersonalsUserProfile_Execution_Completed);
                            membershipDataEntity.DOB = userProfile.DOB;
                            _kycContext.membershipEntities.Update(membershipDataEntity);
                            userProfileId = userProfile.Id;
                            if (userData.Questionnaires != null && userData.Questionnaires.Any())
                            {
                                var mergedQuestionnaire = await MergeQuestionnaireWithAnswersAsync(userData);
                                var simplifiedSections = userData.Questionnaires
                                                         .Select(q => new
                                                         {
                                                             Items = q.Sections?
                                                                      .SelectMany(s => s.Value.Items ?? new Dictionary<string, QuestionAnswer>())
                                                                      .Select(i => new
                                                                      {
                                                                          Title = i.Key,
                                                                          Value = i.Value?.Value
                                                                      })
                                                                      .ToList()
                                                         }).ToList();
                                var jsonData = JsonConvert.SerializeObject(simplifiedSections, Formatting.Indented);
                                var metadata = new MetadataEntity
                                {
                                    Id = Guid.NewGuid(),
                                    Type = "Customer",
                                    TypeId = userData.ExternalUserId,
                                    Data = jsonData,
                                    CreatedDate = DateTime.UtcNow
                                };
                                _kycContext.metadataEntities.Add(metadata);
                                await _kycContext.SaveChangesAsync();
                                _logger.Information(CommonConstants.FillPersonalsUserProfile_Execution_Completed);
                            }
                            await PersonalDefalutAddress(membershipDataEntity, userData);
                        }
                        else
                        {
                            _logger.Information(CommonConstants.FillPersonalsUserProfile_Execution_Started);
                            FillPersonalsUserProfile(userProfileData, userData, membershipDataEntity);
                            userProfileData.UserData = obj;
                            userProfileData.PoaDetails = poaDetails;
                            _kycContext.UserProfiles.Update(userProfileData);
                            userProfileId = userProfileData.Id;
                            if (userData.Questionnaires != null && userData.Questionnaires.Any())
                            {
                                var mergedQuestionnaire = await MergeQuestionnaireWithAnswersAsync(userData);
                                var simplifiedSections = userData.Questionnaires
                                                         .Select(q => new
                                                         {
                                                             Items = q.Sections?
                                                                      .SelectMany(s => s.Value.Items ?? new Dictionary<string, QuestionAnswer>())
                                                                      .Select(i => new
                                                                      {
                                                                          Title = i.Key,
                                                                          Value = i.Value?.Value
                                                                      })
                                                                      .ToList()
                                                         }).ToList();
                                var jsonData = JsonConvert.SerializeObject(simplifiedSections, Formatting.Indented);
                                var metadata = new MetadataEntity
                                {
                                    Id = Guid.NewGuid(),
                                    Type = "Customer",
                                    TypeId = userProfileData.ExternalUserId,
                                    Data = jsonData,
                                    CreatedDate = DateTime.UtcNow
                                };
                                _kycContext.metadataEntities.Add(metadata);
                                await _kycContext.SaveChangesAsync();
                                _logger.Information(CommonConstants.FillPersonalsUserProfile_Execution_Completed);
                            }
                        }
                        userData.UserProfileId = userProfileId == Guid.Empty ? userProfileData?.Id.ToString() : userProfileId.ToString();
                        userData.Obj = obj;
                        var address = await _kycContext.AddressEntities.Where(x => x.CustomerId == membershipDataEntity.Id).FirstOrDefaultAsync();
                        if (address == null)
                        {
                            await PersonalDefalutAddress(membershipDataEntity, userData);
                        }

                    }
                    await _kycContext.SaveChangesAsync();
                }
            }
            catch
            {

            }
            return userData;
        }

        private async Task POAAddress(CustomerEntity membershipDataEntity, string poaDetails)
        {
            if (poaDetails != null)
            {
                AddressEntity address = new();
                POA poa = JsonConvert.DeserializeObject<POA>(poaDetails) ?? new POA();
                if (poa?.checks != null && poa.checks.Any())
                {
                    try
                    {

                        var check = poa.checks.FirstOrDefault();
                        var addr = check.inputDoc?.address;


                        address.Id = Guid.NewGuid();
                        address.CustomerId = membershipDataEntity.Id;
                        address.PostalCode = addr.postCode ?? string.Empty;
                        //address.Town = addr?.townEn ?? string.Empty;
                        address.State = addr?.state ?? string.Empty;
                        address.AddressLine1 = addr?.streetEn ?? string.Empty;
                        address.IsDefault = true;
                        address.AddressLine2 = addr?.street ?? string.Empty;
                        address.Country = await GetCountryNameFromCodeAsync(addr?.country ?? string.Empty);
                        address.CreatedDate = DateTime.UtcNow;
                        address.AddressType = "Registered Address";
                        //address.Email = membershipDataEntity.Email;
                        //address.PhoneNumber = membershipDataEntity.PhoneNo;
                        //address.PhoneCode = membershipDataEntity.PhoneCode;
                        address.CreatedBy = membershipDataEntity.UserName;
                        address.City = addr?.town ?? string.Empty ?? string.Empty;
                        address.IsDummyAddress = false;
                        address.FavoriteName = membershipDataEntity.FullName;

                        _kycContext.AddressEntities.Add(address);
                        await _kycContext.SaveChangesAsync();
                    }
                    catch
                    {


                    }

                }
            }
        }

        private static string ContentToString(HttpContent httpContent)
        {
            return httpContent == null ? "" : httpContent.ReadAsStringAsync().Result;
        }

        public static class BeneficiaryType
        {
            public const string Company = "Company";
            public const string Individual = "Individual";
        }

        private static string DetermineBeneficiaryType(Beneficiaries? b)
        {
            return !string.IsNullOrWhiteSpace(b?.beneficiaryInfo.companyName)
                ? BeneficiaryType.Company
                : BeneficiaryType.Individual;
        }

        private string FillPOAData(string applicantId)
        {
            long ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var Url = $"/resources/checks/latest?type=POA&applicantId={applicantId}";
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var client = new HttpClient
            {
                BaseAddress = new Uri(SUMSUB_TEST_BASE_URL)
            };
            client.DefaultRequestHeaders.Add("X-App-Token", SUMSUB_APP_TOKEN);
            client.DefaultRequestHeaders.Add("X-App-Access-Sig", CreateSignature(ts, HttpMethod.Get, Url, null));
            client.DefaultRequestHeaders.Add("X-App-Access-Ts", ts.ToString());
            var response = client.GetAsync(Url).Result;
            var result = ContentToString(response.Content);
            return result;
        }
        private static string CreateSignature(long ts, HttpMethod httpMethod, string path, byte[] body)
        {

            var hmac256 = new HMACSHA256(Encoding.ASCII.GetBytes(SUMSUB_SECRET_KEY));

            byte[] byteArray = Encoding.ASCII.GetBytes(ts + httpMethod.Method + path);

            if (body != null)
            {
                var s = new MemoryStream();
                s.Write(byteArray, 0, byteArray.Length);
                s.Write(body, 0, body.Length);
                byteArray = s.ToArray();
            }

            var result = hmac256.ComputeHash(
                new MemoryStream(byteArray)).Aggregate("", (s, e) => s + String.Format("{0:x2}", e), s => s);

            return result;
        }

        public void FillPersonalsUserProfile(UserProfile userProfile, UserData userData, CustomerEntity membershipDataEntity)
        {
            userProfile.ApplicantId = userData.Id;
            userProfile.ExternalUserId = userData.ExternalUserId;
            userProfile.Email = userData.Email;
            userProfile.Type = userData.Type;
            userProfile.PhoneNo = userData.Phone;
            userProfile.CreatedDate = DateTime.UtcNow;
            userProfile.Provider = "Sumsub";
            if (CommonConnection.Env == "DEV" || CommonConnection.Env == "TST")
            {
                string? dobString = !string.IsNullOrWhiteSpace(userData?.FixedInfo?.Dob) ? userData.FixedInfo.Dob : userData?.Info?.Dob;
                if (userData.Info != null)
                {
                    userProfile.Gender = userData?.Info?.gender?.ToLower() == "m" ? "Male" : userData?.Info?.gender?.ToLower() == "f" ? "Female" : null;
                    userProfile.FirstName = userData?.FixedInfo?.FirstName;
                    userProfile.LastName = userData?.FixedInfo?.LastName;
                    userProfile.Country = userData?.FixedInfo?.Country;
                    if (!string.IsNullOrWhiteSpace(dobString) && DateTime.TryParse(dobString, out var dob))
                    {
                        userProfile.DOB = dob;
                    }
                    else
                    {
                        userProfile.DOB = null;
                    }

                }
            }
            if (CommonConnection.Env == "PRD" || CommonConnection.Env == "STG")
            {
                if (userData.Info != null)
                {
                    userProfile.Gender = userData?.Info?.gender?.ToLower() == "m" ? "Male" : userData?.Info?.gender?.ToLower() == "f" ? "Female" : null;
                    userProfile.FirstName = userData?.Info?.FirstName;
                    userProfile.LastName = userData?.Info?.LastName;
                    userProfile.Country = userData?.Info?.Country;
                    if (!string.IsNullOrWhiteSpace(userData?.Info?.Dob)
        && DateTime.TryParse(userData.Info.Dob, out var dob))
                    {
                        userProfile.DOB = dob;
                    }
                    else
                    {
                        userProfile.DOB = null;
                    }
                }
            }
            membershipDataEntity.DOB = userProfile.DOB;
            _kycContext.membershipEntities.Update(membershipDataEntity);

        }

        public string GenerateRandomString()
        {
            int length = 10;
            StringBuilder str_build = new();
            Random random = new();
            char letter;
            for (int i = 0; i < length; i++)
            {
                double flt = random.NextDouble();
                int shift = Convert.ToInt32(Math.Floor(25 * flt));
                letter = Convert.ToChar(shift + 65);
                str_build.Append(letter);
            }
            return str_build.ToString();
        }
        private static async Task<HttpResponseMessage> SendGetAsync(string url)
        {
            var ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var signature = CreateSignature(ts, HttpMethod.Get, url, null);

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var client = new HttpClient
            {
                BaseAddress = new Uri(SUMSUB_TEST_BASE_URL)
            };
            client.DefaultRequestHeaders.Add("X-App-Token", SUMSUB_APP_TOKEN);
            client.DefaultRequestHeaders.Add("X-App-Access-Sig", signature);
            client.DefaultRequestHeaders.Add("X-App-Access-Ts", ts.ToString());

            var response = await client.GetAsync(url).ConfigureAwait(false);
            return response;
        }

        private Proofs DocumentsData(string applicantId)
        {
            long ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var res = $"/resources/applicants/{applicantId}/requiredIdDocsStatus";
            var client = new HttpClient
            {
                BaseAddress = new Uri(SUMSUB_TEST_BASE_URL)
            };
            client.DefaultRequestHeaders.Add("X-App-Token", SUMSUB_APP_TOKEN);
            client.DefaultRequestHeaders.Add("X-App-Access-Sig", CreateSignature(ts, HttpMethod.Get, res, null));
            client.DefaultRequestHeaders.Add("X-App-Access-Ts", ts.ToString());
            var response = client.GetAsync(res).Result;
            var result = ContentToString(response.Content);
            Proofs proofs = JsonConvert.DeserializeObject<Proofs>(result) ?? new Proofs();
            proofs.Obj = result;
            return proofs;
        }
        private Rootd CompanyDocumentsData(UserData data)
        {
            long ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            //var res = $"/resources/applicants/63ff05a30946510644288f6a/requiredIdDocsStatus";
            var res = $"/resources/applicants/{data.Id}/requiredIdDocsStatus";
            var client = new HttpClient
            {
                BaseAddress = new Uri(CommonConnection.SUMSUB_TEST_BASE_URL)
            };
            client.DefaultRequestHeaders.Add("X-App-Token", CommonConnection.SUMSUB_APP_TOKEN);
            client.DefaultRequestHeaders.Add("X-App-Access-Sig", CreateSignature(ts, HttpMethod.Get, res, null));
            client.DefaultRequestHeaders.Add("X-App-Access-Ts", ts.ToString());
            var response = client.GetAsync(res).Result;
            var result = ContentToString(response.Content);
            Rootd proofs = JsonConvert.DeserializeObject<Rootd>(result);
            return proofs;
        }

        private BlobDetails FillIdentityImagesData(string inspectionId, int imageId, string identityIdType)
        {
            FilesData filesData = SubmittedDocumetData(inspectionId, imageId);
            byte[] buffer = new byte[4096];
            int bytesRead;
            BlobClient blobClient = null;
            BlobDetails blobDetails = new();
            if (filesData.File != null && filesData.File.ToLower() != ".pdf")
            {
                using (var memoryStream = new MemoryStream())
                {
                    while ((bytesRead = filesData.Stream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        memoryStream.Write(buffer, 0, bytesRead);
                    }

                    byte[] fileBytes = memoryStream.ToArray();

                    byte[] compressedFileBytes = Compress(fileBytes);
                    compressedFileBytes = Decompress(compressedFileBytes);

                    blobDetails = FillBlobData(memoryStream, compressedFileBytes, "CompressedFile", blobDetails, identityIdType);

                    blobDetails = FillBlobData(memoryStream, fileBytes, "OriginalFile", blobDetails, identityIdType);
                    blobDetails.FileType = "Image";
                }
            }

            if (filesData.File != null && filesData.File.ToLower() == ".pdf")
            {
                try
                {
                    // 🔹 Generate a unique temporary filename
                    string fileName = Path.ChangeExtension(Path.GetRandomFileName(), ".pdf");
                    string tempFilePath = Path.Combine(Path.GetTempPath(), fileName);

                    // 🔹 Copy input stream into a MemoryStream (safe for re-use)
                    using var memoryStream = new MemoryStream();
                    filesData.Stream.CopyToAsync(memoryStream).ConfigureAwait(false);
                    memoryStream.Position = 0;

                    // 🔹 Save PDF to a temporary file
                    File.WriteAllBytesAsync(tempFilePath, memoryStream.ToArray()).ConfigureAwait(false);

                    // 🔹 Upload the PDF directly to Azure Blob Storage
                    var connectionString = CommonConnection.StorageAccount;
                    blobClient = new BlobClient(
                       connectionString: connectionString,
                       blobContainerName: CommonConnection.ContainerName,
                       blobName: fileName
                   );

                    blobClient.UploadAsync(tempFilePath, overwrite: true).ConfigureAwait(false);

                    // 🔹 Get file bytes for compression
                    byte[] fileBytes = memoryStream.ToArray();

                    // 🔹 Compress + Decompress
                    byte[] compressedFileBytes = Compress(fileBytes);
                    compressedFileBytes = Decompress(compressedFileBytes);

                    // 🔹 Fill blob data (Compressed)
                    using var compressedStream = new MemoryStream(compressedFileBytes);
                    blobDetails = FillBlobData(
                        compressedStream,
                        compressedFileBytes,
                        "CompressedFile",
                        blobDetails,
                        identityIdType
                    );

                    // 🔹 Fill blob data (Original)
                    memoryStream.Position = 0;
                    blobDetails = FillBlobData(
                        memoryStream,
                        fileBytes,
                        "OriginalFile",
                        blobDetails,
                        identityIdType
                    );

                    blobDetails.FileType = "PDF";

                    // 🔹 Clean up the temporary file
                    if (File.Exists(tempFilePath))
                        File.Delete(tempFilePath);
                }
                catch
                {

                }
            }

            return blobDetails;
        }
        private static BlobDetails FillBlobData(MemoryStream memoryStream, byte[] fileBytes, string fileType, BlobDetails blobDetails, string identityIdType)
        {
            string extension = DetectExtension(fileBytes);

            // 2) Blob name (sanitize a bit)
            string safePrefix = string.IsNullOrWhiteSpace(identityIdType)
                ? "file"
                : string.Concat(identityIdType.Where(ch => char.IsLetterOrDigit(ch) || ch == '_' || ch == '-'));

            string fileName = $"{safePrefix}_{DateTime.UtcNow:yyyyMMddHHmmssfff}_{Guid.NewGuid():N}.{extension}";

            // 3) Upload directly from memory (no temp file)
            var connectionString = CommonConnection.StorageAccount;
            var containerName = CommonConnection.ContainerName;

            var blobClient = new BlobClient(connectionString, containerName, fileName);

            using (var ms = new MemoryStream(fileBytes, writable: false))
            {
                ms.Position = 0;
                blobClient.Upload(ms, overwrite: true);
            }

            // 4) Update blob details
            if (fileType.Equals("compressedfile", StringComparison.OrdinalIgnoreCase))
            {
                blobDetails.CompressedFile = blobClient.Uri.AbsoluteUri;
                blobDetails.CompressedFileBytes = fileBytes;
            }
            else if (fileType.Equals("originalfile", StringComparison.OrdinalIgnoreCase))
            {
                blobDetails.OriginalFile = blobClient.Uri.AbsoluteUri;
                blobDetails.OriginalFileBytes = fileBytes;
            }

            return blobDetails;

        }
        private static string DetectExtension(byte[] bytes)
        {
            if (bytes == null || bytes.Length < 4)
                return "bin";

            // PDF magic: %PDF
            if (IsPdfBytes(bytes))
                return "pdf";

            // Try ImageSharp format detection
            try
            {
                using var ms = new MemoryStream(bytes, writable: false);
                ms.Position = 0;

                IImageFormat? format = Image.DetectFormat(ms);
                var ext = format?.FileExtensions?.FirstOrDefault();

                return string.IsNullOrWhiteSpace(ext) ? "bin" : ext;
            }
            catch (SixLabors.ImageSharp.UnknownImageFormatException)
            {
                return "bin";
            }
            catch
            {
                // Any other unexpected decode/detect error -> treat as binary
                return "bin";
            }
        }

        private static bool IsPdfBytes(byte[] bytes)
        {
            // "%PDF" = 0x25 0x50 0x44 0x46
            return bytes.Length >= 4
    && bytes[0] == 0x25
    && bytes[1] == 0x50
    && bytes[2] == 0x44
    && bytes[3] == 0x46;
        }
        private static bool IsPdfFile(Stream stream)
        {
            try
            {
                stream.Position = 0;

                // Read first 5 bytes — PDFs start with "%PDF-"
                byte[] buffer = new byte[5];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);

                stream.Position = 0;
                string header = Encoding.ASCII.GetString(buffer, 0, bytesRead);

                return header.StartsWith("%PDF", StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }


        public byte[] Compress(byte[] input)
        {
            using (MemoryStream output = new MemoryStream())
            {
                using (GZipStream gzip = new GZipStream(output, CompressionMode.Compress))
                {
                    gzip.Write(input, 0, input.Length);
                }
                return output.ToArray();
            }
        }

        public byte[] Decompress(byte[] input)
        {
            using (MemoryStream inputMemoryStream = new MemoryStream(input))
            using (MemoryStream outputMemoryStream = new MemoryStream())
            {
                using (GZipStream gzip = new GZipStream(inputMemoryStream, CompressionMode.Decompress))
                {
                    gzip.CopyTo(outputMemoryStream);
                }
                return outputMemoryStream.ToArray();
            }
        }

        private static FilesData SubmittedDocumetData(string inspectionId, long imageId)
        {
            long ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var result = $"/resources/inspections/{inspectionId}/resources/{imageId}";
            var client = new HttpClient
            {
                BaseAddress = new Uri(SUMSUB_TEST_BASE_URL)
            };
            client.DefaultRequestHeaders.Add("X-App-Token", SUMSUB_APP_TOKEN);
            client.DefaultRequestHeaders.Add("X-App-Access-Sig", CreateSignature(ts, HttpMethod.Get, result, null));
            client.DefaultRequestHeaders.Add("X-App-Access-Ts", ts.ToString());


            var stream = client.GetStreamAsync(result).Result;

            var stream1 = client.GetAsync(result).Result;
            string fileName = "";
            string fileType = "";
            FilesData filesData = new();
            if (stream1.Content.Headers.ContentDisposition != null)
            {
                fileName = stream1.Content.Headers.ContentDisposition.FileName;
                fileType = Path.GetExtension(fileName);
                filesData.File = fileType;
                filesData.Stream = stream;
            }
            else
            {
                fileType = stream1.Content.Headers.ContentType.MediaType;
                filesData.File = fileType;
                filesData.Stream = stream;
            }
            return filesData;
        }


        private Stream CompanySubmittedDocumetData(string inspectionId, long imageId)
        {
            long ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            //var result = $"/resources/inspections/63ff05a30946510644288f6b/resources/315935577";
            var result = $"/resources/inspections/{inspectionId}/resources/{imageId}";
            var client = new HttpClient
            {
                BaseAddress = new Uri(CommonConnection.SUMSUB_TEST_BASE_URL)
            };
            client.DefaultRequestHeaders.Add("X-App-Token", CommonConnection.SUMSUB_APP_TOKEN);
            client.DefaultRequestHeaders.Add("X-App-Access-Sig", CreateSignature(ts, HttpMethod.Get, result, null));
            client.DefaultRequestHeaders.Add("X-App-Access-Ts", ts.ToString());
            var stream = client.GetStreamAsync(result).Result;
            return stream;
        }

        private BlobDetails FillSelfieData(string inspectionId, long imageId)
        {
            FilesData filesData = SubmittedDocumetData(inspectionId, imageId);
            byte[] buffer = new byte[4096];
            int bytesRead;
            BlobDetails blobDetails = new();
            using (var memoryStream = new MemoryStream())
            {
                while ((bytesRead = filesData.Stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    memoryStream.Write(buffer, 0, bytesRead);
                }
                byte[] fileBytes = memoryStream.ToArray();
                byte[] compressedFileBytes = Compress(fileBytes);
                compressedFileBytes = Decompress(compressedFileBytes);


                blobDetails = FillBlobSelfieData(memoryStream, compressedFileBytes, "CompressedFile", blobDetails);

                blobDetails = FillBlobSelfieData(memoryStream, fileBytes, "OriginalFile", blobDetails);
                blobDetails.FileType = "Image";
            }

            return blobDetails;
        }

        private static BlobDetails FillBlobSelfieData(MemoryStream memoryStream, byte[] fileBytes, string fileType, BlobDetails blobDetails)
        {
            // Detect image format using ImageSharp
            memoryStream.Position = 0;
            IImageFormat? format = Image.DetectFormat(memoryStream);

            // fallback extension if detection fails
            string extension = format?.FileExtensions.FirstOrDefault() ?? "bin";

            string filePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + "_document." + extension);
            string fileName = Path.GetFileName(filePath);

            // Write bytes to temp file
            File.WriteAllBytes(filePath, fileBytes);

            // Upload to Azure Blob
            var connectionString = CommonConnection.StorageAccount;
            BlobClient blobClient = new BlobClient(
                connectionString: connectionString,
                blobContainerName: CommonConnection.ContainerName,
                blobName: fileName);

            blobClient.Upload(filePath, overwrite: true);

            // Update blob details
            if (fileType.Equals("compressedfile", StringComparison.OrdinalIgnoreCase))
            {
                blobDetails.CompressedFile = blobClient.Uri.AbsoluteUri;
                blobDetails.CompressedFileBytes = fileBytes;
            }
            else if (fileType.Equals("originalfile", StringComparison.OrdinalIgnoreCase))
            {
                blobDetails.OriginalFile = blobClient.Uri.AbsoluteUri;
                blobDetails.OriginalFileBytes = fileBytes;
            }

            return blobDetails;
        }
        private void UpdateActivityStatus(SqlConnection conn, string status, string remarks, Guid customerId, string feature, string action)
        {
            try
            {
                string updateQuery = @"UPDATE [Common].[Activity] SET Status = @status,Remarks=@remarks WHERE CustomerId = @customerId and Feature=@feature and Action=@action";
                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@remarks", remarks);
                    cmd.Parameters.AddWithValue("@customerId", customerId);
                    cmd.Parameters.AddWithValue("@feature", feature);
                    cmd.Parameters.AddWithValue("@action", action);
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    cmd.ExecuteNonQuery();
                }

                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
            catch (Exception ex)
            {
                _logger.Information(ex, "Error updating ProviderTaskId.");
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                throw;
            }
        }

        public async Task<string> ActivitySumsub(ActivitiesDtos activitiesDto)
        {
            var customerEntity = await _kycContext.membershipEntities.FirstOrDefaultAsync(a => a.Id == activitiesDto.CustomerId);
            if (customerEntity == null)
            {
                return "Customer not found";
            }

            string url = $"/resources/applicants/-;externalUserId={customerEntity.Id.ToString().ToLower()}/one";
            var response = await SendGetAsync(url);

            if (response.StatusCode != HttpStatusCode.OK || response.Content == null)
            {
                return "Applicant not found";
            }

            var contentString = ContentToString(response.Content);
            UserData? userData = JsonConvert.DeserializeObject<UserData>(contentString);

            if (userData == null)
            {
                return "Failed";
            }

            var statusResponse = await SendGetAsync($"/resources/applicants/{userData.Id}/status");

            if (statusResponse.StatusCode != HttpStatusCode.OK)
            {
                return "Failed";
            }

            var statusContentString = ContentToString(statusResponse.Content);
            ApplicantReviewStatusResponse? applicantReviewStatusResponse = JsonConvert.DeserializeObject<ApplicantReviewStatusResponse>(statusContentString);

            if (applicantReviewStatusResponse == null)
            {
                return "Failed";
            }

            var status = applicantReviewStatusResponse.reviewStatus;

            if (status == "completed")
            {
                List<string> listofstatus = new List<string>() { "applicantcreated", "applicantpending", "applicantreviewed" };
                foreach (var item in listofstatus)
                {
                    var sumsubViewModel = new SumsubViewModel
                    {
                        ApplicantId = userData.Id,
                        InspectionId = userData.inspectionId,
                        ExternalUserId = customerEntity.Id.ToString(),
                        ReviewResult = applicantReviewStatusResponse.reviewResult,
                        Type = item,
                        LevelName = customerEntity.AccountType == "Personal" ? "basic-kyc-level-dev-rm" : "basic-kyb-level-rm-dev"
                    };

                    await MemberKycVerification(sumsubViewModel);
                }
            }
            else
            {
                var sumsubViewModel = new SumsubViewModel
                {
                    ApplicantId = userData.Id,
                    InspectionId = userData.inspectionId,
                    ExternalUserId = customerEntity.Id.ToString(),
                    ReviewResult = applicantReviewStatusResponse.reviewResult,
                    Type = applicantReviewStatusResponse.reviewStatus switch
                    {
                        "init" => "applicantcreated",
                        "pending" => "applicantpending",
                        "completed" => "applicantreviewed",
                        _ => "applicantcreated"
                    }
                };

                await MemberKycVerification(sumsubViewModel);
            }

            return "Success";
        }

        public async Task FillCompanyInfomation(Entities.CompanyInformation companyInformation, UserData userData)
        {
            var infoCompany = userData.Info?.CompanyInfo;
            var fixedCompany = userData.FixedInfo?.CompanyInfo;
            var addr = fixedCompany?.Address;

            var code = SafePick(fixedCompany?.Country, infoCompany?.Country);


            if (fixedCompany == null && infoCompany == null)
                return;


            string? SafePick(string? fixedVal, string? infoVal) =>
                !string.IsNullOrWhiteSpace(fixedVal) ? fixedVal.Trim() :
                !string.IsNullOrWhiteSpace(infoVal) ? infoVal.Trim() : string.Empty;

            companyInformation.Name = SafePick(fixedCompany?.companyName, infoCompany?.companyName);
            companyInformation.RegistrationNumber = SafePick(fixedCompany?.RegistrationNumber, infoCompany?.RegistrationNumber);
            companyInformation.Country = string.IsNullOrWhiteSpace(code) ? string.Empty : await GetCountryNameFromCodeAsync(code);
            companyInformation.Type = SafePick(fixedCompany?.Type, infoCompany?.Type);
            companyInformation.Email = SafePick(fixedCompany?.Email, infoCompany?.Email);
            companyInformation.PhoneNo = SafePick(fixedCompany?.Phone, infoCompany?.Phone);
            companyInformation.TaxId = SafePick(fixedCompany?.TaxId, infoCompany?.TaxId);
            companyInformation.RegistrationLocation = SafePick(fixedCompany?.RegistrationLocation, infoCompany?.RegistrationLocation);
            companyInformation.Website = SafePick(fixedCompany?.Website, infoCompany?.Website);
            companyInformation.PostalAddress = SafePick(fixedCompany?.PostalAddress, infoCompany?.PostalAddress);
            companyInformation.CreatedDate = DateTime.UtcNow;
            companyInformation.IsDefault = true;

            if (addr != null)
            {
                //companyaddress
                companyInformation.PostCode = addr?.postCode ?? string.Empty;
                companyInformation.Town = addr?.town ?? string.Empty;
                companyInformation.State = addr?.state ?? string.Empty;
                companyInformation.Street = addr?.street ?? string.Empty;
                companyInformation.BuildingNumber = addr?.buildingNumber ?? string.Empty;
                companyInformation.FlatNumber = addr?.flatNumber ?? string.Empty;
                companyInformation.Line2 = addr?.subStreet ?? string.Empty;
            }

        }

        private async Task<string> GetCountryNameFromCodeAsync(string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return null;

            var normalized = code.Trim().ToUpperInvariant();

            var name = await _kycContext.countryEntities
                .AsNoTracking()
                .Where(c => c.IsoThree == normalized)
                .Select(c => c.Name)
                .FirstOrDefaultAsync();

            return name ?? code.Trim();
        }


        private async Task FillCompanyBeneficiaries(
     CompanyBeneficiaries companyBeneficiaries,
     Beneficiaries beneficiariesDetails, string type)
        {

            companyBeneficiaries.Email = beneficiariesDetails.beneficiaryInfo.email ?? null;
            companyBeneficiaries.FirstName = beneficiariesDetails.beneficiaryInfo.firstName ?? null;
            companyBeneficiaries.MiddleName = beneficiariesDetails.beneficiaryInfo.middleName ?? null;
            companyBeneficiaries.LastName = beneficiariesDetails.beneficiaryInfo.lastName ?? null;
            companyBeneficiaries.Dob = beneficiariesDetails.beneficiaryInfo.dob;
            companyBeneficiaries.Nationality = null;
            companyBeneficiaries.CountryOfBirth = null;
            //  companyBeneficiaries.PhoneNo = beneficiariesDetails.beneficiaryInfo.phone ?? null;
            companyBeneficiaries.Street = beneficiariesDetails.beneficiaryInfo.street ?? null;
            companyBeneficiaries.State = beneficiariesDetails.beneficiaryInfo.state ?? null;
            companyBeneficiaries.BuildingNumber = beneficiariesDetails.beneficiaryInfo.buildingNumber ?? null;
            companyBeneficiaries.Town = beneficiariesDetails.beneficiaryInfo.town ?? null;
            companyBeneficiaries.PostCode = beneficiariesDetails.beneficiaryInfo.postCode ?? null;
            companyBeneficiaries.Country = beneficiariesDetails.beneficiaryInfo.country ?? null;
            companyBeneficiaries.Type = type ?? null;
            companyBeneficiaries.CreatedDate = DateTime.Now;
            companyBeneficiaries.SubType = type ?? null;
            companyBeneficiaries.CompanyName = beneficiariesDetails.beneficiaryInfo.companyName ?? null;
            companyBeneficiaries.RegistrationNumber = beneficiariesDetails.beneficiaryInfo.registrationNumber ?? null;

            var phoneCodes = await _kycContext.countryEntities
    .AsNoTracking()
    .Select(c => c.MobileCode)
    .ToListAsync();

            // Use the pure helper
            (string code, string number) = ExtractPhoneCodeFromDb(phoneCodes, beneficiariesDetails.beneficiaryInfo.phone);

            companyBeneficiaries.PhoneNo = number ?? null;
            companyBeneficiaries.PhoneCode = code ?? null;
        }


        private (string PhoneCode, string PhoneNumber) ExtractPhoneCodeFromDb(IReadOnlyList<string> phoneCodes, string? mobileNumber)
        {
            if (string.IsNullOrWhiteSpace(mobileNumber)) return (null, null);

            if (phoneCodes == null || phoneCodes.Count == 0) return (null, mobileNumber);

            var phoneCode = phoneCodes
                .Where(code => !string.IsNullOrEmpty(code) && mobileNumber.StartsWith(code))
                .OrderByDescending(code => code.Length)
                .FirstOrDefault();

            return phoneCode is null
                ? (null, mobileNumber)
                : (phoneCode, mobileNumber.Substring(phoneCode.Length));
        }


        #endregion



        public async Task<List<BeneficiariesLu>> BeneficiariesLu(Guid customerId, string beneficiaryType)
        {
            var beneficiaries = await (from customer in _kycContext.membershipEntities
                                       from userProfile in _kycContext.UserProfiles
                                       where (customer.UserId == userProfile.ExternalUserId || customer.Id == userProfile.ExternalUserId)
            && customer.Id == customerId
                                       join companyInformation in _kycContext.CompanyInformation
                                           on userProfile.Id equals companyInformation.UserProfileId
                                       join companyBeneficiary in _kycContext.CompanyBeneficiaries
                                           on companyInformation.Id equals companyBeneficiary.CompanyInfoId
                                       where companyBeneficiary.Type.ToLower() == beneficiaryType.ToLower()
                                       select new BeneficiariesLu
                                       {
                                           Id = companyBeneficiary.Id,
                                           Name = $"{companyBeneficiary.FirstName} {companyBeneficiary.LastName}"
                                       }).ToListAsync();
            return beneficiaries;
        }


        public async Task<UboInfo> GetUboDetails(Guid id)
        {
            //_logger.Information(LoggerMessages.GetUboDetails_Execution_Started_In_Service);
            var uboDetails = await _kycContext.CompanyBeneficiaries.Where(x => x.Id == id).FirstOrDefaultAsync();



            var uboInfoDto = new UboInfo();

            if (uboDetails != null)
            {
                var docEntity = await _kycContext.CustomerIdTypesEntities
                    .Where(d => d.TypeId == uboDetails.Id)
                    .Where(d => d.IdType != null && d.IdType.ToLower() != "selfie")
                    .OrderByDescending(d => d.DocExpiryDate ?? DateTime.MaxValue)
                    .FirstOrDefaultAsync();

                UboDocumentDetails docDetails = null;
                if (docEntity != null)
                {
                    docDetails = new UboDocumentDetails
                    {
                        Id = docEntity.Id,
                        DocumentFront = docEntity.ProfilePicFront,
                        DocumentType = docEntity.IdType,
                        DocumentNumber = string.IsNullOrEmpty(docEntity.IdNumber) ? null : AesEncryptDecrypt.EncryptString(docEntity.IdNumber),
                        DocExpiryDate = docEntity.DocExpiryDate,
                        DocumentBack = docEntity.ProfilePicBack
                    };
                }

                if (uboDetails != null)
                {
                    uboInfoDto = new UboInfo()
                    {
                        Id = uboDetails.Id,
                        FirstName = AesEncryptDecrypt.EncryptString(uboDetails.FirstName),
                        LastName = AesEncryptDecrypt.EncryptString(uboDetails.LastName),
                        MiddleName = uboDetails.MiddleName,
                        Dob = Convert.ToDateTime(uboDetails.Dob),
                        PhoneNumber = AesEncryptDecrypt.EncryptString(uboDetails.PhoneNo),
                        UboPosition = uboDetails.SubType,
                        PhoneCode = AesEncryptDecrypt.EncryptString(uboDetails.PhoneCode),
                        PositionWithCompany = uboDetails.BeneficairyType,
                        Email = AesEncryptDecrypt.EncryptString(uboDetails.Email),
                        Country = uboDetails.Country,
                        RegistrationNumber = uboDetails.RegistrationNumber,
                        CompanyName = uboDetails.CompanyName,
                        DateOfRegistration = uboDetails.Dob != null ? Convert.ToDateTime(uboDetails.Dob) : null,
                        CreatedDate = uboDetails.CreatedDate,
                        Note = uboDetails.Remarks,
                        ShareHolderPercentage = uboDetails.ShareHolderPercentage,
                        DocDetails = docDetails
                    };
                }

            }
            return uboInfoDto ?? new UboInfo();
        }

        #region Sumsub Transaction
        public SumsubAddress SumsubAdderssChange(SumsubAddress address, string applicantId)
        {


            long ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string url = $"/resources/applicants/{applicantId}/fixedInfo";

            string body = JsonConvert.SerializeObject(address);

            var content = new StringContent(body, Encoding.UTF8, "application/json");
            var result = System.Text.Encoding.UTF8.GetBytes(body);
            var client = new HttpClient
            {
                BaseAddress = new Uri(SUMSUB_TEST_BASE_URL)
            };
            client.DefaultRequestHeaders.Add("X-App-Token", SUMSUB_APP_TOKEN);
            client.DefaultRequestHeaders.Add("X-App-Access-Sig", CreateSignature(ts, HttpMethod.Patch, url, result));
            client.DefaultRequestHeaders.Add("X-App-Access-Ts", ts.ToString());
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var response = client.PatchAsync(url, content).Result;

            if (!response.IsSuccessStatusCode)
            {
                address = new SumsubAddress();
            }
            else
            {
                var obj = ContentToString(response.Content);
                address = JsonConvert.DeserializeObject<SumsubAddress>(obj);
            }

            return address;
        }

        public async Task<double?> sumsubWalletAddressScore(SumsubWalletAddressScore sumsubWalletAddress)
        {

            var customerData = await _kycContext.membershipEntities.Where(a => a.Id == sumsubWalletAddress.CustomerId).FirstOrDefaultAsync();
            if (customerData != null)
            {
                var userProfileData = await _kycContext.UserProfiles.Where(a => a.ExternalUserId == customerData.Id).FirstOrDefaultAsync();
                int TokenId = 0;
                Sumsubscore sumsubscore = new();

                if (sumsubWalletAddress.currency == "ERC-20")
                {
                    long tes = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    string geturl = "/resources/kyt/currency";
                    var clients = new HttpClient
                    {
                        BaseAddress = new Uri(CommonConnection.SUMSUB_TEST_BASE_URL)
                    };
                    clients.DefaultRequestHeaders.Add("X-App-Token", SUMSUB_APP_TOKEN);
                    clients.DefaultRequestHeaders.Add("X-App-Access-Sig", CreateSignature(tes, HttpMethod.Get, geturl, null));
                    clients.DefaultRequestHeaders.Add("X-App-Access-Ts", tes.ToString());
                    var response = clients.GetAsync(geturl).Result;
                    if (!response.IsSuccessStatusCode)
                    {
                        string responseContent = await response.Content.ReadAsStringAsync();
                        _logger.Error("Error occured at sumsub Wallet Address Score");

                    }
                    else
                    {
                        string responseContent = await response.Content.ReadAsStringAsync();
                        List<Availabletokens> availabletokensList = JsonConvert.DeserializeObject<List<Availabletokens>>(responseContent);
                        var filteredTokens = availabletokensList.Where(a => a.symbol.ToUpper() == sumsubWalletAddress.currency.ToUpper() && a.currency.ToUpper() == "ETH").Select(a => a.tokenId).FirstOrDefault();
                        TokenId = filteredTokens;
                    }
                }
                long ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string url = $"/resources/applicantActions/-/forApplicant/{userProfileData.ApplicantId}/cryptoSourceOfFunds";
                string jsonPayload = "";
                if (sumsubWalletAddress.currency != "ERC-20")
                {
                    sumsubscore.currency = sumsubWalletAddress.currency;
                    sumsubscore.address = sumsubWalletAddress.WalletAddress;
                    sumsubscore.direction = "withdrawal";
                    jsonPayload = JsonConvert.SerializeObject(sumsubscore);
                }
                else
                {
                    sumsubscore.currency = sumsubWalletAddress.currency;
                    sumsubscore.address = sumsubWalletAddress.WalletAddress;
                    sumsubscore.direction = "withdrawal";
                    sumsubscore.tokenId = TokenId.ToString();
                    jsonPayload = JsonConvert.SerializeObject(sumsubscore);
                }
                HttpContent content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                var result = System.Text.Encoding.UTF8.GetBytes(jsonPayload);
                var client = new HttpClient
                {
                    BaseAddress = new Uri(CommonConnection.SUMSUB_TEST_BASE_URL)
                };
                client.DefaultRequestHeaders.Add("X-App-Token", SUMSUB_APP_TOKEN);
                client.DefaultRequestHeaders.Add("X-App-Access-Sig", CreateSignature(ts, HttpMethod.Post, url, result));
                client.DefaultRequestHeaders.Add("X-App-Access-Ts", ts.ToString());
                HttpResponseMessage responses = await client.PostAsync(url, content);
                if (!responses.IsSuccessStatusCode)
                {
                    string responseContent = await responses.Content.ReadAsStringAsync();
                    _logger.Error($"Error in SumsubSubmitTransaction: {responseContent}");

                }
                else
                {
                    var obj = ContentToString(responses.Content);
                    WalletRiskScore availabletokensList = JsonConvert.DeserializeObject<WalletRiskScore>(obj);
                    var riskscore = availabletokensList?.paymentChecks
                                ?.Select(pc => pc.cryptoTxnRiskScoreInfo.riskScore)
                                .FirstOrDefault();
                    if (sumsubWalletAddress.ScreenName.ToLower() == "addressbook")
                    {
                        SqlConnection sqlConnection = new SqlConnection(CommonConnection.DBConnection);
                        string query = "update Common.PayeeAccounts set WalletScore='" + riskscore + "' where Id='" + sumsubWalletAddress.Id + "'";
                        SqlCommand cmd = new SqlCommand(query, sqlConnection);
                        sqlConnection.Open();
                        try
                        {
                            cmd.ExecuteNonQuery();
                            sqlConnection.Close();
                        }
                        catch
                        {
                            sqlConnection.Close();
                        }
                    }
                    if (sumsubWalletAddress.ScreenName.ToLower() == "deposit")
                    {
                        SqlConnection sqlConnection = new SqlConnection(CommonConnection.DBConnection);
                        string query = "update Exchange.Deposits set CrytpoWalletScore='" + riskscore + "' where Id='" + sumsubWalletAddress.Id + "'";
                        SqlCommand cmd = new SqlCommand(query, sqlConnection);
                        sqlConnection.Open();
                        try
                        {
                            cmd.ExecuteNonQuery();
                            sqlConnection.Close();
                        }
                        catch
                        {
                            sqlConnection.Close();
                        }
                    }
                    return riskscore;
                }
            }
            return 0;

        }

        public async Task<string> SumsubSubmitTransaction(SubmitSumsubScrore SumsubsubmitScrore)
        {
            _logger.Information(CommonConstants.SumsubSubmitTransaction_Execution_Started);
            var customerData = await _kycContext.membershipEntities.Where(a => a.Id == SumsubsubmitScrore.CustomerId).FirstOrDefaultAsync();
            var addressdata = await _kycContext.AddressEntities.Where(x => x.CustomerId == customerData.Id && x.IsDefault == true).FirstOrDefaultAsync();
            if (customerData != null)
            {
                var userProfileData = await _kycContext.UserProfiles.Where(a => a.ExternalUserId == customerData.Id).FirstOrDefaultAsync();
                TransactionsViewmodel transactions = new();



                if (SumsubsubmitScrore.Direction.ToLower() == "deposit")
                {
                    var depositTransaction = await (
                       from deposit in _kycContext.TransactionEntities
                       join wallet in _kycContext.CustomerWalletEntities
                           on deposit.CustomerWalletMasterId equals wallet.WalletId into walletJoin
                       from wallet in walletJoin.DefaultIfEmpty()

                       join walletmaster in _kycContext.customerWalletMasters
                           on wallet.WalletId equals walletmaster.Id into walletMasterJoin
                       from walletmaster in walletMasterJoin.DefaultIfEmpty()
                       where deposit.Id == SumsubsubmitScrore.Id
                       select new
                       {
                           Deposit = deposit,
                           Wallet = wallet
                           //WalletMaster = walletmaster
                       }
                     ).FirstOrDefaultAsync();

                    if (depositTransaction != null)
                    {
                        BankDetails bankaccount = null;


                        var payee = await _kycContext.payeeEntities.Where(x => x.Id == depositTransaction.Deposit.PayReceiveABId).FirstOrDefaultAsync();
                        if (depositTransaction.Deposit.TxSubType.ToLower() == "crypto" && (depositTransaction.Deposit.PayReceiveABId == null || depositTransaction.Deposit.PayReceiveABId == Guid.Empty || payee == null))
                        {
                            _logger.Information("KYT Skipped: No PayeeId found for transaction " + depositTransaction.Deposit.Id);
                            return null; // OR continue with your own logic
                        }
                        else
                        {


                            transactions = FillTransactionViewModel(depositTransaction, bankaccount, payee);


                            SumSubTransaction subSubmitTransaction = await DepositSubmitTransaction(SumsubsubmitScrore, customerData, addressdata, userProfileData, transactions);

                            _logger.Information(CommonConstants.depositTransaction_Execution_Started);
                            string jsonPayload = JsonConvert.SerializeObject(subSubmitTransaction);
                            HttpResponseMessage responses = await SumsubTransactionSubmit(userProfileData, jsonPayload);
                            _logger.Information(CommonConstants.SumsubSubmitTransaction_Execution_Started, responses);
                            if (!responses.IsSuccessStatusCode)
                            {
                                string responseContent = await responses.Content.ReadAsStringAsync();
                                _logger.Error($"Error in SumsubSubmitTransaction: {responseContent}");

                            }
                            else
                            {
                                var obj = ContentToString(responses.Content);
                                SumsubSubmitTransaction sumsubSubmitTransaction = JsonConvert.DeserializeObject<SumsubSubmitTransaction>(obj);
                                var riskscore = sumsubSubmitTransaction;
                                var exchangewallet = await _kycContext.CustomerWalletEntities.Where(x => x.Id == depositTransaction.Deposit.CustomerWalletId).FirstOrDefaultAsync();
                                var products = await _kycContext.ProductsEntities.Where(x => x.Id == exchangewallet.ProductId).FirstOrDefaultAsync();

                                if (riskscore.review.reviewResult != null)
                                {
                                    if (riskscore.review.reviewResult.ReviewAnswer.ToLower() == "green")
                                    {
                                        if (depositTransaction.Deposit.TxSource.ToLower() == "deposit" && depositTransaction.Deposit.TxSource.ToLower() != "banks" && exchangewallet.Provider.ToLower() != "exchange")
                                        {
                                            var minLimit = await _kycContext.commissionEntities.Where(a => a.Currency == depositTransaction.Wallet.Currency && a.ProductId == depositTransaction.Wallet.ProductId && a.Action.ToUpper() == "DEPOSITCRYPTO").Select(a => a.MinLimit ?? 0).FirstOrDefaultAsync();
                                            if (depositTransaction.Deposit.Volume < minLimit)
                                            {
                                                await CryptoSweepingAndWalletAmountDeduct(riskscore);

                                                var IsNativeCoin = await _kycContext.WalletConfigurations.Where(a => a.WalletCode == depositTransaction.Wallet.Currency && a.Network == depositTransaction.Wallet.Network).Select(a => a.IsNativeCoin).FirstOrDefaultAsync();

                                                WithdrawalGas withdrawalGas = new WithdrawalGas
                                                {
                                                    ValutId = customerData?.VaultAccountId,
                                                    WalletAddress = depositTransaction.Wallet.AccNoOrCryptoAddress,
                                                    NetWork = depositTransaction.Deposit.Network,
                                                    TransactionId = depositTransaction.Deposit.Id
                                                };
                                                if (depositTransaction.Deposit.Amount >= 0 && IsNativeCoin != true)
                                                {
                                                    await FillFisrtTimeDepositGas(withdrawalGas);
                                                }
                                                if (depositTransaction.Deposit.TxSource.ToLower() != "banks")
                                                {
                                                    depositTransaction.Deposit.AdminState = "Approved";
                                                    depositTransaction.Deposit.State = "Approved";
                                                }
                                                depositTransaction.Deposit.AMLStatus = "Approved";
                                                depositTransaction.Deposit.AMLProvider = "Sumsub";
                                                _kycContext.TransactionEntities.Update(depositTransaction.Deposit);
                                                InsertRegMetadata(SumsubsubmitScrore, obj, riskscore, "success", transactions.FromWalletAddress);
                                                await _kycContext.SaveChangesAsync();
                                                await UpdateTransactionId(SumsubsubmitScrore, riskscore);
                                                await customerLevelBonusServiceBus(depositTransaction.Deposit);
                                            }
                                        }


                                        else if (depositTransaction.Deposit.TxSource.ToLower() == "banks" && depositTransaction.Deposit.TxSource.ToLower() == "deposit")
                                        {
                                            var Aprrovals = _kycContext.TenantConfigurationEntities.Where(x => x.Name == "TransactionApproval").Select(x => x.ValueOrJson).FirstOrDefault();
                                            var ConfigurationData = JsonConvert.DeserializeObject<TenentConfigurationViewModel>(Aprrovals);
                                            var vaultWithdrawDepositRequiresAdminApproval = ConfigurationData.bank_deposit_fiat_requires_admin_approval;

                                            if (vaultWithdrawDepositRequiresAdminApproval != "true")
                                            {
                                                var customerwallet = await _kycContext.CustomerWalletEntities.FirstOrDefaultAsync(x => x.Id == depositTransaction.Deposit.CustomerWalletId);
                                                var bankAccountMaster = await _kycContext.customerWalletMasters.FirstOrDefaultAsync(x => x.Id == customerwallet.WalletId);
                                                if (bankAccountMaster != null)
                                                {
                                                    bankAccountMaster.Available = bankAccountMaster.Available + Convert.ToDecimal(depositTransaction.Deposit.Amount);
                                                    _kycContext.customerWalletMasters.Update(bankAccountMaster);
                                                }
                                                customerwallet.Amount = customerwallet.Amount + Convert.ToDecimal(depositTransaction.Deposit.Amount);
                                                _kycContext.CustomerWalletEntities.Update(customerwallet);
                                                if (CommonConnection.IsCommonFiatWallets == "true")
                                                {

                                                    var exchangeWalletList = _kycContext.CustomerWalletEntities
                                                        .Where(x => x.Id != customerwallet.Id && x.Currency == customerwallet.Currency && x.CustomerId == customerwallet.CustomerId && x.Type.ToLower() == "exchange")
                                                    .ToList();

                                                    List<CustomerWalletEntity> customerWalletEntityLst = new();
                                                    List<CustomerWalletMaster> customerWalletMasterEntityLst = new();
                                                    if (exchangeWalletList.Any())
                                                    {
                                                        foreach (var wallet in exchangeWalletList)
                                                        {
                                                            wallet.Amount = (wallet.Amount ?? 0) + Convert.ToDecimal(depositTransaction.Deposit.Amount);
                                                            customerWalletEntityLst.Add(wallet);
                                                        }
                                                        _kycContext.CustomerWalletEntities.UpdateRange(customerWalletEntityLst);
                                                    }
                                                }
                                            }
                                            if (vaultWithdrawDepositRequiresAdminApproval != "true")
                                            {
                                                if (depositTransaction.Deposit.TxSource.ToLower() == "banks")
                                                {
                                                    depositTransaction.Deposit.AdminState = "Approved";
                                                    depositTransaction.Deposit.State = "Approved";
                                                }
                                                depositTransaction.Deposit.AMLStatus = "Approved";
                                                depositTransaction.Deposit.AMLProvider = "Sumsub";
                                                depositTransaction.Deposit.RiskScore = riskscore.score;
                                                depositTransaction.Deposit.KytTxnId = riskscore.id;
                                                _kycContext.TransactionEntities.Update(depositTransaction.Deposit);
                                                InsertRegMetadata(SumsubsubmitScrore, obj, riskscore, "success", transactions.FromWalletAddress);
                                                await _kycContext.SaveChangesAsync();
                                                await customerLevelBonusServiceBus(depositTransaction.Deposit);

                                            }

                                        }

                                        else if (depositTransaction.Deposit.TxSource.ToLower() == "deposit" && products.Type.ToLower() == "pooledfiat")
                                        {
                                            decimal amount = depositTransaction.Deposit.Amount.Value;
                                            FiatApprovals? approvaladminconfiguration = JsonConvert.DeserializeObject<FiatApprovals>(CommonConnection.AdminApprovals);

                                            var FiatDepositAdminApprovalRequired = approvaladminconfiguration.IsFiatDepositAdminApprovalRequired;
                                            if (FiatDepositAdminApprovalRequired != true)
                                            {
                                                depositTransaction.Deposit.AdminState = "Approved";
                                                depositTransaction.Deposit.State = "Approved";

                                                await WalletsDepositFiatAmountsAdding(depositTransaction.Deposit);

                                                await Nofitications.SendNofitications(depositTransaction.Deposit.CustomerId ?? Guid.Empty, WalletConstant.DepositFiat, $"Your deposit of {amount.ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {depositTransaction.Deposit.TxWallet} " + (depositTransaction.Deposit.State?.ToLower() == "pending" ? "is pending" : depositTransaction.Deposit.State?.ToLower() == "approved" ? "has been approved." : "has been rejected."), WalletConstant.Exchange, "");
                                                EmailNotifications.NotificationServiceBus(depositTransaction.Deposit.Id, depositTransaction.Deposit.CustomerId.Value, "DepositFiat", "DepositFiat", depositTransaction.Deposit.State, _configuration, _logger);
                                            }
                                            depositTransaction.Deposit.AMLStatus = "Approved";
                                            depositTransaction.Deposit.AMLProvider = "Sumsub";
                                            depositTransaction.Deposit.RiskScore = riskscore.score;
                                            depositTransaction.Deposit.KytTxnId = riskscore.id;
                                            _kycContext.TransactionEntities.Update(depositTransaction.Deposit);
                                            await _kycContext.SaveChangesAsync();
                                            await customerLevelBonusServiceBus(depositTransaction.Deposit);

                                        }
                                    }

                                    if (riskscore.review.reviewResult.ReviewAnswer.ToLower() == "red")
                                    {
                                        InsertRegMetadata(SumsubsubmitScrore, obj, riskscore, "failed", transactions.FromWalletAddress);
                                        await _kycContext.SaveChangesAsync();
                                        await UpdateTransactionId(SumsubsubmitScrore, riskscore);
                                    }
                                }
                            }
                        }
                        _logger.Information(CommonConstants.depositTransaction_Execution_Completed);
                    }
                }




                else if (SumsubsubmitScrore.Direction.ToLower() == "withdraw")
                {
                    var withdrawTransaction = await (
        from withdrawal in _kycContext.TransactionEntities

        join payee in _kycContext.payeeEntities
            on withdrawal.PayReceiveABId equals payee.Id into payeeJoin
        from payee in payeeJoin.DefaultIfEmpty()

        join wallet in _kycContext.CustomerWalletEntities
            on withdrawal.CustomerWalletId equals wallet.Id into walletJoin
        from wallet in walletJoin.DefaultIfEmpty()

        join walletmaster in _kycContext.customerWalletMasters
            on wallet.WalletId equals walletmaster.Id into walletMasterJoin
        from walletmaster in walletMasterJoin.DefaultIfEmpty()

        where withdrawal.Id == SumsubsubmitScrore.Id
        select new
         {
             Withdrawal = withdrawal,
             Payee = payee,
             Wallet = wallet
         }
          ).FirstOrDefaultAsync();

                    if (withdrawTransaction != null)
                    {
                        BankDetails bankaccount = null;


                        transactions = FillWithdrawalTransactionViewModel(withdrawTransaction);

                        var counrycode = await _kycContext.countryEntities.Where(x => x.Name.ToLower() == transactions.Country.ToLower()).Select(x => x.IsoThree).FirstOrDefaultAsync();

                        TravelRule travelRule = await FillCounterPartyDeatils(SumsubsubmitScrore, customerData, userProfileData, transactions, counrycode);
                        _logger.Information(CommonConstants.WithdrawTransaction_Execution_Started);
                        string jsonPayload = JsonConvert.SerializeObject(travelRule);
                        HttpResponseMessage responses = await SumsubTransactionSubmit(userProfileData, jsonPayload);

                        if (!responses.IsSuccessStatusCode)
                        {
                            string responseContent = await responses.Content.ReadAsStringAsync();
                            _logger.Error($"Error in SumsubSubmitTransaction: {responseContent}");

                        }
                        else
                        {
                            var obj = ContentToString(responses.Content);
                            SumsubSubmitTransaction sumsubSubmitTransaction = JsonConvert.DeserializeObject<SumsubSubmitTransaction>(obj);
                            var riskscore = sumsubSubmitTransaction;
                            var exchangewallet = await _kycContext.CustomerWalletEntities.Where(x => x.Id == withdrawTransaction.Withdrawal.CustomerWalletId).FirstOrDefaultAsync();
                            var products = await _kycContext.ProductsEntities.Where(x => x.Id == exchangewallet.ProductId).FirstOrDefaultAsync();

                            if (riskscore.review.reviewResult != null)
                            {
                                if (riskscore.review.reviewResult.ReviewAnswer.ToLower() == "green")
                                {

                                    var adminAprrovals = _kycContext.TenantConfigurationEntities.Where(x => x.Name == "TransactionApproval").Select(x => x.ValueOrJson).FirstOrDefault();
                                    var tenantConfigurationData = JsonConvert.DeserializeObject<TenentConfigurationViewModel>(adminAprrovals);
                                    var bankWithdrawAdminApproval = tenantConfigurationData.bank_withdraw_fiat_requires_admin_approval;

                                    if (bankWithdrawAdminApproval != "true")
                                    {
                                        if (withdrawTransaction.Withdrawal.TxSource.ToLower() == "banks")
                                        {
                                            withdrawTransaction.Withdrawal.AdminState = "Approved";
                                            withdrawTransaction.Withdrawal.State = "Approved";
                                        }
                                        withdrawTransaction.Withdrawal.AMLStatus = "Approved";
                                        withdrawTransaction.Withdrawal.AMLProvider = "Sumsub";
                                        withdrawTransaction.Withdrawal.RiskScore = riskscore.score;
                                        withdrawTransaction.Withdrawal.KytTxnId = riskscore.id;
                                        _kycContext.TransactionEntities.Update(withdrawTransaction.Withdrawal);
                                        InsertRegMetadata(SumsubsubmitScrore, obj, riskscore, "success", transactions.FromWalletAddress);
                                        await _kycContext.SaveChangesAsync();
                                        await customerLevelBonusServiceBus(withdrawTransaction.Withdrawal);

                                    }

                                    else if (withdrawTransaction.Withdrawal.TxType.ToLower() == "withdraw" && products.Type.ToLower() == "pooledfiat")
                                    {
                                        decimal amount = withdrawTransaction.Withdrawal.Amount.Value;
                                        FiatApprovals? approvaladminconfiguration = JsonConvert.DeserializeObject<FiatApprovals>(CommonConnection.AdminApprovals);

                                        var FiatWithdrawAdminApprovalRequired = approvaladminconfiguration.IsFiatWithdrawAdminApprovalRequired;
                                        if (FiatWithdrawAdminApprovalRequired != true)
                                        {
                                            withdrawTransaction.Withdrawal.AdminState = "Approved";
                                            withdrawTransaction.Withdrawal.State = "Approved";

                                            //  await WalletsWithdrawFiat(withdrawTransaction.Withdrawal);
                                            await Nofitications.SendNofitications(withdrawTransaction.Withdrawal.CustomerId.Value, WalletConstant.WithdrawFiat, "Your " + withdrawTransaction.Withdrawal.TxType.ToLower() + " of " + SetFiat(withdrawTransaction.Withdrawal.Amount ?? 0).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + " " + withdrawTransaction.Withdrawal.TxWallet + " " + WalletConstant.ispending, WalletConstant.Exchange, CommonConstants.Customer);
                                            EmailNotifications.NotificationServiceBus(withdrawTransaction.Withdrawal.Id, withdrawTransaction.Withdrawal.CustomerId.Value, "Transaction", "WithdrawFiat", withdrawTransaction.Withdrawal.State, _configuration, _logger);

                                        }
                                        withdrawTransaction.Withdrawal.AMLStatus = "Approved";
                                        withdrawTransaction.Withdrawal.AMLProvider = "Sumsub";
                                        withdrawTransaction.Withdrawal.RiskScore = riskscore.score;
                                        withdrawTransaction.Withdrawal.KytTxnId = riskscore.id;
                                        _kycContext.TransactionEntities.Update(withdrawTransaction.Withdrawal);
                                        await _kycContext.SaveChangesAsync();
                                        await customerLevelBonusServiceBus(withdrawTransaction.Withdrawal);

                                    }

                                    else
                                    {
                                        if (withdrawTransaction.Withdrawal.TxSource.ToLower() != "banks")
                                        {
                                            withdrawTransaction.Withdrawal.AdminState = "Approved";
                                            withdrawTransaction.Withdrawal.State = "Approved";
                                        }
                                        withdrawTransaction.Withdrawal.AMLStatus = "Approved";
                                        withdrawTransaction.Withdrawal.AMLProvider = "Sumsub";
                                        _kycContext.TransactionEntities.Update(withdrawTransaction.Withdrawal);
                                        InsertRegMetadata(SumsubsubmitScrore, obj, riskscore, "success", transactions.FromWalletAddress);
                                        await _kycContext.SaveChangesAsync();
                                        await UpdateTransactionId(SumsubsubmitScrore, riskscore);
                                        await customerLevelBonusServiceBus(withdrawTransaction.Withdrawal);
                                        List<AdminSweepAddress> adminSweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration);
                                        var collectionVault = adminSweepAddresses.FirstOrDefault(a => a.AddressType == "WithdrawVault" && a.Coin.ToUpper() == withdrawTransaction.Wallet.Currency.ToUpper() && a.NetWork == withdrawTransaction.Wallet.Network);


                                        WithdrawalGas withdrawalGas = new WithdrawalGas();

                                        withdrawalGas.ValutId = collectionVault.VaultId;
                                        withdrawalGas.WalletAddress = collectionVault.Address;
                                        withdrawalGas.NetWork = collectionVault.NetWork;
                                        withdrawalGas.TransactionId = withdrawTransaction.Withdrawal.Id;

                                        await withdrawfillgas(withdrawalGas);
                                    }


                                }
                                if (riskscore.review.reviewResult.ReviewAnswer.ToLower() == "red")
                                {
                                    InsertRegMetadata(SumsubsubmitScrore, obj, riskscore, "failed", transactions.DestinationAddress);
                                    await _kycContext.SaveChangesAsync();
                                    await UpdateTransactionId(SumsubsubmitScrore, riskscore);
                                }
                            }

                        }
                    }
                    _logger.Information(CommonConstants.WithdrawTransaction_Execution_Completed);
                }




                else if (SumsubsubmitScrore.Direction.ToLower() == "payee")
                {
                    var payetransaction = await (
          from payee in _kycContext.payeeEntities
          where payee.Id == SumsubsubmitScrore.Id
          select new
          {
              Payee = payee,
          }
           ).FirstOrDefaultAsync();

                    transactions = FillPayeeTransactionViewmodel(payetransaction);
                    string counrycode = string.Empty;

                    counrycode = await _kycContext.countryEntities.Where(x => x.Name.ToLower() == transactions.Country.ToLower()).Select(x => x.IsoThree).FirstOrDefaultAsync();


                    TravelRule travelRule = await FillCounterPartyDeatils(SumsubsubmitScrore, customerData, userProfileData, transactions, counrycode);
                    _logger.Information(CommonConstants.PayeeTransaction_Execution_Started);
                    string jsonPayload = JsonConvert.SerializeObject(travelRule);
                    HttpResponseMessage responses = await SumsubTransactionSubmit(userProfileData, jsonPayload);

                    if (!responses.IsSuccessStatusCode)
                    {
                        string responseContent = await responses.Content.ReadAsStringAsync();
                        _logger.Error($"Error in SumsubSubmitTransaction: {responseContent}");

                    }
                    else
                    {
                        var obj = ContentToString(responses.Content);
                        SumsubSubmitTransaction sumsubSubmitTransaction = JsonConvert.DeserializeObject<SumsubSubmitTransaction>(obj);
                        var riskscore = sumsubSubmitTransaction;
                        if (riskscore.review.reviewResult != null)
                        {
                            if (riskscore.review.reviewResult.ReviewAnswer.ToLower() == "green")
                            {
                                var adminAprrovals = _kycContext.TenantConfigurationEntities.Where(x => x.Name == "TransactionApproval").Select(x => x.ValueOrJson).FirstOrDefault();
                                var tenantConfigurationData = JsonConvert.DeserializeObject<TenentConfigurationViewModel>(adminAprrovals);

                                var paycrypto = tenantConfigurationData.payee_crypto_requires_admin_approval;

                                if (paycrypto != "true")
                                {
                                    payetransaction.Payee.WhiteListState = "Approved";
                                }

                                payetransaction.Payee.Status = RecordStatus.Active;
                                payetransaction.Payee.AMLStatus = "Approved";
                                payetransaction.Payee.Riskscore = riskscore.score;
                                payetransaction.Payee.AMLProvider = "Sumsub";
                                _kycContext.payeeEntities.Update(payetransaction.Payee);
                                InsertRegMetadata(SumsubsubmitScrore, obj, riskscore, "success", transactions.DestinationAddress);
                                await _kycContext.SaveChangesAsync();
                                await Nofitications.SendNofitications(payetransaction.Payee.CustomerId!.Value, "Payee Approved", $"Your {payetransaction.Payee.CurrencyType} payee has been {payetransaction.Payee.WhiteListState} successfully.", CommonConstants.Exchange);
                                EmailNotifications.NotificationServiceBus(payetransaction.Payee.Id, payetransaction.Payee.CustomerId.Value, "Payee Crypto", "Payee Crypto", "Approved", _configuration, _logger);
                            }
                            if (riskscore.review.reviewResult.ReviewAnswer.ToLower() == "red")
                            {
                                payetransaction.Payee.AMLStatus = "Rejected";
                                payetransaction.Payee.Riskscore = riskscore.score;
                                payetransaction.Payee.AMLProvider = "Sumsub";
                                InsertRegMetadata(SumsubsubmitScrore, obj, riskscore, "failed", transactions.DestinationAddress);
                                await _kycContext.SaveChangesAsync();
                                await Nofitications.SendNofitications(payetransaction.Payee.CustomerId!.Value, "Payee Rejected",
                      $"Your {payetransaction.Payee.CurrencyType} payee request has been {payetransaction.Payee}.", CommonConstants.Exchange, "Customer");
                                EmailNotifications.NotificationServiceBus(payetransaction.Payee.Id, payetransaction.Payee.CustomerId.Value, "Payee Crypto", "Payee Crypto", "Approved", _configuration, _logger);

                            }
                        }
                    }
                }
                _logger.Information(CommonConstants.PayeeTransaction_Execution_Completed);
            }
            return "Ok";


        }

        private async Task CryptoSweepingAndWalletAmountDeduct(SumsubSubmitTransaction? riskscore)
        {
            Guid txnId = Guid.Parse(riskscore.data.txnId);
            var txndata = await _kycContext.TransactionEntities.Where(x => x.Id == txnId).FirstOrDefaultAsync();
            var customer = await _kycContext.membershipEntities.Where(x => x.Id == txndata.CustomerId).FirstOrDefaultAsync();
            //var wallet = await _kycContext.CustomerWalletEntities.Where(x => x.Id == txndata.CustomerWalletId).FirstOrDefaultAsync();
            await WalletAmountAdded(txndata);
            txndata.AdminState = "Approved";
            txndata.State = "Approved";
            txndata.AMLStatus = "Approved";
            _kycContext.TransactionEntities.Update(txndata);
            _kycContext.SaveChanges();
            EmailNotifications.NotificationServiceBus(txndata.Id, txndata.CustomerId.Value, "Trasaction", "Deposit", txndata.State, _configuration, _logger);

            var transactionMinimumFee = JsonConvert.DeserializeObject<List<MinimumTransactionFee>>(CommonConnection.TransactionMinimumFee);
            var depositCryptoMinimum = transactionMinimumFee.Where(a => a.TransactionType == "DepositCryptoMinFee").FirstOrDefault();
            if (Convert.ToDecimal(depositCryptoMinimum.Value) <= Convert.ToDecimal(txndata.Amount))
            {
                List<AdminSweepAddress> adminSweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration);
                var sweepAddress = adminSweepAddresses.Where(a => a.AddressType == "CardCollectionVault" && a.Coin.ToUpper() == txndata.TxWallet.ToUpper() && a.NetWork == txndata.Network).FirstOrDefault();

                CryptoSweepingEntity cryptoSweepingEntity = new();
                cryptoSweepingEntity.Id = Guid.NewGuid();
                cryptoSweepingEntity.CustomerId = txndata.CustomerId;
                cryptoSweepingEntity.TransactionId = txndata.Id;
                cryptoSweepingEntity.Amount = txndata.Volume;
                cryptoSweepingEntity.SourceVaultAccountId = customer?.VaultAccountId;
                //  cryptoSweepingEntity.SourceAddress = wallet.AccNoOrCryptoAddress;
                cryptoSweepingEntity.SourceAddress = txndata.AccNoOrCryptoAddress;
                cryptoSweepingEntity.DestinationAddress = sweepAddress.Address;
                cryptoSweepingEntity.DestinationVaultId = sweepAddress.VaultId;
                cryptoSweepingEntity.WalletCode = txndata.TxWallet;
                cryptoSweepingEntity.Network = txndata.Network;
                cryptoSweepingEntity.CoinNetworkId = sweepAddress.NetworkId;
                cryptoSweepingEntity.State = "Submitted";
                cryptoSweepingEntity.CreatedDate = DateTime.UtcNow;
                cryptoSweepingEntity.CreatedBy = txndata.CreatedBy;
                cryptoSweepingEntity.IsGasFilled = false;
                cryptoSweepingEntity.Remarks = "Sweeping from " + cryptoSweepingEntity.SourceVaultAccountId + " to " + cryptoSweepingEntity.DestinationAddress;

                _kycContext.cryptoSweepingEntities.Add(cryptoSweepingEntity);
            }
        }

        private async Task<TravelRule> FillCounterPartyDeatils(SubmitSumsubScrore SumsubsubmitScrore, CustomerEntity? customerData, UserProfile? userProfileData, TransactionsViewmodel transactions, string counrycode)
        {
            TravelRule travelTransaction = new();
            TravelRuleApplicant applicant = new();
            TravelRuleInfo infos = new();
            TravelRulePaymentMethod paymentMethod = new();
            TravelRuleCounterparty travelRuleCounterparty = new();
            TravelRuleAddress travelRuleaddress = new();
            PaymentMethod applicantpaymentMethod = new();
            IpInfo ipInfo = new();
            Device device = new();


            travelTransaction.txnId = transactions.TransactionId;
            // travelTransaction.type = "finance";
            travelTransaction.type = await GetTravelTransactionType(transactions.walletsource);
            travelTransaction.txnDate = new DateTimeOffset(transactions.Date.Value).ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss+0000");


            applicant.externalUserId = userProfileData.ExternalUserId.ToString();
            applicant.type = customerData.AccountType.ToLower() == "personal" ? "individual" : "company";
            applicant.fullName = customerData.FullName;



            infos.currencyCode = transactions.WalletCode;
            infos.currencyType = transactions.Type.ToLower();
            infos.direction = SumsubsubmitScrore.Direction.ToLower() == "withdraw" || SumsubsubmitScrore.Direction.ToLower() == "payee" ? "out" : "in";
            infos.amount = transactions.RequestedAmount;

            applicantpaymentMethod.type = transactions.Type.ToLower() == "fiat" ? "account" : "crypto";
            applicantpaymentMethod.accountId = transactions.BankAccountNumber ?? transactions.SenderAccount;
            applicantpaymentMethod.issuingCountry = transactions.Country;


            paymentMethod.type = transactions.Type.ToLower() == "fiat" ? "account" : "crypto";
            paymentMethod.accountId = transactions.Type.ToLower() == "fiat" ? transactions.Iban : transactions.AccountId;

            travelRuleCounterparty.type = transactions.AccountType.ToLower() == "personal" ? "individual" : "company";
            travelRuleCounterparty.fullName = transactions.FullName;

            travelRuleaddress.country = transactions.Country;
            travelRuleaddress.postCode = transactions.PostCode;
            travelRuleaddress.town = transactions.Town;
            travelRuleaddress.state = transactions.State;

            ipInfo.ip = transactions.IpAddress;

            device.ipInfo = ipInfo;
            travelRuleCounterparty.paymentMethod = paymentMethod;
            travelTransaction.info = infos;
            travelTransaction.applicant = applicant;
            travelTransaction.counterparty = travelRuleCounterparty;
            applicant.paymentMethod = applicantpaymentMethod;
            applicant.device = device;
            travelRuleCounterparty.address = travelRuleaddress;

            return travelTransaction;
        }

        private static async Task UpdateTransactionId(SubmitSumsubScrore SumsubsubmitScrore, SumsubSubmitTransaction? riskscore)
        {
            if (riskscore == null)
                return;

            string adminState = null;
            string state = null;
            string amlStatus = null;

            if (riskscore.review.reviewStatus.ToLower() == "pending".ToLower())
            {

                adminState = CommonConstants.Pending;
                state = CommonConstants.Pending;
                amlStatus = CommonConstants.Pending;
            }
            if (riskscore.review.reviewStatus.ToLower() == "completed".ToLower())
            {
                if (riskscore.review?.reviewResult.ReviewAnswer.ToLower() == "green".ToLower())
                {
                    adminState = CommonConstants.Approved;
                    state = CommonConstants.Approved;
                    amlStatus = CommonConstants.Approved;
                }
                else if (riskscore.review?.reviewResult.ReviewAnswer.ToLower() == "red".ToLower())
                {
                    adminState = CommonConstants.Pending;
                    state = CommonConstants.Pending;
                    amlStatus = CommonConstants.Pending;
                }
            }

            SqlConnection sqlConnection = new SqlConnection(CommonConnection.DBConnection);
            string queryTransaction = "UPDATE [Finance].[Transaction] " + "SET kytTxnId = '" + riskscore.id + "', RiskScore = '" + riskscore.score + "', AdminState = '" + adminState + "', AMLStatus = '" + amlStatus + "', State = '" + state + "', AMLProvider = 'Sumsub' " + "WHERE CustomerId = '" + SumsubsubmitScrore.CustomerId + "' AND Id = '" + SumsubsubmitScrore.Id + "'";

            SqlCommand cmdTransaction = new SqlCommand(queryTransaction, sqlConnection);
            await sqlConnection.OpenAsync();
            try
            {
                await cmdTransaction.ExecuteNonQueryAsync();
                await sqlConnection.CloseAsync();
            }
            catch
            {
                sqlConnection.Close();
            }
        }

        private async Task withdrawfillgas(WithdrawalGas withdrawalGas)
        {

            SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("fillgasfee:ServiceBusPublisher").Value, _configuration.GetSection("fillgasfee:ServiceBusTopic").Value);
            await senders.SendMessage(withdrawalGas);
        }
        private static async Task<HttpResponseMessage> SumsubTransactionSubmit(UserProfile? userProfileData, string jsonPayload)
        {
            long ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string url = $"/resources/applicants/{userProfileData.ApplicantId}/kyt/txns/-/data";

            var content = new StringContent(jsonPayload, System.Text.Encoding.UTF8, "application/json");

            var client = new HttpClient
            {
                BaseAddress = new Uri(CommonConnection.SUMSUB_TEST_BASE_URL)
            };

            client.DefaultRequestHeaders.Add("X-App-Token", SUMSUB_APP_TOKEN);
            string signature = CreateSignature(ts, HttpMethod.Post, url, System.Text.Encoding.UTF8.GetBytes(jsonPayload));
            client.DefaultRequestHeaders.Add("X-App-Access-Sig", signature);
            client.DefaultRequestHeaders.Add("X-App-Access-Ts", ts.ToString());

            HttpResponseMessage responses = await client.PostAsync(url, content);
            return responses;
        }

        private async Task<SumSubTransaction> DepositSubmitTransaction(SubmitSumsubScrore SumsubsubmitScrore, CustomerEntity customerData, AddressEntity? addressdata, UserProfile? userProfileData, TransactionsViewmodel transactions)
        {
            SumSubTransaction subSubmitTransaction = new();
            Applicant applicant = new();
            Addresss address = new();
            Counterparty counterparty = new();
            Infos infos = new();
            PaymentMethod paymentMethod = new();
            CounterPaymentMethod counterPaymentMethod = new();
            CounterpartyAddresss counterpartyAddresss = new();
            TransactionInstitutionInfo transactionInstitutionInfo = new();
            AdminInstitutionInfo institutionInfo = new();
            cryptoParams cryptoParams = new();
            Device device = new();
            IpInfo ipinfo = new();

            subSubmitTransaction.txnId = transactions.TransactionId;
            //subSubmitTransaction.type = "finance";
            subSubmitTransaction.type = transactions.Type.ToLower() == "fiat" ? "finance" : "travelRule";
            subSubmitTransaction.txnDate = new DateTimeOffset(transactions.Date.Value).ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss+0000");

            applicant.externalUserId = userProfileData.ExternalUserId.ToString();
            applicant.fullName = customerData.FullName;
            applicant.type = customerData.AccountType.ToLower() == "personal" ? "individual" : "company";

            address.country = customerData.Country;
            address.postCode = addressdata.PostalCode;
            address.street = addressdata.AddressLine1;
            address.town = addressdata.City;
            address.state = addressdata.State;

            infos.currencyCode = transactions.WalletCode;
            infos.currencyType = transactions.Type.ToLower();
            infos.direction = SumsubsubmitScrore.Direction == "withdraw" ? "out" : "in";
            infos.amount = Convert.ToDouble(transactions.RequestedAmount);
            infos.paymentTxnId = transactions.TxId;

            cryptoParams.cryptoChain = await GetCryptoChain(transactions.WalletCode, transactions.Network);

            paymentMethod.type = transactions.Type.ToLower() == "fiat" ? "account" : "crypto";
            paymentMethod.accountId = transactions.Type.ToLower() == "fiat" ? transactions.UserAccountNumber : transactions.DestinationAddress; //need to clarity
            paymentMethod.issuingCountry = transactions.Country;

            counterPaymentMethod.type = transactions.Type.ToLower() == "fiat" ? "account" : "crypto";
            counterPaymentMethod.accountId = transactions.Type.ToLower() == "fiat" ? transactions.UserAccountNumber : transactions.FromWalletAddress;
            counterPaymentMethod.issuingCountry = transactions.SenderCountry;

            transactionInstitutionInfo.name = transactions.BankName;
            transactionInstitutionInfo.code = transactions.SwiftRouteBICNumber;

            institutionInfo.name = transactions.SenderBankName;
            institutionInfo.code = transactions.BankNetworkCode;

            counterparty.firstName = transactions.FirstName;
            counterparty.lastName = transactions.LastName;
            counterparty.type = "individual";


            counterpartyAddresss.country = transactions.SenderCountry;
            counterpartyAddresss.postCode = transactions.PostCode;
            counterpartyAddresss.street = addressdata.AddressLine1;
            counterpartyAddresss.town = transactions.City;
            counterpartyAddresss.state = transactions.State;

            ipinfo.ip = transactions.IpAddress;

            subSubmitTransaction.applicant = applicant;
            applicant.paymentMethod = paymentMethod;
            applicant.address = address;
            applicant.institutionInfo = institutionInfo;
            counterparty.paymentMethod = counterPaymentMethod;
            counterparty.address = counterpartyAddresss;
            counterparty.institutionInfo = transactionInstitutionInfo;
            subSubmitTransaction.counterparty = counterparty;
            subSubmitTransaction.info = infos;
            infos.cryptoParams = cryptoParams;
            device.ipInfo = ipinfo;
            applicant.device = device;
            return subSubmitTransaction;
        }

        private static TransactionsViewmodel FillPayeeTransactionViewmodel(dynamic payetransaction)
        {
            return new TransactionsViewmodel
            {
                WalletCode = payetransaction.Payee.WalletCode,
                Type = payetransaction.Payee.CurrencyType,
                RequestedAmount = 100,
                BankAccountNumber = payetransaction.Payee?.AccNoorWalletAddress,
                DestinationAddress = payetransaction.Payee?.AccNoorWalletAddress,
                TransactionId = payetransaction.Payee.Id.ToString(),
                FullName = payetransaction.Payee.FavouriteName,
                City = payetransaction.Payee.City,
                Country = payetransaction.Payee.Country,
                PostCode = payetransaction.Payee.PostalCode,
                State = payetransaction.Payee.State,
                AccountId = payetransaction.Payee.AccNoorWalletAddress,
                Id = payetransaction.Payee.Id,
                AccountType = payetransaction.Payee.AccountType
            };
        }

        private static TransactionsViewmodel FillWithdrawalTransactionViewModel(dynamic withdrawTransaction)
        {
            return new TransactionsViewmodel
            {
                WalletCode = withdrawTransaction.Withdrawal.TxWallet,
                Type = withdrawTransaction.Withdrawal.TxSubType,
                RequestedAmount = withdrawTransaction.Withdrawal.Amount ?? 0,
                BankAccountNumber = withdrawTransaction.Wallet?.AccNoOrCryptoAddress,
                DestinationAddress = withdrawTransaction.Withdrawal.AccNoOrCryptoAddress,
                TransactionId = withdrawTransaction.Withdrawal.Id.ToString(),
                FullName = withdrawTransaction.Payee.FirstName,
                City = withdrawTransaction.Payee.City,
                Country = withdrawTransaction.Payee.Country,
                PostCode = withdrawTransaction.Payee.PostalCode,
                State = withdrawTransaction.Payee.State,
                AccountId = withdrawTransaction.Payee.AccNoorWalletAddress,
                Id = withdrawTransaction.Payee.Id,
                AccountType = withdrawTransaction.Payee.AccountType,
                walletsource = withdrawTransaction.Payee.Walletsource,
                Iban = withdrawTransaction.Payee.IBAN,
                SenderAccount = withdrawTransaction.Withdrawal.SenderAccountNumber,
                Date = withdrawTransaction.Withdrawal.TxDate,
                IpAddress = withdrawTransaction.Withdrawal.IpAddress
            };
        }

        private static TransactionsViewmodel FillTransactionViewModel(dynamic depositTransaction, BankDetails bankaccount, PayeeEntity? payee)
        {
            bankaccount ??= new BankDetails();

            var transactions = new TransactionsViewmodel
            {
                WalletCode = depositTransaction.Deposit.TxWallet,
                DestinationAddress = depositTransaction.Wallet.AccNoOrCryptoAddress,
                Type = depositTransaction.Deposit.TxSubType,
                Date = depositTransaction.Deposit.TxDate,
                RequestedAmount = depositTransaction.Deposit.Volume,
                Status = depositTransaction.Deposit.State,
                Createdby = depositTransaction.Deposit.CreatedBy,
                CreatedDate = depositTransaction.Deposit.CreatedDate,
                ModifiedDate = depositTransaction.Deposit.ModifiedDate,
                TransactionId = depositTransaction.Deposit.Id.ToString(),
                TxId = depositTransaction.Deposit.TxRef,
                Network = depositTransaction.Deposit.Network,
                IpAddress = depositTransaction.Deposit.IpAddress
            };


            if (depositTransaction.Deposit.TxSubType?.ToLower() == "crypto")
            {
                if (payee != null)
                {
                    transactions.FromWalletAddress = payee.AccNoorWalletAddress;
                    transactions.FirstName = payee.FirstName;
                    transactions.LastName = payee.LastName;
                    transactions.Country = payee.Country;
                    transactions.PostCode = payee.PostalCode;
                    transactions.State = payee.State;
                    transactions.Town = payee.City;
                    transactions.Town = payee.PostalCode;

                }
            }

            if (depositTransaction.Deposit.TxSubType?.ToLower() == "fiat")
            {
                if (bankaccount != null)
                {
                    transactions.BankNetwork = bankaccount?.routingCodes?.FirstOrDefault()?.value;
                    transactions.BankNetworkCode = bankaccount?.routingCodes?.FirstOrDefault()?.type;
                    transactions.SenderBankName = bankaccount?.bankName;

                    transactions.Country = bankaccount.country;
                    transactions.FirstName = depositTransaction.Deposit.SenderName;
                    transactions.UserAccountNumber = depositTransaction.Deposit.SenderAccountNumber;
                    transactions.BankName = depositTransaction.Deposit.SenderBankName;
                    transactions.BankAccountNumber = bankaccount?.accountNumber;
                }
            }

            return transactions;
        }

        private void InsertRegMetadata(SubmitSumsubScrore SumsubsubmitScrore, string obj, SumsubSubmitTransaction? riskscore, string status, string AddressorHash)
        {
            string cleanedJson = string.Empty;

            RegMetadataEntity regMetadataEntity = new RegMetadataEntity();

            regMetadataEntity.Id = Guid.NewGuid();
            regMetadataEntity.DocId = SumsubsubmitScrore.Id;
            regMetadataEntity.DocType = SumsubsubmitScrore.Direction;
            regMetadataEntity.AddressorHash = AddressorHash;
            regMetadataEntity.ProviderId = riskscore.id;
            regMetadataEntity.Provider = "Sumsub";
            regMetadataEntity.State = status;
            regMetadataEntity.Riskscore = Convert.ToDecimal(riskscore.score);
            // regMetadataEntity.PdfReport = response.PdfReport,
            regMetadataEntity.ResponseJson = obj;
            regMetadataEntity.CreatedDate = DateTime.UtcNow;
            regMetadataEntity.CreatedBy = "System";

            _kycContext.RegMetadataEntities.Add(regMetadataEntity);
        }

        private async Task PayeeDetailsSave(SubmitSumsubScrore SumsubsubmitScrore, SumsubSubmitTransaction? riskscore)
        {
            PayeeAccountsDetailsEntity payeeAccountsDetailsEntity = new PayeeAccountsDetailsEntity();

            payeeAccountsDetailsEntity.Id = Guid.NewGuid();
            payeeAccountsDetailsEntity.TypeId = SumsubsubmitScrore.Id;
            payeeAccountsDetailsEntity.ModuleName = "Payee";
            payeeAccountsDetailsEntity.ProviderName = "Sumsub";
            payeeAccountsDetailsEntity.ProviderRequestJson = JsonConvert.SerializeObject(riskscore);
            payeeAccountsDetailsEntity.ProviderStatus = riskscore.review.reviewStatus;
            //  payeeAccountsDetailsEntity.Remarks = result.remarks ?? result.message;
            payeeAccountsDetailsEntity.ProviderRefId = riskscore.id;
            payeeAccountsDetailsEntity.CreatedDate = DateTime.UtcNow;

            _kycContext.payeeAccountsEntities.Add(payeeAccountsDetailsEntity);
            await _kycContext.SaveChangesAsync();
        }

        public async Task<string> SumsubTransactionStateChange(SubmitSumsubScrore Sumsubstatechange)
        {
            SumSubStateChange sumSubState = new();
            if (Sumsubstatechange.Direction.ToLower() == "deposit")
            {
                sumSubState = await _kycContext.TransactionEntities.Where(x => x.Id == Sumsubstatechange.Id).Select(a => new SumSubStateChange()
                {
                    ReviewAnswer = a.State == "Approved" ? "GREEN" : a.State == "Rejected" ? "RED" : null,
                    //kytTxnId = a.kytTxnId,
                }).FirstOrDefaultAsync();
            }
            if (Sumsubstatechange.Direction.ToLower() == "withdraw")
            {
                sumSubState = await _kycContext.TransactionEntities.Where(x => x.Id == Sumsubstatechange.Id).Select(a => new SumSubStateChange()
                {
                    ReviewAnswer = a.State == "Approved (Sent)" ? "GREEN" : a.State == "Rejected" ? "RED" : null,
                    // kytTxnId = a.kytTxnId,
                }).FirstOrDefaultAsync();
            }
            if (sumSubState.ReviewAnswer != null)
            {
                long ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                string url = $"/resources/kyt/txns/{sumSubState.kytTxnId}/review/status/completed";
                SumsubStateTransaction sumsubStateTransaction = new();
                sumsubStateTransaction.reviewAnswer = sumSubState.ReviewAnswer;
                string jsonPayload = JsonConvert.SerializeObject(sumsubStateTransaction);
                var content = new StringContent(jsonPayload, System.Text.Encoding.UTF8, "application/json");
                var client = new HttpClient
                {
                    BaseAddress = new Uri(CommonConnection.SUMSUB_TEST_BASE_URL)
                };

                client.DefaultRequestHeaders.Add("X-App-Token", SUMSUB_APP_TOKEN);
                string signature = CreateSignature(ts, HttpMethod.Post, url, System.Text.Encoding.UTF8.GetBytes(jsonPayload));
                client.DefaultRequestHeaders.Add("X-App-Access-Sig", signature);
                client.DefaultRequestHeaders.Add("X-App-Access-Ts", ts.ToString());

                HttpResponseMessage responses = await client.PostAsync(url, content);
                string resContent = await responses.Content.ReadAsStringAsync();


                if (!responses.IsSuccessStatusCode)
                {
                    string responseContent = await responses.Content.ReadAsStringAsync();
                    _logger.Error($"Error in SumsubSubmitTransaction: {responseContent}");
                }
                else
                {
                    var obj = await responses.Content.ReadAsStringAsync();
                    Dictionary<string, object> data = JsonConvert.DeserializeObject<Dictionary<string, object>>(obj);
                    if (data.TryGetValue("score", out object value))
                    {
                        int score = Convert.ToInt32(value);

                        if (Sumsubstatechange.Direction.ToLower() == "deposit")
                        {
                            SqlConnection sqlConnection = new SqlConnection(CommonConnection.DBConnection);
                            string query = "update Exchange.Deposits set SumsubRiskScore='" + score + "' where kytTxnId='" + sumSubState.kytTxnId + "'and Id='" + Sumsubstatechange.Id + "'";
                            SqlCommand cmd = new SqlCommand(query, sqlConnection);
                            sqlConnection.Open();
                            try
                            {
                                cmd.ExecuteNonQuery();
                                sqlConnection.Close();
                            }
                            catch
                            {
                                sqlConnection.Close();
                            }
                            return "Ok";
                        }
                        else if (Sumsubstatechange.Direction.ToLower() == "withdraw")
                        {
                            SqlConnection sqlConnection = new SqlConnection(CommonConnection.DBConnection);
                            string query = "update Exchange.withdrawals set SumsubRiskScore='" + score + "' where kytTxnId='" + sumSubState.kytTxnId + "'and Id='" + Sumsubstatechange.Id + "'";
                            SqlCommand cmd = new SqlCommand(query, sqlConnection);
                            sqlConnection.Open();
                            try
                            {
                                cmd.ExecuteNonQuery();
                                sqlConnection.Close();
                            }
                            catch
                            {
                                sqlConnection.Close();
                            }

                            return "Ok";
                        }
                    }
                }
            }
            return "Failed";

        }

        public async Task<List<ReScoreSumsubTransaction>> ReScoreTransactions(ReScoreSumsubTransaction reScoreSumsub)
        {

            List<ReScoreSumsubTransaction> results = new List<ReScoreSumsubTransaction>();
            if (reScoreSumsub.kytTxnId.Count == 1)
            {
                foreach (var kytTxnId in reScoreSumsub.kytTxnId)
                {
                    long tes = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    string geturl = $"/resources/kyt/txns/{kytTxnId}/-/score";
                    var clients = new HttpClient
                    {
                        BaseAddress = new Uri(CommonConnection.SUMSUB_TEST_BASE_URL)
                    };
                    clients.DefaultRequestHeaders.Add("X-App-Token", SUMSUB_APP_TOKEN);
                    string signature = CreateSignature(tes, HttpMethod.Post, geturl, null);
                    clients.DefaultRequestHeaders.Add("X-App-Access-Sig", signature);
                    clients.DefaultRequestHeaders.Add("X-App-Access-Ts", tes.ToString());
                    var response = clients.PostAsync(geturl, null).Result;

                    if (!response.IsSuccessStatusCode)
                    {
                        var responsecontent = await response.Content.ReadAsStringAsync();
                        _logger.Error($"Error in ReScoreSumsubTransaction: {responsecontent}");
                    }
                    else
                    {
                        var obj = ContentToString(response.Content);
                        SumsubSubmitTransaction sumsubSubmitTransaction = JsonConvert.DeserializeObject<SumsubSubmitTransaction>(obj);
                        var riskscore = sumsubSubmitTransaction;

                        if (reScoreSumsub.ScreenName.ToLower() == "deposit")
                        {
                            SqlConnection sqlConnection = new SqlConnection(CommonConnection.DBConnection);
                            string query = "update Exchange.Deposits set SumsubRiskScore = '" + riskscore.score + "' Where kytTxnId='" + kytTxnId + "'";
                            SqlCommand cmd = new SqlCommand(query, sqlConnection);
                            sqlConnection.Open();
                            try
                            {
                                cmd.ExecuteNonQuery();
                                sqlConnection.Close();
                            }
                            catch
                            {
                                sqlConnection.Close();
                            }
                            reScoreSumsub.RiskScore = riskscore.score;
                            results.Add(reScoreSumsub);
                        }
                        else if (reScoreSumsub.ScreenName == "withdraw")
                        {
                            SqlConnection sqlConnection = new SqlConnection(CommonConnection.DBConnection);
                            string query = "update Exchange.Withdrawals set SumsubRiskScore = '" + riskscore.score + "' Where kytTxnId='" + kytTxnId + "'";
                            SqlCommand cmd = new SqlCommand(query, sqlConnection);
                            sqlConnection.Open();
                            try
                            {
                                cmd.ExecuteNonQuery();
                                sqlConnection.Close();
                            }
                            catch
                            {
                                sqlConnection.Close();
                            }
                            reScoreSumsub.RiskScore = riskscore.score;
                            results.Add(reScoreSumsub);
                        }
                    }
                }
            }
            else if (reScoreSumsub.kytTxnId.Count > 1)
            {
                SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("KYTSumsubPublisher:ServiceBusPublisher").Value, _configuration.GetSection("KYTSumsubPublisher:ServiceBusTopic").Value);
                await sender.SendMessage(reScoreSumsub);
            }

            return results;

        }

        public async Task<string> GetSumsubScore(string kytTxnId)
        {

            var data = await _kycContext.TransactionEntities.Where(x => x.KytTxnId == kytTxnId).FirstOrDefaultAsync();

            if (data == null)
            {
                _logger.Warning("No record found for kytTxnId: {kytTxnId}", kytTxnId);
                return "No data found";
            }

            using (HttpClient client = new HttpClient())
            {
                string txnId = data.KytTxnId;
                string baseUrl = CommonConnection.SUMSUB_TEST_BASE_URL.TrimEnd('/') + "/";
                string url = $"{baseUrl}resources/kyt/txns/{txnId}/one";

                _logger.Information("Constructed URL: {Url}", url);

                var request = new HttpRequestMessage(HttpMethod.Get, url);
                client.DefaultRequestHeaders.Add("X-App-Token", CommonConnection.SUMSUB_APP_TOKEN);

                long ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                string pathOnly = new Uri(url).PathAndQuery;
                string signature = CreateSignature(ts, HttpMethod.Get, pathOnly, null);


                client.DefaultRequestHeaders.Add("X-App-Access-Sig", signature);
                client.DefaultRequestHeaders.Add("X-App-Access-Ts", ts.ToString());

                HttpResponseMessage response = await client.SendAsync(request);
                string responseData = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    _logger.Information("Response data: {ResponseData}", responseData);

                    var jsonObject = JObject.Parse(responseData);
                    int? score = jsonObject.Value<int?>("score");

                    if (score.HasValue)
                    {
                        _logger.Information("Extracted score: {Score}", score.Value);

                        using (SqlConnection connection = new SqlConnection(CommonConnection.DBConnection))
                        {
                            connection.Open();

                            string queryDeposit = "UPDATE Exchange.Withdrawals SET SumSubScore = @score WHERE Id = @Id";
                            using (SqlCommand cmd = new SqlCommand(queryDeposit, connection))
                            {
                                cmd.Parameters.AddWithValue("@score", score.Value);
                                cmd.Parameters.AddWithValue("@Id", data.Id);
                                cmd.ExecuteNonQuery();
                            }

                            string queryTransaction = "UPDATE [Finance].[Transaction] SET SumSubScore = @score WHERE DocId = @Id";
                            using (SqlCommand cmd = new SqlCommand(queryTransaction, connection))
                            {
                                cmd.Parameters.AddWithValue("@score", score.Value);
                                cmd.Parameters.AddWithValue("@Id", data.Id);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        return score.Value.ToString();
                    }
                    else
                    {
                        _logger.Warning("Score field not found in response.");
                        return "Score not found";
                    }
                }
                else
                {
                    _logger.Error("Failed request. Status code: {StatusCode}. Response: {ResponseData}",
                        response.StatusCode, responseData);
                    return $"Request failed: {response.StatusCode}";
                }
            }


        }

        public async Task<string?> SumSubScore(string type)
        {

            //List<TransactionInfo> kytTxnIdsAndIds = null;

            //if (type.ToLower() == "deposit")
            //{
            //    kytTxnIdsAndIds = await _kycContext.DepositEntity
            //        .Where(x => x.SumsubScore == null && x.kytTxnId != null)
            //        .Select(x => new TransactionInfo { kytTxnId = x.kytTxnId, Id = x.Id })
            //        .ToListAsync();
            //}
            //else if (type.ToLower() == "withdraw")
            //{
            //    kytTxnIdsAndIds = await _kycContext.WithdrawEntity
            //        .Where(x => x.SumsubScore == null && x.kytTxnId != null)
            //        .Select(x => new TransactionInfo { kytTxnId = x.kytTxnId, Id = x.Id })
            //        .ToListAsync();
            //}

            //if (kytTxnIdsAndIds == null || !kytTxnIdsAndIds.Any())
            //{
            //    return $"No transaction IDs found for type: {type}";
            //}

            //if (kytTxnIdsAndIds == null || !kytTxnIdsAndIds.Any())
            //{
            //    return $"No transaction IDs found for type: {type}";
            //}
            //foreach (var item in kytTxnIdsAndIds)
            //{
            //    var kytTxnId = item.kytTxnId;
            //    var Id = item.Id;
            //    long ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            //    var res = $"resources/kyt/txns/{kytTxnId}/one";
            //    var client = new HttpClient
            //    {
            //        BaseAddress = new Uri(SUMSUB_TEST_BASE_URL)
            //    };
            //    client.DefaultRequestHeaders.Add("X-App-Token", SUMSUB_APP_TOKEN);
            //    string pathOnly = new Uri(client.BaseAddress + res).PathAndQuery;
            //    string signature = CreateSignature(ts, HttpMethod.Get.Method.ToUpperInvariant(), pathOnly, null);
            //    client.DefaultRequestHeaders.Add("X-App-Access-Sig", signature);
            //    client.DefaultRequestHeaders.Add("X-App-Access-Ts", ts.ToString());
            //    var response = client.GetAsync(res).Result;
            //    var result = await response.Content.ReadAsStringAsync();
            //    JObject jObject = JObject.Parse(result);
            //    int score = jObject["score"]?.Value<int>() ?? 0;
            //    if (type.ToLower() == "deposit")
            //    {
            //        using (SqlConnection connection = new SqlConnection(CommonConnection.DBConnection))
            //        {
            //            string query = "UPDATE Exchange.Deposits SET SumSubScore = @score WHERE kytTxnId = @kytTxnId";
            //            using (SqlCommand cmd = new SqlCommand(query, connection))
            //            {
            //                cmd.Parameters.AddWithValue("@score", score);
            //                cmd.Parameters.AddWithValue("@kytTxnId", kytTxnId);
            //                await connection.OpenAsync();
            //                int rowsAffected = await cmd.ExecuteNonQueryAsync();
            //                _logger.Information("Rows updated: {RowsAffected}", rowsAffected);
            //            }
            //            string queryTransaction = "UPDATE [Finance].[Transaction] SET SumSubScore = @score WHERE docId = @kytTxnIdsAndIds";
            //            using (SqlCommand cmdTransaction = new SqlCommand(queryTransaction, connection))
            //            {
            //                cmdTransaction.Parameters.AddWithValue("@score", score);
            //                cmdTransaction.Parameters.AddWithValue("@kytTxnIdsAndIds", Id);
            //                int rowsAffectedTransaction = await cmdTransaction.ExecuteNonQueryAsync();
            //                _logger.Information("Rows updated in [Finanace].[Transaction]: {RowsAffected}", rowsAffectedTransaction);
            //            }
            //            await connection.CloseAsync();
            //        }
            //    }
            //    if (type.ToLower() == "withdraw")
            //    {
            //        using (SqlConnection connection = new SqlConnection(CommonConnection.DBConnection))
            //        {
            //            string query = "UPDATE Exchange.Withdrawals SET SumSubScore = @score WHERE kytTxnId = @kytTxnId";
            //            using (SqlCommand cmd = new SqlCommand(query, connection))
            //            {
            //                cmd.Parameters.AddWithValue("@score", score);
            //                cmd.Parameters.AddWithValue("@kytTxnId", kytTxnId);
            //                await connection.OpenAsync();
            //                int rowsAffected = await cmd.ExecuteNonQueryAsync();
            //                _logger.Information("Rows updated: {RowsAffected}", rowsAffected);
            //            }
            //            string queryTransaction = "UPDATE [Finance].[Transaction] SET SumSubScore = @score WHERE docid = @kytTxnId";
            //            using (SqlCommand cmdTransaction = new SqlCommand(queryTransaction, connection))
            //            {
            //                cmdTransaction.Parameters.AddWithValue("@score", score);
            //                cmdTransaction.Parameters.AddWithValue("@kytTxnId", Id);
            //                int rowsAffectedTransaction = await cmdTransaction.ExecuteNonQueryAsync();
            //                _logger.Information("Rows updated in [Finance].[Transaction]: {RowsAffected}", rowsAffectedTransaction);
            //            }
            //            await connection.CloseAsync();
            //        }
            //    }
            //    Console.WriteLine("kytTxnId" + kytTxnId, "Score" + score);
            //}
            return "SumSubScore updated successfully";

        }


        public async Task<string> TravelRuleTransaction(SubmitSumsubScrore sumsubsubmitScrore)
        {
            var customerData = await _kycContext.membershipEntities.Where(a => a.Id == sumsubsubmitScrore.CustomerId).FirstOrDefaultAsync();
            var addressdata = await _kycContext.AddressEntities.Where(x => x.CustomerId == customerData.Id && x.IsDefault == true).FirstOrDefaultAsync();
            if (customerData != null)
            {
                var userProfileData = await _kycContext.UserProfiles.Where(a => a.ExternalUserId == customerData.Id).FirstOrDefaultAsync();
                TransactionsViewmodel transactions = new();
                if (sumsubsubmitScrore.Direction.ToLower() == "deposit")
                {
                    var depositTransaction = await (
                       from deposit in _kycContext.TransactionEntities
                       join wallet in _kycContext.CustomerWalletEntities
                           on deposit.CustomerWalletId equals wallet.Id
                       where deposit.Id == sumsubsubmitScrore.Id
                       select new
                       {
                           Deposit = deposit,
                           Wallet = wallet
                       }
                         ).FirstOrDefaultAsync();

                    if (depositTransaction != null)
                    {
                        BankDetails bankaccount = null;

                        var bankDetailsJson = depositTransaction?.Wallet?.BankDetails;
                        if (!string.IsNullOrEmpty(bankDetailsJson))
                        {
                            try
                            {
                                bankaccount = JsonConvert.DeserializeObject<BankDetails>(bankDetailsJson);
                            }
                            catch (JsonException ex)
                            {
                                // log if needed, but don't stop the transaction
                                _logger.Information($"Failed to deserialize bank details JSON: {ex.Message}");
                                bankaccount = new BankDetails(); // fallback
                            }
                        }
                        bankaccount ??= new BankDetails();

                        transactions = new TransactionsViewmodel
                        {
                            BankNetwork = bankaccount?.routingCodes?.FirstOrDefault()?.value,
                            BankNetworkCode = bankaccount?.routingCodes?.FirstOrDefault()?.type,
                            SenderBankName = bankaccount?.bankName,
                            WalletCode = depositTransaction.Deposit.TxWallet,
                            FromWalletAddress = depositTransaction.Wallet.AccNoOrCryptoAddress,
                            //DestinationAddress = depositTransaction.Deposit.DestinationAddress, need clarity
                            Type = depositTransaction.Deposit.TxSubType,
                            Date = depositTransaction.Deposit.TxDate,
                            RequestedAmount = depositTransaction.Deposit.NetAmount,
                            Status = depositTransaction.Deposit.State,
                            Createdby = depositTransaction.Deposit.CreatedBy,
                            CreatedDate = depositTransaction.Deposit.CreatedDate,
                            ModifiedDate = depositTransaction.Deposit.ModifiedDate,
                            Country = bankaccount.country,
                            SenderName = depositTransaction.Deposit.SenderName,
                            UserAccountNumber = depositTransaction.Deposit.SenderAccountNumber,
                            //SenderCountry = depositTransaction.Deposit.SenderCountry,       need clarity
                            Network = depositTransaction.Deposit.TxWallet,
                            BankName = depositTransaction.Deposit.SenderBankName,
                            BankAccountNumber = bankaccount.accountNumber,
                            //SenderBankAddress = bankaccount.bankAddress,
                            TransactionId = depositTransaction.Deposit.Id.ToString(),

                        };
                    }
                }

                else if (sumsubsubmitScrore.Direction.ToLower() == "withdraw")
                {
                    var withdrawTransaction = await (
         from withdrawal in _kycContext.TransactionEntities
         join payee in _kycContext.payeeEntities
             on withdrawal.CustomerId equals payee.CustomerId
         join wallet in _kycContext.CustomerWalletEntities
        on withdrawal.CustomerWalletId equals wallet.Id
         where withdrawal.Id == sumsubsubmitScrore.Id
         select new
         {
             Withdrawal = withdrawal,
             Payee = payee,
             Wallet = wallet
         }
          ).FirstOrDefaultAsync();

                    if (withdrawTransaction != null)
                    {
                        BankDetails bankaccount = null;
                        var bankDetailsJson = withdrawTransaction?.Wallet?.BankDetails;
                        if (!string.IsNullOrEmpty(bankDetailsJson))
                        {
                            try
                            {
                                bankaccount = JsonConvert.DeserializeObject<BankDetails>(bankDetailsJson);
                            }
                            catch (JsonException ex)
                            {
                                // log if needed, but don't stop the transaction
                                _logger.Information($"Failed to deserialize bank details JSON: {ex.Message}");
                                bankaccount = new BankDetails(); // fallback
                            }
                        }
                        bankaccount ??= new BankDetails();

                        transactions = new TransactionsViewmodel
                        {
                            BankNetwork = bankaccount?.routingCodes?.FirstOrDefault()?.value,
                            BankNetworkCode = bankaccount?.routingCodes?.FirstOrDefault()?.type,
                            SenderBankName = bankaccount?.bankName,
                            WalletCode = withdrawTransaction.Withdrawal.TxWallet,
                            Type = withdrawTransaction.Withdrawal.TxSubType,
                            Date = withdrawTransaction.Withdrawal.TxDate,
                            RequestedAmount = withdrawTransaction.Withdrawal.Amount,
                            Status = withdrawTransaction.Withdrawal.State,
                            Createdby = withdrawTransaction.Withdrawal.CreatedBy,
                            CreatedDate = withdrawTransaction.Withdrawal.CreatedDate,
                            ModifiedDate = withdrawTransaction.Withdrawal.ModifiedDate,
                            Country = bankaccount?.country,
                            UserAccountNumber = withdrawTransaction.Withdrawal.SenderAccountNumber,
                            Network = withdrawTransaction.Withdrawal.TxWallet,
                            BankName = bankaccount?.bankName,
                            BankAccountNumber = bankaccount?.accountNumber,
                            SenderBankAddress = bankaccount?.bankAddress?.line1,
                            TransactionId = withdrawTransaction.Withdrawal.Id.ToString(),
                            SenderName = withdrawTransaction.Payee.FavouriteName,
                            DestinationAddress = withdrawTransaction.Withdrawal.AccNoOrCryptoAddress
                        };
                    }
                }


                else if (sumsubsubmitScrore.Direction.ToLower() == "payee")
                {
                    var payetransaction = await (
          from payee in _kycContext.payeeEntities
          where payee.Id == sumsubsubmitScrore.Id
          select new
          {
              Payee = payee,
          }
           ).FirstOrDefaultAsync();


                    transactions = new TransactionsViewmodel
                    {
                        WalletCode = payetransaction.Payee.WalletCode,
                        Type = payetransaction.Payee.CurrencyType,
                        RequestedAmount = 100,
                        BankAccountNumber = payetransaction.Payee?.AccNoorWalletAddress,
                        DestinationAddress = payetransaction.Payee?.AccNoorWalletAddress,
                        TransactionId = payetransaction.Payee.Id.ToString()
                    };
                }

                SumSubTransaction subSubmitTransaction = new();
                Applicant applicant = new();
                Infos infos = new();
                PaymentMethod paymentMethod = new();

                subSubmitTransaction.txnId = transactions.TransactionId;
                subSubmitTransaction.type = "travelRule";

                applicant.externalUserId = userProfileData.ExternalUserId.ToString();
                applicant.fullName = customerData.FullName;
                applicant.type = customerData.AccountType.ToLower() == "personal" ? "individual" : "company";



                infos.currencyCode = transactions.WalletCode;
                infos.currencyType = transactions.Type.ToLower();
                infos.direction = sumsubsubmitScrore.Direction == "withdraw" ? "out" : "in";
                infos.amount = Convert.ToDouble(transactions.RequestedAmount);

                paymentMethod.type = transactions.Type.ToLower() == "fiat" ? "account" : "crypto";
                paymentMethod.accountId = transactions.Type.ToLower() == "fiat" ? transactions.BankAccountNumber : transactions.DestinationAddress; //need to clarity

                subSubmitTransaction.applicant = applicant;
                applicant.paymentMethod = paymentMethod;
                subSubmitTransaction.info = infos;

                long ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string url = $"/resources/applicants/{userProfileData.ApplicantId}/kyt/txns/-/data";

                string jsonPayload = JsonConvert.SerializeObject(subSubmitTransaction);

                var content = new StringContent(jsonPayload, System.Text.Encoding.UTF8, "application/json");

                var client = new HttpClient
                {
                    BaseAddress = new Uri(CommonConnection.SUMSUB_TEST_BASE_URL)
                };

                client.DefaultRequestHeaders.Add("X-App-Token", SUMSUB_APP_TOKEN);
                string signature = CreateSignature(ts, HttpMethod.Post, url, System.Text.Encoding.UTF8.GetBytes(jsonPayload));
                client.DefaultRequestHeaders.Add("X-App-Access-Sig", signature);
                client.DefaultRequestHeaders.Add("X-App-Access-Ts", ts.ToString());

                HttpResponseMessage responses = await client.PostAsync(url, content);

                if (!responses.IsSuccessStatusCode)
                {
                    string responseContent = await responses.Content.ReadAsStringAsync();
                    _logger.Error($"Error in SumsubSubmitTransaction: {responseContent}");

                }
                else
                {
                    var obj = ContentToString(responses.Content);
                    SumsubSubmitTransaction sumsubSubmitTransaction = JsonConvert.DeserializeObject<SumsubSubmitTransaction>(obj);
                    var riskscore = sumsubSubmitTransaction;

                    try
                    {
                        await PayeeDetailsSave(sumsubsubmitScrore, riskscore);
                    }
                    catch (Exception ex)
                    {

                        throw ex;
                    }


                    try
                    {
                        //  InsertRegMetadata(sumsubsubmitScrore, obj, riskscore);
                        await _kycContext.SaveChangesAsync();
                    }
                    catch (Exception ex)
                    {

                        throw ex;
                    }


                    if (sumsubsubmitScrore.Direction.ToLower() == "withdraw")
                    {
                        SqlConnection sqlConnection = new SqlConnection(CommonConnection.DBConnection);
                        string queryTransaction = "update [Finance].[Transaction] set kytTxnId='" + riskscore.id + "', KYTScore='" + riskscore.score + "' where CustomerId='" + sumsubsubmitScrore.CustomerId + "' and Id='" + sumsubsubmitScrore.Id + "'";

                        SqlCommand cmdTransaction = new SqlCommand(queryTransaction, sqlConnection);

                        await sqlConnection.OpenAsync();
                        try
                        {
                            await cmdTransaction.ExecuteNonQueryAsync();
                            await sqlConnection.CloseAsync();
                        }
                        catch
                        {
                            sqlConnection.Close();
                        }
                        return "Ok";
                    }
                    else if (sumsubsubmitScrore.Direction.ToLower() == "deposit")
                    {
                        SqlConnection sqlConnection = new SqlConnection(CommonConnection.DBConnection);
                        string queryTransaction = "update [Finance].[Transaction] set kytTxnId='" + riskscore.id + "', KYTScore='" + riskscore.score + "' where CustomerId='" + sumsubsubmitScrore.CustomerId + "' and Id='" + sumsubsubmitScrore.Id + "'";
                        SqlCommand cmdTransaction = new SqlCommand(queryTransaction, sqlConnection);
                        await sqlConnection.OpenAsync();
                        try
                        {
                            await cmdTransaction.ExecuteNonQueryAsync();
                            await sqlConnection.CloseAsync();
                        }
                        catch
                        {
                            sqlConnection.Close();
                        }
                        return "Ok";
                    }
                }
            }

            return "Ok";
        }

        public async Task<HttpResponseMessage> KYTTravelRuleOwnership(string kytTxnId, object applicantData)
        {
            using (HttpClient client = new HttpClient())
            {
                string baseUrl = CommonConnection.SUMSUB_TEST_BASE_URL.TrimEnd('/') + "/";
                string url = $"{baseUrl}resources/kyt/txns/{kytTxnId}/travelRuleOwnership";

                _logger.Information("Constructed TravelRuleOwnership POST URL: {Url}", url);

                // Serialize body
                string jsonBody = JsonConvert.SerializeObject(applicantData);
                var request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                var reslut = System.Text.Encoding.UTF8.GetBytes(jsonBody);

                // Headers
                client.DefaultRequestHeaders.Add("X-App-Token", CommonConnection.SUMSUB_APP_TOKEN);

                long ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                string pathOnly = new Uri(url).PathAndQuery;
                string signature = CreateSignature(ts, HttpMethod.Post, pathOnly, reslut);

                client.DefaultRequestHeaders.Add("X-App-Access-Sig", signature);
                client.DefaultRequestHeaders.Add("X-App-Access-Ts", ts.ToString());

                // Send POST 
                HttpResponseMessage response = await client.SendAsync(request);
                string responseData = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.Error("TravelRuleOwnership POST failed. Status: {StatusCode}, Response: {ResponseData}",
                        response.StatusCode, responseData);
                }
                else
                {
                    _logger.Information("TravelRuleOwnership POST response: {ResponseData}", responseData);
                }

                return response;
            }
        }
        private async Task<string> GetCryptoChain(string currency, string network)
        {
            var nativeToken = await _kycContext.WalletConfigurations
                .Where(x => x.WalletCode == currency && x.Network == network)
                .Select(x => x.NativeToken)
                .FirstOrDefaultAsync();

            return nativeToken;
        }
        private async Task<string> GetTravelTransactionType(string source)
        {
            if (string.IsNullOrWhiteSpace(source))
                return "finance";

            switch (source.Trim().ToLower())
            {
                case "self hosted":
                    return "finance";

                case "exchange":
                    return "travelRule";

                case "others":
                    return "travelRule";

                default:
                    return "finance";
            }
        }

        #endregion Sumsub Transaction

    }
}
