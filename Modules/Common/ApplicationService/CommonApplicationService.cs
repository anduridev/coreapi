using Azure.Storage.Blobs;
using Core.API.Modules.Common.Entities;
using Core.API.Modules.Common.ViewModel;
using Core.API.Modules.Customer.ViewModels;
using Core.API.Modules.Memberships.ViewModel;
using Core.API.Modules.Transaction.View_Model;
using Google.Rpc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Azure.Amqp.Encoding;
using Microsoft.Azure.KeyVault.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.PowerBI.Api;
using Microsoft.PowerBI.Api.Models;
using Microsoft.Rest;
using NeoBankContainers.Services.Core.API.Controllers.Common;
using NeoBankContainers.Services.Core.API.Modules.Common.Context;
using NeoBankContainers.Services.Core.API.Modules.Common.Entities;
using NeoBankContainers.Services.Core.API.Modules.Common.Infra;
using NeoBankContainers.Services.Core.API.Modules.Common.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Common.ViewModel.NeoBankContainers.Services.Core.API.Modules.Common.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Customer.Context;
using NeoBankContainers.Services.Core.API.Modules.Customer.Infra;
using NeoBankContainers.Services.Core.API.Modules.Customer.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.Import.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.Kyc.Context;
using NeoBankContainers.Services.Core.API.Modules.Modules.Transaction.View_Model;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Context;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Context;
using Nethereum.ABI.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Data;
using System.Diagnostics.PerformanceData;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Yellowblock.OtherParties;
using Yellowblock.OtherParties.Services;
using Yellowblock.OtherParties.ViewModels;
using Yellowblock.Utils;
using Yellowblock.Utils.Infrastructure.Exceptions;
using static Google.Protobuf.Compiler.CodeGeneratorResponse.Types;
using static Yellowblock.Utils.Securityquestions;
using Address = Core.API.Modules.Common.ViewModel.Address;
using ILogger = Serilog.ILogger;
using Notification = NeoBankContainers.Services.Core.API.Modules.Common.ViewModel.Notification;
using PayeeFiat = NeoBankContainers.Services.Core.API.Modules.Common.ViewModel.PayeeFiat;

namespace NeoBankContainers.Services.Core.API.Modules.Common.ApplicationService
{
    public class CommonApplicationService : ICommonApplicationService
    {
        private readonly CommonContext _commonContext;
        private readonly IConfiguration _configuration;
        private readonly ILogger _logger;
        private readonly IPaymentProviderService _mestaProviderService;
        private readonly Yellowblock.Utils.AuditLogInsertion _auditLogInsertion = new();
        private readonly string Customer_Token = CommonConnection.CustomerToken;

        public EmbedConfig EmbedConfig => m_embedConfig;

        public TileEmbedConfig TileEmbedConfig => m_tileEmbedConfig;

        private readonly EmbedConfig m_embedConfig;
        private readonly TileEmbedConfig m_tileEmbedConfig;
        private TokenCredentials? m_tokenCredentials;

        public CommonApplicationService(CommonContext commonContext, IConfiguration configuration, IProviderService providerService, ILogger logger, IMemoryCache cache, IPaymentProviderService mestaProviderService)
        {
            _commonContext = commonContext;
            _configuration = configuration;
            _logger = logger;

            m_tokenCredentials = null;
            m_embedConfig = new EmbedConfig();
            m_tileEmbedConfig = new TileEmbedConfig();
            _mestaProviderService = mestaProviderService;
        }

        private static readonly HttpClient client = new HttpClient();

        private static readonly string AuthenticationType = CommonConnection.AuthenticationType;
        private static readonly string AuthorityUrl = CommonConnection.AuthorityUrl;
        private static readonly string ResourceUrl = CommonConnection.ResourceUrl;
        private static readonly string ApplicationId = CommonConnection.ApplicationId;
        private static readonly string ApiUrl = CommonConnection.ApiUrl;
        private static readonly string Username = CommonConnection.PBUsername;
        private static readonly string Password = CommonConnection.PBPassword;
        private static readonly string PBClientSecret = CommonConnection.PBClientSecret;
        private readonly AuditlogInfo _auditlogInfo = new();

        #region Used Services
        public async Task<bool> AMLStateChange(AMLStatusSummary aMLStatusSummary)
        {
            string mappedType = aMLStatusSummary.Type?.ToLower() switch
            {
                "customer" => "Compliance-Customers",
                "transaction" => "Compliance-Transactions",
                "payee" => "Compliance-Payees",
                _ => throw new ArgumentException(CommonConstants.InvalidTypeProvided)
            };

            if (aMLStatusSummary.Type?.ToLower() == "customer")
            {
                var customer = await _commonContext.CustomerEntities.Where(c => c.Id == aMLStatusSummary.TypeId).FirstOrDefaultAsync();
                if (customer != null)
                {
                    customer.AMLStatus = aMLStatusSummary.AMLStatus;
                    customer.AMLRemarks = aMLStatusSummary.AMLRemarks;
                    _commonContext.CustomerEntities.Update(customer);
                }
            }

            else if (aMLStatusSummary.Type?.ToLower() == "transaction")
            {
                var transaction = await _commonContext.TransactionEntities.Where(c => c.Id == aMLStatusSummary.TypeId).FirstOrDefaultAsync();
                if (transaction != null)
                {
                    transaction.AMLStatus = aMLStatusSummary.AMLStatus;
                    transaction.AMLRemarks = aMLStatusSummary.AMLRemarks;
                    _commonContext.TransactionEntities.Update(transaction);

                }
            }
            else if (aMLStatusSummary.Type?.ToLower() == "payee")
            {
                var payee = await _commonContext.payeeEntities.Where(c => c.Id == aMLStatusSummary.TypeId).FirstOrDefaultAsync();
                if (payee != null)
                {
                    payee.AMLStatus = aMLStatusSummary.AMLStatus;
                    payee.AMLRemarks = aMLStatusSummary.AMLRemarks;
                    _commonContext.payeeEntities.Update(payee);
                }
            }

            await _commonContext.SaveChangesAsync();
            return true;
        }
        public async Task<IDictionary<string, List<JsonViewModel>>> GetJsonList(string ccNames)
        {
            _logger.Verbose(CommonLoggers.GetJsonListExecutionStartedInService, ccNames);
            _logger.Debug(CommonLoggers.GetJsonListExecutionStartedInService, ccNames);
            IDictionary<string, List<JsonViewModel>> keyValuePairs = new Dictionary<string, List<JsonViewModel>>();
            var noofScreens = ccNames.Split(",").ToList();

            await AddWalletConfigurationsAsync(keyValuePairs, noofScreens);
            await AddCountryDataAsync(keyValuePairs, noofScreens);
            await AddStateDataAsync(keyValuePairs, noofScreens);
            await AddCaseTemplatesAsync(keyValuePairs, noofScreens);
            AddImportTypes(keyValuePairs, noofScreens);
            var data = await _commonContext.configurationsListEntities.Where(c => noofScreens != null && c.Name != null && noofScreens.Contains(c.Name)).OrderBy(c => c.Name).ToListAsync();
            if (data.Count > 0)
            {
                var deserializedItems = data
                    .Where(item => !string.IsNullOrWhiteSpace(item.JsonData))
                    .Select(item => new
                    {
                        item.Id,
                        Dict = JsonConvert.DeserializeObject<IDictionary<string, List<JsonViewModel>>>(item.JsonData!)
                    })
                    .Where(x => x.Dict != null);

                foreach (var entry in deserializedItems)
                {
                    foreach (var kvp in entry.Dict!)
                    {
                        foreach (var viewModel in kvp.Value)
                        {
                            if (viewModel.Id == null || (viewModel.Id is Guid g && g == Guid.Empty))
                            {
                                viewModel.Id = entry.Id;
                            }
                        }

                        keyValuePairs[kvp.Key] = kvp.Value;
                    }
                }
            }
            _logger.Information(CommonLoggers.GetJsonListExecutionCompletedInService);
            return keyValuePairs;
        }

        public async Task<IDictionary<string, List<JsonViewModel>>> GetAddressList(string ccNames)
        {
            var result = new Dictionary<string, List<JsonViewModel>>();

            var configJson = await _commonContext.configurationsListEntities
                .Where(c => c.Name == "AddressType")
                .Select(c => c.JsonData)
                .FirstOrDefaultAsync();

            if (!string.IsNullOrWhiteSpace(configJson))
            {
                var root = JObject.Parse(configJson);

                // Get the nested AddressTypes object
                var addressTypesToken = root["AddressTypes"];

                if (addressTypesToken != null)
                {
                    var addressTypes = addressTypesToken.ToObject<Dictionary<string, List<AddressDto>>>();

                    foreach (var section in addressTypes)
                    {
                        var jsonList = section.Value.Select(x => new JsonViewModel
                        {
                            Name = x.Name,
                            Code = x.Code,
                            Recorder = x.Recorder
                        }).ToList();

                        result[section.Key] = jsonList;
                    }
                }
            }

            return result;
        }



        private static void AddImportTypes(IDictionary<string, List<JsonViewModel>> keyValuePairs, List<string> noofScreens)
        {
            if (noofScreens.Contains("ImportTypes"))
            {
                var configQuery = EnvConfiguration.GetENVConfiguration.config
                    .FirstOrDefault(c => string.Equals(c.Name, "ImportTypes", StringComparison.OrdinalIgnoreCase))
                    ?.ValueorJson;

                if (!string.IsNullOrEmpty(configQuery))
                {
                    var confige = JsonConvert.DeserializeObject<List<ImportDto>>(configQuery) ?? new List<ImportDto>();

                    var importTypes = confige.Select(x => new JsonViewModel
                    {
                        Name = x.Type,
                        Code = x.Value
                    }).ToList();

                    keyValuePairs["ImportTypes"] = importTypes;
                    noofScreens.Remove("ImportTypes");
                }
            }
        }

        private async Task AddCaseTemplatesAsync(IDictionary<string, List<JsonViewModel>> keyValuePairs, List<string> noofScreens)
        {
            if (noofScreens.Contains("CaseTemplate"))
            {
                var cases = await _commonContext.casesTemplateEntities.Select(x => new JsonViewModel()
                {
                    Id = x.Id,
                    Name = x.TemplateName,
                    Code = x.Remarks,
                }).OrderByDescending(x => x.Name).ToListAsync();

                keyValuePairs["CaseTemplate"] = cases;
                noofScreens.Remove("CaseTemplate");
            }
        }

        private async Task AddStateDataAsync(IDictionary<string, List<JsonViewModel>> keyValuePairs, List<string> noofScreens)
        {
            if (noofScreens.Contains("countryWithStates"))
            {
                var countryData = await _commonContext.CountryEntity.Where(c => c.Status == (int)RecordStatus.Active && c.Name != null && c.RiskFactor.ToLower() != "sanctioned")
                    .Select(c => new { c.Id, c.Name, c.State }).ToListAsync();

                var countryStateList = countryData.GroupBy(c => c.Name)
                    .Select(group => new JsonViewModel
                    {
                        Name = group.Key,
                        Id = group.First().Id,
                        Details = group.Select(c => new JsonDetails
                        {
                            Name = c.State
                        }).DistinctBy(d => d.Name).OrderBy(d => d.Name).ToList()
                    }).OrderBy(vm => vm.Name.ToLower()).ToList();

                keyValuePairs["countryWithStates"] = countryStateList;
            }
        }



        private async Task AddCountryDataAsync(IDictionary<string, List<JsonViewModel>> keyValuePairs, List<string> noofScreens)
        {
            if (noofScreens.Any(screen => screen == "Country" || screen == "PhoneCodes" || screen == "countryWithTowns"))
            {
                var countryData = await _commonContext.CountryEntity
                    .Where(c => c.Status == (int)RecordStatus.Active && c.RiskFactor.ToLower() != "sanctioned")
                    .ToListAsync();

                if (noofScreens.Contains("Country"))
                {
                    keyValuePairs["Country"] = countryData.GroupBy(c => c.Name).Select(g => g.First()).OrderBy(c => c.Name)
            .Select(c => new JsonViewModel
            {
                Id = c.Id,
                Name = c.Name,
                IsoTwo = c.IsoTwo,
                Code = c.Name,
                Image = c.FlagUrl
            })
            .ToList();

                    noofScreens.Remove("Country");
                }

                if (noofScreens.Contains("PhoneCodes"))
                {
                    keyValuePairs["PhoneCodes"] = countryData
                        .Where(c => !string.IsNullOrEmpty(c.MobileCode))
                        .OrderBy(c => c.Name)
                        .Select(c => new JsonViewModel
                        {
                            Id = c.Id,
                            Name = c.Name,
                            Code = c.MobileCode
                        }).DistinctBy(d => d.Name).ToList();

                    noofScreens.Remove("PhoneCodes");
                }

                if (noofScreens.Contains("countryWithTowns"))
                {
                    var countryTownList = (from country in countryData
                                           join town in _commonContext.TownEntity
                                           on country.Id equals town.CountryId
                                           select new
                                           {
                                               country,
                                               town
                                           })
                                           .GroupBy(ct => new { ct.country.Id, ct.country.Name, ct.country.IsoTwo })
                                           .Select(g => new JsonViewModel
                                           {
                                               Name = g.Key.Name,
                                               Code = g.Key.IsoTwo,
                                               Details = g
                                                   .Select(ct => new JsonDetails { Name = ct.town.Town })
                                                   .DistinctBy(t => t.Name)
                                                   .OrderBy(t => t.Name)
                                                   .ToList()
                                           }).DistinctBy(d => d.Name)
                                           .OrderBy(c => c.Name)
                                           .ToList();

                    keyValuePairs["countryWithTowns"] = countryTownList;
                    noofScreens.Remove("countryWithTowns");
                }
            }
        }


        private async Task AddWalletConfigurationsAsync(IDictionary<string, List<JsonViewModel>> keyValuePairs, List<string> noofScreens)
        {
            //if (noofScreens.Contains("fiatCurrency") || noofScreens.Contains("cryptoCurrency"))
            if (noofScreens.Contains("fiatCurrency") || noofScreens.Contains("networks") || noofScreens.Contains("cryptoCurrency"))
            {
                var walletConfigurations = await _commonContext.walletConfigurations.Where(a => a.Status == (int)RecordStatus.Active).ToListAsync(); if (noofScreens.Contains("fiatCurrency"))
                {
                    var fiatSupportedCoins = (from wc in walletConfigurations
                                              where string.Equals(wc.CurrencyType, "fiat", StringComparison.OrdinalIgnoreCase) && wc.Status == (int)RecordStatus.Active
                                              select new JsonViewModel()
                                              {
                                                  Id = Guid.NewGuid(),
                                                  Name = wc.WalletName,
                                                  Code = wc.WalletCode,
                                                  Image = wc.Logo,
                                              }).OrderBy(c => c.Code).ToList();

                    keyValuePairs["fiatCurrency"] = fiatSupportedCoins;
                    noofScreens.Remove("fiatCurrency");
                }


                if (noofScreens.Contains("cryptoCurrency"))
                {
                    var cryptoSupportedCoins = walletConfigurations.Where(a => string.Equals(a.CurrencyType, "crypto", StringComparison.OrdinalIgnoreCase))
                                                .GroupBy(wc => wc.WalletCode)
                                                .Select(g => new JsonViewModel
                                                {
                                                    Id = Guid.NewGuid(),
                                                    Name = g.First().WalletName,
                                                    Code = g.Key,
                                                    Image = g.First().Logo,
                                                    Details = g.Select(wc => new JsonDetails
                                                    {
                                                        Name = wc.Network,
                                                        Code = wc.Network,
                                                    }).ToList()
                                                }).ToList();

                    keyValuePairs["cryptoCurrency"] = cryptoSupportedCoins;
                    noofScreens.Remove("cryptoCurrency");
                }

                //Previous Code

                //if (noofScreens.Contains("networks"))
                //{
                //    var cryptoSupportedNetworks = walletConfigurations
                //        .Where(wc => string.Equals(wc.CurrencyType, "crypto", StringComparison.OrdinalIgnoreCase)
                //                  && !string.IsNullOrEmpty(wc.Network))
                //        .GroupBy(wc => wc.Network)
                //        .Select(g => new JsonViewModel
                //        {
                //            Id = Guid.NewGuid(),
                //            Name = g.Key,
                //            Code = g.Key
                //        })
                //        .OrderBy(x => x.Name)
                //        .ToList();

                //    keyValuePairs["networks"] = cryptoSupportedNetworks;
                //    noofScreens.Remove("networks");
                //}

                //Previous Code

                List<AdminSathoshiSweepAddress> adminSweepAddresses =
JsonConvert.DeserializeObject<List<AdminSathoshiSweepAddress>>(CommonConnection.CompanyConfiguration) ?? new List<AdminSathoshiSweepAddress>();
                var sathoshiNetworks = adminSweepAddresses.Where(a => (a.AddressType == "Sathoshi Test" || a.AddressType == "Satoshi Test") && !string.IsNullOrEmpty(a.NetWork))
                .Select(a => new
                {
                    Network = a.NetWork.Trim(),
                    NetworkId = a.NetworkId
                }).Distinct().ToList();
                var networkLookups = sathoshiNetworks
                .Select(n => new JsonViewModel
                {
                    Id = Guid.NewGuid(),
                    Name = n.Network,
                    Code = n.Network,
                }).OrderBy(n => n.Name).ToList();
                keyValuePairs["networks"] = networkLookups;
                noofScreens.Remove("networks");

            }
        }

        public async Task<IQueryable<Address>> Addresses(Guid customerId)
        {
            _logger.Verbose(CommonLoggers.GetAddress_Grid_Execution_Started_In_Service, customerId);
            _logger.Debug(CommonLoggers.Validating_Address_Grid_ExecutionStarted, customerId);

            var data = (
                from address in _commonContext.AddressEntities
                where address.CustomerId == customerId
                      && address.IsDummyAddress == false
                      && address.KycId == null
                orderby address.CreatedDate descending
                select new Address
                {
                    Id = address.Id,
                    FavoriteName = address.FavoriteName,
                    Country = string.IsNullOrWhiteSpace(address.Country) ? null : address.Country,
                    State = string.IsNullOrWhiteSpace(address.State) ? null : address.State,
                    City = string.IsNullOrWhiteSpace(address.City) ? null : address.City,
                    AddressLine1 = string.IsNullOrWhiteSpace(address.AddressLine1) ? null : address.AddressLine1,
                    AddressLine2 = string.IsNullOrWhiteSpace(address.AddressLine2) ? null : address.AddressLine2,
                    PostalCode = string.IsNullOrWhiteSpace(address.PostalCode) ? null : address.PostalCode,
                    //PhoneNumber = address.PhoneNumber,
                    //PhoneCode = address.PhoneCode,
                    //Email = address.Email,
                    IsDefault = address.IsDefault ?? false,
                    //Town = address.Town,
                    AddressType = address.AddressType,
                    CreatedDate = address.CreatedDate ?? DateTime.UtcNow
                }).AsQueryable();

            _logger.Information(CommonLoggers.GetAddress_Grid_Execution_Completed_In_Service, customerId);
            return await Task.FromResult(data);
        }

        public async Task<IQueryable<Address>> CustomerAddresses(Guid id)
        {
            _logger.Verbose(CommonLoggers.Get_CustomerAddresses_Execution_Started, id);
            _logger.Debug(CommonLoggers.Validating_CustomerAddresses, id);
            var data = (from address in _commonContext.AddressEntities
                        where address.CustomerId == id && address.IsDummyAddress == false && address.KycId == null
                        orderby address.CreatedDate descending
                        select new Address
                        {
                            Id = address.Id,
                            FavoriteName = address.FavoriteName,
                            Country = address.Country,
                            State = address.State,
                            City = address.City,
                            AddressLine1 = address.AddressLine1,
                            AddressLine2 = address.AddressLine2,
                            PostalCode = address.PostalCode,
                            //PhoneNumber = address.PhoneNumber != null ? AesEncryptDecrypt.EncryptString(address.PhoneNumber) : null,
                            //PhoneCode = address.PhoneCode != null ? AesEncryptDecrypt.EncryptString(address.PhoneCode) : null,
                            //Email = address.Email != null ? AesEncryptDecrypt.EncryptString(address.Email) : null,
                            IsDefault = address.IsDefault ?? false,
                            //Town = address.Town,
                            AddressType = address.AddressType,
                            CreatedDate = address.CreatedDate ?? DateTime.UtcNow
                        }).AsQueryable();
            _logger.Information(CommonLoggers.Get_AddressGrid_Execution_Sucessfully);
            return await Task.FromResult(data);
        }

        public async Task<Address> AddressDetails(Guid id)
        {
            _logger.Verbose(CommonLoggers.AddressDetailView_Execution_Started, id);
            _logger.Debug(CommonLoggers.Validatiing_Get_AddressDetails_View, id);
            var addressview = await _commonContext.AddressEntities
                                .Where(address => address.Id == id)
                                .OrderByDescending(a => a.CreatedDate)
                                .Select(address => new Address
                                {
                                    Id = address.Id,
                                    FavoriteName = address.FavoriteName,
                                    Country = address.Country,
                                    State = address.State,
                                    City = address.City,
                                    AddressLine1 = address.AddressLine1,
                                    AddressLine2 = address.AddressLine2,
                                    PostalCode = address.PostalCode,
                                    //PhoneNumber = address.PhoneNumber,
                                    //PhoneCode = address.PhoneCode,
                                    //Email = address.Email,
                                    IsDefault = address.IsDefault ?? false,
                                    AddressType = address.AddressType,
                                    //Town = address.Town
                                }).FirstOrDefaultAsync();
            if (addressview == null)
                throw new DomainException($"Address with ID {id} was not found.");
            EncryptUserPersonalProfile(addressview);
            _logger.Information(CommonLoggers.AddressDetailView_Execution_Completed, id);
            return addressview;
        }
        private static void EncryptUserPersonalProfile(Address personal)
        {
            if (personal == null)
                return;
            //personal.Email = personal.Email != null ? AesEncryptDecrypt.EncryptString(personal.Email) : null;
            //personal.PhoneCode = personal.PhoneCode != null ? AesEncryptDecrypt.EncryptString(personal.PhoneCode) : null;
            //personal.PhoneNumber = personal.PhoneNumber != null ? AesEncryptDecrypt.EncryptString(personal.PhoneNumber) : null;
            personal.PostalCode = personal.PostalCode != null ? AesEncryptDecrypt.EncryptString(personal.PostalCode) : null;
        }

        public async Task<string> CustomerAddressSave(Guid customerId, Address addressVm)
        {
            _logger.Verbose(CommonLoggers.Customer_AddressSave_Execution_Started_In_Service, customerId, addressVm);
            _logger.Debug(CommonLoggers.Validating_CustomerAddressSave_ForCustomerId, customerId, addressVm);
            DecryptAddress(addressVm);

            //  await ValidatePhoneNumberAsync(addressVm.PhoneCode, addressVm.PhoneNumber);

            var customerData = await _commonContext.CustomerEntities.Where(a => a.Id == customerId).FirstOrDefaultAsync();
            if (customerData != null)
            {
                _logger.Information(LoggerMessages.AddressSaveExecutionStarted, addressVm);
                var existingAddresses = await _commonContext.AddressEntities.Where(x => x.CustomerId == customerId && x.IsDefault == true).ToListAsync();
                if (existingAddresses.Count == 0 && !addressVm.IsDefault)
                {
                    throw new DomainException(CommonConstants.Atleast_one_address_mustbe_the_default_address);
                }
                if (_commonContext.AddressEntities.Any(a => a.CustomerId == customerId && a.FavoriteName == addressVm.FavoriteName))
                {
                    throw new DomainException(CommonConstants.Favorite_name__already_exists);
                }
                if (addressVm.IsDefault)
                {
                    await SaveAddessIsDefault(customerId, addressVm);
                    await SaveAddress(addressVm, customerId);
                }
                else
                {
                    await SaveAddress(addressVm, customerId);
                }
                await _commonContext.SaveChangesAsync();
                _ = Task.Run(() => _auditlogInfo.AuditlogEvent(customerData.Id, CommonConstants.Address, addressVm.Metadata ?? string.Empty, _logger, _configuration));
            }
            else
            {
                throw new DomainException(CommonConstants.Customer_data_not_found_Please_provide_valid_customer_information);
            }
            _logger.Information(LoggerMessages.AddressSaveSucessfully, addressVm);
            return CommonConstants.InsertedSuccessfully;
        }


        private async Task ValidatePhoneNumberAsync(string phoneCode, string phoneNumber)
        {

            var countryIsoTwo = await _commonContext.CountryEntity.Where(x => x.MobileCode == phoneCode).Select(x => x.IsoTwo).FirstOrDefaultAsync();


            if (!string.IsNullOrEmpty(countryIsoTwo))
            {
                if (!PhoneNumberUtils.IsValid(countryIsoTwo, phoneNumber ?? string.Empty))
                {
                    throw new DomainException(CommonConstants.Invalidphonenumber);
                }
            }
        }



        public async Task<string> UpdateCustomerAddress(Guid customerId, Address updateAddress)
        {
            _logger.Verbose(CommonLoggers.Customer_AddressSave_Execution_Started_In_Service, customerId, updateAddress);
            _logger.Debug(CommonLoggers.Validating_CustomerAddressSave_ForCustomerId, customerId, updateAddress);
            DecryptAddress(updateAddress);
            _logger.Information(LoggerMessages.CustomerAddressUpdateExecutionStarted, updateAddress);

            // await ValidatePhoneNumberAsync(updateAddress.PhoneCode, updateAddress.PhoneNumber);
            var existingAddresses = await _commonContext.AddressEntities.Where(x => x.CustomerId == customerId && x.IsDefault == true && x.Id != updateAddress.Id).ToListAsync();

            if (existingAddresses.Count == 0 && !updateAddress.IsDefault)
            {
                throw new DomainException(CommonConstants.Atleast_one_address_mustbe_the_default_address);
            }
            if (_commonContext.AddressEntities.Any(a => a.CustomerId == customerId && a.FavoriteName == updateAddress.FavoriteName && a.KycId == null && a.Id != updateAddress.Id))
            {
                throw new DomainException(CommonConstants.Favorite_name__already_exists);
            }
            if (updateAddress.IsDefault)
            {
                await UpdateAddessIsDefault(customerId);
            }
            UpdateAddress(updateAddress, customerId);
            await _commonContext.SaveChangesAsync();

            _logger.Information(CommonLoggers.Customer_Address_Updated_Sucessfully, updateAddress);
            return CommonConstants.UpdatedSuccessfully;
        }

        public void UpdateAddress(Address updateaddressVm, Guid customerId)
        {
            AddressEntity? existingAddress = _commonContext.AddressEntities.FirstOrDefault(a => a.Id == updateaddressVm.Id);
            if (existingAddress != null)
            {
                FillAddressEntityToModel(updateaddressVm, existingAddress, customerId);
            }
            else
            {
                throw new DomainException(CommonConstants.Address_Doesnot_Exist);
            }
        }




        //public async Task<List<Notification>> Notifications(Guid customerId, int pageSize, int pageNo, string? search, string notificationType)
        //{
        //    var normalizedSearch = search?.Trim().ToLower();
        //    var normalizedType = notificationType?.Trim().ToLower();

        //    var notifications = await _commonContext.NotificationEntities
        //        .Where(n => (customerId == Guid.Empty || n.CustomerId == customerId) &&
        //            (string.IsNullOrEmpty(normalizedSearch) ||
        //                normalizedSearch == "all" ||
        //                (!string.IsNullOrEmpty(n.Message) && n.Message.ToLower().Contains(normalizedSearch)) ||
        //                (!string.IsNullOrEmpty(n.Action) && n.Action.ToLower().Contains(normalizedSearch))) && (
        //                normalizedType == "admin"
        //                    ? n.NotificationType != null && n.NotificationType.ToLower() == "admin"
        //                    : (n.NotificationType == null || n.NotificationType.ToLower() == normalizedType)))
        //        .OrderByDescending(n => n.NotifiedDate)
        //        .Skip((pageNo - 1) * pageSize)
        //        .Take(pageSize)
        //        .Select(n => new Notification
        //        {
        //            Id = n.Id,
        //            Date = n.NotifiedDate,
        //            Message = n.Message,
        //            Action = n.Action
        //        }).DistinctBy(n => n.Id).ToListAsync();

        //    _logger.Information(LoggerMessages.GetNotoificationsExecutionCompletedInService);
        //    return notifications;
        //}

        public async Task<List<Notification>> Notifications(Guid customerId, int pageSize, int pageNo, string? search, string notificationType)
        {
            var normalizedSearch = search?.Trim().ToLower();
            var normalizedType = notificationType?.Trim().ToLower();
            var query = _commonContext.NotificationEntities.Where(n => (customerId == Guid.Empty || n.CustomerId == customerId) &&
                    (string.IsNullOrEmpty(normalizedSearch) || normalizedSearch == "all" ||
                     (!string.IsNullOrEmpty(n.Message) && n.Message.ToLower().Contains(normalizedSearch)) ||
                     (!string.IsNullOrEmpty(n.Action) && n.Action.ToLower().Contains(normalizedSearch))) &&
                    (normalizedType == "admin" ? n.NotificationType != null && n.NotificationType.ToLower() == "admin" : (!string.IsNullOrEmpty(n.NotificationType) ? n.NotificationType.ToLower() == normalizedType.ToLower() : true)))
                .OrderByDescending(n => n.NotifiedDate)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .Select(n => new Notification
                {
                    Id = n.Id,
                    Date = n.NotifiedDate,
                    Message = n.Message,
                    Action = n.Action
                })
                .ToList();

            _logger.Information(LoggerMessages.GetNotoificationsExecutionCompletedInService);
            return query;
        }


        public async Task SaveUserToken(Token token, Guid customerId)
        {
            _logger.Information(LoggerMessages.SaveUserTokenExecutionStartedInService, token);
            bool userTokenExists = await _commonContext.UserTokenEntities.AnyAsync(x => x.CustomerId == customerId && x.TokenId == token.Value);
            if (!userTokenExists)
            {
                var userToken = new UserTokenEntity
                {
                    Id = Guid.NewGuid(),
                    CustomerId = customerId,
                    AppName = CommonConstants.Cards,
                    TokenId = token.Value,
                    CreatedDate = DateTime.UtcNow
                };
                _commonContext.UserTokenEntities.Add(userToken);
                await _commonContext.SaveChangesAsync();
                _logger.Information(LoggerMessages.SaveUserTokenExecutionCompleted);
            }
        }

        public async Task DeleteUserToken(Token token, Guid customerId)
        {
            _logger.Information(LoggerMessages.DeleteUserTokenExecutionStartedInService, token);
            var userToken = _commonContext.UserTokenEntities.Where(x => x.CustomerId == customerId && x.TokenId == token.Value).FirstOrDefault();
            if (userToken != null)
            {
                _commonContext.UserTokenEntities.Remove(userToken);
                await _commonContext.SaveChangesAsync();
            }
            _logger.Information(LoggerMessages.DeleteUserTokenExecutionCompleted);
        }

        public async Task UpdateReadCount(Guid customerId, string notificationType)
        {
            _logger.Information(LoggerMessages.UpdateReadCountExecutionStartedInService);
            var normalizedType = notificationType?.Trim().ToLower();

            var notificationsList = _commonContext.NotificationEntities.Where(x => (customerId == Guid.Empty || x.CustomerId == customerId) && (
                        normalizedType == "admin"
                            ? x.NotificationType != null && x.NotificationType.ToLower() == "admin"
                            : (x.NotificationType == null || x.NotificationType.ToLower() == normalizedType))).ToList();

            if (notificationsList.Count > 0)
            {
                foreach (var notification in notificationsList)
                {
                    notification.IsRead = true;
                    notification.ReadDate = DateTime.UtcNow;
                    _commonContext.Update(notification);
                }
                await _commonContext.SaveChangesAsync();
                _logger.Information(LoggerMessages.UpdateReadCountExecutionCompleted);
            }
        }

        public async Task<string> CreateFiatPayee(PayeeFiat payeeFiat, Guid customerId)
        {
            _logger.Verbose(CommonLoggers.CreateFiatPayeeCalledInService, payeeFiat, customerId);
            DecryptFiatPayee(payeeFiat);
            _logger.Information(LoggerMessages.PayeetSaveExecutionStarted, payeeFiat);
            await PayeeValdations(payeeFiat, customerId);

            var customer = await _commonContext.CustomerEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();
            if (customer == null)
                throw new Exception("Customer not found");
            var payees = await _commonContext.payeeEntities.Where(x => x.Id == payeeFiat.Id).FirstOrDefaultAsync();
            if (payees == null)
            {
                PayeeEntity payee = new PayeeEntity();
                payee = await InsertPayeeEntity(payeeFiat, payee, payeeFiat.StableCoinPayout, customerId);
                _logger.Information(LoggerMessages.PayeetSaveExecutionCompleted);

                _commonContext.payeeEntities.Add(payee);
                await _commonContext.SaveChangesAsync();
                _ = Task.Run(() => _auditlogInfo.AuditlogEvent(customer.Id, CommonConstants.PayeeFiat, payeeFiat.Metadata ?? string.Empty, _logger, _configuration));

                string notificationMessage = string.Empty;
                string status = payee.WhiteListState?.ToLowerInvariant();

                var approvalConfig = JsonConvert.DeserializeObject<TransactionApprovalProcessConfig>(CommonConnection.AdminTransactionApprovals);

                if (approvalConfig.Payee_Fiat_Requires_Admin_Approval)
                {
                    if (payee.WhiteListState.ToLower() == "submitted" && CommonConnection.IsAddressBook == true)
                    {
                        Nofitications.SendNofitications(payee.CustomerId!.Value, "Address Book Submitted", $"Your {payee.CurrencyType} address book has been {payee.WhiteListState} successfully.", CommonConstants.Exchange, "Customer");
                    }
                    else
                    {
                        Nofitications.SendNofitications(payee.CustomerId!.Value, "Payee Submitted", $"Your {payee.CurrencyType} payee has been {payee.WhiteListState} successfully.", CommonConstants.Exchange, "Customer");
                    }

                    var currency = payee.WalletCode?.Trim().ToUpper();
                    var templates = await _commonContext.templateEntities.ToListAsync();
                    //var exactTemplate = templates.FirstOrDefault(t => t.Type.Trim().ToUpper() == currency);

                    // var template = exactTemplate ?? templates.FirstOrDefault(t => t.Type.Trim().ToUpper() == "ALL");
                    var exactTemplate = templates.FirstOrDefault(t => !string.IsNullOrEmpty(t.Type) && t.Type.Trim().ToUpper() == currency);
                    var template = exactTemplate ?? templates.FirstOrDefault(t => !string.IsNullOrEmpty(t.Type) && t.Type.Trim().ToUpper() == "ALL");
                    if (template != null)
                    {
                        EmailNotifications.NotificationServiceBus(payee.Id, payee.CustomerId.Value, "Payee Fiat", "Payee Fiat", "Submitted", _configuration, _logger);
                    }
                    else
                    {
                        EmailNotifications.NotificationServiceBus(payee.Id, payee.CustomerId.Value, "Payee Fiat", "Payee Fiat", "Submitted", _configuration, _logger);
                    }

                }
                else
                {
                    payee.WhiteListState = "Approved";
                    _commonContext.SaveChanges();

                    if (payee.WhiteListState.ToLower() == "approved" && CommonConnection.IsAddressBook == true)
                    {
                        Nofitications.SendNofitications(payee.CustomerId!.Value, "Address Book Approved",
                     $"Your {payee.CurrencyType} address book has been {payee.WhiteListState} successfully.", CommonConstants.Exchange);
                        EmailNotifications.NotificationServiceBus(payee.Id, payee.CustomerId.Value, "Payee Fiat", "Payee Fiat", "Approved", _configuration, _logger);
                    }
                    else
                    {
                        Nofitications.SendNofitications(payee.CustomerId!.Value, "Payee Approved",
                      $"Your {payee.CurrencyType} payee has been {payee.WhiteListState} successfully.", CommonConstants.Exchange);

                        EmailNotifications.NotificationServiceBus(payee.Id, payee.CustomerId.Value, "Payee Fiat", "Payee Fiat", "Approved", _configuration, _logger);
                    }

                    var providerList = CommonConnection.PayeeProviders?.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(p => p.Trim()).ToList() ?? new List<string>();
                    var bankProducts = await _commonContext.productsEntities.Where(p => p.AppName.ToUpper() == "BANKS" && p.Type.ToUpper() == "BANKFIAT").ToListAsync();

                    var supportedcurrecnices = bankProducts.Select(a => a.Name).ToList();
                    //providerList = _commonContext.productsEntities.Where(p => !string.IsNullOrEmpty(p.Provider)).SelectMany(p => p.Provider.Split(',', StringSplitOptions.RemoveEmptyEntries)).Select(p => p.Trim()).Distinct().ToList();
                    providerList = _commonContext.productsEntities.Where(p => !string.IsNullOrEmpty(p.Provider)).AsEnumerable()
                        .SelectMany(p => p.Provider.Split(',', StringSplitOptions.RemoveEmptyEntries)).Select(p => p.Trim()).Distinct().ToList();

                    if (providerList.Count > 0)
                    {

                        foreach (var provider in providerList)
                        {
                            if (provider == "FiatRepublic")
                            {
                                var customerWallet = await _commonContext.CustomerWalletEntities
                                    .FirstOrDefaultAsync(a => a.CustomerId == customer.Id
                                        && a.Type.ToLower() == "banks"
                                        && a.Currency == payee.WalletCode
                                        && a.BankReferenceId != null
                                        && a.BankStatus.ToLower() == "approved");

                                var payeeAccountType = bankProducts.Where(a => a.Name.ToUpper() == payee.WalletCode.ToUpper()).Select(a => a.PayeeAccountTypes).FirstOrDefault();
                                if (customerWallet != null && payee.AddressType.ToUpper() == payeeAccountType.ToUpper())
                                {
                                    var countries = await _commonContext.CountryEntity
                                        .Where(x => x.Name == payee.Country || x.Name == payee.BankCountry)
                                        .ToListAsync();

                                    var payeeCountryIso = countries.FirstOrDefault(x => x.Name == payee.Country)?.IsoTwo;
                                    var payeeCountry = payeeCountryIso;
                                    var bankCountryIso = countries.FirstOrDefault(x => x.Name == payee.BankCountry)?.IsoTwo;
                                    var payeeBankCountry = bankCountryIso;

                                    string payload = await BuildFiatRepublicPayeeSaveRequest(payeeFiat, customer, payee, customerWallet, payeeCountry, payeeBankCountry);
                                    RestResponse response = IntegrationPost(payload, "bank/createpayee");
                                    string jsonString = response.Content;
                                    var result = JsonConvert.DeserializeObject<KrakenResponse>(jsonString);

                                    if (response.IsSuccessful && result.id != null)
                                    {
                                        await InsertPayeeAccountDetailsToEntity(payee, payload, result.id,
                                            CommonConstants.PayeeSubmitted, "Submitted", null);
                                    }
                                    else
                                    {
                                        await InsertPayeeAccountDetailsToEntity(payee, payload, null,
                                        CommonConstants.UnableToProcessPayeeRequest,
                                            "Rejected", JsonConvert.SerializeObject(result));
                                    }
                                }
                                else if (supportedcurrecnices.Contains(payee.WalletCode))
                                {
                                    await InsertPayeeAccountDetailsToEntity(payee, null, null,
                                       CommonConstants.ThisPayeeIsNotEligibleForFiatBankWithdrawalsBecauseYouDoNotHaveAnAccount,
                                        null, null);
                                }
                            }
                            else if (provider == "Mesta")
                            {
                                await HandleMestaAsync(payee, customer);
                            }
                            #region Avenia
                            else if (provider == "Avenia")
                            {
                                await HandleAveniaAsync(payee, customer);
                            }
                            #endregion Avenia
                        }
                    }
                }

            }

            _logger.Information(CommonLoggers.PayeetSaveExecutionCompleted, payeeFiat, customerId);
            return CommonConstants.PayeeSavedSucessFully;
        }


        private async Task InsertMestaPayeeAccountDetailsToEntity(PayeeEntity payee, MestaProfileData? payload, string id, string remarks, string state, string failedResponse)
        {
            PayeeAccountsDetailsEntity payeeDetails = new PayeeAccountsDetailsEntity();

            payeeDetails.Id = Guid.NewGuid();
            payeeDetails.TypeId = payee.Id;
            payeeDetails.ModuleName = "Payments";
            payeeDetails.ProviderName = "Mesta";
            payeeDetails.ProviderRequestJson = JsonConvert.SerializeObject(payload);
            payeeDetails.ProviderStatus = state;
            payeeDetails.ProviderRefId = id;
            payeeDetails.CreatedDate = DateTime.UtcNow;
            payeeDetails.Remarks = remarks;
            payeeDetails.FailedRemarks = failedResponse;
            _commonContext.payeeAccountsDetailsEntities.Add(payeeDetails);
            await _commonContext.SaveChangesAsync();
        }


        private async Task UpdateMestaPayeeAccountDetailsToEntity(PayeeAccountsDetailsEntity payeeDetails, MestaProfileData? payload, string id, string remarks, string state, string failedResponse)
        {
            //payeeDetails.TypeId = payee.Id;
            // payeeDetails.ProviderName = "Mesta";
            //payeeDetails.ModuleName = "Payments";
            payeeDetails.ProviderStatus = state;
            payeeDetails.CreatedDate = DateTime.UtcNow;
            payeeDetails.ModifiedDate = DateTime.UtcNow;
            payeeDetails.Remarks = remarks;
            _commonContext.payeeAccountsDetailsEntities.Update(payeeDetails);
            await _commonContext.SaveChangesAsync();
        }
        private async Task InsertPayeeAccountDetailsToEntity(PayeeEntity payee, string payload, string id, string remarks, string state, string failedResponse)
        {
            PayeeAccountsDetailsEntity payeeDetails = new PayeeAccountsDetailsEntity();

            payeeDetails.Id = Guid.NewGuid();
            payeeDetails.TypeId = payee.Id;
            payeeDetails.ModuleName = "Banks";
            payeeDetails.ProviderName = "FiatRepublic";
            payeeDetails.ProviderRequestJson = payload;
            payeeDetails.ProviderStatus = state;
            payeeDetails.ProviderRefId = id;
            payeeDetails.CreatedDate = DateTime.UtcNow;
            payeeDetails.Remarks = remarks;
            payeeDetails.FailedRemarks = failedResponse;
            _commonContext.payeeAccountsDetailsEntities.Add(payeeDetails);
            await _commonContext.SaveChangesAsync();
        }
        private async Task InsertPayoutPayeeAccountDetailsToEntity(PayeeEntity payee, string? payload, string id, string remarks, string state, string failedResponse)
        {
            PayeeAccountsDetailsEntity payeeDetails = new PayeeAccountsDetailsEntity();

            payeeDetails.Id = Guid.NewGuid();
            payeeDetails.TypeId = payee.Id;
            payeeDetails.ModuleName = "Payments";
            payeeDetails.ProviderName = "EasyLink";
            payeeDetails.ProviderRequestJson = JsonConvert.SerializeObject(payload);
            payeeDetails.ProviderStatus = state;
            payeeDetails.ProviderRefId = id;
            payeeDetails.CreatedDate = DateTime.UtcNow;
            payeeDetails.Remarks = remarks;
            payeeDetails.FailedRemarks = failedResponse;
            _commonContext.payeeAccountsDetailsEntities.Add(payeeDetails);
            await _commonContext.SaveChangesAsync();
        }
        private static async Task<string> BuildFiatRepublicPayeeRequest(PayeeState payeeFiat, CustomerEntity? customer, PayeeEntity payee, CustomerWallet customerWallet, string country, string bankCountry)
        {
            FiatRepublicPayee fapayee = new FiatRepublicPayee
            {
                name = (payee.AccountType.ToLower() == "business" && payee.FirstName != null) ? payee.FirstName.Trim() : payee.FirstName + " " + payee.LastName,
                endUserId = customerWallet.BankReferenceId,
                currency = payee.WalletCode,
                type = customer.AccountType,
                //dob = payee.DateOfBirth.HasValue ? payee.DateOfBirth.Value.ToString("yyyy-MM-dd") : customer.DOB.Value.ToString("yyyy-MM-dd"),
                //abaRouteCodes = payeeFiat.PaymentInfo.GetValueOrDefault("routeNumber") ?? string.Empty,
                abaRouteCodes = payee.SwiftRouteBICNumber ?? string.Empty,
                address = new PayeeAddress
                {
                    line1 = payee.City + ", " + payee.State + ", " + payee.Address + ", " + payee.Country + ", " + payee.PostalCode,
                    city = payee.City,
                    postalCode = payee.PostalCode,
                    country = country,
                    state = payee.State
                },
                bankDetails = new BankDetails
                {
                    accountNumber = payee.AccNoorWalletAddress ?? string.Empty,
                    iban = null,
                    bic = payee.BIC ?? string.Empty,
                    bankName = payee.BankName ?? string.Empty,
                    bankAddressLine1 = payee.BankAddress ?? string.Empty,
                    bankAddressCity = payee.BankCity ?? string.Empty,
                    bankAddressCountry = bankCountry ?? string.Empty,
                    bankAddressPostalCode = payee.BankPostalCode ?? string.Empty,
                    accountType = payee.PaymentAccountType ?? string.Empty
                }
            };
            string payload = JsonConvert.SerializeObject(fapayee);
            return payload;
        }



        private static async Task<string> BuildFiatRepublicPayeeSaveRequest(PayeeFiat payeeFiat, CustomerEntity? customer, PayeeEntity payee, CustomerWallet customerWallet, string country, string bankCountry)
        {
            FiatRepublicPayee fapayee = new FiatRepublicPayee
            {
                name = (payee.AccountType.ToLower() == "business" && payee.FirstName != null) ? payee.FirstName.Trim() : payee.FirstName + " " + payee.LastName,
                endUserId = customerWallet.BankReferenceId,
                currency = payee.WalletCode,
                type = customer.AccountType,
                //dob = payee.DateOfBirth.HasValue ? payee.DateOfBirth.Value.ToString("yyyy-MM-dd") : customer.DOB.Value.ToString("yyyy-MM-dd"),
                //abaRouteCodes = payeeFiat.PaymentInfo.GetValueOrDefault("routeNumber") ?? string.Empty,
                abaRouteCodes = payee.SwiftRouteBICNumber ?? string.Empty,
                address = new PayeeAddress
                {
                    line1 = payee.City + ", " + payee.State + ", " + payee.Address + ", " + payee.Country + ", " + payee.PostalCode,
                    city = payee.City,
                    postalCode = payee.PostalCode,
                    country = country,
                    state = payee.State
                },
                bankDetails = new BankDetails
                {
                    accountNumber = payee.AccNoorWalletAddress ?? string.Empty,
                    iban = null,
                    bic = payee.BIC ?? string.Empty,
                    bankName = payee.BankName ?? string.Empty,
                    bankAddressLine1 = payee.BankAddress ?? string.Empty,
                    bankAddressCity = payee.BankCity ?? string.Empty,
                    bankAddressCountry = bankCountry ?? string.Empty,
                    bankAddressPostalCode = payee.BankPostalCode ?? string.Empty,
                    accountType = payee.PaymentAccountType ?? string.Empty
                }
            };
            string payload = JsonConvert.SerializeObject(fapayee);
            return payload;
        }

        private static RestResponse IntegrationPost(string payload, string method)
        {
            RestClient client = new RestClient($"{CommonConnection.IntegrationURL}{method}");
            RestRequest request = new RestRequest();
            request.Method = Method.Post;
            request.AddHeader("Content-Type", "application/json");
            request.AddParameter("application/json", payload, ParameterType.RequestBody);
            var response = client.Execute(request);
            return response;
        }

        private async Task<MestaProfileData?> MestaProvider(string? bankNameFromPaymentInfo, string? mestaBankNameCode, PayeeEntity payeeFiat)
        {
            var createBenificiaryDto = new CreateBenificiaryDto();

            var payeeData = await FillPayeeStateCountryMobileCodes(payeeFiat, mestaBankNameCode);
            var response = await _mestaProviderService.CreateBenificiary(createBenificiaryDto, payeeData);

            if (!string.IsNullOrWhiteSpace(response?.taskId))
                payeeFiat.BeneficiaryId = Guid.Parse(response.taskId);

            return response;
        }


        private static void DecryptFiatPayee(PayeeFiat payeeFiat)
        {
            //payeeFiat.FirstName = payeeFiat.FirstName != null ? AesEncryptDecrypt.DecryptString(payeeFiat.FirstName) : null;
            //payeeFiat.LastName = payeeFiat.LastName != null ? AesEncryptDecrypt.DecryptString(payeeFiat.LastName) : null;
            //payeeFiat.Email = payeeFiat.Email != null ? AesEncryptDecrypt.DecryptString(payeeFiat.Email) : null;
            //payeeFiat.PhoneNumber = payeeFiat.PhoneNumber != null ? AesEncryptDecrypt.DecryptString(payeeFiat.PhoneNumber) : null;
            //payeeFiat.PhoneCode = payeeFiat.PhoneCode != null ? AesEncryptDecrypt.DecryptString(payeeFiat.PhoneCode) : null;
            ////payeeFiat.IBAN = payeeFiat.IBAN != null ? AesEncryptDecrypt.DecryptString(payeeFiat.IBAN) : null;
            //payeeFiat.PostalCode = payeeFiat.PostalCode != null ? AesEncryptDecrypt.DecryptString(payeeFiat.PostalCode) : null;
            //payeeFiat.DocumentNumber = payeeFiat.DocumentNumber != null ? AesEncryptDecrypt.DecryptString(payeeFiat.DocumentNumber) : null;

            static string? D(string? v) => string.IsNullOrWhiteSpace(v) ? v : AesEncryptDecrypt.DecryptString(v);
            payeeFiat.FirstName = D(payeeFiat.FirstName);
            payeeFiat.LastName = D(payeeFiat.LastName);
            payeeFiat.Email = D(payeeFiat.Email);
            payeeFiat.PhoneNumber = D(payeeFiat.PhoneNumber);
            payeeFiat.PhoneCode = D(payeeFiat.PhoneCode);
            payeeFiat.PostalCode = D(payeeFiat.PostalCode);
            payeeFiat.DocumentNumber = D(payeeFiat.DocumentNumber);
        }

        public async Task<IQueryable<PayeesList>> CustomerPayees(Guid customerId)
        {
            try
            {
                _logger.Verbose(CommonLoggers.CustomerPayeesCalledInService, customerId);
                _logger.Debug(CommonLoggers.RetrievingCustomerPayeesInService, customerId);
                var payeeData = await (from address in _commonContext.payeeEntities
                                       join customer in _commonContext.CustomerEntities on address.CustomerId equals customer.Id
                                       where customer.Id == customerId
                                       select new
                                       {
                                           Address = address,
                                           CustomerName = customer.FullName
                                       })
                                       .OrderByDescending(a => a.Address.CreatedDate)
                                       .ToListAsync();

                var payeeList = payeeData.Select(a => new PayeesList
                {
                    Id = a.Address.Id,
                    Name = a.CustomerName,
                    FavouriteName = a.Address.FavouriteName,
                    Type = a.Address.CurrencyType,
                    Currency = a.Address.WalletCode,
                    WhiteListStatus = a.Address.WhiteListState,
                    CreatedDate = a.Address.CreatedDate,
                    //Walletaddress =
                    //    string.Equals(a.Address.WalletCode, CommonConstants.EUR, StringComparison.OrdinalIgnoreCase) ||
                    //    (string.Equals(a.Address.WalletCode, CommonConstants.GBP, StringComparison.OrdinalIgnoreCase) &&
                    //     string.Equals(a.Address.TransferType ?? string.Empty, CommonConstants.international, StringComparison.OrdinalIgnoreCase))
                    //        ? a.Address.SwiftRouteBICNumber
                    //        : a.Address.AccNoorWalletAddress,
                    Walletaddress =
a.Address.CurrencyType.Equals("crypto", StringComparison.OrdinalIgnoreCase)
? (
!string.IsNullOrEmpty(a.Address.SwiftRouteBICNumber) ? a.Address.SwiftRouteBICNumber :
!string.IsNullOrEmpty(a.Address.IBAN) ? a.Address.IBAN :
a.Address.AccNoorWalletAddress
)
: (
!string.IsNullOrEmpty(a.Address.IBAN) ? a.Address.IBAN :
a.Address.AccNoorWalletAddress
),
                    RejectReason = a.Address.RejectReason,
                    Network = a.Address.CurrencyType == "Crypto"
? a.Address.Network
: (!string.IsNullOrWhiteSpace(a.Address.SwiftRouteBICNumber)
    ? a.Address.SwiftRouteBICNumber
    : a.Address.BIC),
                    BankName = a.Address.BankName,
                    AMLStatus = a.Address.AMLStatus,
                    Riskscore = a.Address.Riskscore,
                    RiskScoreProvider = a.Address.AMLProvider,
                    RoutingNumber = GetRoutingNumber(a.Address),
                }).AsQueryable();

                _logger.Information(CommonLoggers.CustomerPayeesExecutionCompletedSucessFully, customerId);

                return payeeList;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in CustomerPayees for customerId {CustomerId}", customerId);
                throw;
            }
        }


        public async Task<string> UpdateFiatPayee(PayeeFiat payeeFiat, Guid customerId)
        {
            _logger.Verbose(CommonLoggers.UpdateFiatPayeeCalledInService, payeeFiat, customerId);
            _logger.Debug(CommonLoggers.ValidatingUpdateFiatPayeeInService, payeeFiat, customerId);
            DecryptUpdateFiatPayee(payeeFiat);
            string? bankNameFromPaymentInfo = null;
            string? mestabankNameCode = null;
            await PayeeValdations(payeeFiat, customerId);
            var customer = await _commonContext.CustomerEntities.Where(a => a.Id == customerId).FirstOrDefaultAsync();
            var payeess = await _commonContext.payeeEntities.Where(x => x.Id == payeeFiat.Id).FirstOrDefaultAsync();
            var payeeDetails = await _commonContext.payeeAccountsDetailsEntities.Where(x => x.TypeId == payeeFiat.Id && x.ProviderName == "Avenia").FirstOrDefaultAsync();
            if (payeess != null)
            {
                UpdatePayeeEntity(payeeFiat, payeess, payeeFiat.StableCoinPayout);
                _logger.Information(LoggerMessages.PayeeFiatUpdateExecutionSucessFully);
                await _commonContext.SaveChangesAsync();
                string notificationMessage = string.Empty;
                string status = payeess.WhiteListState?.ToLowerInvariant();

                if (payeess.WhiteListState.ToLower() == "submitted" && CommonConnection.IsAddressBook == true)
                {
                    Nofitications.SendNofitications(payeess.CustomerId!.Value, "Address Book Submitted", $"Your {payeess.CurrencyType} address book has been {payeess.WhiteListState} successfully.", CommonConstants.Exchange, "Customer");
                    EmailNotifications.NotificationServiceBus(payeess.Id, payeess.CustomerId.Value, "Payee Fiat", "Payee Fiat", "Submitted", _configuration, _logger);
                }
                else
                {
                    Nofitications.SendNofitications(payeess.CustomerId!.Value, "Payee Submitted", $"Your {payeess.CurrencyType} payee has been {payeess.WhiteListState} successfully.", CommonConstants.Exchange, "Customer");
                    EmailNotifications.NotificationServiceBus(payeess.Id, payeess.CustomerId.Value, "Payee Fiat", "Payee Fiat", "Submitted", _configuration, _logger);
                }
                if (payeess.WhiteListState.ToLower() == "approved" && payeess.StableCoinPayout == true)
                {
                    if (payeeDetails.ProviderName == "Mesta")
                    {
                        await HandleMestaAsync(payeess, customer);
                    }
                    else if (payeeDetails.ProviderName == "Avenia")
                    {
                        await HandleAveniaAsync(payeess, customer);
                    }

                }
                if (payeess.WhiteListState.ToLower() == "approved" && CommonConnection.IsAddressBook == true)
                {
                    Nofitications.SendNofitications(payeess.CustomerId!.Value, "Address Book Approved",
                    $"Your {payeess.CurrencyType} address book has been {payeess.WhiteListState} successfully.", CommonConstants.Exchange, "Customer");
                    EmailNotifications.NotificationServiceBus(payeess.Id, payeess.CustomerId.Value, "Payee Fiat", "Payee Fiat", "Approved", _configuration, _logger);
                }
                else
                {
                    Nofitications.SendNofitications(payeess.CustomerId!.Value, "Payee Approved",
                  $"Your {payeess.CurrencyType} payee has been {payeess.WhiteListState} successfully.", CommonConstants.Exchange, "Customer");
                    EmailNotifications.NotificationServiceBus(payeess.Id, payeess.CustomerId.Value, "Payee Fiat", "Payee Fiat", "Approved", _configuration, _logger);
                }
            }
            else
            {
                _logger.Warning(CommonLoggers.InvalidFiatPayeeInService, payeeFiat, customerId);
                throw new DomainException(CommonConstants.PayeeDoesNotExist);
            }


            _logger.Information(CommonLoggers.UpdateFiatPayeeExecutionCompleted, payeeFiat, customerId);
            return CommonConstants.PayeeUpdatedSucessFully;

        }
        public async Task<PayeeFiat> PayeeFiatView(Guid payeeId, string? appName = null)
        {
            _logger.Information(LoggerMessages.PayeesViewExecutionStarted);
            var payee = await GetPayeesView(payeeId);
            if (payee == null)
                throw new DomainException("Payee not found.");
            return payee;
        }
        private async Task<PayeeFiat?> GetPayeesView(Guid payeeId)
        {
            _logger.Verbose(CommonLoggers.GetPayeesCalledInService, payeeId);
            _logger.Debug(CommonLoggers.RetrievingPayeesInService, payeeId);
            var payeeEntity = await _commonContext.payeeEntities.Where(x => x.Id == payeeId).FirstOrDefaultAsync();
            var providerStatuses = await _commonContext.payeeAccountsDetailsEntities.Where(x => x.TypeId == payeeId).Select(x => x.ProviderStatus.ToLower()).ToListAsync();
            bool isEditable = providerStatuses.All(s => s == "rejected") ? true : false;
            if (payeeEntity != null)
            {
                return MapToPayeeView(payeeEntity, isEditable);
            }
            _logger.Information(CommonLoggers.GetPayeesExecutionCompletedInService, payeeId);
            return null;
        }
        private static PayeeFiat MapToPayeeView(PayeeEntity data, bool isEditable)
        {
            Dictionary<string, string>? formattedPaymentInfo = null;

            if (!string.IsNullOrWhiteSpace(data.PaymentInfo))
            {
                var rawPaymentInfo = JsonConvert.DeserializeObject<Dictionary<string, string>>(data.PaymentInfo);
                var encrypted = EncryptPaymentInfoAccountNumber(rawPaymentInfo!);

                formattedPaymentInfo = encrypted?.Where(kvp => !string.IsNullOrWhiteSpace(kvp.Value)).ToDictionary(kvp => ToCamelCaseKey(kvp.Key), kvp => kvp.Value!);
            }

            return new PayeeFiat
            {
                Id = data.Id,
                CustomerId = data.CustomerId,
                FavouriteName = data.FavouriteName,
                TransferType = data.TransferType,
                FirstName = data.FirstName,
                LastName = data.LastName,
                MiddleName = data.MiddleName,
                FullName = data.FirstName + " " + data.MiddleName + " " + data.LastName,
                //BirthDate = data.DateOfBirth,
                DateOfBirth = data.DateOfBirth.ToString(),
                Email = data.Email != null ? AesEncryptDecrypt.EncryptString(data.Email) : null,
                PhoneNumber = data.PhoneNumber != null ? AesEncryptDecrypt.EncryptString(data.PhoneNumber) : null,
                BankName = data.BankName,
                IBAN = data.IBAN,
                Line1 = data.Address,
                State = data.State,
                City = data.City,
                Country = data.Country,
                PostalCode = data.PostalCode != null ? AesEncryptDecrypt.EncryptString(data.PostalCode) : null,
                Currency = data.WalletCode,
                Network = data.Network,
                Relation = data.Relation,
                AddressType = data.AddressType,
                AccountType = data.AccountType,
                RelationCode = data.RelationCode,
                WalletSource = data.WalletSource,
                DocumentType = data.DocType,
                DocumentNumber = data.DocNo,
                BankCountry = data.BankCountry,
                FrontImage = data.DocFront != null ? JsonConvert.DeserializeObject<FrontBackImage>(data.DocFront) : null,
                BackImage = data.DocBack != null ? JsonConvert.DeserializeObject<FrontBackImage>(data.DocBack) : null,
                BusinessRegistrationNo = data.BusinessRegistrationNumber,
                BusinessType = data.BusinessType,
                BusinessRegistrationNumber = data.BusinessRegistrationNumber,
                PaymentType = data.PaymentType,
                PaymentInfo = formattedPaymentInfo ?? new Dictionary<string, string>(),
                WhiteListState = data.WhiteListState,
                WhiteListRemarks = data.WhiteilstRemarks,
                CreatedBy = data.UserCreated,
                RejectReason = data.RejectReason,
                Status = PayeesStatus(data),
                PhoneCode = data.PhoneCode != null ? AesEncryptDecrypt.EncryptString(data.PhoneCode) : null,
                SwiftOrBicCode = data.SwiftRouteBICNumber,
                UKShortCode = data.UKShortCode,
                Walletaddress = data.AccNoorWalletAddress != null ? AesEncryptDecrypt.EncryptString(data.AccNoorWalletAddress) : null,
                BankBranch = data.BankBranch,
                StableCoinPayout = data.StableCoinPayout,
                OtherWallet = data.OtherWallet,
                PaymentAccountType = data.PaymentAccountType,
                BIC = data.BIC,
                IFSCCode = data.SwiftRouteBICNumber,
                RouteNumber = data.SwiftRouteBICNumber,
                SortCode = data.SwiftRouteBICNumber,
                BSBNumber = data.BranchCode,
                BankCode = data.BankCode,
                BankAccountType = data.PaymentAccountType,
                AccountNumber = data.AccNoorWalletAddress,
                SwiftBIC = data.BIC,
                BranchCode = data.BranchCode,
                ClearingNumber = data.SwiftRouteBICNumber,
                HolderName = data.HolderName,
                BusinessName = data.HolderName,
                RemittancePurpose = data.RemittancePurpose,
                IsEditable = isEditable
            };
        }

        private static string ToCamelCaseKey(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) return key;

            var words = key.Split(new[] { ' ', '_', '-' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0) return key;

            return words[0].Substring(0, 1).ToLower() + words[0].Substring(1) +
                   string.Concat(words.Skip(1).Select(w => char.ToUpper(w[0]) + w.Substring(1)));
        }

        private static void DecryptUpdateFiatPayee(PayeeFiat payeeFiat)
        {
            payeeFiat.FirstName = payeeFiat.FirstName != null ? AesEncryptDecrypt.DecryptString(payeeFiat.FirstName) : null;
            payeeFiat.LastName = payeeFiat.LastName != null ? AesEncryptDecrypt.DecryptString(payeeFiat.LastName) : null;
            payeeFiat.PhoneNumber = payeeFiat.PhoneNumber != null ? AesEncryptDecrypt.DecryptString(payeeFiat.PhoneNumber) : null;
            payeeFiat.PhoneCode = payeeFiat.PhoneCode != null ? AesEncryptDecrypt.DecryptString(payeeFiat.PhoneCode) : null;
            payeeFiat.Email = payeeFiat.Email != null ? AesEncryptDecrypt.DecryptString(payeeFiat.Email) : null;
            payeeFiat.PostalCode = payeeFiat.PostalCode != null ? AesEncryptDecrypt.DecryptString(payeeFiat.PostalCode) : null;
            //payeeFiat.IBAN = payeeFiat.IBAN != null ? AesEncryptDecrypt.DecryptString(payeeFiat.IBAN) : null;
            payeeFiat.DocumentNumber = payeeFiat.DocumentNumber != null ? AesEncryptDecrypt.DecryptString(payeeFiat.DocumentNumber) : null;
        }

        public async Task<PayeeFiatDetails> PayeeFiatDetails(Guid payeeId, bool isadmin, string? appName = null)
        {
            _logger.Information(LoggerMessages.PayeesViewExecutionStarted);
            var payee = await GetPayees(payeeId, isadmin);
            if (payee == null)
                throw new DomainException("Payee not found.");
            return payee;
        }

        public async Task<PayeeCryptoViewModel> CreateCryptoPayee(PayeeCrypto payeeCrypto, Guid customerId)
        {

            _logger.Verbose(CommonLoggers.PayeeCryptoCalledInService, payeeCrypto, customerId);
            _logger.Debug(CommonLoggers.ValidatingPayeeCryptoInService, payeeCrypto, customerId);
            ModelValidations(payeeCrypto, customerId);

            var providerConfig = TransactionConfiguration();
            var travelRuleProvider = providerConfig.GetValueOrDefault("TravelRule");
            var payeesCrypto = await _commonContext.payeeEntities.Where(x => x.Id == payeeCrypto.Id).FirstOrDefaultAsync();
            PayeeEntity payeeEntity = new PayeeEntity();
            if (payeesCrypto == null)
            {
                PayeeAccountsDetailsEntity payeeAccountsDetails = new PayeeAccountsDetailsEntity();
                payeeEntity = FillPayeeCrypto2PayeeEntity(payeeCrypto, payeeEntity, customerId);
                payeeEntity.AMLStatus = travelRuleProvider != null && travelRuleProvider.ToLower() == "aml" ? "Pending" : null;
                _commonContext.payeeEntities.Add(payeeEntity);
                await _commonContext.SaveChangesAsync();
                var adminAprrovals = _commonContext.TenantConfigurations.Where(x => x.Name == "TransactionApproval").Select(x => x.ValueorJson).FirstOrDefault();
                var tenantConfigurationData = JsonConvert.DeserializeObject<TenentConfigurationViewModel>(adminAprrovals);

                var paycrypto = tenantConfigurationData.payee_crypto_requires_admin_approval;

                if (paycrypto == "false" && (travelRuleProvider != null && travelRuleProvider.ToLower() == "sumsub"))
                {
                    if (payeeEntity != null && payeeEntity.WhiteListState.ToLower() == "approved" && payeeEntity.CurrencyType.ToLower() == "crypto")
                    {
                        await _commonContext.TransactionEntities.Where(x => x.CustomerId == payeeEntity.CustomerId && x.AccNoOrCryptoAddress == payeeEntity.AccNoorWalletAddress).ExecuteUpdateAsync(setters => setters
                                .SetProperty(t => t.PayReceiveABId, payeeEntity.Id));
                    }

                    AmlServiceBusModelDto aMLServiceBusModelDto = new();
                    aMLServiceBusModelDto.TransactionId = payeeEntity.Id;
                    aMLServiceBusModelDto.Asset = payeeEntity.Network;
                    aMLServiceBusModelDto.Address = payeeEntity.AccNoorWalletAddress;
                    aMLServiceBusModelDto.Direction = "payee";
                    aMLServiceBusModelDto.CustomerId = payeeEntity.CustomerId;
                    aMLServiceBusModelDto.Provider = travelRuleProvider;

                    SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("TravelRule:ServiceBusPublisher").Value, _configuration.GetSection("TravelRule:ServiceBusTopic").Value);
                    await senders.SendMessage(aMLServiceBusModelDto);
                }

                if (travelRuleProvider != null && (travelRuleProvider?.ToLower() == "aml"))
                {
                    payeeEntity.WhiteListState = (payeeEntity.PaymentType != null) && (payeeEntity.PaymentType.ToLower() == "Self".ToLower() || payeeEntity.PaymentType.ToLower() == "Sathoshi Test".ToLower()) ? "Unverified" : "Submitted";
                    _commonContext.payeeEntities.Update(payeeEntity);
                    await _commonContext.SaveChangesAsync();

                    AmlServiceBusModelDto aMLServiceBusModelDto = new();
                    aMLServiceBusModelDto.TransactionId = payeeEntity.Id;
                    aMLServiceBusModelDto.Asset = payeeEntity.Network;
                    aMLServiceBusModelDto.Address = payeeEntity.AccNoorWalletAddress;
                    aMLServiceBusModelDto.Direction = "payee";
                    aMLServiceBusModelDto.CustomerId = payeeEntity.CustomerId;
                    aMLServiceBusModelDto.Provider = travelRuleProvider;

                    SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("AmlRiskScoreExchangaPay:ServiceBusPublisher").Value, _configuration.GetSection("AmlRiskScoreExchangaPay:ServiceBusTopic").Value);
                    await senders.SendMessage(aMLServiceBusModelDto);

                }
                else if (travelRuleProvider == null)
                {
                    if (payeeEntity.WhiteListState.ToLower() == "approved")
                    {

                        //await Nofitications.SendNofitications(payeeEntity.CustomerId!.Value, "Payee Approved", $"Your {payeeEntity.CurrencyType} payee has been {payeeEntity.WhiteListState} successfully.", CommonConstants.Exchange);
                        //EmailNotifications.NotificationServiceBus(payeeEntity.Id, payeeEntity.CustomerId.Value, "Payee Crypto", "Payee Crypto", "Approved", _configuration, _logger);
                    }
                }


                string state = payeeEntity.WhiteListState.ToLower();
                bool isAddressBook = CommonConnection.IsAddressBook;

                string typePrefix = isAddressBook ? "Address book" : "Payee";
                string entityType = isAddressBook ? "address book" : "payee";

                if (state == "unverified")
                {
                    string draftTitle = $"{typePrefix} Unverified";
                    string draftMessage = $"Your {payeeEntity.CurrencyType} {entityType} has been Unverified.";

                    //await Nofitications.SendNofitications(payeeEntity.CustomerId!.Value, draftTitle, draftMessage, CommonConstants.Exchange);
                    //EmailNotifications.NotificationServiceBus(payeeEntity.Id, payeeEntity.CustomerId.Value, "Payee Crypto", "Payee Crypto", "Unverified", _configuration, _logger);

                }
                else
                {
                    string title = $"{typePrefix} {CultureInfo.CurrentCulture.TextInfo.ToTitleCase(state)}";
                    string message = $"Your {payeeEntity.CurrencyType} {entityType} has been {state} successfully.";
                    await Nofitications.SendNofitications(payeeEntity.CustomerId!.Value, title, message, CommonConstants.Exchange);
                    EmailNotifications.NotificationServiceBus(payeeEntity.Id, payeeEntity.CustomerId.Value, "Payee Crypto", "Payee Crypto", CultureInfo.CurrentCulture.TextInfo.ToTitleCase(state), _configuration, _logger);

                }

                if (CommonConnection.IsOnlyWhitelistAddresses == "true")
                {
                    ExternalWalletResponseDto externalWallet = new();

                    externalWallet = await ExternalWalletRegistration(payeeCrypto, payeeEntity);
                    if (externalWallet != null)
                    {
                        await ExternalWallets(payeeCrypto, payeeEntity, externalWallet, payeeAccountsDetails);
                    }
                    payeeAccountsDetails.ProviderRefId = externalWallet.Id;
                    _commonContext.payeeAccountsDetailsEntities.Add(payeeAccountsDetails);
                    await _commonContext.SaveChangesAsync();

                }

                _ = Task.Run(() =>
                    _auditlogInfo.AuditlogEvent(customerId, CommonConstants.PayeeCrypto, payeeCrypto.Metadata ?? string.Empty, _logger, _configuration)
                );

                _logger.Information(LoggerMessages.PayeeCryptoSaveExecutionSucessfully);
            }
            _logger.Information(CommonLoggers.PayeeCryptoExecutionCompleted, payeeCrypto, customerId);

            return new PayeeCryptoViewModel
            {
                Id = payeeEntity.Id,
                CustomerId = payeeEntity.CustomerId ?? Guid.Empty,
                CurrencyType = payeeEntity.CurrencyType,
                FavouriteName = payeeEntity.FavouriteName,
                BusinessType = payeeEntity.BusinessType,
                BusinessRegistrationNumber = payeeEntity.BusinessRegistrationNumber,
                WalletCode = payeeEntity.WalletCode,
                Network = payeeEntity.Network,
                AccNoorWalletAddress = payeeEntity.AccNoorWalletAddress,
                WhiteilstRemarks = payeeEntity.WhiteilstRemarks,
                UserCreated = payeeEntity.UserCreated,
                CreatedDate = payeeEntity.CreatedDate ?? DateTime.UtcNow,
                ModifiedDate = payeeEntity.ModifiedDate ?? DateTime.UtcNow,
                Status = payeeEntity.Status == RecordStatus.Active ? RecordStatus.Active : RecordStatus.Inactive,
                AddressType = payeeEntity.AddressType,
                WalletSource = payeeEntity.WalletSource,
                OtherWallet = payeeEntity.OtherWallet,
                AnalyticsId = payeeEntity.AnalyticsId,
                PaymentType = payeeEntity.PaymentType,
                IsCoolingPeriod = payeeEntity.IsCoolingPeriod,
                WhiteListState = payeeEntity.WhiteListState,
                AMLStatus = payeeEntity.AMLStatus,
                FirstName = payeeEntity.FirstName,
                LastName = payeeEntity.LastName,
                Email = payeeEntity.Email,
                PhoneNumber = payeeEntity.PhoneNumber,
                PhoneCode = payeeEntity.PhoneCode,
                BusinessName = payeeEntity.HolderName,
                Address = payeeEntity.Address,
                Street = payeeEntity.Street,
                Country = payeeEntity.Country,
                State = payeeEntity.State,
                City = payeeEntity.City,
                PostalCode = payeeEntity.PostalCode,
                AccountType = payeeEntity.AccountType,
                Amount = payeeEntity.Amount,
            };

        }

        private static Dictionary<string, string> TransactionConfiguration()
        {
            var transactionConfigJson = EnvConfiguration.GetENVConfiguration.config
        .FirstOrDefault(c => c.Name == "KYTandTravelRule")?.ValueorJson;

            if (string.IsNullOrEmpty(transactionConfigJson))
                return new Dictionary<string, string>();

            var transactionConfig = JsonConvert.DeserializeObject<KYTandTravelRuleConfig>(transactionConfigJson);

            return new Dictionary<string, string>
            {
                ["KYT"] = transactionConfig?.KYT?.IsEnable == 1 ? transactionConfig.KYT.Provider : null,
                ["TravelRule"] = transactionConfig?.TravelRule?.IsEnable == 1 ? transactionConfig.TravelRule.Provider : null
            };
        }

        private async Task<ExternalWalletResponseDto> ExternalWalletRegistration(PayeeCrypto payeeCrypto, PayeeEntity payeeEntity)
        {

            var customer = await _commonContext.CustomerEntities.Where(x => x.Id == payeeCrypto.CustomerId).FirstOrDefaultAsync();
            var name = $"{customer?.FullName ?? "Unknown"}_{payeeCrypto?.FavouriteName ?? "Wallet"}_{DateTime.UtcNow.Ticks}";
            var Response = ExternalWalletRegistraion(name, customer.Id.ToString());
            var jsonstring = Response.Content;

            var normalized = TryUnwrapDoubleEncodedJson(jsonstring);
            var jsonStrings = JsonConvert.DeserializeObject<ExternalWalletResponseDto>(normalized);

            return jsonStrings;
        }
        private static string TryUnwrapDoubleEncodedJson(string content)
        {
            content = content?.Trim();
            if (string.IsNullOrEmpty(content)) return content;

            // If the whole payload is a quoted JSON string, unwrap once
            if ((content.StartsWith("\"") && content.EndsWith("\"")) ||
                (content.StartsWith("'") && content.EndsWith("'")))
            {
                try
                {
                    var inner = JsonConvert.DeserializeObject<string>(content);
                    if (!string.IsNullOrWhiteSpace(inner) &&
                        (inner.TrimStart().StartsWith("{") || inner.TrimStart().StartsWith("[")))
                    {
                        return inner;
                    }
                }
                catch { /* not double-encoded, keep as-is */ }
            }

            return content;
        }


        private async Task ExternalWallets(
    PayeeCrypto payeeCrypto,
    PayeeEntity payeeEntity,
    ExternalWalletResponseDto walletResponseDto,
    PayeeAccountsDetailsEntity payeeAccountsDetails)
        {
            var walletsReqDto = AddressExternalWallets(payeeEntity.AccNoorWalletAddress, string.Empty);

            var custwalletIds = await _commonContext.CustomerWalletEntities
                .Where(x => x.CustomerId == payeeCrypto.CustomerId && x.Network == payeeCrypto.Network)
                .Select(x => x.CoinNetworkId)
                .ToListAsync();

            if (custwalletIds == null || !custwalletIds.Any())
            {
                _logger.Warning("No customer wallet found for CustomerId={CustomerId}, Network={Network}",
                    payeeCrypto.CustomerId, payeeCrypto.Network);
                return;
            }

            foreach (var coinNetworkId in custwalletIds)
            {
                RestResponse response = ExternalWalletsPost(
                    $"Fireblocks/external_wallets/{walletResponseDto.Id}/{coinNetworkId}",
                    walletsReqDto);

                if (response == null || string.IsNullOrWhiteSpace(response.Content))
                {
                    _logger.Warning("Empty response from Fireblocks external_wallets API.");
                    continue;
                }

                var normalized = TryUnwrapDoubleEncodedJson(response.Content);
                var result = JsonConvert.DeserializeObject<ExternalWalletResponse>(normalized);

                if (result != null)
                {
                    await ExternalWalletsPayeeDetails(payeeEntity, result, payeeAccountsDetails);
                }
            }
        }

        private bool IsErrorResponse(string jsonString)
        {
            try
            {
                if (string.IsNullOrEmpty(jsonString))
                    return false;

                // Check if JSON contains error properties
                var jObject = JObject.Parse(jsonString);
                return jObject.ContainsKey("message") && jObject.ContainsKey("code");
            }
            catch
            {
                return false;
            }
        }


        private async Task ExternalWalletsPayeeDetails(PayeeEntity payeeEntity, ExternalWalletResponse? result, PayeeAccountsDetailsEntity payeeDetails)
        {

            payeeDetails.Id = Guid.NewGuid();
            payeeDetails.TypeId = payeeEntity.Id;
            payeeDetails.ModuleName = "Wallets";
            payeeDetails.ProviderName = "Fireblocks";
            payeeDetails.ProviderRequestJson = JsonConvert.SerializeObject(result);
            payeeDetails.ProviderStatus = result?.status == "WAITING_FOR_APPROVAL" ? "Pending" : (result?.status == "APPROVED") ? "Approved" : (result?.status == "CANCELLED" || result?.status == "REJECTED" || result?.status == "FAILED") ? "Failed" : null;
            payeeDetails.CreatedDate = DateTime.UtcNow;
            payeeDetails.Remarks = result.remarks ?? result.message;

        }


        private async Task SaveApiError(PayeeEntity payeeEntity, ErrorResponse errorResponse)
        {
            var payeeAccountId = await _commonContext.payeeEntities
            .Where(x => x.Id == payeeEntity.Id) // Assuming PayeeAccounts has PayeeId field
            .Select(x => x.Id)
            .FirstOrDefaultAsync();
            PayeeAccountsDetailsEntity payeeDetails = new PayeeAccountsDetailsEntity();

            payeeDetails.Id = Guid.NewGuid();
            payeeDetails.TypeId = payeeEntity.Id;
            payeeDetails.ModuleName = "Wallets";
            payeeDetails.ProviderName = "Fireblocks";
            payeeDetails.ProviderRequestJson = JsonConvert.SerializeObject(errorResponse);
            payeeDetails.ProviderStatus = "Failed";
            payeeDetails.CreatedDate = DateTime.UtcNow;
            payeeDetails.Remarks = errorResponse.Message;
            _commonContext.payeeAccountsDetailsEntities.Add(payeeDetails);
            await _commonContext.SaveChangesAsync();
        }

        private static ExternalWalletsReqDto AddressExternalWallets(string address, string tag)
        {
            ExternalWalletsReqDto walletsReqDto = new()
            {
                address = address,
                tag = tag
            };

            return walletsReqDto;
        }
        private static ExternalReqDto AddressExternalWalletsRequest(string name, string refid)
        {
            return new ExternalReqDto
            {
                name = name,
                customerRefId = refid
            };
        }

        private static RestResponse ExternalWalletsPost(string endpoint, object body)
        {
            // Base URL only
            var client = new RestClient(CommonConnection.IntegrationURL);

            // Pass endpoint here instead of ""
            var request = new RestRequest(endpoint, Method.Post);
            request.AddHeader("Content-Type", "application/json");

            request.AddJsonBody(body);

            var response = client.Execute(request);
            return response;
        }

        private static RestResponse ExternalWalletsRegisttration(string endpoint, object body)
        {
            // Base URL only
            var client = new RestClient(CommonConnection.IntegrationURL);

            // Pass endpoint here instead of ""
            var request = new RestRequest(endpoint, Method.Post);
            request.AddHeader("Content-Type", "application/json");

            request.AddJsonBody(body);

            var response = client.Execute(request);
            return response;
        }

        private static RestResponse ExternalWalletRegistraion(string name, string refid)
        {
            var reqDto = AddressExternalWalletsRequest(name, refid);
            RestResponse response = ExternalWalletsRegisttration("Fireblocks/externalwallet", reqDto);

            return response;
        }
        public async Task<PayeeCryptoViewModel> UpdateCryptoPayee(PayeeCrypto payeeCrypto, Guid customerId)
        {

            _logger.Verbose(CommonLoggers.PayeeCryptoCalledInService, payeeCrypto, customerId);
            _logger.Debug(CommonLoggers.ValidatingPayeeCryptoInService, payeeCrypto, customerId);
            ModelValidations(payeeCrypto, customerId);
            var providerConfig = TransactionConfiguration();
            var travelRuleProvider = providerConfig.GetValueOrDefault("TravelRule");
            var payeesCrypto = await _commonContext.payeeEntities.Where(x => x.Id == payeeCrypto.Id).FirstOrDefaultAsync();
            if (payeesCrypto != null)
            {
                payeesCrypto = FillUpdatePayeeCrypto2PayeeEntity(payeeCrypto, payeesCrypto);
                _commonContext.payeeEntities.Update(payeesCrypto);
                await _commonContext.SaveChangesAsync();
                _logger.Information(LoggerMessages.PayeeCryptoSaveExecutionSucessfully);
                string state = payeesCrypto.WhiteListState.ToLower();
                bool isAddressBook = CommonConnection.IsAddressBook;

                string typePrefix = isAddressBook ? "Address book" : "Payee";
                string entityType = isAddressBook ? "address book" : "payee";

                if (state == "unverified")
                {
                    //string draftTitle = $"{typePrefix} Unverified";
                    //string draftMessage = $"Your {payeesCrypto.CurrencyType} {entityType} has been Unverified.";

                    //await Nofitications.SendNofitications(payeesCrypto.CustomerId!.Value, draftTitle, draftMessage, CommonConstants.Exchange);
                    //EmailNotifications.NotificationServiceBus(payeesCrypto.Id, payeesCrypto.CustomerId.Value, "Payee Crypto", "Payee Crypto", "Unverified", _configuration, _logger);

                }
                else
                {
                    string title = $"{typePrefix} {CultureInfo.CurrentCulture.TextInfo.ToTitleCase(state)}";
                    string message = $"Your {payeesCrypto.CurrencyType} {entityType} has been {state} successfully.";
                    await Nofitications.SendNofitications(payeesCrypto.CustomerId!.Value, title, message, CommonConstants.Exchange);
                    EmailNotifications.NotificationServiceBus(payeesCrypto.Id, payeesCrypto.CustomerId.Value, "Payee Crypto", "Payee Crypto", CultureInfo.CurrentCulture.TextInfo.ToTitleCase(state), _configuration, _logger);

                }
                if (payeesCrypto != null && payeesCrypto.WhiteListState.ToLower() == "approved" && payeesCrypto.CurrencyType.ToLower() == "crypto")
                {
                    await _commonContext.TransactionEntities.Where(x => x.CustomerId == payeesCrypto.CustomerId && x.AccNoOrCryptoAddress == payeesCrypto.AccNoorWalletAddress).ExecuteUpdateAsync(setters => setters
                            .SetProperty(t => t.PayReceiveABId, payeesCrypto.Id));
                }

                if (travelRuleProvider != null && travelRuleProvider.ToLower() == "sumsub")
                {
                    AmlServiceBusModelDto aMLServiceBusModelDto = new();
                    aMLServiceBusModelDto.TransactionId = payeesCrypto.Id;
                    aMLServiceBusModelDto.Asset = payeesCrypto.Network;
                    aMLServiceBusModelDto.Address = payeesCrypto.AccNoorWalletAddress;
                    aMLServiceBusModelDto.Direction = "payee";
                    aMLServiceBusModelDto.CustomerId = payeesCrypto.CustomerId;
                    aMLServiceBusModelDto.Provider = travelRuleProvider;

                    SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("TravelRule:ServiceBusPublisher").Value, _configuration.GetSection("TravelRule:ServiceBusTopic").Value);
                    await senders.SendMessage(aMLServiceBusModelDto);
                }
            }

            _logger.Information(CommonLoggers.PayeeCryptoExecutionCompleted, payeeCrypto, customerId);
            // return CommonConstants.PayeeCryptoSavedSucessfully;
            return new PayeeCryptoViewModel
            {
                Id = payeesCrypto.Id,
                CustomerId = payeesCrypto.CustomerId ?? Guid.Empty,
                CurrencyType = payeesCrypto.CurrencyType,
                FavouriteName = payeesCrypto.FavouriteName,
                BusinessType = payeesCrypto.BusinessType,
                BusinessRegistrationNumber = payeesCrypto.BusinessRegistrationNumber,
                WalletCode = payeesCrypto.WalletCode,
                Network = payeesCrypto.Network,
                AccNoorWalletAddress = payeesCrypto.AccNoorWalletAddress,
                WhiteListState = payeesCrypto.WhiteListState,
                WhiteListRemarks = payeesCrypto.WhiteilstRemarks,
                WalletSource = payeesCrypto.WalletSource,
                OtherWallet = payeesCrypto.OtherWallet,
                AnalyticsId = payeesCrypto.AnalyticsId,
                PaymentType = payeesCrypto.PaymentType,
                AddressType = payeesCrypto.AddressType,
                AccountType = payeesCrypto.AccountType,
                FirstName = payeesCrypto.FirstName,
                MiddleName = payeesCrypto.MiddleName,
                LastName = payeesCrypto.LastName,
                BusinessName = payeesCrypto.HolderName,
                HolderName = payeesCrypto.HolderName,
                Email = payeesCrypto.Email,
                PhoneCode = payeesCrypto.PhoneCode,
                PhoneNumber = payeesCrypto.PhoneNumber,
                Address = payeesCrypto.Address,
                Street = payeesCrypto.Street,
                Country = payeesCrypto.Country,
                State = payeesCrypto.State,
                City = payeesCrypto.City,
                PostalCode = payeesCrypto.PostalCode,
                Status = payeesCrypto.Status == RecordStatus.Active ? RecordStatus.Active : RecordStatus.Inactive,
                AMLStatus = payeesCrypto.AMLStatus,
                IsCoolingPeriod = payeesCrypto.IsCoolingPeriod,
                UserCreated = payeesCrypto.UserCreated,
                Amount = payeesCrypto.Amount,
                CreatedDate = payeesCrypto.CreatedDate ?? DateTime.UtcNow,
                ModifiedDate = payeesCrypto.ModifiedDate ?? DateTime.UtcNow
            };
        }

        private static PayeeEntity FillUpdatePayeeCrypto2PayeeEntity(PayeeCrypto payeeCrypto, PayeeEntity payeeEntity)
        {
            var phno = !string.IsNullOrWhiteSpace(payeeCrypto.PhoneNumber) ? AesEncryptDecrypt.DecryptString(payeeCrypto.PhoneNumber) : null;
            var accountType = payeeCrypto.AccountType?.ToLower() ?? string.Empty;
            var fullName = (accountType == "personal") ? (!string.IsNullOrWhiteSpace(payeeCrypto.FirstName) ? AesEncryptDecrypt.DecryptString(payeeCrypto.FirstName) : null) : (!string.IsNullOrWhiteSpace(payeeCrypto.BusinessName) ? AesEncryptDecrypt.DecryptString(payeeCrypto.BusinessName) : null);
            payeeEntity.CurrencyType = CommonConstants.Crypto;
            payeeEntity.FavouriteName = payeeCrypto.FavouriteName;
            payeeEntity.BusinessType = payeeCrypto.BusinessType;
            payeeEntity.BusinessRegistrationNumber = payeeCrypto.BusinessRegistrationNumber;
            payeeEntity.WalletCode = payeeCrypto.Currency;
            payeeEntity.Network = payeeCrypto.Network;
            payeeEntity.AccNoorWalletAddress = payeeCrypto.Walletaddress;
            payeeEntity.WhiteListState = payeeCrypto.WhiteListState;
            payeeEntity.WhiteilstRemarks = payeeCrypto.WhiteListRemarks;
            payeeEntity.ModifiedBy = payeeCrypto.CreatedBy;
            payeeEntity.ModifiedDate = DateTime.UtcNow;
            payeeEntity.Status = payeeCrypto.Status;
            payeeEntity.AddressType = payeeCrypto.AddressType;
            payeeEntity.WalletSource = payeeCrypto.WalletSource;
            payeeEntity.OtherWallet = payeeCrypto.OtherWallet;
            payeeEntity.AnalyticsId = payeeCrypto.AnalyticsId;
            payeeEntity.PaymentType = payeeCrypto.WalletType;
            payeeEntity.FirstName = fullName;
            payeeEntity.MiddleName = payeeCrypto.MiddleName;
            payeeEntity.LastName = !string.IsNullOrWhiteSpace(payeeCrypto.LastName) ? AesEncryptDecrypt.DecryptString(payeeCrypto.LastName) : null;
            payeeEntity.Email = !string.IsNullOrWhiteSpace(payeeCrypto.Email) ? AesEncryptDecrypt.DecryptString(payeeCrypto.Email) : null;
            payeeEntity.PhoneNumber = ValidatePhoneNumber(phno ?? string.Empty);
            payeeEntity.PhoneCode = !string.IsNullOrWhiteSpace(payeeCrypto.PhoneCode)
    ? AesEncryptDecrypt.DecryptString(payeeCrypto.PhoneCode)
    : null;
            payeeEntity.Address = payeeCrypto.Line1;
            payeeEntity.Street = payeeCrypto.Line1;
            payeeEntity.Country = payeeCrypto.Country;
            payeeEntity.State = payeeCrypto.State;
            payeeEntity.City = payeeCrypto.City;
            payeeEntity.HolderName = payeeCrypto.BusinessName;
            payeeEntity.PostalCode = payeeCrypto.PostalCode;
            payeeEntity.AccountType = payeeCrypto.AccountType;
            payeeEntity.Amount = payeeCrypto.WalletType?.ToLower() == "self" ? payeeEntity.Amount : payeeCrypto.Amount;
            payeeEntity.HolderName = fullName;
            var paymentType = payeeEntity.PaymentType ?? string.Empty;

            if (paymentType.Equals("Self", StringComparison.OrdinalIgnoreCase)
                || paymentType.Equals("Sathoshi Test", StringComparison.OrdinalIgnoreCase))
            {
                payeeEntity.WhiteListState = "Unverified";
            }
            else
            {
                payeeEntity.WhiteListState = "Approved";
            }
            return payeeEntity;
        }
        private string? EncryptIfNotNull(string? value)
        {
            return string.IsNullOrEmpty(value) ? null : AesEncryptDecrypt.EncryptString(value);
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

        public async Task<PayeeCryptoDetails> PayeeCryptoDetails(Guid payeeId, bool isadmin)
        {
            var data = await _commonContext.payeeEntities.FirstOrDefaultAsync(x => x.Id == payeeId);
            if (data == null)
            {
                return new PayeeCryptoDetails
                {
                    RecipientDetailsData = new Dictionary<string, string>(),
                    AddressDetailsData = new Dictionary<string, string>(),
                    WalletDetails = new Dictionary<string, string>()
                };
            }


            var selfSignedEntity = await _commonContext.selfSignedEntities.FirstOrDefaultAsync();
            string proofType = selfSignedEntity?.Type ?? "";
            var jsonData = await _commonContext.configurationsListEntities.Where(x => x.ModuleName == "PayeeRecipient").Select(x => x.JsonData).FirstOrDefaultAsync();
            var latestHash = await _commonContext.selfSignedEntities.OrderByDescending(s => s.CreatedDate).Select(s => s.Hash).FirstOrDefaultAsync();
            var config = JsonConvert.DeserializeObject<JsonConfig>(jsonData ?? "{}");
            var payeeDetails = new PayeeCryptoDetails
            {
                RecipientDetailsData = new Dictionary<string, string>(),
                AddressDetailsData = new Dictionary<string, string>(),
                WalletDetails = new Dictionary<string, string>()
            };
            payeeDetails.RecipientDetailsData.Add("Favorite Name", data.FavouriteName ?? "");
            if (string.Equals(data.AccountType?.Trim(), "personal", StringComparison.OrdinalIgnoreCase))
            {
                var personalFields = config.recipient.Where(f => f.isEnable).Select(f => f.field.ToLower()).ToHashSet();
                payeeDetails.RecipientDetailsData.Add("Account", data.AccountType ?? "");
                payeeDetails.RecipientDetailsData.Add("Transfer", data.AddressType ?? "");
                if (personalFields.Contains("firstname"))
                    payeeDetails.RecipientDetailsData.Add("First Name", EncryptIfNotNull(data.FirstName ?? ""));
                if (personalFields.Contains("lastname"))
                    payeeDetails.RecipientDetailsData.Add("Last Name", EncryptIfNotNull(data.LastName ?? ""));
                if (string.Equals(data.AddressType?.Trim(), "1st party", StringComparison.OrdinalIgnoreCase))
                {
                    payeeDetails.RecipientDetailsData.Add("Email", string.IsNullOrEmpty(data.Email) ? "" : AesEncryptDecrypt.EncryptString(data.Email));
                    payeeDetails.RecipientDetailsData.Add("Phone Code", string.IsNullOrEmpty(data.PhoneCode) ? "" : AesEncryptDecrypt.EncryptString(data.PhoneCode));
                    payeeDetails.RecipientDetailsData.Add("Phone Number", string.IsNullOrEmpty(data.PhoneNumber) ? "" : AesEncryptDecrypt.EncryptString(data.PhoneNumber));
                }
                if (string.Equals(data.AddressType?.Trim(), "3rd party", StringComparison.OrdinalIgnoreCase))
                {
                    if (personalFields.Contains("email"))
                        payeeDetails.RecipientDetailsData.Add("Email", string.IsNullOrEmpty(data.Email) ? "" : AesEncryptDecrypt.EncryptString(data.Email));

                    if (personalFields.Contains("phone"))
                    {
                        payeeDetails.RecipientDetailsData.Add("Phone Code", string.IsNullOrEmpty(data.PhoneCode) ? "" : AesEncryptDecrypt.EncryptString(data.PhoneCode));
                        payeeDetails.RecipientDetailsData.Add("Phone Number", string.IsNullOrEmpty(data.PhoneNumber) ? "" : AesEncryptDecrypt.EncryptString(data.PhoneNumber));

                    }
                }
            }
            else if (string.Equals(data.AccountType?.Trim(), "business", StringComparison.OrdinalIgnoreCase))
            {
                var businessFields = config.recipient.Where(f => f.isEnable).Select(f => f.field.ToLower()).ToHashSet();
                payeeDetails.RecipientDetailsData.Add("Account", data.AccountType ?? "");
                payeeDetails.RecipientDetailsData.Add("Transfer", data.AddressType ?? "");

                if (businessFields.Contains("businessname"))
                    payeeDetails.RecipientDetailsData.Add("Business Name", data.HolderName ?? "");
                if (string.Equals(data.AddressType?.Trim(), "1st party", StringComparison.OrdinalIgnoreCase))
                {
                    payeeDetails.RecipientDetailsData.Add("Email", string.IsNullOrEmpty(data.Email) ? "" : AesEncryptDecrypt.EncryptString(data.Email));
                    payeeDetails.RecipientDetailsData.Add("Phone Code", string.IsNullOrEmpty(data.PhoneCode) ? "" : AesEncryptDecrypt.EncryptString(data.PhoneCode));
                    payeeDetails.RecipientDetailsData.Add("Phone Number", string.IsNullOrEmpty(data.PhoneNumber) ? "" : AesEncryptDecrypt.EncryptString(data.PhoneNumber));
                }
                if (string.Equals(data.AddressType?.Trim(), "3rd party", StringComparison.OrdinalIgnoreCase))
                {
                    if (businessFields.Contains("email"))
                        payeeDetails.RecipientDetailsData.Add("Email", string.IsNullOrEmpty(data.Email) ? "" : AesEncryptDecrypt.EncryptString(data.Email));

                    if (businessFields.Contains("phone"))
                    {
                        payeeDetails.RecipientDetailsData.Add("Phone Code", string.IsNullOrEmpty(data.PhoneCode) ? "" : AesEncryptDecrypt.EncryptString(data.PhoneCode));
                        payeeDetails.RecipientDetailsData.Add("Phone Number", string.IsNullOrEmpty(data.PhoneNumber) ? "" : AesEncryptDecrypt.EncryptString(data.PhoneNumber));
                    }
                }
            }

            foreach (var field in config.address.Where(f => f.isEnable))
            {
                switch (field.field.ToLower())
                {
                    case "country":
                        payeeDetails.AddressDetailsData.Add(field.label, data.Country ?? "");
                        break;
                    case "state":
                        payeeDetails.AddressDetailsData.Add(field.label, data.State ?? "");
                        break;
                    case "city":
                        payeeDetails.AddressDetailsData.Add(field.label, data.City ?? "");
                        break;
                    case "line1":
                        payeeDetails.AddressDetailsData.Add(field.label, data.Address ?? "");
                        break;
                    case "postalcode":
                        payeeDetails.AddressDetailsData.Add(field.label, data.PostalCode);
                        break;
                }
            }
            var walletDetails = new Dictionary<string, string>
                {
                    //{ "Token", data.WalletCode ?? "" },
                    { "Network", data.Network ?? "" },
                    { "Wallet Address", data.AccNoorWalletAddress ?? "" },
                    { "Wallet Source", data.WalletSource ?? "" }
                };

            var walletSource = (data.WalletSource ?? "").Trim().ToLower();
            var paymentType = (data.PaymentType ?? "").Trim().ToLower();

            if (walletSource == "self hosted")
            {
                walletDetails.Add("Proof Type", data.PaymentType ?? "");
            }

            if ((walletSource == "self hosted" || paymentType == "self" || paymentType == "satoshi test" || paymentType == "sathoshi test") &&
     string.Equals(data.WhiteListState, "approved", StringComparison.OrdinalIgnoreCase))
            {
                walletDetails.Add("Hash", latestHash ?? "");
            }
            if ((paymentType == "satoshi test" || paymentType == "sathoshi test") &&
string.Equals(data.WhiteListState, "approved", StringComparison.OrdinalIgnoreCase))
            {
                string amountToDisplay = "";
                if (data?.Amount.HasValue == true)
                {
                    List<AdminSathoshiSweepAddress> adminSweepAddresses =
                               JsonConvert.DeserializeObject<List<AdminSathoshiSweepAddress>>(CommonConnection.CompanyConfiguration) ?? new List<AdminSathoshiSweepAddress>();

                    var sweepAddress = adminSweepAddresses.FirstOrDefault(a => (a.AddressType == "Sathoshi Test" || a.AddressType == "Satoshi Test"));
                    if (sweepAddress.Coin.ToLower() == "trx" || sweepAddress.Coin.ToLower() == "pol")
                    {
                        amountToDisplay = SetFiat(data.Amount.Value).ToString("F2");
                    }
                    else
                    {
                        amountToDisplay = SetFiat(data.Amount.Value).ToString("F6");
                    }
                }
                walletDetails.Add("Amount", amountToDisplay);
            }

            walletDetails.Add("Remarks", data.OtherWallet ?? "");
            walletDetails.Add("WhiteList State", data.WhiteListState ?? "");
            walletDetails.Add("Status", data.Status?.ToString() ?? "");
            if (isadmin == false)
            {
                walletDetails.Add("AnalyticsId", data.WhiteListState.ToLower() == "unverified" ? data.AnalyticsId : string.Empty);
            }
            if (data.WhiteListState == "Rejected")
            {
                walletDetails.Add("Reject Reason", data.RejectReason ?? "");
            }

            payeeDetails.WalletDetails = walletDetails;



            var coolingPeriod = JsonConvert.DeserializeObject<PayeeCoolingPeriod>(CommonConnection.IsCoolingPeriod);
            int minutes = int.TryParse(coolingPeriod?.CoolingPeriod?.ToString(), out var m) ? m : 0;

            string entityLabel = CommonConnection.IsAddressBook == true ? "address book" : "payee";

            if (data.IsCoolingPeriod == true && minutes > 0)
            {
                payeeDetails.Note = $"Your {entityLabel} will be available after {(minutes < 60 ? $"{minutes} minutes" : $"{minutes / 60} hours")} for transactions.";
            }
            else if (data.IsCoolingPeriod == false && minutes > 0)
            {
                payeeDetails.Note = $"Your {entityLabel} is now available for transactions.";
            }
            else
            {
                payeeDetails.Note = null;
            }

            return payeeDetails;
        }


        //public async Task<PayeeCrypto> PayeeCryptoDetails(Guid payeeId)
        //{
        //    _logger.Verbose(CommonLoggers.PayeeCryptoDetailsCalledInService, payeeId);
        //    _logger.Debug(CommonLoggers.RetrievingPayeeCryptoDetails, payeeId);

        //    var coolingPeriod = JsonConvert.DeserializeObject<PayeeCoolingPeriod>(CommonConnection.IsCoolingPeriod);
        //    int minutes = int.TryParse(coolingPeriod?.CoolingPeriod?.ToString(), out var m) ? m : 0;

        //    var payeeEntity = await _commonContext.payeeEntities
        //        .FirstOrDefaultAsync(x => x.Id == payeeId);

        //    if (payeeEntity == null)
        //    {
        //        _logger.Warning(CommonLoggers.InvalidPayeeCryptoDetails, payeeId);
        //        return new PayeeCrypto();
        //    }
        //    var payeeAmountData = await (from payees in _commonContext.payeeEntities
        //                                 join trans in _commonContext.TransactionEntities
        //                                     on payees.Id equals trans.PayReceiveABId
        //                                 where payees.Id == payeeId && trans.State == "Disabled"
        //                                 orderby trans.CreatedDate descending
        //                                 select trans
        //                                          ).FirstOrDefaultAsync();

        //    var latestHash = await _commonContext.selfSignedEntities
        //        .OrderByDescending(s => s.CreatedDate)
        //        .Select(s => s.Hash)
        //        .FirstOrDefaultAsync();

        //    var selfSign = await _commonContext.selfSignedEntities
        //        .OrderByDescending(s => s.CreatedDate)
        //        .FirstOrDefaultAsync();

        //    var payee = new PayeeCrypto
        //    {
        //        Id = payeeEntity.Id,
        //        FavouriteName = payeeEntity.FavouriteName,
        //        Network = payeeEntity.Network,
        //        Currency = payeeEntity.WalletCode,
        //        Status = payeeEntity.Status,
        //        Walletaddress = payeeEntity.AccNoorWalletAddress,
        //        WhiteListState = payeeEntity.WhiteListState,
        //        WhiteListRemarks = payeeEntity.WhiteilstRemarks,
        //        CreatedBy = payeeEntity.UserCreated,
        //        RejectReason = payeeEntity.RejectReason,
        //        WalletSource = payeeEntity.WalletSource,
        //        ProofType = payeeEntity.ProofType,
        //        OtherWallet = payeeEntity.OtherWallet,
        //        AddressType = payeeEntity.AddressType,
        //        WalletType = payeeEntity.PaymentType,
        //        AccountType = payeeEntity.AccountType,
        //        FirstName = EncryptIfNotNull(payeeEntity.FirstName),
        //        LastName = EncryptIfNotNull(payeeEntity.LastName),
        //        BusinessName = EncryptIfNotNull(payeeEntity.HolderName),
        //        HolderName = EncryptIfNotNull(payeeEntity.HolderName),
        //        Email = EncryptIfNotNull(payeeEntity.Email),
        //        PhoneNumber = EncryptIfNotNull(payeeEntity.PhoneNumber),
        //        PhoneCode = EncryptIfNotNull(payeeEntity.PhoneCode),
        //        Address = payeeEntity.Address,
        //        Street = payeeEntity.Street,
        //        Country = payeeEntity.Country,
        //        State = payeeEntity.State,
        //        City = payeeEntity.City,
        //        PostalCode = payeeEntity.PostalCode,
        //        Hash =
        //(string.Equals(payeeEntity.WalletSource, "Satoshi Test", StringComparison.OrdinalIgnoreCase) ||
        //string.Equals(payeeEntity.PaymentType, "Satoshi Test", StringComparison.OrdinalIgnoreCase) ||
        //string.Equals(payeeEntity.PaymentType, "Self", StringComparison.OrdinalIgnoreCase))
        //? latestHash
        //: null,
        //        Amount = payeeAmountData?.Amount.HasValue == true ? Math.Round(payeeAmountData.Amount.Value, 4) : (decimal?)null,

        //    };
        //    string entityLabel = CommonConnection.IsAddressBook == true ? "address book" : "payee";

        //    if (payeeEntity.IsCoolingPeriod == true && minutes > 0)
        //    {
        //        payee.Note = $"Your {entityLabel} will be available after {(minutes < 60 ? $"{minutes} minutes" : $"{minutes / 60} hours")} for transactions.";
        //    }
        //    else if (payeeEntity.IsCoolingPeriod == false && minutes > 0)
        //    {
        //        payee.Note = $"Your {entityLabel} is now available for transactions.";
        //    }
        //    else
        //    {
        //        payee.Note = null;
        //    }

        //    _logger.Information(CommonLoggers.PayeeCryptoDetailsExecutionCompleted, payeeId);
        //    return payee;
        //}


        public IbanAccountDetails IbanAccountDetails(string iban)
        {
            _logger.Verbose(CommonLoggers.IbanAccountDetailsCalledInService, iban);
            _logger.Debug(CommonLoggers.RetrievingIbanAccountDetailsInService, iban);

            IbanAccountDetails favouriteModel = new IbanAccountDetails()
            {
                BankName = "UAB PYRROS LITHUANIA",
                BankAddress = "Mesiniu St 5",
                RoutingNumber = "UAPLLT21",
                Country = "Lithuania",
                State = "Vilnius",
                ZipCode = AesEncryptDecrypt.EncryptString("01133"),
                Branch = "Vilnius",
                City = "Vilnius"
            };

            _logger.Information(CommonLoggers.IbanAccountDetailsExecutionCompleted, iban);
            return favouriteModel;
        }

        public async Task<IDictionary<string, List<PaymentLinkJson>>> PaymentFields(string name)
        {
            _logger.Verbose(CommonLoggers.PaymentFieldsCalledInService, name);
            _logger.Debug(CommonLoggers.RetrievingPaymentFieldsInService, name);


            var configurationList = await _commonContext.configurationsListEntities
        .FirstOrDefaultAsync(x => x.Name.ToLower() == name.ToLower());

            if (configurationList == null || string.IsNullOrWhiteSpace(configurationList.JsonData))
            {
                _logger.Warning("No configuration found for PaymentFields with name: {Name}", name);
                return new Dictionary<string, List<PaymentLinkJson>>();
            }

            var daysLUData = JsonConvert.DeserializeObject<IDictionary<string, List<PaymentLinkJson>>>(configurationList.JsonData);

            _logger.Information(CommonLoggers.PaymentFieldsExecutionCompleted, name);
            return daysLUData ?? new Dictionary<string, List<PaymentLinkJson>>();
        }

        public async Task<string> ActiveInactive(EnableDisable model, Guid id)
        {

            _logger.Verbose(CommonLoggers.ActiveInactiveCalledInService, model, id);
            _logger.Debug(CommonLoggers.ValidatingActiveInactiveInService, model, id);

            var payee = await _commonContext.payeeEntities.FindAsync(id);
            if (payee == null)
                throw new DomainException(CommonConstants.PayeeAccountNotFound);

            payee.Status = model.Status == CommonConstants.Active ? RecordStatus.Active : RecordStatus.Inactive;
            payee.ModifiedBy = model.ModifiedBy;
            payee.ModifiedDate = DateTime.UtcNow;

            await _commonContext.SaveChangesAsync();

            _logger.Information(CommonLoggers.ActiveInactiveExecutionCompleted, model, id);
            return CommonConstants.Successfullycompleted;

        }

        public async Task<IQueryable<PayeesList>> AdminPayees(Guid customerId, DateTime? fromDate, DateTime? toDate, string search)
        {
            _logger.Verbose(CommonLoggers.AdminPayeesCalledInService, customerId, fromDate, toDate, search);
            _logger.Debug(CommonLoggers.RetrievingAdminPayeesInService, customerId, fromDate, toDate, search);

            var query = from address in _commonContext.payeeEntities
                        join customer in _commonContext.CustomerEntities on address.CustomerId equals customer.Id
                        where
                            (customerId == Guid.Empty || customer.Id == customerId)
                            && (!fromDate.HasValue || (address.CreatedDate.HasValue && address.CreatedDate.Value.Date >= fromDate.Value.Date))
                            && (!toDate.HasValue || (address.CreatedDate.HasValue && address.CreatedDate.Value.Date <= toDate.Value.Date))
                            && (string.IsNullOrWhiteSpace(search) || search.ToLower() == "all" || search.ToLower() == "null"
                                || address.FavouriteName.Contains(search)
                                || address.WalletCode.Contains(search)
                                || address.CurrencyType.Contains(search)
                                || customer.FullName.Contains(search)
                                || customer.BusinessName.Contains(search)
                                || address.RejectReason.Contains(search)
                                || (address.Network != null && address.Network.ToLower().Contains(search.ToLower()))
                                || (address.AccNoorWalletAddress != null && address.AccNoorWalletAddress.ToLower().Contains(search.ToLower()))
                                || address.WhiteListState.Contains(search))
                        select new PayeesList
                        {
                            Id = address.Id,
                            CustomerId = address.CustomerId,
                            Name = customer.FullName,
                            FavouriteName = address.FavouriteName,
                            Type = address.CurrencyType,
                            Currency = address.WalletCode,
                            WhiteListStatus = address.WhiteListState,
                            CreatedDate = address.CreatedDate,
                            //Walletaddress = address.CurrencyType.ToLower() == "crypto" ?
                            //    (string.Equals(address.WalletCode, CommonConstants.EUR, StringComparison.OrdinalIgnoreCase) ||
                            //    (string.Equals(address.WalletCode, CommonConstants.GBP, StringComparison.OrdinalIgnoreCase) &&
                            //    string.Equals(address.TransferType, CommonConstants.international, StringComparison.OrdinalIgnoreCase)))
                            //        ? address.SwiftRouteBICNumber
                            //        : address.AccNoorWalletAddress : string.Empty,
                            Walletaddress =
        address.CurrencyType.Equals("crypto", StringComparison.OrdinalIgnoreCase)
        ? (
        !string.IsNullOrEmpty(address.SwiftRouteBICNumber) ? address.SwiftRouteBICNumber :
        !string.IsNullOrEmpty(address.IBAN) ? address.IBAN :
        address.AccNoorWalletAddress
        )
        : (
        !string.IsNullOrEmpty(address.IBAN) ? address.IBAN :
        address.AccNoorWalletAddress
        ),

                            RejectReason = address.RejectReason,
                            Network = address.CurrencyType == "Crypto"
    ? address.Network
    : (!string.IsNullOrWhiteSpace(address.SwiftRouteBICNumber)
        ? address.SwiftRouteBICNumber
        : address.BIC),
                            BankName = address.BankName,
                            RoutingNumber = GetRoutingNumber(address),
                            AccountNumber = address.AccNoorWalletAddress,
                            IFSCCode = address.SwiftRouteBICNumber,
                            RouteNumber = address.SwiftRouteBICNumber,
                            SortCode = address.SwiftRouteBICNumber,
                            ClearingNumber = address.SwiftRouteBICNumber,
                            SwiftOrBicCode = address.ABARoutingCode,
                            SwiftBIC = address.BIC,
                            IBAN = address.IBAN,
                            CaseIds = (from cases in _commonContext.casesEntities
                                       where cases.TypeId == address.Id
                                       select new CasesList
                                       {
                                           CaseId = cases.Id,
                                           CaseNumber = cases.CaseNumber
                                       }).ToList(),
                            AMLStatus = address.AMLStatus,
                            Riskscore = address.Riskscore,
                            RiskScoreProvider = address.AMLProvider
                        };

            var result = await query.OrderByDescending(a => a.CreatedDate).ToListAsync();
            _logger.Information(CommonLoggers.PayeesExecutionCompletedSucessFully, customerId);
            return result.AsQueryable();
        }

        public async Task<List<StatusLookup<Guid>>> StateChangeLU(string screenName, string fromStatus)
        {
            _logger.Verbose(CommonLoggers.StateChangeLU_Execution_Started, screenName, fromStatus);
            _logger.Debug(CommonLoggers.StateChangeLU_Execution_Started, screenName, fromStatus);
            List<StatusLookup<Guid>> stateLookup = new();
            var stateChangeLU = await _commonContext.StateChangeEntity.Where(x => x.Type != null && x.Type.ToLower() == screenName.ToLower() && (
            // If it's first-time (null or "null"), match DB FromState IS NULL
            (x.FromState == null && (fromStatus == null || fromStatus.ToLower() == "null")) || (x.FromState != null && fromStatus != null && x.FromState.ToLower() == fromStatus.ToLower())
        )).Select(a => a.ToStates).FirstOrDefaultAsync();
            if (stateChangeLU != null)
            {
                stateLookup = stateLookups(stateChangeLU);
            }
            _logger.Information(CommonLoggers.StateChangeLU_Execution_Completed);
            return stateLookup;
        }

        public IQueryable<AuditLogs> GetAdminLogsK(DateTime? fDate, DateTime? tDate, Guid? userId, string type, string feature)
        {
            IQueryable<AuditLogs> auditlogs;
            string userName = userId != Guid.Empty ? "" : "All Users";
            if (string.Equals(type, "All Features", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(feature, "All Actions", StringComparison.OrdinalIgnoreCase) && userName == "All Users")
            {
                auditlogs = (from au in _commonContext.auditLogEntities.AsQueryable()
                             join membership in _commonContext.CustomerEntities.AsQueryable() on au.CustomerId equals membership.Id
                             where au.Date.HasValue &&
                                              fDate.HasValue && tDate.HasValue &&
                                              au.Date.Value.Date >= fDate.Value.Date &&
                                              au.Date.Value.Date <= tDate.Value.Date && au.Product != null &&
                                              au.Product != null
                             select new AuditLogs()
                             {
                                 Id = au.Id,
                                 CustomerId = au.CustomerId,
                                 Feature = au.Product,
                                 Action = au.Action,
                                 UserName = membership.UserName,
                                 Date = au.Date,
                                 Description = au.Description,
                                 State = au.State,
                                 CountryName = au.CountryName,
                                 ActionState = au.ActionState,
                                 IpAddress = au.IpAddress,
                                 IsUserAction = au.IsUserAction,
                             }).OrderByDescending(x => x.Date).AsQueryable();
            }
            else
            {
                auditlogs = (from au in _commonContext.auditLogEntities.AsQueryable()
                             where au.Date.HasValue &&
                                               fDate.HasValue && tDate.HasValue &&
                                               au.Date.Value.Date >= fDate.Value.Date &&
                                               au.Date.Value.Date <= tDate.Value.Date && au.Product != null &&
                                               au.Product != null && au.Product.ToUpper() != "SWAP"
                               && ((type.ToLower() == "user features" || type.ToLower() == "admin features") ? (feature.ToLower() != null ? au.Product.ToLower() == feature.ToLower() : true) : true) && (userId != Guid.Empty ? au.CustomerId == userId : true)

                             select new AuditLogs()
                             {
                                 Id = au.Id,
                                 CustomerId = au.CustomerId,
                                 Feature = au.Product,
                                 Action = au.Action,
                                 UserName = _commonContext.CustomerEntities.Where(x => x.Id == au.CustomerId).Select(x => x.UserName).FirstOrDefault(),
                                 Date = au.Date,
                                 Description = au.Description,
                                 State = au.State,
                                 ActionState = au.ActionState,
                                 IpAddress = au.IpAddress,
                                 IsUserAction = au.IsUserAction,
                             }).OrderByDescending(x => x.Date).AsQueryable();
            }

            return auditlogs;
        }

        public DateTime? GeneratingDate(string timeSpan, DateTime? fDate)
        {
            if (timeSpan == "Last One Hour")
            {
                fDate = DateTime.Now.AddHours(-1);
            }
            if (timeSpan == "Last One Day")
            {
                fDate = DateTime.Now.AddDays(-1);
            }
            if (timeSpan == "Last One Week")
            {
                fDate = DateTime.Now.AddDays(-7);
            }
            return fDate;
        }

        public List<UsersLookup> UsersLookUp(string search)
        {
            _logger.Information(LoggerMessages.UsersLookUpExecutionStarted);
            var customers = _commonContext.CustomerEntities.AsQueryable();
            if (string.Equals(search, CommonConstants.All, StringComparison.OrdinalIgnoreCase))
            {
                return customers.Where(x => x.Status == RecordStatus.Active)
            .Select(c => new UsersLookup
            {
                Id = c.Id,
                Name = c.UserName,
                Status = c.Status
            }).ToList();
            }
            else
            {
                if (!string.IsNullOrEmpty(search))
                {
                    customers = customers.Where(c => c.Status == RecordStatus.Active && c.UserName != null && c.UserName.Contains(search));
                }
                List<UsersLookup> result = customers
                .Select(c => new UsersLookup
                {
                    Id = c.Id,
                    Name = c.UserName,
                    Status = c.Status
                }).ToList();
                return result;
            }
        }

        public async Task<bool> UpdateBusinessStatus(Guid id)
        {
            _logger.Verbose(CommonLoggers.UpdateBusinessStatus_Execution_Started_In_Service, id);
            _logger.Debug(CommonLoggers.Validate_UpdateBusinessStatus, id);
            var customerDetails = await _commonContext.CustomerEntities.Where(x => x.Id == id).FirstOrDefaultAsync();
            await FillAffiliateStateChangeValidations(customerDetails);
            var roles = _commonContext.RolesEntities.Where(x => x.Status == 1 && x.AppName != null && x.AppName.ToLower() == CommonConstants.Customer.ToLower()).AsQueryable();
            if (roles != null && customerDetails != null)
            {
                customerDetails.RoleId = roles.Where(x => x.Role != null && x.Role.ToLower() == CommonConstants.Affiliate.ToLower()).Select(x => x.Id).FirstOrDefault();
                customerDetails.Role = CommonConstants.Affiliate;
                customerDetails.AffiliateReferralCode = customerDetails.Reference;
                _commonContext.CustomerEntities.Update(customerDetails);
                _commonContext.SaveChanges();
                Nofitications.SendNofitications(id, CommonConstants.Affiliate_Status_Activated, CommonConstants.You_have_been_upgraded_to_an_affiliate, CommonConstants.Exchange, "");
                //_auditLogInsertion.InsertAuditLog(customerDetails.Id, CommonConstants.Customer, CommonConstants.Affiliate, "", "", buyTransaction.Metadata, JsonConvert.SerializeObject(buyTransaction), "Customer Affiliate", customerDetails.Id, _logger, _configuration);
            }
            _logger.Information(CommonLoggers.UpdateBusinessStatusCompleted);
            return true;
        }

        private async Task FillAffiliateStateChangeValidations(CustomerEntity? customerDetails)
        {
            if (customerDetails == null)
                return;
            if (!string.IsNullOrEmpty(customerDetails.Role)
                && string.Equals(customerDetails.Role, "Affiliate", StringComparison.OrdinalIgnoreCase))
            {
                throw new DomainException("This customer is already an affiliate.");
            }

            if (!string.IsNullOrEmpty(customerDetails.Role)
                && string.Equals(customerDetails.Role, "Employee", StringComparison.OrdinalIgnoreCase))
            {
                throw new DomainException("You cannot change Employee To Affiliate.");
            }
            var referManager = await _commonContext.CustomerEntities.Where(x => x.Reference == customerDetails.ReferralCode
                                     && x.Role == "Affiliate").FirstOrDefaultAsync();

            if (referManager != null)
            {
                throw new DomainException("This customer is already under affiliate.");
            }
            if (string.IsNullOrEmpty(customerDetails.State)
                || !string.Equals(customerDetails.State, "approved", StringComparison.OrdinalIgnoreCase))
            {
                throw new DomainException("Please approve the account before converting it to Affiliate.");
            }
        }

        public Yellowblock.Utils.ViewModel.InfoM? AuditlogInfo(Guid id)
        {
            _logger.Information(LoggerMessages.AuditlogInfoStarted);
            string? data = _commonContext.auditLogEntities.Where(x => x.Id == id).Select(x => x.DeviceInfo).FirstOrDefault();
            Yellowblock.Utils.ViewModel.InfoM? info = new Yellowblock.Utils.ViewModel.InfoM();

            if (!string.IsNullOrEmpty(data))
            {
                var name = data.Replace(@"\", "");
                info = JsonConvert.DeserializeObject<Yellowblock.Utils.ViewModel.InfoM>(name);
            }

            _logger.Information(LoggerMessages.AuditlogInfoCompleted);
            return info;
        }

        public List<ReportDetails> Reports(string module)
        {
            _logger.Verbose(CommonLoggers.GetReportsExecutionStarted, module);
            _logger.Debug(CommonLoggers.GetReportsExecutionStarted, module);
            SqlDataAdapter sqlDataAdapter;
            DataSet dataSet;
            DataTable dt;
            List<ReportDetails> masterRecords = new();
            string query = $"select * from [Report].[Report] where Status = 1 and AppName='{module}'";
            SqlConnection con;
            using (con = new SqlConnection(CommonConnection.DBConnection))
            {
                con.Open();
                sqlDataAdapter = new SqlDataAdapter(query, con);
                dataSet = new DataSet();
                sqlDataAdapter.Fill(dataSet);
                dt = dataSet.Tables[0];
                if (dt.Rows.Count > 0)
                {
                    string JSONString1 = JsonConvert.SerializeObject(dt);
                    masterRecords = JsonConvert.DeserializeObject<List<ReportDetails>>(JSONString1) ?? new List<ReportDetails>();
                }
            }
            _logger.Information(CommonLoggers.GetReportsExecutionCompleted);
            return masterRecords.OrderBy(a => a.RecOrder).ToList();
        }

        public async Task<PbiReportModel> EmbedReport_API(string reportName)
        {
            _logger.Verbose(CommonLoggers.GetEmbdedReportsExecutionStarted, reportName);
            _logger.Debug(CommonLoggers.GetEmbdedReportsExecutionStarted, reportName);
            ReportWorkSpaceDetail workSpaceDetail = await _commonContext.reportWorkSpaceDetails.Where(c => c.ReportName.ToLower() == reportName.ToLower()).FirstOrDefaultAsync();
            if (workSpaceDetail == null)
            {
                throw new DomainException("Report Name doen't exist. Please check the Report Name.");
            }
            var ReportWorkSpace = await _commonContext.reportWorkSpaces.Where(x => x.Id == workSpaceDetail.MasterId).FirstOrDefaultAsync();
            Guid workSpaceId = ReportWorkSpace?.WorkSpaceId ?? Guid.Empty;

            System.Net.ServicePointManager.SecurityProtocol |= /*SecurityProtocolType.Tls11 |*/  SecurityProtocolType.Tls12;  // Added on 29/06/2020

            PbiReportModel pbiReportModel = new PbiReportModel();
            pbiReportModel.Type = "report";
            pbiReportModel.TokenType = "1";
            pbiReportModel.permissions = "All";
            // Get token credentials for userProfile
            bool getCredentialsResult = await GetTokenCredentials();
            if (!getCredentialsResult)
            {
                // The error message set in GetTokenCredentials
                return /*false*/pbiReportModel;
            }

            // Create a Power BI Client object. It will be used to call Power BI APIs.
            using (PowerBIClient powerBIClient = new PowerBIClient(new Uri(ApiUrl), m_tokenCredentials))
            {
                if (workSpaceDetail.ReportId == Guid.Empty)
                {
                    m_embedConfig.ErrorMessage = "No report with the given Name. Make sure Report Name is valid.";
                    return /*false*/pbiReportModel;
                }
                // Get a list of reports.
                Reports reports = await powerBIClient.Reports.GetReportsInGroupAsync(workSpaceId);

                // No reports retrieved for the given workspace.
                if (reports.Value.Count == 0)
                {
                    m_embedConfig.ErrorMessage = "No reports were found in the workspace";
                    return /*false*/pbiReportModel;
                }

                Microsoft.PowerBI.Api.Models.Report? report;
                if (string.IsNullOrWhiteSpace(/*ReportId*/workSpaceDetail.ReportId.ToString()))
                {
                    // Get the first report in the workspace.
                    report = reports.Value.FirstOrDefault();
                }
                else
                {
                    report = reports.Value.FirstOrDefault(r => r.Id == workSpaceDetail.ReportId);
                }
                if (report == null)
                {
                    m_embedConfig.ErrorMessage = "No report with the given ID was found in the workspace. Make sure ReportId is valid.";
                    return /*false*/pbiReportModel;
                }
                Dataset datasets = await powerBIClient.Datasets.GetDatasetInGroupAsync(/*WorkspaceId*/workSpaceId, report.DatasetId);
                m_embedConfig.IsEffectiveIdentityRequired = datasets.IsEffectiveIdentityRequired;
                m_embedConfig.IsEffectiveIdentityRolesRequired = datasets.IsEffectiveIdentityRolesRequired;
                GenerateTokenRequest generateTokenRequestParameters;
                // This is how you create embed token with effective identities

                // Generate Embed Token for reports without effective identities.
                generateTokenRequestParameters = new GenerateTokenRequest(accessLevel: "view");

                EmbedToken tokenResponse = await powerBIClient.Reports.GenerateTokenInGroupAsync(/*WorkspaceId*/workSpaceId, report.Id, generateTokenRequestParameters);

                if (tokenResponse == null)
                {
                    m_embedConfig.ErrorMessage = "Failed to generate embed token.";
                    return /*false*/pbiReportModel;
                }
                m_embedConfig.EmbedToken = pbiReportModel.accessToken = tokenResponse;
                m_embedConfig.EmbedUrl = pbiReportModel.embedUrl = report.EmbedUrl;
                report.WebUrl = pbiReportModel.WebUrl = report.EmbedUrl;
                m_embedConfig.Id = pbiReportModel.id = report.Id;
            }
            _logger.Information(CommonLoggers.GetEmbdedReportsExecutionCompleted);
            return pbiReportModel;
        }

        public class OAuthResultModel
        {
            [JsonProperty("token_type")]
            public string? TokenType { get; set; }

            [JsonProperty("scope")]
            public string? Scope { get; set; }

            [JsonProperty("experies_in")]
            public int ExpiresIn { get; set; }

            [JsonProperty("ext_experies_in")]
            public int ExtExpiresIn { get; set; }

            [JsonProperty("experies_on")]
            public int ExpiresOn { get; set; }

            [JsonProperty("not_before")]
            public int NotBefore { get; set; }

            [JsonProperty("resource")]
            public Uri? Resource { get; set; }

            [JsonProperty("access_token")]
            public string? AccessToken { get; set; }

            [JsonProperty("refresh_token")]
            public string? RefreshToken { get; set; }
        }

        public async Task<PayeeState> AddresstatusUpdate(PayeeState addressbookStatus, Guid id)
        {
            _logger.Verbose(CommonLoggers.AddresstatusUpdateCalledInService, addressbookStatus, id);
            _logger.Debug(CommonLoggers.ValidatingAddresstatusInService, addressbookStatus, id);
            var providerConfig = TransactionConfiguration();
            var travelRuleProvider = providerConfig.GetValueOrDefault("TravelRule");
            var payee = await _commonContext.payeeEntities.Where(a => a.Id == id).FirstOrDefaultAsync();

            var customer = await _commonContext.CustomerEntities.Where(a => a.Id == payee.CustomerId).FirstOrDefaultAsync();

            if (payee == null)
            {
                _logger.Warning(CommonLoggers.InvalidAddresstatusInService, addressbookStatus, id);
                throw new DomainException(CommonConstants.AddressInformationMissingForSecifiedCustomerID);
            }
            var cases = await _commonContext.casesEntities.Where(c => c.TypeId == payee.Id).FirstOrDefaultAsync();
            if (cases != null && cases.State != "Approved")
            {
                throw new DomainException(CommonConstants.CannotApprovePayeeBecauseTheRelatedCaseIsNotApproved);
            }

            bool isApproved = addressbookStatus.Status == "Approved";


            payee = FillAddressBookUpateInPayeeAccountsEntity(addressbookStatus, payee);

            var providerList = CommonConnection.PayeeProviders?.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(p => p.Trim()).ToList() ?? new List<string>();

            var approvalConfig = JsonConvert.DeserializeObject<TransactionApprovalProcessConfig>(CommonConnection.AdminTransactionApprovals);

            if (CommonConnection.IsSandbox == "true")
            {
                //await InsertPayeeAccountDetailsToEntity(payee, "", Guid.NewGuid().ToString(),
                //   CommonConstants.ThePayeeRequestHasBeenApprovedInFiatRepublic, "Approved", null);

                //MestaProfileData? payload = new MestaProfileData();
                //await InsertMestaPayeeAccountDetailsToEntity(payee, payload, Guid.NewGuid().ToString(),
                //   CommonConstants.ThePayeeRequestHasBeenApprovedInMesta, "Approved", null);
            }
            else
            {
                //List<string> providerlst = new List<string> {};
                var bankProducts = await _commonContext.productsEntities.Where(p => p.AppName.ToUpper() == "BANKS" && p.Type.ToUpper() == "BANKFIAT").ToListAsync();
                var supportedcurrecnices = bankProducts.Select(a => a.Name).ToList();


                if (providerList.Count > 0 && approvalConfig.Payee_Fiat_Requires_Admin_Approval)
                {
                    foreach (var provider in providerList)
                    {
                        if (provider == "FiatRepublic")
                        {
                            var customerWallet = await _commonContext.CustomerWalletEntities
                                .FirstOrDefaultAsync(a => a.CustomerId == customer.Id
                                    && a.Type.ToLower() == "banks"
                                    && a.Currency == payee.WalletCode
                                    && a.BankReferenceId != null
                                    && a.BankStatus.ToLower() == "approved");

                            var payeeAccountType = bankProducts.Where(a => a.Name.ToUpper() == payee.WalletCode.ToUpper()).Select(a => a.PayeeAccountTypes).FirstOrDefault();
                            if (customerWallet != null && payee.AddressType.ToUpper() == payeeAccountType.ToUpper())
                            {
                                var countries = await _commonContext.CountryEntity
                                    .Where(x => x.Name == payee.Country || x.Name == payee.BankCountry)
                                    .ToListAsync();

                                var payeeCountryIso = countries.FirstOrDefault(x => x.Name == payee.Country)?.IsoTwo;
                                var payeeCountry = payeeCountryIso;
                                var bankCountryIso = countries.FirstOrDefault(x => x.Name == payee.BankCountry)?.IsoTwo;
                                var payeeBankCountry = bankCountryIso;

                                string payload = await BuildFiatRepublicPayeeRequest(addressbookStatus, customer, payee, customerWallet, payeeCountry, payeeBankCountry);
                                RestResponse response = IntegrationPost(payload, "bank/createpayee");
                                string jsonString = response.Content;
                                var result = JsonConvert.DeserializeObject<KrakenResponse>(jsonString);

                                if (response.IsSuccessful && result.id != null)
                                {
                                    await InsertPayeeAccountDetailsToEntity(payee, payload, result.id,
                                        CommonConstants.PayeeSubmitted, "Submitted", null);
                                }
                                else
                                {
                                    await InsertPayeeAccountDetailsToEntity(payee, payload, null,
                                    CommonConstants.UnableToProcessPayeeRequest,
                                        "Rejected", JsonConvert.SerializeObject(result));
                                }
                            }
                            else if (supportedcurrecnices.Contains(payee.WalletCode))
                            {
                                await InsertPayeeAccountDetailsToEntity(payee, null, null,
                                   CommonConstants.ThisPayeeIsNotEligibleForFiatBankWithdrawalsBecauseYouDoNotHaveAnAccount,
                                    null, null);
                            }
                        }
                        else if (provider == "Mesta")
                        {
                            await HandleMestaAsync(payee, customer);
                        }
                        #region Avenia
                        else if (provider == "Avenia")
                        {
                            _logger.Information(CommonLoggers.AveniaFiatBenificiaryCreationStartedInCommonApplicationService, payee, customer);
                            await HandleAveniaAsync(payee, customer);
                            _logger.Information(CommonLoggers.AveniaFiatBenificiaryCreationCompletedInCommonApplicationService);
                        }
                        #endregion Avenia

                    }

                }
                if (addressbookStatus.Status == "Rejected")
                {
                    var payeeAccountDetails = await _commonContext.payeeAccountsDetailsEntities
                        .FirstOrDefaultAsync(x => x.TypeId == payee.Id && x.ModuleName.ToLower() == "banks");

                    if (payeeAccountDetails != null)
                    {
                        payeeAccountDetails.ProviderStatus = "Rejected";
                        payeeAccountDetails.ModifiedDate = DateTime.UtcNow;

                        var transaction = await _commonContext.TransactionEntities
                            .FirstOrDefaultAsync(x => x.PayReceiveABId == payeeAccountDetails.TypeId && x.TxSource.ToLower() == "banks");

                        if (transaction != null)
                        {
                            var customerWallet = await _commonContext.CustomerWalletEntities
                                .FirstOrDefaultAsync(x => x.Id == transaction.CustomerWalletId);

                            if (customerWallet != null)
                            {
                                var customerWalletMaster = await _commonContext.CustomerWalletMasterEntities
                                    .FirstOrDefaultAsync(x => x.Id == customerWallet.WalletId);

                                if (customerWalletMaster != null)
                                {
                                    customerWalletMaster.Available += transaction.Volume;
                                    _commonContext.CustomerWalletMasterEntities.Update(customerWalletMaster);
                                }

                                customerWallet.Amount += transaction.Volume;
                                customerWallet.ModifiedDate = DateTime.UtcNow;

                                _commonContext.CustomerWalletEntities.Update(customerWallet);
                                _commonContext.TransactionEntities.Update(transaction);
                            }

                            transaction.State = "Rejected";
                            _commonContext.Update(transaction);
                        }

                        _commonContext.payeeAccountsDetailsEntities.Update(payeeAccountDetails);
                    }
                }


                var adminAprrovals = _commonContext.TenantConfigurations.Where(x => x.Name == "TransactionApproval").Select(x => x.ValueorJson).FirstOrDefault();
                var tenantConfigurationData = JsonConvert.DeserializeObject<TenentConfigurationViewModel>(adminAprrovals);

                var paycrypto = tenantConfigurationData.payee_crypto_requires_admin_approval;

                if (paycrypto == "true" && travelRuleProvider.ToLower() == "sumsub")
                {
                    if (payee != null && addressbookStatus.Status.ToLower() == "approved" && payee.CurrencyType.ToLower() == "crypto")
                    {
                        await _commonContext.TransactionEntities.Where(x => x.CustomerId == payee.CustomerId && x.AccNoOrCryptoAddress == payee.AccNoorWalletAddress).ExecuteUpdateAsync(setters => setters
                                .SetProperty(t => t.PayReceiveABId, payee.Id));
                    }
                    AmlServiceBusModelDto aMLServiceBusModelDto = new();
                    aMLServiceBusModelDto.TransactionId = payee.Id;
                    aMLServiceBusModelDto.Asset = payee.Network;
                    aMLServiceBusModelDto.Address = payee.AccNoorWalletAddress;
                    aMLServiceBusModelDto.Direction = "payee";
                    aMLServiceBusModelDto.CustomerId = payee.CustomerId;
                    aMLServiceBusModelDto.Provider = travelRuleProvider;

                    SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("TravelRule:ServiceBusPublisher").Value, _configuration.GetSection("TravelRule:ServiceBusTopic").Value);
                    await senders.SendMessage(aMLServiceBusModelDto);

                }



                _commonContext.payeeEntities.Update(payee);
                await _commonContext.SaveChangesAsync();


                await _auditLogInsertion.InsertAuditLog(payee.CustomerId, CommonConstants.Payees, CommonConstants.Statechange, "", "",
                    addressbookStatus.Metadata, JsonConvert.SerializeObject(addressbookStatus), "Payee Statechange", payee.Id, _logger, _configuration);

                _logger.Information(CommonLoggers.AddresstatusUpdateExecutionCompleted, addressbookStatus, id);
            }


            _commonContext.payeeEntities.Update(payee);
            await _commonContext.SaveChangesAsync();
            string payeeStatus = payee.WhiteListState?.ToLowerInvariant();
            if (isApproved)
            {
                if (payee.WhiteListState.ToLower() == "approved" && CommonConnection.IsAddressBook == false)
                {
                    Nofitications.SendNofitications(payee.CustomerId!.Value, "Payee Approved", $"Your {payee.CurrencyType} payee has been {payee.WhiteListState} successfully.", CommonConstants.Exchange, "Customer");
                }
                else
                {
                    Nofitications.SendNofitications(payee.CustomerId!.Value, "Address Book Approved", $"Your {payee.CurrencyType} address book has been {payee.WhiteListState} successfully.", CommonConstants.Exchange, "Customer");
                }
                if (payee.CurrencyType.ToLower() == "fiat")
                {
                    EmailNotifications.NotificationServiceBus(payee.Id, payee.CustomerId.Value, "Payee Fiat", "Payee Fiat", "Approved", _configuration, _logger);
                }
                else
                {
                    EmailNotifications.NotificationServiceBus(payee.Id, payee.CustomerId.Value, "Payee Crypto", "Payee Crypto", "Approved", _configuration, _logger);
                }
            }
            else
            {
                if (payee.WhiteListState.ToLower() == "rejected" && CommonConnection.IsAddressBook == false)
                {
                    Nofitications.SendNofitications(payee.CustomerId!.Value, "Payee Rejected", $"Your {payee.CurrencyType} payee request has been {payeeStatus}.", CommonConstants.Exchange, "Customer");
                }
                else
                {
                    Nofitications.SendNofitications(payee.CustomerId!.Value, "Address Book Rejected", $"Your {payee.CurrencyType} address book request has been {payeeStatus}.", CommonConstants.Exchange, "Customer");
                }
                if (payee.CurrencyType.ToLower() == "fiat")
                {
                    EmailNotifications.NotificationServiceBus(payee.Id, payee.CustomerId.Value, "Payee Fiat", "Payee Fiat", "Rejected", _configuration, _logger);
                }
                else
                {
                    EmailNotifications.NotificationServiceBus(payee.Id, payee.CustomerId.Value, "Payee Crypto", "Payee Crypto", "Rejected", _configuration, _logger);
                }
            }
            return addressbookStatus;
        }





        private async Task HandleMestaAsync(PayeeEntity payee, CustomerEntity? customer, CancellationToken ct = default)
        {

            var payoutSupportedCurrencies = await _commonContext.productsEntities.Where(p => p.AppName.ToLower().Contains("payments")
           && p.Type.ToLower().Contains("crypto")).Join(_commonContext.productPairsEntities.Where(pp => pp.Action.ToLower() == "payoutcrypto"),
        p => p.Id, pp => pp.ProductId, (p, pp) => pp.Pair).Distinct().ToListAsync();

            string? providerRemarksIfNotSubmitted = payee.StableCoinPayout == false ? "NotSubmitted" : null;

            var providerStatus = await _commonContext.payeeAccountsDetailsEntities.Where(a => a.ModuleName == "Payments" && a.TypeId == payee.Id).FirstOrDefaultAsync();
            if (!payoutSupportedCurrencies.Contains(payee.WalletCode))
            {
                if (providerStatus == null)
                {
                    await InsertMestaPayeeAccountDetailsToEntity(
                                        payee,
                                        payload: null,
                                        id: null,
                                        remarks: CommonConstants.CurrencyNotSupport,
                                        state: "Rejected",
                                        failedResponse: $"Currency {payee.WalletCode} is not available in Provider supported list."
                                    );
                }
                else
                {
                    await UpdateMestaPayeeAccountDetailsToEntity(
                                       providerStatus,
                                       payload: null,
                                       id: null,
                                       remarks: CommonConstants.CurrencyNotSupport,
                                       state: "Rejected",
                                       failedResponse: $"Currency {payee.WalletCode} is not available in Provider supported list."
                                   );

                }

                return;
            }

            if (payee.StableCoinPayout == false)
            {

                if (providerStatus == null)
                {
                    await InsertMestaPayeeAccountDetailsToEntity(payee, payload: null, id: null, remarks: "Payment info details not submitted.", state: "Not Submitted", failedResponse: "Stablecoin payout Additional Info is missing or incomplete.");
                }
                else
                {
                    await UpdateMestaPayeeAccountDetailsToEntity(
                                       providerStatus,
                                       payload: null,
                                       id: null,
                                       remarks: "Currency not supported by payout provider.",
                                       state: "Rejected",
                                       failedResponse: $"Currency {payee.WalletCode} is not available in Provider supported list."
                                   );

                }

                return;
            }

            // var mestaBankCode = mestaBankData.MestaBankCode;
            string mestaBankCode = null;
            var bankData = await _commonContext.countryWityBanksEntities.Where(a => a.BankName == payee.BankName).FirstOrDefaultAsync();
            if (bankData != null)
            {
                mestaBankCode = bankData.MestaBankCode;
            }

            var mestaResponse = await MestaProvider(payee.BankName, mestaBankCode, payee);

            if (mestaResponse is null)
            {
                string entityLabel = CommonConnection.IsAddressBook == true ? "address book" : "payee";
                if (providerStatus == null)
                {
                    await InsertMestaPayeeAccountDetailsToEntity(
                    payee,
                    payload: null,
                    id: null,
                    remarks: $"Unable to process {entityLabel} request. Please verify the {entityLabel} details and try again.",
                    state: "Rejected",
                    failedResponse: "Empty response from Provider."
                );
                }

                else
                {
                    await UpdateMestaPayeeAccountDetailsToEntity(
                                       providerStatus,
                                       payload: null,
                                       id: null,
                                       remarks: "Currency not supported by payout provider.",
                                       state: "Rejected",
                                       failedResponse: $"Currency {payee.WalletCode} is not available in Provider supported list."
                                   );

                }
                return;
            }


            if (!string.IsNullOrWhiteSpace(mestaResponse.taskId))
            {
                string entityLabel = CommonConnection.IsAddressBook == true ? "address book" : "payee";
                if (providerStatus == null)
                {
                    payee.WhiteListState = "Approved";
                    await InsertMestaPayeeAccountDetailsToEntity(
                        payee,
                        payload: mestaResponse,
                        id: mestaResponse.taskId,
                        remarks: $"The {entityLabel} request has been submitted to Provider.",
                        state: "Pending",
                        failedResponse: mestaResponse.Remarks);
                }

                else
                {
                    await UpdateMestaPayeeAccountDetailsToEntity(
                                       providerStatus,
                                       payload: null,
                                       id: null,
                                       remarks: $"The {entityLabel} request has been submitted to Provider.",
                                       state: "Pending",
                                       failedResponse: mestaResponse.Remarks
                                   );
                }
            }
            else
            {
                string entityLabel = CommonConnection.IsAddressBook == true ? "address book" : "payee";
                if (providerStatus == null)
                {
                    await InsertMestaPayeeAccountDetailsToEntity(
                   payee,
                   payload: mestaResponse,
                   id: null,
                   remarks: $"Unable to process {entityLabel} request. Please verify the {entityLabel} details and try again.",
                   state: "Rejected",
                   failedResponse: Newtonsoft.Json.JsonConvert.SerializeObject(mestaResponse.Remarks)
               );
                }

                else
                {
                    await UpdateMestaPayeeAccountDetailsToEntity(
                                       providerStatus,
                                       payload: null,
                                       id: null,
                                       remarks: $"Unable to process {entityLabel} request. Please verify the {entityLabel} details and try again.",
                                       state: "Rejected",
                                       failedResponse: Newtonsoft.Json.JsonConvert.SerializeObject(mestaResponse.Remarks)
                    );
                }
            }
        }

        #region Avenia
        private async Task HandleAveniaAsync(PayeeEntity payee, CustomerEntity? customer, CancellationToken ct = default)
        {
            //    var payoutSupportedCurrencies = await _commonContext.productsEntities.Where(p => p.AppName.ToLower().Contains("wallets")
            //   && p.Type.ToLower().Contains("payinfiat")).Join(_commonContext.productPairsEntities.Where(pp => pp.Action.ToLower() == "payoutcrypto"),
            //p => p.Id, pp => pp.ProductId, (p, pp) => pp.Pair).Distinct().ToListAsync();

            var isSupported = await _commonContext.productsEntities
                .AnyAsync(p => p.AppName.ToLower().Contains("wallets") && p.Type.ToLower().Contains("payinfiat") && p.Code == payee.WalletCode);

            var providerStatus = await _commonContext.payeeAccountsDetailsEntities
     .FirstOrDefaultAsync(a => a.ModuleName == "Payments" && a.TypeId == payee.Id);

            if (!isSupported)
            {
                var failedResponse = $"Currency {payee.WalletCode} is not available in Provider supported list.";
                if (providerStatus == null)
                {
                    await InsertAveniaPayeeAccountDetailsToEntity(
                        payee,
                        payload: null,
                        id: null,
                        remarks: CommonConstants.CurrencyNotSupport,
                        state: "Rejected",
                        failedResponse: failedResponse
                    );
                }
                else
                {
                    await UpdateAveniaPayeeAccountDetailsToEntity(
                        providerStatus,
                        payload: null,
                        id: null,
                        remarks: CommonConstants.CurrencyNotSupport,
                        state: "Rejected",
                        failedResponse: failedResponse
                    );
                }
                return;
            }


            _logger.Information(CommonLoggers.AveniaFiatBenificiaryCreationStartedInHandleAveniaAsyncMethod, payee, customer);

            var avniaResponse = await AveniaProvider(payee);

            if (avniaResponse is null)
            {
                string entityLabel = CommonConnection.IsAddressBook == true ? "address book" : "payee";
                if (providerStatus == null)
                {
                    await InsertAveniaPayeeAccountDetailsToEntity(
                    payee,
                    payload: null,
                    id: null,
                    remarks: $"Unable to process {entityLabel} request. Please verify the {entityLabel} details and try again.",
                    state: "Rejected",
                    failedResponse: "Empty response from Provider."
                );
                }

                else
                {
                    await UpdateAveniaPayeeAccountDetailsToEntity(
                                       providerStatus,
                                       payload: null,
                                       id: null,
                                       remarks: "Currency not supported by payout provider.",
                                       state: "Rejected",
                                       failedResponse: $"Currency {payee.WalletCode} is not available in Provider supported list."
                                   );

                }
                return;
            }


            if (!string.IsNullOrWhiteSpace(avniaResponse.Id))
            {
                string entityLabel = CommonConnection.IsAddressBook == true ? "address book" : "payee";
                if (providerStatus == null)
                {
                    payee.WhiteListState = "Approved";
                    await InsertAveniaPayeeAccountDetailsToEntity(
                        payee,
                        payload: avniaResponse,
                        id: avniaResponse.Id,
                        remarks: $"The {entityLabel} request has been submitted to Provider.",
                        state: "Pending",
                        failedResponse: avniaResponse.Remarks);
                }

                else
                {
                    await UpdateAveniaPayeeAccountDetailsToEntity(
                                       providerStatus,
                                       payload: null,
                                       id: null,
                                       remarks: $"The {entityLabel} request has been submitted to Provider.",
                                       state: "Pending",
                                       failedResponse: avniaResponse.Remarks
                                   );
                }
            }
            else
            {
                string entityLabel = CommonConnection.IsAddressBook == true ? "address book" : "payee";
                if (providerStatus == null)
                {
                    await InsertAveniaPayeeAccountDetailsToEntity(
                   payee,
                   payload: avniaResponse,
                   id: null,
                   remarks: $"Unable to process {entityLabel} request. Please verify the {entityLabel} details and try again.",
                   state: "Rejected",
                   failedResponse: Newtonsoft.Json.JsonConvert.SerializeObject(avniaResponse.Remarks)
               );
                }

                else
                {
                    await UpdateAveniaPayeeAccountDetailsToEntity(
                                       providerStatus,
                                       payload: null,
                                       id: null,
                                       remarks: $"Unable to process {entityLabel} request. Please verify the {entityLabel} details and try again.",
                                       state: "Rejected",
                                       failedResponse: Newtonsoft.Json.JsonConvert.SerializeObject(avniaResponse.Remarks)
                                   );
                }
            }
        }


        private async Task<MestaProfileData?> AveniaProvider(PayeeEntity payeeFiat)
        {
            _logger.Information(CommonLoggers.AveniaFiatBenificiaryCreationStartedInAveniaProviderMethod, payeeFiat);
            var createBenificiaryDto = new CreateBenificiaryDto();
            var payeeData = FillPayeeDetails(payeeFiat);
            var response = await _mestaProviderService.CreateAveniaBenificiary(createBenificiaryDto, payeeData);
            if (!string.IsNullOrWhiteSpace(response?.Id))
                payeeFiat.BeneficiaryId = Guid.Parse(response.Id);
            _logger.Information(CommonLoggers.AveniaFiatBenificiaryCreationCompletedInAveniaProviderMethod, response);
            return response;
        }

        private PayeeFiatVm FillPayeeDetails(PayeeEntity payeeFiat)
        {
            PayeeFiatVm payeeFiatVm = new PayeeFiatVm();
            payeeFiatVm.FavouriteName = payeeFiat.FavouriteName;
            payeeFiatVm.FullName = payeeFiat.BeneficiaryName;
            payeeFiatVm.BankCode = payeeFiat.BankCode;
            payeeFiatVm.BranchCode = payeeFiat.BranchCode;
            payeeFiatVm.AccountNumber = !string.IsNullOrWhiteSpace(payeeFiat.AccNoorWalletAddress) ? payeeFiat.AccNoorWalletAddress : payeeFiat.IBAN;
            payeeFiatVm.AccountType = payeeFiat.AccountType;
            payeeFiatVm.SwiftRouteBICNumber = !string.IsNullOrWhiteSpace(payeeFiat.SwiftRouteBICNumber) ? payeeFiat.SwiftRouteBICNumber : payeeFiat.BIC; ;
            return payeeFiatVm;
        }

        private async Task InsertAveniaPayeeAccountDetailsToEntity(PayeeEntity payee, MestaProfileData? payload, string id, string remarks, string state, string failedResponse)
        {
            PayeeAccountsDetailsEntity payeeDetails = new PayeeAccountsDetailsEntity();

            payeeDetails.Id = Guid.NewGuid();
            payeeDetails.TypeId = payee.Id;
            payeeDetails.ModuleName = "Payments";
            payeeDetails.ProviderName = "Avenia";
            payeeDetails.ProviderRequestJson = JsonConvert.SerializeObject(payload);
            payeeDetails.ProviderStatus = state;
            payeeDetails.ProviderRefId = id;
            payeeDetails.CreatedDate = DateTime.UtcNow;
            payeeDetails.Remarks = remarks;
            payeeDetails.FailedRemarks = failedResponse;
            _commonContext.payeeAccountsDetailsEntities.Add(payeeDetails);
            await _commonContext.SaveChangesAsync();
        }

        private async Task UpdateAveniaPayeeAccountDetailsToEntity(PayeeAccountsDetailsEntity payeeDetails, MestaProfileData? payload, string id, string remarks, string state, string failedResponse)
        {
            //payeeDetails.TypeId = payee.Id;
            // payeeDetails.ProviderName = "Mesta";
            //payeeDetails.ModuleName = "Payments";
            payeeDetails.ProviderStatus = state;
            payeeDetails.CreatedDate = DateTime.UtcNow;
            payeeDetails.ModifiedDate = DateTime.UtcNow;
            payeeDetails.Remarks = remarks;
            _commonContext.payeeAccountsDetailsEntities.Update(payeeDetails);
            await _commonContext.SaveChangesAsync();
        }

        #endregion Avenia


        private async Task VerifyBank(PayeeState addressbookStatus, PayeeEntity? payee)
        {

            var provider = await _commonContext.productsEntities
                .Where(a => a.Code.ToLower() == "idr"
                         && a.Provider.ToLower().Contains("easylink"))
                .ToListAsync();
            if (addressbookStatus.Status == "Approved")
            {
                if (payee.WalletCode.Trim().ToLower() == "idr" && provider.Any())
                {
                    var banks = _commonContext.countryWityBanksEntities.Where(a => a.BankName == payee.BankName).Select(a => a.EasyLinkBankCode).FirstOrDefault();
                    if (banks != null)
                    {
                        VerifyBankDto verifyBankDto = new()
                        {
                            AccountNumber = payee.AccNoorWalletAddress,
                            BankId = banks != null ? banks : null,
                            PaymentMethod = "2"
                        };
                        var data = await _mestaProviderService.verifyBankAccount(verifyBankDto);
                        if (data.code == 200)
                        {
                            await InsertPayoutPayeeAccountDetailsToEntity(
                                payee, null, null, "IDR payout verification is Success", "Approved", $"IDR payout verification is Success");
                        }
                        else
                        {
                            await InsertPayoutPayeeAccountDetailsToEntity(
                                payee, null, null, "IDR payout  verification is rejected", "Rejected", data.message);
                            throw new DomainException("Invalid bank account number.");
                        }
                    }


                }
            }
        }

        private async Task<ResponseData> VerifyBankStatus(PayeeFiat payeeFiat)
        {
            ResponseData response = new ResponseData();

            var banks = await _commonContext.countryWityBanksEntities
                .Where(a => a.BankName == payeeFiat.BankName)
                .Select(a => a.EasyLinkBankCode)
                .FirstOrDefaultAsync();

            if (banks != null)
            {
                VerifyBankDto verifyBankDto = new()
                {
                    AccountNumber = payeeFiat.AccountNumber,
                    BankId = banks,
                    PaymentMethod = "2"
                };

                var data = await _mestaProviderService.verifyBankAccount(verifyBankDto);

                if (data.code == 200)
                {
                    response.code = 200;
                    response.message = "Bank account verified successfully.";
                }
                else
                {
                    response.code = data.code;
                    response.message = !string.IsNullOrEmpty(data.message)
                        ? data.message
                        : "Bank verification failed.";
                    response.err_code = data.err_code;
                }
            }
            else
            {
                response.code = 400;
                response.message = "Bank not found for the given bank name.";
            }

            return response;
        }



        private static PayeeEntity FillAddressBookUpateInPayeeAccountsEntity(PayeeState addressbookStatus, PayeeEntity payeeAccountsData)
        {
            payeeAccountsData.WhiteListState = addressbookStatus.Status;
            payeeAccountsData.RejectReason = addressbookStatus.RejectReason;
            payeeAccountsData.ModifiedBy = addressbookStatus.ModifiedBy;
            payeeAccountsData.ModifiedDate = DateTime.UtcNow;
            return payeeAccountsData;
        }
        private static void DecryptAddress(Address addressVm)
        {
            //addressVm.Email = addressVm.Email != null ? AesEncryptDecrypt.DecryptString(addressVm.Email) : null;
            //addressVm.PhoneCode = addressVm.PhoneCode != null ? AesEncryptDecrypt.DecryptString(addressVm.PhoneCode) : null;
            //addressVm.PhoneNumber = addressVm.PhoneNumber != null ? AesEncryptDecrypt.DecryptString(addressVm.PhoneNumber) : null;
            addressVm.PostalCode = addressVm.PostalCode != null ? AesEncryptDecrypt.DecryptString(addressVm.PostalCode) : null;
        }

        public async Task<string> SathosiTestDeposit(SathosiSelfSigned saveselfsigneddto, string proofType)
        {
            _logger.Verbose(CommonLoggers.SathosiTestDepositCalledInService, saveselfsigneddto, proofType);
            _logger.Debug(CommonLoggers.ValidatingSathosiTestDepositInService, saveselfsigneddto, proofType);

            var dtoHash = saveselfsigneddto.Hash?.Trim().ToLower();

            //var callbacklogsData = await _commonContext.CallBackLogsEntities.Where(x => x.Payload.Contains("CONFIRMED") && x.Payload.ToLower().Contains(dtoHash)).FirstOrDefaultAsync();
            var callbacklogsData = await _commonContext.CallBackLogsEntities.Where(x => (x.Payload.Contains("CONFIRMED") || x.Payload.Contains("Active") || x.Payload.Contains("CONFIRMING") || x.Payload.Contains("COMPLETED")) && x.Payload.ToLower().Contains(dtoHash)).FirstOrDefaultAsync();
            if (proofType == "Satoshi Test")
            {
                await SathosiTestValidations(saveselfsigneddto, proofType, dtoHash, callbacklogsData);

            }
            if (proofType == "Self")
            {
                return await HandleSelfProofAsync(saveselfsigneddto);
            }
            else
            {
                await HandleExternalProofAsync(saveselfsigneddto);
                _logger.Information(CommonLoggers.SathosiTestDepositExecutionCompleted, saveselfsigneddto, proofType);
                return "save successfully";
            }
        }

        private async Task SathosiTestValidations(SathosiSelfSigned saveselfsigneddto, string proofType, string? dtoHash, CallBackLogsEntity? callbacklogsData)
        {
            if (callbacklogsData == null)
            {
                _logger.Warning(CommonLoggers.SathosiTestDepositInvalidHash, saveselfsigneddto, proofType);
                throw new DomainException(CommonLoggers.TransactionHashisinvalidBlockChain);
            }
            //var payloadJson = callbacklogsData.Payload.Contains(dtoHash);
            var sourceWallet = callbacklogsData.Payload.Contains(saveselfsigneddto.WalletAddress);

            //if (!payloadJson)
            //{
            //    _logger.Warning(CommonLoggers.SathosiTestDepositInvalidHash, saveselfsigneddto, proofType);
            //    throw new DomainException(CommonLoggers.HashVerificationFailed);
            //}


            string? payloadHash = null;
            string? sourceWalletAddress = null;

            switch (callbacklogsData.Source)
            {
                case "FireBlocks":
                    var fbPayload = JsonConvert.DeserializeObject<FireBlocksPayloads>(callbacklogsData.Payload);
                    payloadHash = fbPayload?.data?.txHash?.Trim().ToLower();
                    sourceWalletAddress = fbPayload?.data?.sourceAddress?.Trim();
                    break;

                case "DFNS":
                    var dfnsPayload = JsonConvert.DeserializeObject<DFNSPayload>(callbacklogsData.Payload);
                    payloadHash = dfnsPayload?.Data?.BlockchainEvent?.TxHash?.Trim().ToLower();
                    sourceWalletAddress = dfnsPayload?.Data?.BlockchainEvent?.From;
                    break;

                case "Utila":
                    var utPayload = JsonConvert.DeserializeObject<UTPayload>(callbacklogsData.Payload);
                    payloadHash = utPayload?.Transaction?.Hash?.Trim().ToLower();
                    sourceWalletAddress = utPayload?.Transaction?.Transfers?.FirstOrDefault()?.SourceAddress?.Value;

                    break;

                default:
                    throw new DomainException("Unknown callback source");
            }

            if (payloadHash != dtoHash?.Trim().ToLower())
                throw new DomainException(CommonLoggers.HashVerificationFailed);

            if (!string.Equals(sourceWalletAddress, saveselfsigneddto.WalletAddress, StringComparison.OrdinalIgnoreCase))
                throw new DomainException(CommonLoggers.HashVerificationFailed);

            //if (!sourceWallet)
            //{
            //    throw new DomainException(CommonLoggers.HashVerificationFailed);
            //}

            var selfsignedData = await _commonContext.selfSignedEntities.Where(x => x.Hash == saveselfsigneddto.Hash).FirstOrDefaultAsync();

            if (selfsignedData != null)
            {
                _logger.Warning(CommonLoggers.SathosiTestDepositAlreadyExists, saveselfsigneddto, proofType);
                throw new DomainException(CommonLoggers.Thistransactionalreadyexists);
            }

            var config = await _commonContext.walletConfigurations.Where(c => c.Network.ToLower() == saveselfsigneddto.Network.ToLower()).FirstOrDefaultAsync();

            if (!saveselfsigneddto.Amount.HasValue)
                throw new DomainException(CommonLoggers.AmountIsNull);

            decimal minValue = config?.SelfSignedMinValue ?? 0;
            decimal expectedAmount = saveselfsigneddto.Amount ?? 0m;
            decimal? blockchainAmount = null;

            if (callbacklogsData.Source.Equals("Utila", StringComparison.OrdinalIgnoreCase))
            {
                var utilaPayload = JsonConvert.DeserializeObject<UtilaPayloadData>(callbacklogsData.Payload);
                var amountString = utilaPayload?.Transaction?.Transfers?.FirstOrDefault()?.Amount;
                if (!string.IsNullOrWhiteSpace(amountString) && decimal.TryParse(amountString, out decimal parsedAmount))
                {
                    blockchainAmount = parsedAmount;
                }
            }

            else if (callbacklogsData.Source.Equals("Fireblocks", StringComparison.OrdinalIgnoreCase))
            {
                var fireblocksPayload = JsonConvert.DeserializeObject<FireblocksPayload>(callbacklogsData.Payload);
                blockchainAmount = fireblocksPayload?.Data?.Amount;
            }
            else if (callbacklogsData.Source.Equals("DFNS", StringComparison.OrdinalIgnoreCase))
            {
                var dfnsPayload = JsonConvert.DeserializeObject<DfnsPayload>(callbacklogsData.Payload);

                var blockchainEvent = dfnsPayload?.Data?.BlockchainEvent;
                if (blockchainEvent != null && !string.IsNullOrWhiteSpace(blockchainEvent.Value))
                {
                    if (decimal.TryParse(blockchainEvent.Value, out decimal rawValue))
                    {
                        int assetDecimals = blockchainEvent.Metadata?.Asset?.Decimals ?? 0;
                        decimal computedAmount = rawValue / (decimal)Math.Pow(10, assetDecimals);
                        blockchainAmount = computedAmount;
                    }
                }
            }
            if (blockchainAmount.Value != expectedAmount)
            {
                throw new DomainException("The transaction cannot be verified due to an incorrect amount.");
            }
        }


        private async Task HandleExternalProofAsync(SathosiSelfSigned saveselfsigneddto)
        {
            SathoshiHashRes response = new();

            var providerConfig = TransactionConfiguration();
            var travelRuleProvider = providerConfig.GetValueOrDefault("TravelRule");

            var adminAprrovals = _commonContext.TenantConfigurations.Where(x => x.Name == "TransactionApproval").Select(x => x.ValueorJson).FirstOrDefault();
            var tenantConfigurationData = JsonConvert.DeserializeObject<TenentConfigurationViewModel>(adminAprrovals);

            var paycrypto = tenantConfigurationData.payee_crypto_requires_admin_approval;

            List<AdminSathoshiSweepAddress> adminSweepAddresses =
        JsonConvert.DeserializeObject<List<AdminSathoshiSweepAddress>>(CommonConnection.CompanyConfiguration) ?? new List<AdminSathoshiSweepAddress>();
            var toAddress = adminSweepAddresses.Where(x => x.NetWork != null && x.NetWork.ToLower() == saveselfsigneddto.Network.ToLower() && x.AddressType == "Sathoshi Test").Select(x => x.Address).FirstOrDefault();
            response.from = saveselfsigneddto.WalletAddress;
            response.to = toAddress;
            response.value = decimal.TryParse(saveselfsigneddto.Amount?.ToString(), out var result) ? result.ToString(CultureInfo.InvariantCulture) : "0";
            response.contractRet = "Success";
            response.contractData = new ContractData
            {
                amount = result,
                owner_address = saveselfsigneddto.WalletAddress,
                to_address = toAddress
            };
            if (response != null)
            {
                CommonNetworksRes networksRes = MapTransactionToNetworkRes(saveselfsigneddto, response);
                var payeeAccountsEntity = await _commonContext.payeeEntities.Where(x => x.AccNoorWalletAddress == networksRes.FromAddress && x.CustomerId == saveselfsigneddto.CustomerId).FirstOrDefaultAsync();

                SelfSignedEntity selfSignedEntity = new SelfSignedEntity();
                if (saveselfsigneddto.Amount == networksRes.amount && networksRes.isSuccessful && networksRes.ToAddress == toAddress && payeeAccountsEntity != null)
                {
                    payeeAccountsEntity.WhiteListState = "Approved";
                    payeeAccountsEntity.ModifiedDate = DateTime.UtcNow;
                    _commonContext.Entry(payeeAccountsEntity).State = EntityState.Modified;
                    _commonContext.payeeEntities.Update(payeeAccountsEntity);

                    if (paycrypto == "false" && (travelRuleProvider != null && travelRuleProvider.ToLower() == "sumsub"))
                    {
                        if (payeeAccountsEntity != null && payeeAccountsEntity.WhiteListState.ToLower() == "approved" && payeeAccountsEntity.CurrencyType.ToLower() == "crypto")
                        {
                            await _commonContext.TransactionEntities.Where(x => x.CustomerId == payeeAccountsEntity.CustomerId && x.AccNoOrCryptoAddress == payeeAccountsEntity.AccNoorWalletAddress).ExecuteUpdateAsync(setters => setters
                                    .SetProperty(t => t.PayReceiveABId, payeeAccountsEntity.Id));
                        }
                        AmlServiceBusModelDto aMLServiceBusModelDto = new();
                        aMLServiceBusModelDto.TransactionId = payeeAccountsEntity.Id;
                        aMLServiceBusModelDto.Asset = payeeAccountsEntity.Network;
                        aMLServiceBusModelDto.Address = payeeAccountsEntity.AccNoorWalletAddress;
                        aMLServiceBusModelDto.Direction = "payee";
                        aMLServiceBusModelDto.CustomerId = payeeAccountsEntity.CustomerId;
                        aMLServiceBusModelDto.Provider = travelRuleProvider;

                        SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("TravelRule:ServiceBusPublisher").Value, _configuration.GetSection("TravelRule:ServiceBusTopic").Value);
                        await senders.SendMessage(aMLServiceBusModelDto);

                    }
                    await FillSelfSignedEntityToModel(saveselfsigneddto, selfSignedEntity, "Approved");
                    if (payeeAccountsEntity.WhiteListState.ToLower() == "approved" && CommonConnection.IsAddressBook == false)
                    {
                        Nofitications.SendNofitications(payeeAccountsEntity.CustomerId!.Value, "Payee Approved", $"Your {payeeAccountsEntity.CurrencyType} payee has been {payeeAccountsEntity.WhiteListState} successfully.", CommonConstants.Exchange, "Customer");
                        EmailNotifications.NotificationServiceBus(payeeAccountsEntity.Id, payeeAccountsEntity.CustomerId.Value, "Payee Crypto", "Payee Crypto", "Approved", _configuration, _logger);
                    }
                    else
                    {
                        Nofitications.SendNofitications(payeeAccountsEntity.CustomerId!.Value, "Address Book Approved", $"Your {payeeAccountsEntity.CurrencyType} payee has been {payeeAccountsEntity.WhiteListState} successfully.", CommonConstants.Exchange, "Customer");
                        EmailNotifications.NotificationServiceBus(payeeAccountsEntity.Id, payeeAccountsEntity.CustomerId.Value, "Payee Crypto", "Payee Crypto", "Approved", _configuration, _logger);
                    }
                    await _commonContext.SaveChangesAsync();
                }
                else
                {
                    await FillSelfSignedEntityToModel(saveselfsigneddto, selfSignedEntity, "Rejected");
                    await _commonContext.SaveChangesAsync();
                    FillTransactionsValidationsForSathoshiTest(saveselfsigneddto, networksRes, null!, toAddress ?? string.Empty);
                }
            }
        }

        //private static async Task<SathoshiHashRes> GetTransactionDetails(SathosiSelfSigned saveselfsigneddto, SathoshiHashRes response)
        //{
        //    //if (saveselfsigneddto.TransactionId != null && saveselfsigneddto.Network != null && (saveselfsigneddto.Network.ToLower() == "btc" || saveselfsigneddto.Network.ToLower() == "trc-20"))
        //    //{
        //       //response = await TransactionHashDetails(saveselfsigneddto.TransactionId, saveselfsigneddto.Network);
        //    //}
        //    //else if (!string.IsNullOrEmpty(saveselfsigneddto.TransactionId))
        //    //{
        //    //    //var nodeUrl = "https://mainnet.infura.io/v3/fa69674cebcf48e88aee5fd36b6c7c3e";
        //    //    //var web3 = new Web3(nodeUrl);
        //    //    //var transaction = await web3.Eth.Transactions.GetTransactionByHash.SendRequestAsync(saveselfsigneddto.TransactionId);
        //    //    //response.from = transaction.From;
        //    //    //response.to = transaction.To;
        //    //    //response.value = transaction.Value.ToString();


        //    //    string url = "https://sepolia.infura.io/v3/9d4ec3dab77041e89c4b05d6bd513ce7";

        //    //    var receiptRequestContent = new StringContent($"{{\"jsonrpc\":\"2.0\",\"method\":\"eth_getTransactionReceipt\",\"params\":[\"{saveselfsigneddto.TransactionId}\"],\"id\":1}}", System.Text.Encoding.UTF8, "application/json");
        //    //    HttpResponseMessage receiptResponse = await client.PostAsync(url, receiptRequestContent);
        //    //    receiptResponse.EnsureSuccessStatusCode();
        //    //    string receiptBody = await receiptResponse.Content.ReadAsStringAsync();

        //    //    JObject receipt = JObject.Parse(receiptBody);
        //    //    string status = (string)receipt["result"]["status"];

        //    //    bool isSuccess = status == "0x1";
        //    //    var nodeUrl = "https://sepolia.infura.io/v3/9d4ec3dab77041e89c4b05d6bd513ce7";
        //    //    var web3 = new Web3(nodeUrl);
        //    //    var transaction = await web3.Eth.Transactions.GetTransactionByHash.SendRequestAsync(saveselfsigneddto.TransactionId);
        //    //    response.from = transaction.From;
        //    //    response.to = transaction.To;
        //    //    response.value = transaction.Value.ToString();



        //}

        //    return response;
        //}

        private static CommonNetworksRes MapTransactionToNetworkRes(SathosiSelfSigned saveselfsigneddto, SathoshiHashRes response)
        {
            CommonNetworksRes networksRes = new();

            if (response.addresses != null && response.addresses.Count > 0 && saveselfsigneddto.Network != null && saveselfsigneddto.Network.ToLower() == "btc")
            {
                networksRes.FromAddress = !string.IsNullOrEmpty(response.addresses[0]) ? response.addresses[0] : string.Empty;
                networksRes.ToAddress = (response.addresses.Count > 1 && !string.IsNullOrEmpty(response.addresses[1])) ? response.addresses[1] : string.Empty;
                networksRes.amount = (response.total != null ? response.total.Value : 0M) / 100000000;
                networksRes.isSuccessful = response.confirmations > 0;
            }
            if (response.contractData != null && !string.IsNullOrEmpty(response.contractData.owner_address) && saveselfsigneddto.Network != null && saveselfsigneddto.Network.ToLower() == "trc-20")
            {
                networksRes.FromAddress = response.contractData.owner_address;
                networksRes.ToAddress = !string.IsNullOrEmpty(response.contractData.to_address) ? response.contractData.to_address : string.Empty;
                networksRes.amount = (response.contractData != null ? response.contractData.amount : 0M);
                networksRes.isSuccessful = string.Equals(response.contractRet, "SUCCESS", StringComparison.OrdinalIgnoreCase);
            }
            if (!string.IsNullOrEmpty(response.from) && saveselfsigneddto.Network != null && (saveselfsigneddto.Network.ToLower() != "btc" && saveselfsigneddto.Network.ToLower() != "trc-20"))
            {
                //BigInteger wei = BigInteger.Parse("1000000000000000000");
                networksRes.FromAddress = response.from;
                networksRes.ToAddress = !string.IsNullOrEmpty(response.to) ? response.to : string.Empty;
                networksRes.amount = (response.value != null ? Convert.ToDecimal(response.value) : 0M);
                networksRes.isSuccessful = string.Equals(response.contractRet, "SUCCESS", StringComparison.OrdinalIgnoreCase);
            }

            return networksRes;
        }

        private async Task<string> HandleSelfProofAsync(SathosiSelfSigned saveselfsigneddto)
        {
            try
            {
                var providerConfig = TransactionConfiguration();
                var travelRuleProvider = providerConfig.GetValueOrDefault("TravelRule");

                var adminAprrovals = _commonContext.TenantConfigurations.Where(x => x.Name == "TransactionApproval").Select(x => x.ValueorJson).FirstOrDefault();
                var tenantConfigurationData = JsonConvert.DeserializeObject<TenentConfigurationViewModel>(adminAprrovals);

                var paycrypto = tenantConfigurationData.payee_crypto_requires_admin_approval;

                var accountsEntity = await _commonContext.payeeEntities.Where(x => x.AnalyticsId == saveselfsigneddto.IframId.ToString()).FirstOrDefaultAsync();
                if (accountsEntity != null)
                {
                    if (accountsEntity.AccNoorWalletAddress != saveselfsigneddto.WalletAddress)
                    {
                        throw new DomainException(CommonConstants.PleaseSignWithProvidedWalletAddress);
                    }
                    accountsEntity.WhiteListState = "Approved";
                    accountsEntity.ModifiedDate = DateTime.UtcNow;
                    _commonContext.Entry(accountsEntity).State = EntityState.Modified;
                    _commonContext.payeeEntities.Update(accountsEntity);
                    SelfSignedEntity selfSignedEntity = new SelfSignedEntity();
                    await FillSelfSignedEntityToModel(saveselfsigneddto, selfSignedEntity, "Approved");

                    if (paycrypto == "false" && (travelRuleProvider != null && travelRuleProvider.ToLower() == "sumsub"))
                    {
                        if (accountsEntity != null && accountsEntity.WhiteListState.ToLower() == "approved" && accountsEntity.CurrencyType.ToLower() == "crypto")
                        {
                            await _commonContext.TransactionEntities.Where(x => x.CustomerId == accountsEntity.CustomerId && x.AccNoOrCryptoAddress == accountsEntity.AccNoorWalletAddress).ExecuteUpdateAsync(setters => setters
                                    .SetProperty(t => t.PayReceiveABId, accountsEntity.Id));
                        }
                        AmlServiceBusModelDto aMLServiceBusModelDto = new();
                        aMLServiceBusModelDto.TransactionId = accountsEntity.Id;
                        aMLServiceBusModelDto.Asset = accountsEntity.Network;
                        aMLServiceBusModelDto.Address = accountsEntity.AccNoorWalletAddress;
                        aMLServiceBusModelDto.Direction = "payee";
                        aMLServiceBusModelDto.CustomerId = accountsEntity.CustomerId;
                        aMLServiceBusModelDto.Provider = travelRuleProvider;

                        SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("TravelRule:ServiceBusPublisher").Value, _configuration.GetSection("TravelRule:ServiceBusTopic").Value);
                        await senders.SendMessage(aMLServiceBusModelDto);
                    }
                    await _commonContext.SaveChangesAsync();
                    _logger.Information(LoggerMessages.SelfSignedSaveExecutionCompleted);
                    if (accountsEntity.WhiteListState.ToLower() == "approved" && CommonConnection.IsAddressBook == false)
                    {
                        Nofitications.SendNofitications(accountsEntity.CustomerId!.Value, "Payee Approved", $"Your {accountsEntity.CurrencyType} payee has been {accountsEntity.WhiteListState} successfully.", CommonConstants.Exchange, "Customer");
                        EmailNotifications.NotificationServiceBus(accountsEntity.Id, accountsEntity.CustomerId.Value, "Payee Crypto", "Payee Crypto", "Approved", _configuration, _logger);
                    }
                    else
                    {
                        Nofitications.SendNofitications(accountsEntity.CustomerId!.Value, "Address Book Approved", $"Your {accountsEntity.CurrencyType} payee has been {accountsEntity.WhiteListState} successfully.", CommonConstants.Exchange, "Customer");
                        EmailNotifications.NotificationServiceBus(accountsEntity.Id, accountsEntity.CustomerId.Value, "Payee Crypto", "Payee Crypto", "Approved", _configuration, _logger);
                    }
                    return "save successfully";
                }
                else
                {
                    _logger.Warning(CommonLoggers.InvalidSathosiTestDepositDetails);
                    throw new DomainException("please enter valid details");
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static async Task<SathoshiHashRes> TransactionHashDetails(string txId, string network)
        {
            string url = string.Empty;
            HttpResponseMessage response;
            string responseBody = string.Empty;
            if (network.ToLower() == "btc")
            {
                url = $"https://api.blockcypher.com/v1/btc/main/txs/{txId}";
            }
            else if (network.ToLower() == "trc-20")
            {
                url = $"https://apilist.tronscan.org/api/transaction-info?hash={txId}";
            }
            response = await client.GetAsync(url);
            SathoshiHashRes res = new();
            if (response.StatusCode == System.Net.HttpStatusCode.OK || response.StatusCode == System.Net.HttpStatusCode.Created || response.IsSuccessStatusCode)
            {
                responseBody = await response.Content.ReadAsStringAsync();
                res = JsonConvert.DeserializeObject<SathoshiHashRes>(responseBody) ?? throw new InvalidOperationException("Failed to deserialize response.");
                return res!;
            }
            else
                throw new DomainException("transaction not found.");
        }

        public async Task<SelfSignedModel> GetSelfSignedDetails(string coin, string network, string address, Guid customerId)
        {
            try
            {

                _logger.Verbose(CommonLoggers.SelfSignedDetailsCalledInService, customerId, network, address);
                _logger.Debug(CommonLoggers.RetrievingSelfSignedDetailsInService, customerId, network, address);

                var payeeDetails = await _commonContext.payeeEntities
                    .Where(payee => payee.CustomerId == customerId && payee.WalletCode.ToLower() == coin.ToLower() &&
                                    payee.Network != null &&
                                    payee.Network.ToLower() == network.ToLower() &&
                                    payee.AccNoorWalletAddress == address)
                    .FirstOrDefaultAsync();
                string? code = coin.ToUpper() switch
                {
                    "USDT" when network.Equals("erc-20", StringComparison.OrdinalIgnoreCase) => "USDT",
                    "USDT" when network.Equals("trc-20", StringComparison.OrdinalIgnoreCase) => "USDT",
                    "USDT" when network.Equals("bep-20", StringComparison.OrdinalIgnoreCase) => "USDT",
                    "USDC" when network.Equals("erc-20", StringComparison.OrdinalIgnoreCase) => "USDC",
                    "USDC" when network.Equals("trc-20", StringComparison.OrdinalIgnoreCase) => "USDC",
                    "USDC" when network.Equals("polygon", StringComparison.OrdinalIgnoreCase) => "USDC",
                    "BTC" => "BTC",
                    "ETH" => "ETH",
                    "TRX" => "TRX",
                    "SOL" => "SOL",
                    "arbitrum" => "Arbitrum One",
                    _ => coin.ToUpper()
                };

                string? networkForSweep = network.ToLower() switch
                {
                    "myrc" => "Arbitrum",
                    "xsgd" => "Arbitrum",
                    _ => network
                };
                int expireHours = Convert.ToInt32(_configuration["SathoshiAmountExpireTime"]);

                DateTime? payeeExpiryDate = payeeDetails?.ModifiedDate?.AddHours(expireHours)
                                         ?? payeeDetails?.CreatedDate?.AddHours(expireHours);

                List<AdminSathoshiSweepAddress> adminSweepAddresses =
            JsonConvert.DeserializeObject<List<AdminSathoshiSweepAddress>>(CommonConnection.CompanyConfiguration) ?? new List<AdminSathoshiSweepAddress>();

                var sweepAddress = adminSweepAddresses.FirstOrDefault(a => (a.AddressType == "Sathoshi Test" || a.AddressType == "Satoshi Test") &&
            string.Equals(a.NetWork, networkForSweep, StringComparison.OrdinalIgnoreCase));

                var config = await _commonContext.walletConfigurations.Where(c => c.Network.ToLower() == network.ToLower() && c.WalletCode == coin).FirstOrDefaultAsync();

                decimal minValue = config.SelfSignedMinValue ?? 0m;
                decimal maxValue = config.SelfSignedMaxValue ?? 0m;

                decimal randomAmount = minValue;

                if (maxValue > minValue)
                {
                    var rnd = new Random();
                    double fraction = rnd.NextDouble();
                    randomAmount = minValue + (decimal)fraction * (maxValue - minValue);
                }

                //randomAmount = Math.Round(randomAmount, 6);
                randomAmount = coin.ToUpper() == "USDT" || coin.ToUpper() == "USDC" ? Math.Round(randomAmount, 2) : Math.Round(randomAmount, 6);
                var selfSignedDetails = new SelfSignedModel
                {
                    Id = Guid.NewGuid(),
                    ProofType = "Satoshi Test",
                    Asset = network,
                    //Code = code,
                    FromAddress = address,
                    ToAddress = sweepAddress?.Address,
                    Status = "Pending",
                    //Amount = (payeeDetails != null && payeeDetails.Amount.HasValue) ? payeeDetails.Amount.Value : randomAmount,
                    Amount = (payeeDetails != null && payeeDetails.Amount.HasValue) ? (coin.ToUpper() == "USDT" || coin.ToUpper() == "USDC" ? Math.Round(payeeDetails.Amount.Value, 2) : Math.Round(payeeDetails.Amount.Value, 6)) : randomAmount,
                    CreatedDate = payeeExpiryDate ?? DateTime.UtcNow.AddHours(expireHours)
                };

                _logger.Information(CommonLoggers.SelfSignedDetailsExecutionCompleted, customerId, network, address);
                return selfSignedDetails ?? new SelfSignedModel();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<SelfSignedModel> GetSelfSignedDetailsData(string network, string address, Guid customerId)
        {
            _logger.Verbose(CommonLoggers.SelfSignedDetailsCalledInService, customerId, network, address);
            _logger.Debug(CommonLoggers.RetrievingSelfSignedDetailsInService, customerId, network, address);

            var payeeDetails = await _commonContext.payeeEntities
                                .Where(payee => payee.CustomerId == customerId &&
                                                payee.Network != null &&
                                                payee.Network.ToLower() == network.ToLower() &&
                                                payee.AccNoorWalletAddress == address)
                                .FirstOrDefaultAsync();

            int expireHours = Convert.ToInt32(_configuration["SathoshiAmountExpireTime"]);

            DateTime? payeeExpiryDate = payeeDetails?.ModifiedDate?.AddHours(expireHours)
                                     ?? payeeDetails?.CreatedDate?.AddHours(expireHours);

            List<AdminSathoshiSweepAddress> adminSweepAddresses =
        JsonConvert.DeserializeObject<List<AdminSathoshiSweepAddress>>(CommonConnection.CompanyConfiguration) ?? new List<AdminSathoshiSweepAddress>();

            var sweepAddress = adminSweepAddresses.FirstOrDefault(a => (a.AddressType == "Sathoshi Test" || a.AddressType == "Satoshi Test") && a.NetWork.ToLower() == network.ToLower());
            decimal minValue = sweepAddress.SelfSignedMinValue ?? 0m;
            decimal maxValue = sweepAddress.SelfSignedMaxValue ?? 0m;

            decimal randomAmount = minValue;

            if (maxValue > minValue)
            {
                var rnd = new Random();
                double fraction = rnd.NextDouble();
                randomAmount = minValue + (decimal)fraction * (maxValue - minValue);
            }

            randomAmount = sweepAddress.Coin.ToLower() == "trx" || sweepAddress.Coin.ToLower() == "pol" ? Math.Round(randomAmount, 2) : Math.Round(randomAmount, 6);
            var selfSignedDetails = new SelfSignedModel
            {
                Id = Guid.NewGuid(),
                ProofType = "Satoshi Test",
                Asset = network,
                FromAddress = address,
                ToAddress = sweepAddress?.Address,
                Status = "Pending",
                Amount = (payeeDetails != null && payeeDetails.Amount.HasValue) ? (sweepAddress.Coin.ToLower() == "trx" || sweepAddress.Coin.ToLower() == "pol" ? Math.Round(payeeDetails.Amount.Value, 2) : Math.Round(payeeDetails.Amount.Value, 6)) : randomAmount,
                CreatedDate = payeeExpiryDate ?? DateTime.UtcNow.AddHours(expireHours)
            };

            _logger.Information(CommonLoggers.SelfSignedDetailsExecutionCompleted, customerId, network, address);
            return selfSignedDetails ?? new SelfSignedModel();
        }


        private decimal GetCurrencyInCrypto(string coin, string currency, decimal currencyAmount)
        {
            string? rate = null;

            PollySharpService _pollySharpService = new PollySharpService(_logger);
            rate = _pollySharpService.GetMethod(CommonConnection.IntegrationURL, CommonConnection.SubUrl + "api/Ticker/Kraken.Public.GetFiatToCryptoTickerValue?price=" + currencyAmount + "&from=" + currency + "&to=" + coin + "").Result;
            if (!string.IsNullOrEmpty(rate) && decimal.TryParse(rate, out var decimalRate))
            {
                return decimalRate;
            }
            else
            {
                return 0;
            }
        }


        public IQueryable<NoticeSummary> Notices()
        {
            IQueryable<NoticeSummary> notesGrids = _commonContext.notesEntities
                                                    .OrderByDescending(x => x.CreatedDate)
                                                    .Select(notes => new NoticeSummary
                                                    {
                                                        Id = notes.Id,
                                                        Name = notes.Name,
                                                        FromDate = notes.FromDate,
                                                        ToDate = notes.ToDate,
                                                        Status = notes.Status.HasValue ? (RecordStatus)notes.Status.Value : (RecordStatus?)null,
                                                    });

            return notesGrids;
        }

        public async Task<Notice> SaveNotes(Notice notesModel, Guid customerId)
        {
            NotesEntity? notes = await _commonContext.notesEntities.Where(x => x.Name == notesModel.Name).FirstOrDefaultAsync();
            _logger.Information(CommonConstants.SaveNoteExecutionStartedInService, notesModel);
            if (notes != null)
            {
                throw new DomainException($"A note with the name '{notesModel.Name}' already exists. Please choose a different name.");
            }
            if (notes == null)
            {
                Guid NoteId = Guid.NewGuid();
                if (notesModel.CustomerIds != null && notesModel.CustomerIds.Count == 0)
                {
                    NotesEntity notesEntity = CreateNoteEntity(notesModel, NoteId);
                    _commonContext.notesEntities.Add(notesEntity);
                }
                else if (notesModel.CustomerIds != null && notesModel.CustomerIds.Count > 0)
                {
                    AddNoteCustomers(notesModel, NoteId);
                }
                await _commonContext.SaveChangesAsync();
                //await PublishNoteToServiceBus(NoteId);
                _auditLogInsertion.InsertAuditLog(customerId, CommonConstants.Settings, CommonConstants.Notices, "", "", notesModel.Metadata, JsonConvert.SerializeObject(notesModel), "Notices saved succesfully", NoteId, _logger, _configuration);
            }
            return notesModel;
        }
        public async Task<Notice> UpdateNotes(Notice notesModel, Guid customerid)
        {
            NotesEntity? notes = await _commonContext.notesEntities.Where(x => x.Id == notesModel.Id).FirstOrDefaultAsync();
            _logger.Information(CommonConstants.SaveNoteExecutionStartedInService, notesModel);
            if (notes != null)
            {
                notes.Name = notesModel.Name;
                notes.FromDate = notesModel.FromDate;
                notes.ToDate = notesModel.ToDate;
                notes.Note = notesModel.Note;

                List<NotesCustomerEntity> existingNotesCustomers = await _commonContext.notesCustomerEntities.Where(x => x.NoteId == notes.Id)
           .ToListAsync();

                var newCustomerIds = notesModel.CustomerIds ?? new List<Guid>();

                var existingCustomerIds = existingNotesCustomers.Select(x => x.CustomerId).ToList();

                var toDelete = existingNotesCustomers.Where(x => !newCustomerIds.Contains(x.CustomerId.Value)).ToList();
                if (toDelete.Any())
                {
                    _commonContext.notesCustomerEntities.RemoveRange(toDelete);
                }

                var toInsert = newCustomerIds.Where(id => !existingCustomerIds.Contains(id)).ToList();
                foreach (var customerId in toInsert)
                {
                    NotesCustomerEntity newEntity = new NotesCustomerEntity
                    {
                        Id = Guid.NewGuid(),
                        NoteId = notes.Id,
                        CustomerId = customerId,
                        Status = (int)RecordStatus.Active
                    };
                    _commonContext.notesCustomerEntities.Add(newEntity);
                }
                await _commonContext.SaveChangesAsync();
                _auditLogInsertion.InsertAuditLog(customerid, CommonConstants.Settings, CommonConstants.Notices, "", "", notesModel.Metadata, JsonConvert.SerializeObject(notesModel), "Notices updated succesfully", notes.Id, _logger, _configuration);
            }
            return notesModel;
        }
        private async Task PublishNoteToServiceBus(Guid NoteId)
        {
            var serviceBusClient = _configuration.GetSection("notices:ServiceBusPublisher").Value;
            var serviceBusTopic = _configuration.GetSection("notices:ServiceBusTopic").Value;
            if (serviceBusClient != null && serviceBusTopic != null)
            {
                var sender = new SBPublisher(_configuration, _logger, serviceBusClient, serviceBusTopic);
                await sender.SendMessage(NoteId);
            }
        }

        private void AddNoteCustomers(Notice notesModel, Guid NoteId)
        {
            NotesEntity notesEntity = new NotesEntity
            {
                Id = NoteId,
                Name = notesModel.Name,
                FromDate = notesModel.FromDate,
                ToDate = notesModel.ToDate,
                Note = notesModel.Note,
                Status = notesModel.Status.HasValue ? (int)notesModel.Status.Value : null,
                CreatedBy = notesModel.CreatedBy,
                CreatedDate = DateTime.UtcNow,
            };
            _commonContext.notesEntities.Add(notesEntity);
            if (notesModel.CustomerIds != null)
            {
                foreach (var customerid in notesModel.CustomerIds)
                {
                    NotesCustomerEntity notesCustomerEntity = new();
                    notesCustomerEntity.Id = Guid.NewGuid();
                    notesCustomerEntity.NoteId = notesEntity.Id;
                    notesCustomerEntity.CustomerId = customerid;
                    notesCustomerEntity.Status = (int)RecordStatus.Active;
                    _commonContext.notesCustomerEntities.Add(notesCustomerEntity);
                }
            }
        }

        private static NotesEntity CreateNoteEntity(Notice notesModel, Guid NoteId)
        {
            return new NotesEntity
            {
                Id = NoteId,
                Name = notesModel.Name,
                FromDate = notesModel.FromDate,
                ToDate = notesModel.ToDate,
                Note = notesModel.Note,
                Status = notesModel.Status.HasValue ? (int)notesModel.Status.Value : null,
                CreatedBy = notesModel.CreatedBy,
                CreatedDate = DateTime.UtcNow,
            };
        }

        public async Task<Notice> GetNoteDetails(Guid id)
        {
            Notice? notesModel = null;

            _logger.Information(CommonConstants.GetNoteDetailsExecutionStartedInService, id);
            if (id == Guid.Empty)
            {
                return new Notice();
            }
            notesModel = await _commonContext.notesEntities.Where(n => n.Id == id).Select(n => new Notice
            {
                Id = n.Id,
                Name = n.Name,
                FromDate = n.FromDate,
                ToDate = n.ToDate,
                Note = n.Note,
            }).FirstOrDefaultAsync();

            if (notesModel != null)
            {
                var customerNotesListData = await _commonContext.notesCustomerEntities.Where(a => a.NoteId == notesModel.Id).ToListAsync();
                if (customerNotesListData.Count > 0)
                {
                    var customerNoteIds = customerNotesListData.Where(note => note.CustomerId.HasValue).Select(note => note.CustomerId.Value).Distinct().ToList();
                    var customerListData = await _commonContext.CustomerEntities.Where(customer => customerNoteIds.Contains(customer.Id)).ToListAsync();
                    notesModel.CustomerName = customerListData.Select(customer => customer.FullName ?? string.Empty).ToList();
                    notesModel.CustomerIds = customerNoteIds;
                }
            }
            if (notesModel == null)
            {
                return new Notice();
            }
            _logger.Information(CommonConstants.GetNoteDetailsExecutionSuccessfullyInService, id);
            return notesModel;
        }

        public async Task<string> UpdateNoticeStatus(Guid id, string action)
        {
            NotesEntity? notes = await _commonContext.notesEntities.Where(x => x.Id == id).FirstOrDefaultAsync();
            _logger.Information(CommonConstants.UpdateStatusNoteExecutionStartedInService, id);
            if (notes != null)
            {
                if (string.Equals(action, "enable", StringComparison.OrdinalIgnoreCase))
                {
                    notes.Status = (int)RecordStatus.Active;
                }
                else if (string.Equals(action, "disable", StringComparison.OrdinalIgnoreCase))
                {
                    notes.Status = (int)RecordStatus.Inactive;
                }
                _commonContext.notesEntities.Update(notes);
            }
            await _commonContext.SaveChangesAsync();
            _logger.Information(CommonConstants.UpdateStatusNoteExecutionSuccessfullyInService, id);
            //_auditLogInsertion.InsertAuditLog(notes.Id, CommonConstants.Settings, CommonConstants.Notices, "", "", notesModel.Metadata, JsonConvert.SerializeObject(notesModel), "Buy crypto", notes.Id, _logger, _configuration);

            return CommonConstants.StatusUpdatedSucessFully;
        }

        public async Task<List<PayeesKpi>> GetPayeeKpis(Guid customerId)
        {
            _logger.Verbose(CommonLoggers.PayeeKpisCalledInService, customerId);
            _logger.Debug(CommonLoggers.RetrievingPayeeKpisInService, customerId);
            var cryptoPayeesCount = await _commonContext.payeeEntities.Where(x => x.CustomerId == customerId && x.CurrencyType == "Crypto").CountAsync();
            var fiatPayeesCount = await _commonContext.payeeEntities.Where(x => x.CustomerId == customerId && x.CurrencyType == "Fiat").CountAsync();
            var result = new List<PayeesKpi>
                          {
                              new PayeesKpi()
                              {
                                  Name = "Total",
                                  Value = fiatPayeesCount+cryptoPayeesCount,
                                  IsCount = true
                              },
                              new PayeesKpi()
                              {
                                  Name = "Crypto",
                                  Value =cryptoPayeesCount,
                                  IsCount = true
                              },
                              new PayeesKpi()
                              {
                                  Name = "Fiat",
                                  Value =fiatPayeesCount,
                                  IsCount = true
                              }
                          };
            _logger.Information(CommonLoggers.GetPayeesKpisCompletedInService, customerId);
            return result;
        }

        public async Task<IQueryable<PayeesSummary>> GetCryptoPayees(Guid customerId, string? netWork, string? search, bool? isCoolingPeriod, string? feature, string? action)
        {
            _logger.Verbose(CommonLoggers.CryptoPayeesCalledInService, customerId);
            _logger.Debug(CommonLoggers.RetrievingCryptoPayeesInService, customerId);

            var query = _commonContext.payeeEntities
                           .AsNoTracking()
                           .Where(p => p.CustomerId == customerId && p.CurrencyType == "Crypto");


            //if (!string.IsNullOrWhiteSpace(currency) && currency != "null")
            //{
            //    var normalizedCurrency = currency.Trim().ToLower();
            //    query = query.Where(p => p.WalletCode.ToLower() == normalizedCurrency);
            //}

            if (!string.IsNullOrWhiteSpace(netWork) && netWork != "null")
            {
                var normalizedNetwork = netWork.Trim().ToLower();
                query = query.Where(p => p.Network.ToLower() == normalizedNetwork);
            }

            if (!string.IsNullOrWhiteSpace(search) && search != "null")
            {
                var normalizedSearch = search.Trim().ToLower();
                query = query.Where(p =>
                    p.WalletCode.ToLower().Contains(normalizedSearch) ||
                    p.WhiteListState.ToLower().Contains(normalizedSearch) ||
                    p.FavouriteName.ToLower().Contains(normalizedSearch));
            }

            if (isCoolingPeriod.HasValue)
            {
                query = query.Where(p => p.IsCoolingPeriod == isCoolingPeriod.Value); // adjust the field name
            }
            if (string.IsNullOrWhiteSpace(feature) || feature.ToLower() != "payees")
            {
                query = query.Where(p =>
                    p.Status == RecordStatus.Active &&
                    (p.WhiteListState.ToLower() == "approved" || p.IsOnTheGo));
            }
            if (action != null && (action.ToLower() == "withdraw crypto") && CommonConnection.IsOnlyWhitelistAddresses == "true")
            {
                query = from p in query
                        join d in _commonContext.payeeAccountsDetailsEntities
                            on p.Id equals d.TypeId
                        where d.ProviderStatus.ToLower() == "approved"
                        select p;
            }
            var result = query
                .OrderByDescending(p => p.CreatedDate)
                .Select(p => new PayeesSummary
                {
                    Id = p.Id,
                    FavoriteName = p.FavouriteName,
                    Type = p.CurrencyType,
                    Currency = p.WalletCode,
                    State = p.WhiteListState,
                    Network = p.Network,
                    Status = p.WhiteListState == "Rejected" ? RecordStatus.Inactive : p.Status ?? RecordStatus.Inactive,
                    WalletAddress = p.AccNoorWalletAddress,
                })
                .AsQueryable();

            _logger.Information(CommonLoggers.GetPayeesCryptoExecutionCompletedInService, customerId);
            return await Task.FromResult(result);
        }



        public async Task<IQueryable<PayeesSummary>> GetFiatPayees(Guid customerId, string? currency, string? search, bool? isCoolingPeriod, string? feature)
        {
            _logger.Verbose(CommonLoggers.PayeesFiatCalledInService, customerId);
            _logger.Debug(CommonLoggers.RetrievingPayeesFiatInService, customerId, search);

            var hasFeature = !string.IsNullOrWhiteSpace(feature);
            var normalizedFeature = (feature?.Trim() == "payoutcrypto" || feature?.Trim() == "payoutfiat") ? "payments" : feature?.Trim();
            string? payeeAccountType = null;

            var normalizedSearch = search?.Trim().ToLower();


            if (hasFeature)
            {
                var product = await _commonContext.productsEntities.FirstOrDefaultAsync(x => x.AppName.ToLower() == normalizedFeature.ToLower());
                payeeAccountType = product?.PayeeAccountTypes;
            }
            var query = _commonContext.payeeEntities.Where(p => p.CustomerId == customerId && p.CurrencyType == "Fiat" && (payeeAccountType == null || p.AddressType == payeeAccountType) &&
                (
                    string.IsNullOrWhiteSpace(normalizedSearch) || normalizedSearch == "null" ||
                    (!string.IsNullOrEmpty(p.FavouriteName) && p.FavouriteName.ToLower().Contains(normalizedSearch)) ||
                    (!string.IsNullOrEmpty(p.WhiteListState) && p.WhiteListState.ToLower().Contains(normalizedSearch)) ||
                    (!string.IsNullOrEmpty(p.WalletCode) && p.WalletCode.ToLower().Contains(normalizedSearch))
                )
            );
            if (!string.IsNullOrWhiteSpace(currency) && currency.ToLower() != "null")
            {
                query = query.Where(p => p.WalletCode == currency);
                var data = query.ToList();
            }

            if (isCoolingPeriod.HasValue && normalizedFeature != "payees")
            {
                query = query.Where(p => p.IsCoolingPeriod == isCoolingPeriod.Value || p.IsOnTheGo == true);
                var data1 = query.ToList();

            }

            if (hasFeature && normalizedFeature != "payees" && feature.ToLower() != "payoutfiat")
            {
                query = from p in query
                        join d in _commonContext.payeeAccountsDetailsEntities
                            on p.Id equals d.TypeId into pdGroup
                        from d in pdGroup.DefaultIfEmpty()
                        where (d == null || (
                                  d.ModuleName == normalizedFeature &&
                                  (
                                      d.ProviderStatus.ToLower() == "approved" || d.ProviderStatus.ToLower() == "not submitted" || d.ProviderStatus.ToLower() == "pending" ||
                                      (d.ProviderStatus.ToLower() == "submitted" && p.IsOnTheGo == true)
                                  )
                              ))
                              && p.Status == RecordStatus.Active
                              && (p.WhiteListState.ToLower() == "approved" || p.IsOnTheGo == true)
                        select p;

                var query1 = query.ToList();


            }
            else if (normalizedFeature != "payees" || !hasFeature)
            {
                query = query.Where(p => p.Status == RecordStatus.Active && (p.WhiteListState.ToLower() == "approved" || p.IsOnTheGo == true) && p.WhiteListState.ToUpper() != "REJECTED");
            }

            if (feature?.ToLower() == "payoutfiat")
            {


                string? accountType = await _commonContext.productPairsEntities
        .Where(x => x.Pair.ToLower() == currency.ToLower() && x.Action.ToLower() == feature)
        .Select(x => x.PayeeAccountTypes)
        .FirstOrDefaultAsync();

                var accountTypesList = accountType.Split(',').Select(a => a.Trim().ToLower());
                query = query.Where(a => accountTypesList.Contains(a.AccountType.ToLower()));
                var data5 = query.ToList();
                if (currency.ToLower() == "idr")
                {
                    query = from p in query
                            join d in _commonContext.payeeAccountsDetailsEntities
                                on p.Id equals d.TypeId into pdGroup
                            from d in pdGroup.DefaultIfEmpty()
                            where (d == null || (
                                      d.ModuleName == "Payments" && (d.ProviderName == "EasyLink" || d.ProviderName == "Mesta") &&
                                      (
                                          d.ProviderStatus.ToLower() == "approved" || d.ProviderStatus.ToLower() == "not submitted" ||
                                          (d.ProviderStatus.ToLower() == "submitted" && p.IsOnTheGo == true)
                                      )
                                  ))
                                  && p.Status == RecordStatus.Active
                                  && (p.WhiteListState.ToLower() == "approved" || p.IsOnTheGo == true)
                            select p;
                    var query3 = query.ToList();
                }
            }


            var result = from p in query
                         join d in _commonContext.payeeAccountsDetailsEntities
                             on p.Id equals d.TypeId into pdGroup
                         from d in pdGroup.OrderByDescending(x => x.CreatedDate).Take(1).DefaultIfEmpty() // latest record if multiple
                         orderby p.CreatedDate descending
                         select new PayeesSummary
                         {
                             Id = p.Id,
                             FavoriteName = p.FavouriteName,
                             Type = p.CurrencyType,
                             Currency = p.WalletCode,
                             State = p.WhiteListState,
                             AccountType = p.AccountType,
                             Status = p.Status ?? RecordStatus.Inactive,
                             WalletAddress = p.AccNoorWalletAddress,
                             AccountNoOrAddress = !string.IsNullOrWhiteSpace(p.AccNoorWalletAddress) ? p.AccNoorWalletAddress : p.IBAN,
                             Name = p.HolderName,
                             ProviderStatus = d != null ? d.ProviderStatus : null,
                             IsEditable = d != null && d.ProviderStatus.ToLower() == "rejected"
                         };
            _logger.Information(CommonLoggers.GetPayeesFiatExecutionCompletedInService, customerId);
            return await Task.FromResult(result);
        }



        public List<Statuses<Guid>> StatechangeLU(string screenName, string fromStatus)
        {
            _logger.Information(CommonLoggers.Statechange_Method_Request_Came_In_Service, screenName);

            var noofScreens = screenName?.Split(',').Select(name => name.Trim()).ToList() ?? new List<string>();
            List<Statuses<Guid>> data = new List<Statuses<Guid>>();
            foreach (var screen in noofScreens)
            {
                if (!string.IsNullOrEmpty(screen) && !string.IsNullOrEmpty(fromStatus))
                {
                    var statechangeLU = _commonContext.StateChangeEntity.Where(x => x.Type != null && x.FromState != null &&
                            string.Equals(x.Type, screen, StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(x.FromState, fromStatus, StringComparison.OrdinalIgnoreCase))
                        .Select(a => a.ToStates).FirstOrDefault();

                    if (!string.IsNullOrEmpty(statechangeLU))
                    {
                        data = statechangeLU.Split(',')
                            .Select(x => new Statuses<Guid>()
                            {
                                Id = Guid.NewGuid(),
                                Code = x,
                                Name = x
                            })
                            .DistinctBy(x => x.Name)
                            .ToList();
                    }
                }
            }

            _logger.Information(CommonLoggers.Statechange_Method_Executed_Successfully);
            return data;
        }

        public async Task<KycImages> KYCInformation()
        {
            _logger.Verbose(CommonLoggers.KYCInformationCalledInService);
            _logger.Debug(CommonLoggers.RetrievingKYCInformationInService);

            KycImages kYCInformation = new KycImages();
            var kycConfiguration = await GetConfiguration("KYC DummyInformation");

            if (!string.IsNullOrEmpty(kycConfiguration))
            {
                MapKYCInformation(kYCInformation, kycConfiguration);
            }
            _logger.Information(CommonLoggers.KYCInformationExecutionCompleted);
            return kYCInformation;
        }

        public async Task<string> GetConfiguration(string type)
        {
            return await Task.Run(() =>
            {
                var configQuery = EnvConfiguration.GetENVConfiguration.config.Where(c => c.Name == type).Select(c => c.ValueorJson).FirstOrDefault();
                return configQuery ?? string.Empty;
            });
        }

        public byte[] FilePreview(Guid docId)
        {
            _logger.Information(LoggerMessages.FilePreviewExecutionStartedInApplicationService);
            byte[] bytes = Array.Empty<byte>();
            string document = _commonContext.DocRepositoryEntities.Where(x => x.Id == docId).Select(x => x.BlobFileName).FirstOrDefault() ?? string.Empty;
            BlobServiceClient blobServiceClient = new BlobServiceClient(CommonConnection.StorageAccount);
            BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(CommonConnection.ContainerName);
            BlobClient blobClient = containerClient.GetBlobClient(document);
            if (blobClient.ExistsAsync().Result)
            {
                using (var ms = new MemoryStream())
                {
                    blobClient.DownloadTo(ms);
                    bytes = ms.ToArray();
                }
            }
            _logger.Information(LoggerMessages.FilePreview_Method_Executed_Successfully);
            return bytes ?? Array.Empty<byte>();
        }

        public async Task<FAQList> GetFaq()
        {
            _logger.Verbose(CommonLoggers.Security_QuestionsLu_Execution_Started);
            _logger.Debug(CommonLoggers.Validating_GetFaq_Execution);
            var data = await (from faqs in _commonContext.CommonFaqsEntities.Where(x => x.Category != null && x.Category.ToLower() == "support".ToLower())
                              select new Qnsans()
                              {
                                  Question = faqs.Question ?? string.Empty,
                                  Answer = faqs.Answer ?? string.Empty,
                                  Recorder = faqs.Recorder
                              }).OrderBy(x => x.Recorder).ToListAsync();
            var faqList = new FAQList()
            {
                FAQs = data
            };
            _logger.Information(CommonLoggers.Security_QuestionsLu_Execution_Successful);
            return faqList;
        }
        public async Task<List<NotesModel>> GetNotes(Guid customerId)
        {
            try
            {
                DateTime currentDateTime = Convert.ToDateTime(DateTime.UtcNow.ToString("yyyy-MM-dd"));
                DateTime startOfCurrentDay = currentDateTime.Date;
                DateTime endOfCurrentDay = startOfCurrentDay.AddDays(1).AddTicks(-1);

                var unseenNotesCustomer = await (from note in _commonContext.notesEntities
                                                 join notecustomer in _commonContext.notesCustomerEntities
                                                     on note.Id equals notecustomer.NoteId into noteCustomersJoin
                                                 from notecustomer in noteCustomersJoin.DefaultIfEmpty()
                                                 where
                                                     (
                                                         (notecustomer != null && notecustomer.CustomerId == customerId)
                                                         || (notecustomer == null)
                                                     )
                                                     && (note.FromDate.Value.Date <= endOfCurrentDay.Date)
                                                     && (note.ToDate.Value.Date >= startOfCurrentDay)
                                                     && (note.Status == (int)RecordStatus.Active)
                                                 select new NotesModel()
                                                 {
                                                     Id = note.Id,
                                                     Tittle = note.Name,
                                                     Content = note.Note
                                                 }).Distinct().ToListAsync();

                return unseenNotesCustomer;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Notes };
                _logger.Error(CommonConstants.ErrorMessage, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Notes };
                _logger.Error(CommonConstants.ErrorMessage, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task AuditlogLogin(string payload)
        {
            _logger.Information(LoggerMessages.AuditlogexecutionStarted, payload);

            if (!string.IsNullOrWhiteSpace(payload))
            {
                LoginModel loginModel = new LoginModel();

                loginModel = JsonConvert.DeserializeObject<List<LoginModel>>(payload).FirstOrDefault();

                _logger.Information(LoggerMessages.AuditlogInfoStarted);
                try
                {
                    var customer = await _commonContext.CustomerEntities.Where(x => x.Email == loginModel.data.user_name).FirstOrDefaultAsync();

                    if (customer != null && loginModel != null && loginModel.data.type.ToLower() == "s")
                    {
                        await _auditLogInsertion.InsertAuditLog(customer.Id, CommonConstants.Login, CommonConstants.Login, "", loginModel.data.ip, "", payload, "Login Successfully", customer.Id, _logger, _configuration);
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }
                _logger.Information(LoggerMessages.AuditlogInfoCompleted);
            }
        }
        public void AuditlogLogout(Login login)
        {
            _logger.Information(LoggerMessages.AuditlogInfoStarted);
            var customer = _commonContext.CustomerEntities.Where(x => x.Id == login.Id).FirstOrDefault();

            if (customer != null)
            {
                _auditLogInsertion.InsertAuditLog(customer.Id, CommonConstants.Logout, CommonConstants.Logout, "", "", login.Metadata, JsonConvert.SerializeObject(login), "Logout Successfully", customer.Id, _logger, _configuration);
            }

            _logger.Information(LoggerMessages.AuditlogInfoCompleted);
        }

        #endregion Used Services

        #region Mlm
        public async Task<AddressVm> AddressView(Guid addressId)
        {
            _logger.Information(LoggerMessages.AddressViewExecutionStarted, addressId);
            var addressview = await (from address in _commonContext.AddressEntities.AsQueryable()
                                     where address.Id == addressId
                                     select new AddressVm
                                     {
                                         Id = address.Id,
                                         CustomerId = address.CustomerId,
                                         //Firstname = address.FirstName,
                                         //Lastname = address.LastName,
                                         //Fullname = address.FirstName + " " + address.LastName,
                                         FavoriteName = address.FavoriteName,
                                         Country = address.Country,
                                         State = address.State,
                                         City = address.City,
                                         AddressLine1 = address.AddressLine1,
                                         AddressLine2 = address.AddressLine2,
                                         PostalCode = address.PostalCode != null ? AesEncryptDecrypt.EncryptString(address.PostalCode) : null,
                                         PhoneNumber = address.PhoneNumber != null ? AesEncryptDecrypt.EncryptString(address.PhoneNumber) : null,
                                         PhoneCode = address.PhoneCode != null ? AesEncryptDecrypt.EncryptString(address.PhoneCode) : null,
                                         Email = address.Email != null ? AesEncryptDecrypt.EncryptString(address.Email) : null,
                                         IsDefault = address.IsDefault,
                                         CreatedBy = address.CreatedBy,
                                         CreatedDate = address.CreatedDate,
                                         ModifiedBy = address.ModifiedBy,
                                         ModifiedDate = address.ModifiedDate,
                                         //Town = address.Town
                                     }).OrderByDescending(a => a.CreatedDate).FirstOrDefaultAsync();
            return addressview ?? new AddressVm();
        }
        #endregion Mlm


        #region Private methods

        private async Task SaveAddress(Address addressVm, Guid customerId)
        {
            var addressType = addressVm.AddressType?.Trim();
            var addressLine1 = addressVm.AddressLine1?.Trim();
            //var town = addressVm.Town?.Trim();
            var state = addressVm.State?.Trim();
            var country = addressVm.Country?.Trim();

            // Check for duplicate
            bool isDuplicate = await _commonContext.AddressEntities.AnyAsync(a =>
                a.CustomerId == customerId &&
                a.AddressType == addressType &&
                a.AddressLine1 == addressLine1 &&
                a.State == state &&
                a.Country == country
            );

            if (isDuplicate)
                throw new DomainException("An address with the same details already exists for the customer.");

            var addressList = new List<AddressEntity>();

            // Primary address
            var mainAddress = new AddressEntity
            {
                Id = Guid.NewGuid(),
                CustomerId = customerId,
                FavoriteName = addressVm.FavoriteName,
                Country = country,
                State = state,
                City = addressVm.City,
                PostalCode = addressVm.PostalCode,
                //PhoneNumber = addressVm.PhoneNumber,
                //PhoneCode = addressVm.PhoneCode,
                AddressLine1 = addressLine1,
                AddressLine2 = addressVm.AddressLine2,
                // Email = addressVm.Email,
                IsDefault = addressVm.IsDefault,
                CreatedBy = addressVm.CreatedBy,
                CreatedDate = DateTime.UtcNow,
                //Town = town,
                IsDummyAddress = false,
                AddressType = addressType
            };

            addressList.Add(mainAddress);

            // If trading address flag is true and current type isn't "Trading Address", add a duplicate with type "Trading Address"
            if (addressVm.isTradingAddress && !string.Equals(addressType, "Trading Address", StringComparison.OrdinalIgnoreCase))
            {
                var tradingAddress = new AddressEntity
                {
                    Id = Guid.NewGuid(),
                    CustomerId = customerId,
                    FavoriteName = $"{addressVm.FavoriteName} Trading",
                    Country = country,
                    State = state,
                    City = addressVm.City,
                    PostalCode = addressVm.PostalCode,
                    //PhoneNumber = addressVm.PhoneNumber,
                    //PhoneCode = addressVm.PhoneCode,
                    AddressLine1 = addressLine1,
                    AddressLine2 = addressVm.AddressLine2,
                    // Email = addressVm.Email,
                    IsDefault = false,
                    CreatedBy = addressVm.CreatedBy,
                    CreatedDate = DateTime.UtcNow,
                    //Town = town,
                    IsDummyAddress = false,
                    //KycId = kycId,
                    AddressType = "Trading Address"
                };

                addressList.Add(tradingAddress);
            }

            await _commonContext.AddressEntities.AddRangeAsync(addressList);

            await _commonContext.SaveChangesAsync();
        }


        private async Task UpdateAddessIsDefault(Guid customerId)
        {
            var existingAddresses = await _commonContext.AddressEntities.Where(add => add.CustomerId == customerId).ToListAsync();
            if (existingAddresses != null)
            {
                foreach (var existingAddress in existingAddresses)
                {
                    existingAddress.IsDefault = false;
                    _commonContext.AddressEntities.Update(existingAddress);
                }
            }
        }

        private async Task SaveAddessIsDefault(Guid customerId, Address updateAddress)
        {
            var existingAddresses = await _commonContext.AddressEntities.Where(add => add.CustomerId == customerId).ToListAsync();
            if (existingAddresses != null)
            {
                foreach (var existingAddress in existingAddresses)
                {
                    existingAddress.IsDefault = false;
                    _commonContext.AddressEntities.Update(existingAddress);
                }
            }
        }

        private void FillAddressEntityToModel(Address updateaddressVm, AddressEntity existingAddress, Guid customerId)
        {
            existingAddress.CustomerId = customerId;
            existingAddress.FavoriteName = updateaddressVm.FavoriteName;
            existingAddress.City = updateaddressVm.City;
            existingAddress.State = updateaddressVm.State;
            existingAddress.Country = updateaddressVm.Country;
            existingAddress.AddressLine1 = updateaddressVm.AddressLine1;
            existingAddress.AddressLine2 = updateaddressVm.AddressLine2;
            existingAddress.PostalCode = updateaddressVm.PostalCode;
            //existingAddress.PhoneNumber = updateaddressVm.PhoneNumber;
            //existingAddress.PhoneCode = updateaddressVm.PhoneCode;
            //existingAddress.Email = updateaddressVm.Email;
            existingAddress.IsDefault = updateaddressVm.IsDefault;
            existingAddress.ModifiedBy = updateaddressVm.ModifiedBy;
            existingAddress.ModifiedDate = DateTime.UtcNow;
            //existingAddress.Town = updateaddressVm.Town;
            existingAddress.AddressType = updateaddressVm.AddressType;
            _commonContext.AddressEntities.Update(existingAddress);
        }

        private static string ValidatePhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return phoneNumber;

            return Regex.Replace(phoneNumber, @"\D", "");
        }

        private async Task<PayeeFiatVm> FillPayeeStateCountryMobileCodes(PayeeEntity payeeFiat, string? mestaBankNameCode)
        {
            PayeeFiatVm payeeFiatVm = new();
            CountryEntity? countryData = null;

            if (!string.IsNullOrWhiteSpace(payeeFiat.Country))
            {
                var countryName = payeeFiat.Country.Trim().ToLower();
                countryData = await _commonContext.CountryEntity
                    .FirstOrDefaultAsync(a => a.Name != null && a.Name.ToLower() == countryName);
            }
            if (countryData != null)
            {
                payeeFiatVm.Country = countryData?.IsoTwo ?? string.Empty;
                //if (!string.IsNullOrWhiteSpace(countryData.State) && !string.IsNullOrWhiteSpace(countryData.StateCode))
                //{
                //    var stateList = countryData.State.Split(',');
                //    var stateCodeList = (countryData?.StateCode ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries);
                //    stateCode = stateCodeList[0].Trim();
                //    stateCode = $"{isoTwoCode}-{stateCode}";
                //}
            }
            CountryEntity? bankCountry = null;
            if (!string.IsNullOrWhiteSpace(payeeFiat.BankCountry))
            {
                var bankCountryName = payeeFiat.BankCountry.Trim().ToLower();
                bankCountry = await _commonContext.CountryEntity
                    .FirstOrDefaultAsync(a => a.Name != null && a.Name.ToLower() == bankCountryName);


            }

            string? stateCode = null;
            if (!string.IsNullOrWhiteSpace(bankCountry?.StateCode))
            {
                stateCode = bankCountry.StateCode
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .FirstOrDefault();
            }

            payeeFiatVm.BankId = mestaBankNameCode;
            payeeFiatVm.BankCountry = bankCountry?.IsoTwo ?? payeeFiat.BankCountry ?? string.Empty;

            payeeFiatVm.AccountType = payeeFiat?.AccountType;
            payeeFiatVm.FirstName = payeeFiat?.FirstName ?? string.Empty;
            payeeFiatVm.LastName = payeeFiat?.LastName ?? string.Empty;
            payeeFiatVm.FullName = payeeFiat?.FirstName + "" + payeeFiat.LastName ?? string.Empty;
            payeeFiatVm.BirthDate = payeeFiat?.DateOfBirth;
            payeeFiatVm.Email = payeeFiat?.Email ?? string.Empty;
            payeeFiatVm.PhoneCode = payeeFiat?.PhoneCode ?? string.Empty;
            payeeFiatVm.PhoneNumber = payeeFiat?.PhoneNumber ?? string.Empty;
            payeeFiatVm.Line1 = payeeFiat?.Address ?? string.Empty;
            payeeFiatVm.BankBranch = payeeFiat?.BankBranch ?? string.Empty;
            payeeFiatVm.BankName = payeeFiat?.BankName ?? string.Empty;
            payeeFiatVm.Country =
        (bankCountry?.Name?.Equals("Korea, Republic of", StringComparison.OrdinalIgnoreCase) == true ||
        bankCountry?.Name?.Equals("South Korea", StringComparison.OrdinalIgnoreCase) == true)
         ? "KR"
         : (bankCountry?.IsoTwo?.ToUpperInvariant() ?? string.Empty);
            payeeFiatVm.State = $"{payeeFiatVm.Country}-{stateCode}";
            payeeFiatVm!.City = payeeFiat?.City ?? string.Empty;
            payeeFiatVm.PostalCode = payeeFiat?.PostalCode ?? string.Empty;
            payeeFiatVm.DocumentType = GetDocumentType(payeeFiat?.DocType);
            payeeFiatVm.DocumentNumber = payeeFiat?.DocNo ?? string.Empty;
            payeeFiatVm.IBAN = payeeFiat?.IBAN ?? string.Empty;
            payeeFiatVm.BankBranch = payeeFiat?.BankBranch ?? string.Empty;
            payeeFiatVm.BankCountry =
        (bankCountry?.Name?.Equals("Korea, Republic of", StringComparison.OrdinalIgnoreCase) == true ||
        bankCountry?.Name?.Equals("South Korea", StringComparison.OrdinalIgnoreCase) == true)
         ? "KR"
         : (bankCountry?.IsoTwo?.ToUpperInvariant() ?? string.Empty);
            payeeFiatVm.PaymentType = GetPaymentType(payeeFiat?.PaymentType);
            payeeFiatVm.PaymentAccountType = payeeFiat?.PaymentAccountType ?? string.Empty;
            payeeFiatVm.AccNoorWalletAddress = payeeFiat?.AccNoorWalletAddress ?? string.Empty;
            //payeeFiatVm.PaymentInfo = payeeFiat?.PaymentInfo!;
            payeeFiatVm.BankName = payeeFiat?.BankName ?? string.Empty;
            payeeFiatVm.BankBranch = payeeFiat?.BankBranch ?? string.Empty;
            payeeFiatVm.BusinessType = GetBusinessType(payeeFiat?.BusinessType) ?? string.Empty;
            payeeFiatVm.BusinessRegistrationNo = payeeFiat?.BusinessRegistrationNumber ?? string.Empty;
            payeeFiatVm.BusinessRegistrationNumber = payeeFiat?.BusinessRegistrationNumber ?? string.Empty;
            payeeFiatVm.BranchCode = payeeFiat?.BranchCode ?? string.Empty;
            payeeFiatVm.BankCode = payeeFiat?.BankCode ?? string.Empty;
            payeeFiatVm.IFSCCode = payeeFiat?.SwiftRouteBICNumber ?? string.Empty;
            payeeFiatVm.BIC = payeeFiat?.BIC ?? string.Empty;
            payeeFiatVm.SwiftRouteBICNumber = payeeFiat?.SwiftRouteBICNumber ?? string.Empty;
            payeeFiatVm.RemittancePurpose = payeeFiat?.RemittancePurpose ?? string.Empty;



            _logger.Information(CommonLoggers.FillPayeeStateCountryMobileCodesExecutionCompleted, payeeFiat);
            return payeeFiatVm;
        }

        private string GetPaymentType(string? paymentType)
        {
            if (string.IsNullOrWhiteSpace(paymentType))
                return string.Empty;

            paymentType = paymentType.Trim().ToLowerInvariant();

            return paymentType switch
            {
                "pix" => "pix",
                "instapay" => "instapay",
                "swiftpay_pesonet" or "swiftpay pesonet" => "swiftpay_pesonet",
                "spei" => "spei",
                "bank" or "bank_account" or "bank account" => "bank_account",
                "crypto" or "crypto_wallet" or "crypto wallet" => "crypto_wallet",
                "mobile" or "mobile_money" or "mobile money" => "mobile_money",
                _ => "unknown"
            };
        }

        private string GetBusinessType(string? BusinessType)
        {
            if (string.IsNullOrWhiteSpace(BusinessType))
                return string.Empty;

            BusinessType = BusinessType.Trim().ToLowerInvariant();

            return BusinessType switch
            {
                "sole_proprietorship" or "sole proprietorship" or "sole-proprietorship" => "sole_proprietorship",
                "partnership" => "partnership",
                "corporation" or "corp" => "corporation",
                _ => "corporation"
            };
        }

        private string GetDocumentType(string? DocType)
        {
            if (string.IsNullOrWhiteSpace(DocType))
                return string.Empty;

            DocType = DocType.Trim();

            return DocType switch
            {
                "Passport" or "PASSPORT" => "PASSPORT",
                "Driver License" or "DRIVER LICENSE" or "Driver_License" => "DRIVER_LICENSE    ",
                "ID Card" or "ID_Card" => "ID_CARD",
                "National Id" or "National_Id" => "NATIONAL_ID",
                "Resident Card" or "Resident_Card" => "RESIDENT_CARD",
                _ => "PASSPORT"
            };
        }


        private async Task<PayeeEntity> InsertPayeeEntity(PayeeFiat payeeFiat, PayeeEntity payee, bool? StableCoinPayout, Guid customerId)
        {
            try
            {

                var accountType = payeeFiat.AccountType?.ToLower() ?? string.Empty;
                var fullName = (accountType == "personal") ? payeeFiat.FirstName + " " + payeeFiat.LastName : payeeFiat.BusinessName;

                payee.Id = Guid.NewGuid();
                payee.CustomerId = customerId;
                payee.FirstName = (accountType == "personal") ? payeeFiat.FirstName : payeeFiat.BusinessName;
                payee.MiddleName = payeeFiat.MiddleName;
                payee.LastName = payeeFiat.LastName;
                payee.DateOfBirth = payeeFiat.BirthDate;
                payee.Email = payeeFiat.Email;
                payee.PhoneNumber = ValidatePhoneNumber(payeeFiat.PhoneNumber ?? string.Empty);
                payee.PhoneCode = payeeFiat.PhoneCode;
                payee.Address = payeeFiat.Line1;
                payee.Street = payeeFiat.Line1;
                payee.City = payeeFiat.City;
                payee.State = payeeFiat.State;
                payee.Country = payeeFiat.Country;
                payee.PostalCode = payeeFiat.PostalCode;
                payee.WalletCode = payeeFiat.Currency;
                payee.CurrencyType = CommonConstants.Fiat;
                payee.AccountType = payeeFiat.AccountType;
                payee.AddressType = payeeFiat.AddressType;
                payee.Relation = payeeFiat.AddressType == "1st Party" ? "Self" : payeeFiat.Relation;
                payee.RelationCode = payeeFiat.AddressType == "1st Party" ? "11" : payeeFiat.RelationCode;
                payee.AccNoorWalletAddress = payeeFiat.AccountNumber ?? string.Empty;
                FillSaveAndUpdateAccNoorWalletAddress(payeeFiat, payee);
                payee.BIC = payeeFiat.SwiftBIC ?? string.Empty;
                payee.IBAN = payeeFiat.IBAN ?? string.Empty;
                payee.BankName = payeeFiat.BankName ?? string.Empty;
                payee.BankCountry = payeeFiat.BankCountry ?? string.Empty;
                payee.BankBranch = payeeFiat.BankBranch ?? string.Empty;
                payee.BranchCode = payeeFiat.BranchCode ?? payeeFiat.BSBNumber ?? string.Empty;
                payee.UKShortCode = payeeFiat.UKShortCode ?? string.Empty;
                payee.PaymentType = payeeFiat.PaymentType ?? string.Empty;
                payee.PaymentAccountType = payeeFiat.BankAccountType ?? string.Empty;
                payee.PaymentInfo = JsonConvert.SerializeObject(payeeFiat.PaymentInfo);
                payee.Status = payeeFiat.Status;
                payee.UserCreated = payeeFiat.CreatedBy;
                payee.CreatedDate = DateTime.UtcNow;
                payee.ModifiedDate = DateTime.UtcNow;
                payee.FavouriteName = payeeFiat.FavouriteName;
                payee.WhiteListState = payeeFiat.WhiteListState;
                payee.HolderName = fullName;
                payee.BeneficiaryName = payeeFiat.AccountType.ToLower() == CommonConstants.Personal.ToLower() ? (payeeFiat.FirstName + " " + payeeFiat.LastName) : payeeFiat.FirstName ?? string.Empty;


                payee.BusinessType = payeeFiat.BusinessType;
                payee.BusinessRegistrationNumber = payeeFiat.BusinessRegistrationNo;
                var paymentInfo = payeeFiat.PaymentInfo;
                payee.SwiftRouteBICNumber = payeeFiat.IFSCCode ?? payeeFiat.RouteNumber ?? payeeFiat.SortCode
          ?? payeeFiat.ClearingNumber ?? string.Empty;
                payee.BankCode = payeeFiat.BankCode ?? string.Empty;
                payee.ABARoutingCode = payeeFiat.SwiftOrBicCode ?? string.Empty;
                payee.BankAddress = payeeFiat.BankAddress ?? string.Empty;
                payee.BankCity = payeeFiat.BankCity ?? string.Empty;
                payee.BankPostalCode = payeeFiat.BankPostalCode ?? string.Empty;
                payee.RemittancePurpose = payeeFiat.RemittancePurpose ?? string.Empty;


                payee.IsOnTheGo = payeeFiat.IsOnTheGo ?? false;
                switch (payeeFiat.PaymentType?.ToLower())
                {
                    case "instapay":
                        payee.AccNoorWalletAddress = paymentInfo?.GetValueOrDefault("Account Number") ?? string.Empty;
                        break;
                    case "swiftpay pesonet":
                        payee.AccNoorWalletAddress = paymentInfo?.GetValueOrDefault("channelSubject") ?? string.Empty;
                        break;
                    case "spei":
                        payee.AccNoorWalletAddress = paymentInfo?.GetValueOrDefault("targetBankAccountId") ?? string.Empty;
                        break;
                    case "bank account":
                        payee.AccNoorWalletAddress = paymentInfo?.GetValueOrDefault("accountNumber") ?? string.Empty;
                        break;
                    default:
                        payee.AccNoorWalletAddress = paymentInfo?.GetValueOrDefault("accountNumber") ?? string.Empty;
                        break;
                }
                CoolingPeriodConfig? coolingPeriod = null;
                string? jsonString = CommonConnection.IsCoolingPeriod?.Trim();

                if (!string.IsNullOrWhiteSpace(jsonString))
                {
                    if (jsonString.StartsWith("\""))
                    {
                        jsonString = JsonConvert.DeserializeObject<string>(jsonString);
                    }

                    coolingPeriod = JsonConvert.DeserializeObject<CoolingPeriodConfig>(jsonString);
                }

                if (coolingPeriod != null && double.TryParse(coolingPeriod.CoolingPeriod, out double minutes))
                {
                    if (payee.ModifiedDate == null)
                    {
                        payee.ModifiedDate = DateTime.UtcNow;
                        payee.IsCoolingPeriod = true;
                    }
                    else
                    {
                        var elapsed = DateTime.UtcNow - payee.ModifiedDate.Value;
                        payee.IsCoolingPeriod = elapsed.TotalMinutes < minutes;
                        if (payee.IsCoolingPeriod == false)
                        {
                            payee.ModifiedDate = null;
                        }
                    }
                }
                else
                {
                    payee.IsCoolingPeriod = false;
                    payee.ModifiedDate = null;
                }



                if (StableCoinPayout == true)
                {
                    payee.DocType = payeeFiat.DocumentType;
                    payee.DocNo = payeeFiat.DocumentNumber;
                    payee.DocFront = JsonConvert.SerializeObject(payeeFiat.FrontImage);
                    payee.DocBack = JsonConvert.SerializeObject(payeeFiat.BackImage);
                    payee.PaymentType = payeeFiat.PaymentType;
                    payee.BankBranch = payeeFiat.BankBranch;
                    payee.UKShortCode = payeeFiat.UKShortCode;
                    payee.Address = payeeFiat.Line1;
                    payee.StableCoinPayout = true;
                }
                else
                {
                    payee.DocType = payeeFiat.DocumentType;
                    payee.DocNo = payeeFiat.DocumentNumber;
                    payee.DocFront = JsonConvert.SerializeObject(payeeFiat.FrontImage);
                    payee.DocBack = JsonConvert.SerializeObject(payeeFiat.BackImage);
                    payee.BusinessType = payeeFiat.BusinessType;
                    payee.PaymentType = payeeFiat.PaymentType;
                    payee.PaymentInfo = JsonConvert.SerializeObject(payeeFiat.PaymentInfo);
                    payee.BusinessRegistrationNumber = payeeFiat.BusinessRegistrationNo;
                    payee.TransferType = payeeFiat.TransferType;
                    payee.RejectReason = payeeFiat.RejectReason;
                    payee.WhiteilstRemarks = payeeFiat.WhiteListRemarks;
                    payee.StableCoinPayout = false;
                }
                return payee;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        private static void FillSaveAndUpdateAccNoorWalletAddress(PayeeFiat payeeFiat, PayeeEntity payee)
        {
            string keyToFind = (payeeFiat.Currency == "EUR" || payeeFiat.Currency == "CHF")
                ? CommonConstants.IBAN
                : CommonConstants.AccountNumber;
            if (payeeFiat.PaymentInfo != null)
            {
                var paymentInfoEntry = payeeFiat.PaymentInfo
                     .FirstOrDefault(x => x.Key.Equals(keyToFind, StringComparison.OrdinalIgnoreCase));
                payee.AccNoorWalletAddress = string.IsNullOrEmpty(paymentInfoEntry.Value)
                    ? string.Empty
                    : paymentInfoEntry.Value;
            }
            else
            {
                payee.AccNoorWalletAddress = string.Empty;
            }
        }

        private async Task PayeeValdations(PayeeFiat payeeFiat, Guid customerId)
        {
            _logger.Information(CommonLoggers.PayeeValdationsExecutionStarted, payeeFiat, customerId);
            string? payeeEntityname = await _commonContext.payeeEntities.Where(a => a.Id != payeeFiat.Id && a.FavouriteName != null && a.FavouriteName.ToLower() == payeeFiat.FavouriteName!.ToLower() && a.CustomerId == customerId).Select(a => a.FavouriteName).FirstOrDefaultAsync();
            if (payeeEntityname != null)
            {
                throw new DomainException(CommonConstants.FavouriteNamealreadyexists);
            }
            string? payeeAccountNumber = await _commonContext.payeeEntities.Where(a => a.Id != payeeFiat.Id && a.AccNoorWalletAddress == payeeFiat.AccountNumber && a.AccNoorWalletAddress != null && a.CustomerId == customerId).Select(a => a.FavouriteName).FirstOrDefaultAsync();
            if (payeeAccountNumber != null)
            {
                throw new DomainException(CommonConstants.AccountNumberisalreadyexists);
            }
            string? payeeIban = await _commonContext.payeeEntities.Where(a => a.Id != payeeFiat.Id && a.IBAN == payeeFiat.IBAN && a.IBAN != null && a.CustomerId == customerId).Select(a => a.FavouriteName).FirstOrDefaultAsync();
            if (payeeIban != null)
            {
                throw new DomainException(CommonConstants.IBANisalreadyexists);
            }
            PayeeEntity payee = new PayeeEntity();
            ValidateAccountAndSortCode(payeeFiat, payee, customerId);
            accountnumberValidations(payeeFiat, customerId);
            var countryIsoTwo = await _commonContext.CountryEntity.Where(x => x.MobileCode == payeeFiat.PhoneCode).Select(x => x.IsoTwo).FirstOrDefaultAsync();
            if (!string.IsNullOrEmpty(countryIsoTwo) && !PhoneNumberUtils.IsValid(countryIsoTwo, payeeFiat.PhoneNumber ?? string.Empty))
            {
                throw new DomainException(CommonConstants.Invalidphonenumber);
            }

            //var providerList = CommonConnection.PayeeProviders?.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(p => p.Trim()).ToList() ?? new List<string>();
            var providerList = JsonConvert.DeserializeObject<PayoutCryptoConfig>(CommonConnection.ProvidersAndServices);
            bool easylinkEnabled = providerList?.PayoutCrypto?.Any(x => x.Provider == "Easylink" && x.isEnabled == true) == true;
            if (payeeFiat.Currency == "IDR" && easylinkEnabled)
            {
                ResponseData response = new ResponseData();

                var banks = await _commonContext.countryWityBanksEntities.Where(a => a.BankName == payeeFiat.BankName)
                    .Select(a => a.EasyLinkBankCode)
                    .FirstOrDefaultAsync();

                if (banks != null)
                {
                    VerifyBankDto verifyBankDto = new()
                    {
                        AccountNumber = payeeFiat.AccountNumber,
                        BankId = banks,
                        PaymentMethod = "1"
                    };

                    var data = await _mestaProviderService.verifyBankAccount(verifyBankDto);

                    if (data.code == 200)
                    {
                        response.code = 200;
                        response.message = "Bank account verified successfully.";
                    }
                    else
                    {
                        throw new DomainException(CommonConstants.InvalidAccountnumber);
                    }
                }

            }

        }

        private void ValidateAccountAndSortCode(PayeeFiat payeeFiat, PayeeEntity payee, Guid customerId)
        {
            payee.AccNoorWalletAddress = payeeFiat.AccountNumber?.Trim();
            payee.SwiftRouteBICNumber = payeeFiat.SortCode?.Trim();
            payee.IBAN = payeeFiat.IBAN?.Trim();
            payee.BIC = payeeFiat.SwiftBIC?.Trim();
            if (payeeFiat.Currency?.Trim().ToUpper() == "GBP")
            {
                if (string.IsNullOrEmpty(payee.IBAN))
                    throw new DomainException(CommonConstants.IBANrequired);

                if (string.IsNullOrEmpty(payee.BIC))
                    throw new DomainException(CommonConstants.SwiftBICrequired);
            }
        }

        private void accountnumberValidations(PayeeFiat payeeFiat, Guid customerId)
        {
            if (!string.IsNullOrWhiteSpace(payeeFiat.Walletaddress))
            {
                var accountNumber =
           _commonContext.payeeEntities.Where(a => a.Id != payeeFiat.Id && a.AccNoorWalletAddress == payeeFiat.Walletaddress && a.AccNoorWalletAddress != null && a.CustomerId == customerId).FirstOrDefault();
                if (accountNumber != null)
                {
                    throw new DomainException(CommonConstants.AccountNumberisalreadyexists);
                }
            }
        }

        private void UpdatePayeeEntity(PayeeFiat payeeFiat, PayeeEntity payeess, bool? StableCoinPayout)
        {
            var accountType = payeeFiat.AccountType?.ToLower() ?? string.Empty;
            var fullName = (accountType == "personal") ? payeeFiat.FirstName + " " + payeeFiat.LastName : payeeFiat.BusinessName;

            _logger.Information(CommonLoggers.UpdatePayeeEntityExecutionStarted, payeeFiat);
            payeess.FavouriteName = payeeFiat.FavouriteName;
            payeess.BusinessType = payeeFiat.BusinessType;
            payeess.TransferType = payeeFiat.TransferType;
            payeess.AddressType = payeeFiat.AddressType;
            payeess.FirstName = (accountType == "personal") ? payeeFiat.FirstName : payeeFiat.BusinessName;
            payeess.LastName = payeeFiat.LastName;
            payeess.MiddleName = payeeFiat.MiddleName;
            payeess.Street = payeeFiat.Line1;
            payeess.DateOfBirth = payeeFiat.BirthDate;
            payeess.Email = payeeFiat.Email;
            payeess.PhoneNumber = payeeFiat.PhoneNumber;
            payeess.Address = payeeFiat.Line1;
            payeess.State = payeeFiat.State;
            payeess.City = payeeFiat.City;
            payeess.Country = payeeFiat.Country;
            payeess.PostalCode = payeeFiat.PostalCode;
            payeess.CurrencyType = CommonConstants.Fiat;
            payeess.BusinessType = payeeFiat.BusinessType;
            payeess.BusinessRegistrationNumber = payeeFiat.BusinessRegistrationNo;
            payeess.FavouriteName = payeeFiat.FavouriteName;
            FillSaveAndUpdateAccNoorWalletAddress(payeeFiat, payeess);
            payeess.IBAN = payeeFiat.IBAN;
            payeess.BankBranch = payeeFiat.BankBranch;
            payeess.WalletSource = payeeFiat.WalletSource;
            payeess.AddressType = payeeFiat.AddressType;
            payeess.AccountType = payeeFiat.AccountType;
            payeess.DocType = payeeFiat.DocumentType;
            payeess.BankCountry = payeeFiat.BankCountry;
            payeess.PaymentInfo = JsonConvert.SerializeObject(payeeFiat.PaymentInfo);
            var paymentInfo = payeeFiat.PaymentInfo;
            string bankName = paymentInfo?.GetValueOrDefault("bankName") ?? string.Empty;
            string ibanNumber = paymentInfo?.GetValueOrDefault("ibanNumber") ?? string.Empty;
            string accountNumber = paymentInfo?.GetValueOrDefault("accountNumber") ?? string.Empty;
            string routingNumber = paymentInfo?.GetValueOrDefault("routingNumber") ?? string.Empty;
            string bankAddress = paymentInfo?.GetValueOrDefault("bankAddress") ?? string.Empty;
            string ukShortCode = paymentInfo?.GetValueOrDefault("ukShortCode") ?? string.Empty;
            string paymentAccountType = paymentInfo?.GetValueOrDefault("accountType") ?? string.Empty;
            string swiftRouteBICNumber = paymentInfo?.GetValueOrDefault("swiftRouteBICNumber") ?? string.Empty;
            string bic = paymentInfo?.GetValueOrDefault("swiftBIC") ?? string.Empty;
            string routeNumber = paymentInfo?.GetValueOrDefault("routeNumber") ?? string.Empty; ;
            payeess.AccNoorWalletAddress = payeeFiat.AccountNumber ?? string.Empty;
            payeess.SwiftRouteBICNumber =
        payeeFiat.IFSCCode
        ?? payeeFiat.RouteNumber
        ?? payeeFiat.SortCode
        ?? payeeFiat.ClearingNumber
        ?? string.Empty;
            payeess.BIC = payeeFiat.SwiftBIC ?? string.Empty;
            payeess.HolderName = fullName;
            payeess.BranchCode = payeeFiat.BranchCode ?? string.Empty;
            payeess.BranchCode = payeeFiat.BSBNumber ?? string.Empty;
            payeess.BankCode = payeeFiat.BankCode ?? string.Empty;
            payeess.IBAN = payeeFiat.IBAN ?? string.Empty;
            payeess.ABARoutingCode = payeeFiat.SwiftOrBicCode ?? string.Empty;
            payeess.BankCountry = payeeFiat.BankCountry ?? string.Empty;
            payeess.PaymentAccountType = payeeFiat.BankAccountType ?? string.Empty;
            payeess.BankName = payeeFiat.BankName ?? string.Empty;
            payeess.PaymentType = payeeFiat.PaymentType ?? string.Empty;
            payeess.Relation = payeeFiat.Relation = payeeFiat.AddressType == "1st Party" ? "Self" : payeeFiat.Relation;
            payeess.RelationCode = payeeFiat.RelationCode = payeeFiat.AddressType == "1st Party" ? "11" : payeeFiat.RelationCode;

            payeess.Status = payeeFiat.Status;
            payeess.WhiteListState = payeeFiat.WhiteListState == "Rejected" ? "Submitted" : payeeFiat.WhiteListState;
            payeess.WhiteilstRemarks = payeeFiat.WhiteListRemarks;
            payeess.DocNo = payeeFiat.DocumentNumber;
            payeess.WalletCode = payeeFiat.Currency;
            payeess.ModifiedBy = payeeFiat.ModifiedBy;
            payeess.PhoneCode = payeeFiat.PhoneCode;
            payeess.ModifiedDate = DateTime.UtcNow;
            payeess.BeneficiaryName = accountType == CommonConstants.Personal.ToLower() ? (payeeFiat.FirstName + " " + payeeFiat.LastName) : payeeFiat.FirstName ?? string.Empty;

            payeess.BankCity = payeeFiat.BankCity ?? string.Empty;
            payeess.BankAddress = payeeFiat.BankAddress ?? string.Empty;
            payeess.BankPostalCode = payeeFiat.BankPostalCode ?? string.Empty;
            payeess.RemittancePurpose = payeeFiat.RemittancePurpose ?? string.Empty;

            if (StableCoinPayout == true)
            {
                payeess.DocType = payeeFiat.DocumentType;
                payeess.DocNo = payeeFiat.DocumentNumber;
                payeess.DocFront = payeeFiat.FrontImage != null ? JsonConvert.SerializeObject(payeeFiat.FrontImage) : null;
                payeess.DocBack = payeeFiat.BackImage != null ? JsonConvert.SerializeObject(payeeFiat.BackImage) : null;
                payeess.PaymentType = payeeFiat.PaymentType;
                payeess.PaymentAccountType = payeeFiat.BankAccountType;
                payeess.StableCoinPayout = true;
                //payeess.BankName = bankName;
                //payeess.SwiftRouteBICNumber = swiftRouteBICNumber;
                //payeess.BankBranch = payeeFiat.BankBranch;
                //payeess.UKShortCode = payeeFiat.UKShortCode;
                //payeess.IBAN = accountNumber;

                payeess.BankName = payeeFiat.BankName ?? string.Empty;
                payeess.BankBranch = payeeFiat.BankBranch ?? string.Empty;
                payeess.UKShortCode = payeeFiat.UKShortCode ?? string.Empty;
                payeess.IBAN = payeeFiat.IBAN ?? string.Empty;
                payeess.SwiftRouteBICNumber = payeeFiat.IFSCCode ?? payeeFiat.RouteNumber ?? string.Empty;
                payeess.RemittancePurpose = payeeFiat.RemittancePurpose ?? string.Empty;

            }
            else
            {
                payeess.PaymentType = payeeFiat.PaymentType;
                payeess.StableCoinPayout = false;
            }
            _commonContext.payeeEntities.Update(payeess);
        }

        private bool IsFieldVisible(FieldConfig field, Dictionary<string, object> context, Dictionary<string, object> form)
        {
            if (field?.Conditions == null || !field.Conditions.Any())
                return true;

            foreach (var condition in field.Conditions)
            {
                object value = null;
                if (condition.Source == "context")
                    context.TryGetValue(condition.Key, out value);
                else if (condition.Source == "form")
                    form.TryGetValue(condition.Key, out value);

                if (value == null ||
                    !value.ToString().Equals(condition.Equals?.ToString(), StringComparison.OrdinalIgnoreCase))
                    return false;
            }
            return true;
        }

        private async Task<PayeeFiatDetails?> GetPayees(Guid payeeId, bool isadmin)
        {
            _logger.Verbose(CommonLoggers.GetPayeesCalledInService, payeeId);
            _logger.Debug(CommonLoggers.RetrievingPayeesInService, payeeId);
            var payeeEntity = await _commonContext.payeeEntities.Where(x => x.Id == payeeId).FirstOrDefaultAsync();
            if (payeeEntity != null)
            {
                return await MapToPayeeFiat(payeeEntity, isadmin);
            }
            _logger.Information(CommonLoggers.GetPayeesExecutionCompletedInService, payeeId);
            return null;
        }

        private async Task<PayeeFiatDetails> MapToPayeeFiat(PayeeEntity data, bool isadmin)
        {
            try
            {


                var payeeFiat = new PayeeFiatDetails
                {
                    RecipientDetails = new Dictionary<string, string>(),
                    AddressDetails = new Dictionary<string, string>(),  // FIX
                    PaymentInfo = new Dictionary<string, string>(),
                    KycDetails = new Dictionary<string, object>()
                };
                var jsonConfig = await _commonContext.configurationsListEntities
            .Where(x => x.ModuleName == "PayeeRecipient" && x.Code == "PayeeRecipient" && x.Status == true)
            .Select(x => x.JsonData).FirstOrDefaultAsync();

                var config = JsonConvert.DeserializeObject<JsonConfig>(jsonConfig ?? "{}");
                payeeFiat.RecipientDetails.Add("Favorite Name", data.FavouriteName ?? "");
                if (string.Equals(data.AccountType?.Trim(), "personal", StringComparison.OrdinalIgnoreCase))
                {
                    var personalFields = config.recipient.Where(f => f.isEnable).Select(f => f.field.ToLower()).ToHashSet();
                    payeeFiat.RecipientDetails.Add("Account", data.AccountType ?? "");
                    payeeFiat.RecipientDetails.Add("Transfer", data.AddressType ?? "");
                    if (personalFields.Contains("firstname"))
                        payeeFiat.RecipientDetails.Add("First Name", data.FirstName ?? "");
                    if (personalFields.Contains("lastname"))
                        payeeFiat.RecipientDetails.Add("Last Name", data.LastName ?? "");
                    //if (string.Equals(data.AddressType?.Trim(), "3rd party", StringComparison.OrdinalIgnoreCase))
                    //{
                    if (personalFields.Contains("email"))
                        payeeFiat.RecipientDetails.Add("Email", string.IsNullOrEmpty(data.Email) ? "" : AesEncryptDecrypt.EncryptString(data.Email));

                    if (personalFields.Contains("phone"))
                    {
                        payeeFiat.RecipientDetails.Add("Phone Code", string.IsNullOrEmpty(data.PhoneCode) ? "" : AesEncryptDecrypt.EncryptString(data.PhoneCode));
                        payeeFiat.RecipientDetails.Add("Phone Number", string.IsNullOrEmpty(data.PhoneNumber) ? "" : AesEncryptDecrypt.EncryptString(data.PhoneNumber));
                    }
                    //}

                    payeeFiat.RecipientDetails.Add("Currency", data.WalletCode ?? "");
                }
                else if (string.Equals(data.AccountType?.Trim(), "business", StringComparison.OrdinalIgnoreCase))
                {
                    var businessFields = config.recipient.Where(f => f.isEnable).Select(f => f.field.ToLower()).ToHashSet();
                    payeeFiat.RecipientDetails.Add("Account", data.AccountType ?? "");
                    payeeFiat.RecipientDetails.Add("Transfer", data.AddressType ?? "");
                    if (businessFields.Contains("businessname"))
                        payeeFiat.RecipientDetails.Add("Business Name", $"{data.HolderName}".Trim() ?? "");
                    if (string.Equals(data.AddressType?.Trim(), "1st party", StringComparison.OrdinalIgnoreCase))
                    {
                        payeeFiat.RecipientDetails.Add("Email", string.IsNullOrEmpty(data.Email) ? "" : AesEncryptDecrypt.EncryptString(data.Email));
                        payeeFiat.RecipientDetails.Add("Phone Code", string.IsNullOrEmpty(data.PhoneCode) ? "" : AesEncryptDecrypt.EncryptString(data.PhoneCode));
                        payeeFiat.RecipientDetails.Add("Phone Number", string.IsNullOrEmpty(data.PhoneNumber) ? "" : AesEncryptDecrypt.EncryptString(data.PhoneNumber));
                    }
                    if (string.Equals(data.AddressType?.Trim(), "3rd party", StringComparison.OrdinalIgnoreCase))
                    {
                        if (businessFields.Contains("email"))
                            payeeFiat.RecipientDetails.Add("Email", string.IsNullOrEmpty(data.Email) ? "" : AesEncryptDecrypt.EncryptString(data.Email));

                        if (businessFields.Contains("phone"))
                        {
                            payeeFiat.RecipientDetails.Add("Phone Code", string.IsNullOrEmpty(data.PhoneCode) ? "" : AesEncryptDecrypt.EncryptString(data.PhoneCode));
                            payeeFiat.RecipientDetails.Add("Phone Number", string.IsNullOrEmpty(data.PhoneNumber) ? "" : AesEncryptDecrypt.EncryptString(data.PhoneNumber));
                        }
                        if (businessFields.Contains("relation"))
                            payeeFiat.RecipientDetails.Add("Relation", $"{data.Relation}".Trim() ?? "");
                    }
                    payeeFiat.RecipientDetails.Add("Currency", data.WalletCode ?? "");

                }

                foreach (var field in config.address.Where(f => f.isEnable))
                {
                    switch (field.field.ToLower())
                    {
                        case "country":
                            payeeFiat.AddressDetails.Add(field.label, data.Country ?? "");
                            break;
                        case "state":
                            payeeFiat.AddressDetails.Add(field.label, data.State ?? "");
                            break;
                        case "city":
                            payeeFiat.AddressDetails.Add(field.label, data.City ?? "");
                            break;
                        case "line1":
                            payeeFiat.AddressDetails.Add(field.label, data.Address ?? "");
                            break;
                        case "postalcode":
                            payeeFiat.AddressDetails.Add(field.label, data.PostalCode);
                            break;
                    }
                }

                payeeFiat.PaymentInfo = new Dictionary<string, string>
{
    //{ "Payment Type", data.PaymentType ?? "" },
    { "Account Number", data.AccNoorWalletAddress?? ""},
    { "Sort Code", data.SwiftRouteBICNumber ?? "" },
     { "IBAN", data.IBAN ?? "" },
     { "Swift/BIC", data.BIC ?? "" },
    { "Bank Account Type", data.PaymentAccountType  ?? "" },
    { "Route Number", data.SwiftRouteBICNumber ?? "" },
    { "IFSC Code", data.SwiftRouteBICNumber ?? "" },
    { "Clearing Number", data.SwiftRouteBICNumber ?? "" },
    { "BIC", data.BIC ?? "" },
    { "Remittance Purpose", data.RemittancePurpose ?? "" },
    { "BSB Number", data.BranchCode ?? "" },
    { "Bank Code", data.BankCode ?? "" },
    { "Bank Country", data.BankCountry ?? "" },
    { "Bank Name", data.BankName ?? "" },
    { "Branch Code", data.BranchCode ?? "" },
    { "Address", data.BankAddress ?? "" },
    { "City", data.BankCity ?? "" },
    { "Postal Code", data.BankPostalCode ?? "" }
};

                payeeFiat.KycDetails = new Dictionary<string, object>();

                if (string.Equals(data.AccountType?.Trim(), "personal", StringComparison.OrdinalIgnoreCase))
                {
                    payeeFiat.KycDetails["Document Type"] = data.DocType ?? "";
                    payeeFiat.KycDetails["Document Number"] = data.DocNo ?? "";
                    var frontImg = !string.IsNullOrWhiteSpace(data.DocFront)
                        ? JsonConvert.DeserializeObject<FrontBackImage>(data.DocFront)
                        : null;

                    var backImg = !string.IsNullOrWhiteSpace(data.DocBack)
                        ? JsonConvert.DeserializeObject<FrontBackImage>(data.DocBack)
                        : null;

                    if (frontImg != null)
                        payeeFiat.KycDetails.Add("Front Image", frontImg);

                    if (backImg != null)
                        payeeFiat.KycDetails.Add("Back Image", backImg);
                }
                else if (string.Equals(data.AccountType?.Trim(), "business", StringComparison.OrdinalIgnoreCase))
                {
                    payeeFiat.KycDetails["Business Type"] = data.BusinessType ?? "";
                    payeeFiat.KycDetails["Business Registration Number"] = data.BusinessRegistrationNumber ?? "";
                }
                if (!string.IsNullOrWhiteSpace(data.PaymentInfo))
                {
                    var paymentInfo = JsonConvert.DeserializeObject<Dictionary<string, string>>(data.PaymentInfo);
                    if (paymentInfo != null && paymentInfo.Any())
                    {
                        var prettyPaymentInfo = paymentInfo
                            .Where(kvp => !string.IsNullOrWhiteSpace(kvp.Value))
                            .ToDictionary(kvp => ConvertToLabel(kvp.Key), kvp => kvp.Value!);

                        var orderedKeys = new[]
                        {
       "Account Number",
        "Sort Code",
        "RecipientDetails Account Number",
        "Account",
        "Bank Account Type",
        "Payment Type",
        "IBAN",
        "Swift/BIC",
        "BIC",
        "Route Number",
        "IFSC Code",
        "Clearing Number",
        "Branch Code",
        "Bank Code",
        "BSB Number",
        "Bank Country",
        "Bank Name",
        "Address",
        "City",
        "Postal Code",
        "Remittance Purpose",
        "Target Bank Account ID",
        "Target Name",
        "Business Name",
        "Service Provider",
        "RecipientDetails Details",
        "Channel Subject",
        "Transfer",
        "ExtendInfo"
    };

                        var orderedPaymentInfo = orderedKeys
                            .Where(k => prettyPaymentInfo.ContainsKey(k))
                            .ToDictionary(k => k, k => prettyPaymentInfo[k]);

                        if (orderedPaymentInfo.Any())
                            payeeFiat.PaymentInfo = orderedPaymentInfo;
                    }
                }
                var coolingPeriod = JsonConvert.DeserializeObject<PayeeCoolingPeriod>(CommonConnection.IsCoolingPeriod);
                int minutes = int.TryParse(coolingPeriod?.CoolingPeriod?.ToString(), out var m) ? m : 0;
                var payeeInfo = await _commonContext.payeeEntities.Where(x => x.Id == data.Id).FirstOrDefaultAsync();
                string entityLabel = CommonConnection.IsAddressBook == true ? "address book" : "payee";
                if (isadmin == true)
                {
                    if (payeeInfo.IsCoolingPeriod == true && minutes > 0)
                    {
                        payeeFiat.Note = $"Your {entityLabel} will be available after {(minutes < 60 ? $"{minutes} minutes" : $"{minutes / 60} hours")} for transactions.";
                    }
                    else if (payeeInfo.IsCoolingPeriod == false && minutes > 0)
                    {
                        payeeFiat.Note = $"Your {entityLabel} is now available for transactions.";
                    }
                    else
                    {
                        payeeFiat.Note = null;
                    }
                }
                payeeFiat.RejectReason = data.WhiteListState == "Rejected" ? data.RejectReason : "";
                payeeFiat.Status = data.Status?.ToString() ?? string.Empty;
                payeeFiat.WhiteListState = data.WhiteListState ?? string.Empty;
                var providerStatuses = await _commonContext.payeeAccountsDetailsEntities.Where(x => x.TypeId == data.Id).Select(x => x.ProviderStatus.ToLower()).ToListAsync();
                //payeeFiat.IsEditable = providerStatuses.All(s => s == "rejected") ? true : false;
                payeeFiat.IsEditable = providerStatuses != null && providerStatuses.Any() && providerStatuses.All(s => s != null && s == "rejected");

                payeeFiat.Id = data.Id;
                payeeFiat.StableCoinPayout = data.StableCoinPayout == true ? true : false;

                var providerDetailsData = await _commonContext.payeeAccountsDetailsEntities.Where(x => x.TypeId == data.Id).Select(x => new
                {
                    ModuleName = x.ModuleName,
                    Remarks = x.Remarks
                }).ToListAsync();

                payeeFiat.ProviderDetails = providerDetailsData
                    .GroupBy(p => p.ModuleName)
                    .ToDictionary(
                        g => g.Key,
                        g => string.Join(", ", g.Select(p => p.Remarks))
                    );
                return payeeFiat;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        private static string ConvertToLabel(string key)
        {
            var formattedKey = key.ToLower();

            return formattedKey switch
            {
                "accountnumber" => "Account Number",
                "sortcode" => "Sort Code",
                "iban" => "IBAN",
                "swiftbic" => "Swift/BIC",
                "routenumber" => "Route Number",
                "branchcode" => "Branch Code",
                "bankname" => "Bank Name",
                "bankaddress" => "Address",
                "bankcity" => "City",
                "ifsccode" => "IFSC Code",
                "bankpostalcode" => "Postal Code",
                "channelsubject" => "Channel Subject",
                "extendinfo" => "RecipientDetails Details",
                "account" => "Account",
                "transfer" => "Transfer",
                "bankaccounttype" => "Bank Account Type",
                "paymenttype" => "Payment Type",
                "bankcode" => "Bank Code",
                "clearingnumber" => "Clearing Number",
                "bsbnumber" => "BSB Number",

                "bic" => "BIC",

                "bankcountry" => "Bank Country",
                "remittancepurpose" => "Remittance Purpose",
                "targetbankaccountid" => "Target Bank Account ID",
                "targetname" => "Target Name",
                "businessname" => "Business Name",
                "serviceprovider" => "Service Provider",
                "recipientaccountnumber" => "RecipientDetails Account Number",
                _ => System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(key.Replace("_", " ").Replace("-", " "))
            };
        }



        private static Dictionary<string, string>? EncryptPaymentInfoAccountNumber(Dictionary<string, string> paymentInfo)
        {
            if (paymentInfo != null && paymentInfo.TryGetValue("accountNumber", out var accountNumber) && !string.IsNullOrWhiteSpace(accountNumber))
            {
                paymentInfo["accountNumber"] = AesEncryptDecrypt.EncryptString(accountNumber);
            }
            return paymentInfo;
        }

        private static RecordStatus PayeesStatus(PayeeEntity payee)
        {
            RecordStatus status;
            if (payee.Status != null && (int)payee.Status == 1)
            {
                status = RecordStatus.Active;
            }
            else if (payee.Status != null && (int)payee.Status == 2)
            {
                status = RecordStatus.Inactive;
            }
            else if (payee.Status != null && (int)payee.Status == 3)
            {
                status = RecordStatus.Disable;
            }
            else
            {
                status = RecordStatus.Delete;
            }
            return status;
        }

        private static PayeeEntity FillPayeeCrypto2PayeeEntity(PayeeCrypto payeeCrypto, PayeeEntity payeeEntity, Guid customerId)
        {

            var accountType = payeeCrypto.AccountType?.ToLower() ?? string.Empty;
            var fullName = (accountType == "personal") ? (!string.IsNullOrWhiteSpace(payeeCrypto.FirstName) ? AesEncryptDecrypt.DecryptString(payeeCrypto.FirstName) : null) : (!string.IsNullOrWhiteSpace(payeeCrypto.BusinessName) ? AesEncryptDecrypt.DecryptString(payeeCrypto.BusinessName) : null);

            var phno = !string.IsNullOrWhiteSpace(payeeCrypto.PhoneNumber) ? AesEncryptDecrypt.DecryptString(payeeCrypto.PhoneNumber) : null;
            var payeeCoolingPeriod = JsonConvert.DeserializeObject<PayeeCoolingPeriod>(CommonConnection.IsCoolingPeriod);
            payeeEntity.Id = Guid.NewGuid();
            payeeEntity.CustomerId = customerId;
            payeeEntity.CurrencyType = CommonConstants.Crypto;
            payeeEntity.FavouriteName = payeeCrypto.FavouriteName;
            payeeEntity.BusinessType = payeeCrypto.BusinessType;
            payeeEntity.BusinessRegistrationNumber = payeeCrypto.BusinessRegistrationNumber;
            payeeEntity.WalletCode = payeeCrypto.Currency;
            payeeEntity.Network = payeeCrypto.Network;
            payeeEntity.AccNoorWalletAddress = payeeCrypto.Walletaddress;
            payeeEntity.WhiteilstRemarks = payeeCrypto.WhiteListRemarks;
            payeeEntity.UserCreated = payeeCrypto.CreatedBy;
            payeeEntity.CreatedDate = DateTime.UtcNow;
            payeeEntity.ModifiedDate = DateTime.UtcNow;
            payeeEntity.Status = payeeCrypto.Status;
            payeeEntity.FirstName = fullName;
            payeeEntity.MiddleName = payeeCrypto.MiddleName;
            payeeEntity.LastName = !string.IsNullOrWhiteSpace(payeeCrypto.LastName) ? AesEncryptDecrypt.DecryptString(payeeCrypto.LastName) : null;
            payeeEntity.Email = !string.IsNullOrWhiteSpace(payeeCrypto.Email) ? AesEncryptDecrypt.DecryptString(payeeCrypto.Email) : null;
            payeeEntity.PhoneNumber = ValidatePhoneNumber(phno ?? string.Empty);
            payeeEntity.Address = payeeCrypto.Line1;
            payeeEntity.PhoneCode = !string.IsNullOrWhiteSpace(payeeCrypto.PhoneCode)
        ? AesEncryptDecrypt.DecryptString(payeeCrypto.PhoneCode)
        : null;
            payeeEntity.Street = payeeCrypto.Line1;
            payeeEntity.Country = payeeCrypto.Country;
            payeeEntity.State = payeeCrypto.State;
            payeeEntity.City = payeeCrypto.City;
            payeeEntity.PostalCode = payeeCrypto.PostalCode;
            payeeEntity.AccountType = payeeCrypto.AccountType;
            payeeEntity.AddressType = payeeCrypto.AddressType;
            payeeEntity.WalletSource = payeeCrypto.WalletSource;
            payeeEntity.OtherWallet = payeeCrypto.OtherWallet;
            payeeEntity.AnalyticsId = payeeCrypto.AnalyticsId;
            payeeEntity.PaymentType = payeeCrypto.WalletType;
            payeeEntity.Amount = payeeCrypto.Amount;
            // payeeEntity.HolderName = payeeCrypto.BusinessName;
            payeeEntity.HolderName = fullName;
            //payeeEntity.HolderName = !string.IsNullOrWhiteSpace(fullName)? AesEncryptDecrypt.DecryptString(fullName): null; ;
            payeeEntity.IsCoolingPeriod = payeeCoolingPeriod.CoolingPeriod == "0" ? false : true;
            payeeEntity.WhiteListState = (payeeEntity.PaymentType != null) && (payeeEntity.PaymentType.ToLower() == "Self".ToLower() || payeeEntity.PaymentType.ToLower() == "Sathoshi Test".ToLower()) ? "Unverified" : "Approved";
            return payeeEntity;
        }

        private void ModelValidations(PayeeCrypto payeeCrypto, Guid customerId)
        {
            _logger.Information(LoggerMessages.PayeeCryptoModelValidationsExecutionStarted);
            CryptoAddressValidator cryptoAddressValidator = new CryptoAddressValidator();
            if (!cryptoAddressValidator.ValidateCryptoAddress(payeeCrypto.Walletaddress ?? string.Empty, payeeCrypto.Network ?? string.Empty))
            {
                throw new DomainException(CommonConstants.PleaseEnterValidCryptoAddress);
            }

            string? payeeEntityname = _commonContext.payeeEntities.Where(a => a.Id != payeeCrypto.Id && a.FavouriteName != null && a.FavouriteName.ToLower() == payeeCrypto.FavouriteName!.ToLower() && a.CustomerId == customerId).Select(a => a.FavouriteName).FirstOrDefault();
            if (payeeEntityname != null)
            {
                throw new DomainException(CommonConstants.FavouriteNamealreadyexists);
            }
            //if (_commonContext.payeeEntities.Where(c => c.CustomerId == customerId && c.Id != payeeCrypto.Id && c.AccNoorWalletAddress == payeeCrypto.Walletaddress && c.Network != null && c.Network.ToLower() == payeeCrypto.Network!.ToLower() && c.WalletCode != null && c.WalletCode.ToLower() == payeeCrypto.Currency!.ToLower()).Any())
            //{
            //    throw new DomainException(CommonConstants.Cryptoaddressalreadyexists);
            //}
            if (_commonContext.payeeEntities.Where(c => c.CustomerId == customerId && c.Id != payeeCrypto.Id && c.AccNoorWalletAddress == payeeCrypto.Walletaddress && c.Network != null && c.Network.ToLower() == payeeCrypto.Network!.ToLower()).Any())
            {
                throw new DomainException(CommonConstants.Cryptoaddressalreadyexists);
            }
            //if (_commonContext.CustomerWalletEntities.Where(c => c.CustomerId == customerId && c.AccNoOrCryptoAddress == payeeCrypto.Walletaddress && c.Network != null && c.Network.ToLower() == payeeCrypto.Network!.ToLower() && c.Currency != null && c.Currency.ToLower() == payeeCrypto.Currency!.ToLower()).Any())
            //{
            //    throw new DomainException(CommonConstants.You_cannot_Add_to_self_Address);
            //}
            if (_commonContext.CustomerWalletEntities.Where(c => c.CustomerId == customerId && c.AccNoOrCryptoAddress == payeeCrypto.Walletaddress && c.Network != null && c.Network.ToLower() == payeeCrypto.Network!.ToLower()).Any())
            {
                throw new DomainException(CommonConstants.You_cannot_Add_to_self_Address);
            }
            _logger.Information(LoggerMessages.PayeeCryptoModelValidationsExecutionCompleted);
        }

        private static string? GetRoutingNumber(PayeeEntity address)
        {
            if (address == null)
                return null;

            string currencyType = address.CurrencyType?.ToLower() ?? string.Empty;
            string walletCode = address.WalletCode?.ToLower() ?? string.Empty;
            string transferType = address.TransferType?.ToLower() ?? string.Empty;

            switch (currencyType)
            {
                case "crypto":
                    return address.Network;

                case "fiat":
                    switch (walletCode)
                    {
                        case "eur":
                            return address.BIC;

                        case "usd":
                            return address.SwiftRouteBICNumber;

                        case "chf":
                            return address.SwiftRouteBICNumber;

                        case "gbp":
                            if (transferType == "local")
                                return address.UKShortCode;
                            if (transferType == "international")
                                return address.IBAN;
                            break;

                        default:
                            return null;
                    }
                    break;

                default:
                    return null;
            }
            return null;
        }

        private static List<StatusLookup<Guid>> stateLookups(string statechangeLU)
        {
            var res = JsonConvert.DeserializeObject<CustomerSubStatus>(CommonConnection.CustomerStatus);
            return statechangeLU.Split(',').Select(x => new StatusLookup<Guid>
            {
                Id = Guid.NewGuid(),
                Code = x,
                Name = x,
                CustomerSubStatus = (x == "Approval In Progress" || x == "Rejected") && Convert.ToBoolean(res!.CustomerStatus),
            }).DistinctBy(x => x.Name).ToList();
        }

        private async Task<bool> GetTokenCredentials()
        {
            _logger.Information("get token credentials");
            OAuthResultModel? authenticationResult = null;

            authenticationResult = await DoAuthentication();

            if (authenticationResult == null)
            {
                m_embedConfig.ErrorMessage = "Authentication Failed.";
                return false;
            }

            m_tokenCredentials = new TokenCredentials(authenticationResult.AccessToken, "Bearer");
            _logger.Information("complete get token credentials");
            return true;
        }

        private async Task<OAuthResultModel> DoAuthentication()
        {
            _logger.Information("do authentication method starts");
            OAuthResultModel? authenticationResult = null;
            if (AuthenticationType.Equals("MasterUser"))
            {
                Uri oauthEndpoint = new Uri(AuthorityUrl);

                using (HttpClient httpClient = new HttpClient())
                {
                    HttpResponseMessage result = await httpClient.PostAsync(oauthEndpoint, new FormUrlEncodedContent(new[]
                    {
                new KeyValuePair<string, string>("resource", ResourceUrl),
                new KeyValuePair<string, string>("client_id", ApplicationId),
                new KeyValuePair<string, string>("grant_type", "password"),
                new KeyValuePair<string, string>("username", Username),
                new KeyValuePair<string, string>("password", Password),
                new KeyValuePair<string, string>("scope", "openid"),
                new KeyValuePair<string, string>("client_secret", PBClientSecret),
                    }
                    ));

                    string content = await result.Content.ReadAsStringAsync().ConfigureAwait(false);
                    authenticationResult = JsonConvert.DeserializeObject<OAuthResultModel>(content) ?? new OAuthResultModel();
                }
            }
            _logger.Information("do authentication method end");
            return authenticationResult ?? new OAuthResultModel();
        }

        private static void FillTransactionsValidationsForSathoshiTest(SathosiSelfSigned analyticsModel, CommonNetworksRes networksRes, string fromAddress, string toAddress)
        {
            if (string.IsNullOrEmpty(networksRes.FromAddress) && string.IsNullOrEmpty(networksRes.ToAddress) && networksRes.amount == null)
                throw new DomainException(CommonConstants.TransactionDetailsNotFound);

            if (!string.IsNullOrEmpty(fromAddress) ? fromAddress != analyticsModel.WalletAddress : networksRes.FromAddress != analyticsModel.WalletAddress)
                throw new DomainException($"Depositor address {analyticsModel.WalletAddress} does not match the provided address.");
            if (networksRes.ToAddress != toAddress)
                throw new DomainException($"The amount was sent to an incorrect address {networksRes.ToAddress}");
            if (analyticsModel.Amount != networksRes.amount)
                throw new DomainException($"The transferred amount does not match the expected (show value if possible) amount {analyticsModel.Amount}.");
        }

        private async Task FillSelfSignedEntityToModel(SathosiSelfSigned analyticsModel, SelfSignedEntity selfSignedEntity, string status)
        {
            selfSignedEntity.Id = Guid.NewGuid();
            selfSignedEntity.CustomerId = analyticsModel.CustomerId;
            selfSignedEntity.Address = analyticsModel.WalletAddress;
            selfSignedEntity.State = status;
            selfSignedEntity.Network = analyticsModel.Network;
            // selfSignedEntity.Coin = analyticsModel.Coin;
            selfSignedEntity.Message = analyticsModel.Message;
            selfSignedEntity.Hash = analyticsModel.Hash;
            selfSignedEntity.Type = analyticsModel.ProofType;
            selfSignedEntity.TransactionDate = analyticsModel.TransactionDate;
            selfSignedEntity.TransactionId = analyticsModel.TransactionId;
            selfSignedEntity.PayeeAccountId = analyticsModel.PayeeId;
            selfSignedEntity.IframId = analyticsModel.IframId;
            selfSignedEntity.CreatedBy = analyticsModel.CreatedBy;
            selfSignedEntity.CreatedDate = DateTime.UtcNow;
            selfSignedEntity.ModifiedDate = DateTime.UtcNow;
            await _commonContext.selfSignedEntities.AddAsync(selfSignedEntity);
        }

        private static void MapKYCInformation(KycImages kYCInformation, string kycConfiguration)
        {
            var dummyKyc = JsonConvert.DeserializeObject<KycImages>(kycConfiguration);
            kYCInformation.FrontIDPhoto = dummyKyc?.FrontIDPhoto;
            kYCInformation.BackIDPhoto = dummyKyc?.BackIDPhoto;
            kYCInformation.HandHoldingIDPhoto = dummyKyc?.HandHoldingIDPhoto;
            kYCInformation.FaceImage = dummyKyc?.FaceImage;
            kYCInformation.SignPhoto = dummyKyc?.SignPhoto;
            kYCInformation.ATMHoldingIdPhoto = dummyKyc?.ATMHoldingIdPhoto;
        }

        #endregion Private methods

        public async Task<IDictionary<string, List<PaymentTypes>>> PaymenttypeJson(string currency)
        {
            _logger.Verbose(CommonLoggers.PaymenttypeJsonCalledInService);
            _logger.Debug(CommonLoggers.RetrievingPaymentTypesInService);

            var result = new Dictionary<string, List<PaymentTypes>>();

            var configData = await _commonContext.configurationsListEntities
                .Where(c => c.Name == CommonConstants.PaymentTypes)
                .OrderBy(c => c.Name)
                .ToListAsync();

            List<PaymentTypes>? foundPaymentTypes = null;
            List<PaymentTypes>? defaultBankAccount = null;

            foreach (var jsonData in configData.Select(config => config.JsonData))
            {
                if (string.IsNullOrWhiteSpace(jsonData))
                    continue;

                var json = JsonConvert.DeserializeObject<Dictionary<string, List<PaymentTypes>>>(jsonData)
                           ?? new Dictionary<string, List<PaymentTypes>>();

                if (json.TryGetValue(currency, out var paymentTypes) && paymentTypes.Any())
                {
                    foundPaymentTypes = paymentTypes;
                }

                if (defaultBankAccount == null)
                {
                    defaultBankAccount = json.Values
                     .SelectMany(pt => pt)
                     .Where(pt => pt.Name == "Bank Account").DistinctBy(pt => pt.Name)
                     .ToList();
                }

                if (foundPaymentTypes != null && defaultBankAccount != null)
                    break;
            }

            result[currency] = foundPaymentTypes ?? defaultBankAccount ?? new List<PaymentTypes>();

            _logger.Information(CommonLoggers.PaymentTypeJsonExecutionCompleted);
            return result;
        }


        public async Task<List<Currency>> FiatCurrencies(string type, Guid productId)
        {
            _logger.Verbose(CommonLoggers.FiatCurrenciesCalledInService);
            _logger.Debug(CommonLoggers.RetrievingFiatCurrenciesInService);
            var normalizedType = type.ToUpper();
            var result = (
                from product in _commonContext.productsEntities
                join pair in _commonContext.productPairsEntities on product.Id equals pair.ProductId
                where product.SupportedActions != null && product.Id == productId && pair.Action.ToUpper() == normalizedType && product.Status == RecordStatus.Active && pair.Status == RecordStatus.Active
                select new { product, pair }
            )
            .AsEnumerable()
            .Where(x => x.product.SupportedActions.Any(a => a.Trim().ToUpper() == normalizedType))
            .Select(x => new Currency
            {
                Id = x.product.Id,
                Code = x.pair.Pair,
                Name = x.pair.Pair,
                Note = x.pair.Note,
                TransactionAdditionalFields = x.pair.TransactionAdditionalFields

            })
            .GroupBy(c => new { c.Code }).Select(g => g.First())
            .OrderBy(c => c.Name)
            .ToList();
            _logger.Information(CommonLoggers.FiatCurrenciesExecutionCompleted);
            return result;
        }

        public async Task<List<BankProvider>> GetBanks(string countryCode)
        {
            var updatedBanks = new List<BankProvider>();

            if (string.IsNullOrWhiteSpace(countryCode) || countryCode.Length < 2)
            {
                _logger.Warning("GetBanks: Invalid countryCode provided.");
                return updatedBanks;
            }

            var isoTwo = countryCode.Substring(0, 2).ToUpperInvariant();
            string url = $"api/v1/BanksLu?countryCode={isoTwo}";

            var client = new RestClient(CommonConnection.MestaProviderBaseUrl);
            var request = new RestRequest(url, Method.Get);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("customerToken", Customer_Token);

            try
            {
                var response = await client.ExecuteAsync(request).ConfigureAwait(false);

                if (response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.Created)
                {
                    if (!string.IsNullOrWhiteSpace(response.Content))
                    {
                        // Try deserializing as list
                        try
                        {
                            updatedBanks = JsonConvert.DeserializeObject<List<BankProvider>>(response.Content)
                                           ?? new List<BankProvider>();
                        }
                        catch
                        {
                            // If response is a single object instead of list
                            var singleBank = JsonConvert.DeserializeObject<BankProvider>(response.Content);
                            if (singleBank != null)
                                updatedBanks.Add(singleBank);
                        }

                        // cleanup
                        updatedBanks = updatedBanks
                            .Where(b => !string.IsNullOrWhiteSpace(b.Name))
                            .Select(b => new BankProvider
                            {
                                Id = b.Id,
                                Name = b.Name?.Trim(),
                                Code = string.IsNullOrWhiteSpace(b.Code) ? b.Name?.Trim() : b.Code?.Trim()
                            })
                            .ToList();

                        _logger.Information(LoggerMessages.BanksWithCurrencyExecutionCompletedInService);
                    }
                    else
                    {
                        _logger.Warning("GetBanks: Received empty content from provider.");
                    }
                }
                else
                {
                    _logger.Warning("GetBanks: API call failed with status code {StatusCode}", response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "GetBanks: Exception occurred while fetching banks.");
            }

            return updatedBanks;
        }


        public async Task<List<Currency>> GetPayeeData(string country)
        {
            var result = await (
            from countries in _commonContext.CountryEntity
            where countries.Name != null && countries.Name.ToLower() == country.ToLower()
            group countries by countries.Name into g
            select new Currency
            {
                Id = g.First().Id,
                Code = g.First().MestaCurrencySupport,
                Name = g.Key
            })
            .OrderBy(c => c.Name)
            .ToListAsync();



            return result;
        }

        public async Task<List<PayeeCurrency>> GetPayee()
        {
            var countryGroups = await _commonContext.CountryEntity
                .Where(c => c.MestaCurrencySupport != null && c.IsSupportedCurrency == 1 && c.Status == 1)
                .GroupBy(c => c.MestaCurrencySupport)
                .Select(g => new
                {
                    Currency = g.Key,
                    Countries = g.GroupBy(c => c.Name)
                                 .Select(cg => new CountryDto
                                 {
                                     Id = cg.First().Id,
                                     Name = cg.Key,
                                     Code = cg.Key,
                                     Type = cg.Key

                                 }).OrderBy(c => c.Name).ToList(),
                    PaymentInfoJson = g.FirstOrDefault().PaymentInfo
                }).ToListAsync();

            var result = countryGroups
                .Select(g =>
                {
                    var paymentInfo = string.IsNullOrWhiteSpace(g.PaymentInfoJson)
        ? new List<PaymentInformation>()
        : JsonConvert.DeserializeObject<List<PaymentInformation>>(g.PaymentInfoJson)
        ?? new List<PaymentInformation>();

                    return new PayeeCurrency
                    {
                        Code = g.Currency,
                        Name = g.Currency,
                        PaymentInfo = paymentInfo,
                        Countries = g.Countries
                    };
                })
                .OrderBy(c => c.Code)
                .ToList();

            return result;
        }



        public async Task<CustomerPayeeKPI> CustomerKPI(Guid? customerId = null)
        {
            CustomerPayeeKPI customerPayeeKPI = new();
            var customerPayeeData = await _commonContext.payeeEntities.Where(a => a.CustomerId == customerId || a.CustomerId == null).ToListAsync();
            if (customerPayeeData.Count > 0)
            {
                customerPayeeKPI.TotalPayeeCount = customerPayeeData.Count();
                customerPayeeKPI.TotalPayeeSubmittedCount = customerPayeeData.Where(a => a.WhiteListState.ToLower() == "submitted").Count();
                customerPayeeKPI.TotalPayeeRejectedCount = customerPayeeData.Where(a => a.WhiteListState.ToLower() == "rejected").Count();
                customerPayeeKPI.TotalPayeeApprovedCount = customerPayeeData.Where(a => a.WhiteListState.ToLower() == "approved").Count();
            }
            else
            {
                customerPayeeKPI.TotalPayeeCount = 0;
                customerPayeeKPI.TotalPayeeSubmittedCount = 0;
                customerPayeeKPI.TotalPayeeRejectedCount = 0;
                customerPayeeKPI.TotalPayeeApprovedCount = 0;

            }
            return customerPayeeKPI;
        }

        public async Task<TransactionsGraph> TransactionLineGraph(Guid customerId, int? days)
        {
            _logger.Verbose(CommonLoggers.TransactionsLineGraphCalledInService);
            _logger.Debug(CommonLoggers.TransactionsLineGraphRetrievingInService);
            days = days == null ? 7 : days;

            var transactionsGraphModel = new TransactionsGraph
            {
                TransactionsModels = new List<TransactionType>()
            };

            using (var connection = new SqlConnection(CommonConnection.DBConnection))
            {
                await connection.OpenAsync();

                using (var command = new SqlCommand("[dbo].[GetWeeklyTransactionSummary]", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@TxSource", "Payees");
                    command.Parameters.AddWithValue("@CustomerId", customerId);
                    command.Parameters.AddWithValue("@Days", days);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        var data = new List<(DateTime Date, string TxType, decimal Amount)>();

                        while (await reader.ReadAsync())
                        {
                            var date = reader.GetDateTime(reader.GetOrdinal("TransactionDate"));
                            var txType = reader.IsDBNull(reader.GetOrdinal("CurrencyType"))
                                ? "Unknown"
                                : reader.GetString(reader.GetOrdinal("CurrencyType"));
                            var amount = reader.GetInt32(reader.GetOrdinal("TransactionCount"));

                            data.Add((date, txType, amount));
                        }

                        // Group data by TxType
                        var grouped = data
                            .GroupBy(d => d.TxType)
                            .Select(g => new TransactionType
                            {
                                Name = g.Key,
                                ColorByPoint = false,
                                Color = g.Key.ToLower() == "fiat" ? "#71D875" : "#E6BEFF",
                                Data = g.Select(x => new MonthlyTransactions
                                {
                                    Name = x.Date.ToString("dd MMM"),
                                    YAxis = (int)x.Amount,
                                    Color = g.Key.ToLower() == "fiat" ? "#28A745" : "#FF5733"
                                }).ToList()
                            }).ToList();

                        transactionsGraphModel.TransactionsModels = grouped;
                    }
                }
            }

            _logger.Information(CommonLoggers.TransactionsLineGraphMethodExecutionCompleted);
            return transactionsGraphModel;
        }



        public async Task<IDictionary<string, List<JsonViewModel>>> ReKycLookups(string name)
        {
            var result = new Dictionary<string, List<JsonViewModel>>();

            var configJson = await _commonContext.configurationsListEntities
                .Where(c => c.Name == "ReKYC")
                .Select(c => c.JsonData)
                .FirstOrDefaultAsync();

            if (!string.IsNullOrWhiteSpace(configJson))
            {
                var root = JObject.Parse(configJson);

                // Get the nested AddressTypes object
                var addressTypesToken = root["ReKYC"];

                if (addressTypesToken != null)
                {
                    var addressTypes = addressTypesToken.ToObject<Dictionary<string, List<AddressDto>>>();

                    foreach (var section in addressTypes)
                    {
                        var jsonList = section.Value.Select(x => new JsonViewModel
                        {
                            Name = x.Name,
                            Code = x.Code,
                            Recorder = x.Recorder
                        }).ToList();

                        result[section.Key] = jsonList;
                    }
                }
            }

            return result;
        }




        public async Task<bool> UpdatePayeeStatus(UpdatePayeeStatus updatePayeeStatus)
        {
            var payeeAccountDetails = await _commonContext.payeeAccountsDetailsEntities.FirstOrDefaultAsync(x => x.Id == updatePayeeStatus.Id && x.TypeId == updatePayeeStatus.TypeId);
            if (payeeAccountDetails != null)
            {
                var payeeAccount = await _commonContext.payeeEntities.FirstOrDefaultAsync(x => x.Id == payeeAccountDetails.TypeId);

                string method = $"bank/payee?id={payeeAccountDetails.ProviderRefId}";
                var response = IntegrationGet(method);
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonConvert.DeserializeObject<KrakenResponse>(response.Content);
                    if (result.status == "ACTIVE")
                    {
                        payeeAccountDetails.ProviderStatus = "Approved";
                        payeeAccountDetails.Remarks = "Your payee is now available for transactions.";
                        payeeAccountDetails.ModifiedDate = DateTime.UtcNow;
                        _commonContext.payeeAccountsDetailsEntities.Update(payeeAccountDetails);
                        await _commonContext.SaveChangesAsync();
                        if (payeeAccount.CurrencyType.ToLower() == "fiat")
                        {

                            EmailNotifications.NotificationServiceBus(payeeAccount.Id, payeeAccount.CustomerId.Value, "Payee Fiat", "Payee Fiat", "Approved", _configuration, _logger);
                        }
                        else
                        {
                            EmailNotifications.NotificationServiceBus(payeeAccount.Id, payeeAccount.CustomerId.Value, "Payee Crypto", "Payee Crypto", "Approved", _configuration, _logger);
                        }
                        return true;
                    }
                }
                return true;
            }
            else
            {
                return false;
            }
        }

        private static RestResponse IntegrationGet(string method)
        {
            RestClient client = new RestClient($"{CommonConnection.IntegrationURL}{method}");
            RestRequest request = new RestRequest();
            request.Method = Method.Get;
            var response = client.Execute(request);
            return response;
        }

        public async Task<Dictionary<string, string>> PayeeStatusInfo(Guid id)
        {
            var payeeAccount = await _commonContext.payeeEntities.Where(p => p.Id == id).Select(p => new { p.Id, p.AccountType, p.CustomerId }).FirstOrDefaultAsync();
            var query = _commonContext.payeeAccountsDetailsEntities.Where(a => a.TypeId == id);
            var customer = await _commonContext.CustomerEntities.Where(x => x.Id == payeeAccount.CustomerId).FirstOrDefaultAsync();

            if (customer.AccountType.ToLower() == "personal")
            {
                query = query.Where(a => a.ModuleName != "Payments");
            }

            var payeeDetails = await query
                .Select(a => new
                {
                    a.ModuleName,
                    a.ProviderStatus
                })
                .OrderBy(a => a.ModuleName)
                .ToListAsync();

            var result = new Dictionary<string, string>();
            if (payeeDetails.Count > 0)
            {
                foreach (var item in payeeDetails)
                {
                    string entityLabel = CommonConnection.IsAddressBook == true ? "address book" : "payee";
                    string message = item.ProviderStatus switch
                    {
                        "Approved" => "Provider has been approved successfully.",
                        "Rejected" => "Provider was rejected. Please review and resubmit.",
                        "Submitted" => "Provider verification is pending. Please wait for approval.",
                        _ => $"This {entityLabel} is not eligible for fiat bank withdrawals because they do not have an account."
                    };

                    result[item.ModuleName] = message;
                }
            }
            return result;
        }

        public async Task<KYTScore> GetKYTScore()
        {
            _logger.Verbose("GetKYTScore called in service");
            _logger.Debug("Retrieving KYT scores in service");
            try
            {
                var config = await _commonContext.TenantConfigurations
                    .FirstOrDefaultAsync(c => c.Name == "KYT scores" && c.Status);

                if (config == null || string.IsNullOrWhiteSpace(config.ValueorJson))
                    return null;

                _logger.Information("KYT scores retrieved successfully.");
                return JsonConvert.DeserializeObject<KYTScore>(config.ValueorJson);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Failed to get KYT scores.");
                throw;
            }
        }


        public async Task<bool> UpdateKYTScore(KYTScore score)
        {
            _logger.Verbose("UpdateKYTScore called in service");
            _logger.Debug("Updating KYT scores in service");
            try
            {
                var config = await _commonContext.TenantConfigurations
                    .FirstOrDefaultAsync(c => c.Name == "KYT scores" && c.Status);

                if (config == null)
                    return false;

                config.ValueorJson = JsonConvert.SerializeObject(score);

                _commonContext.TenantConfigurations.Update(config);
                await _commonContext.SaveChangesAsync();

                _logger.Information("KYT scores updated successfully.");
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Failed to update KYT scores.");
                throw;
            }
        }
        public async Task<List<AddressLookUp>> GetAddress(Guid customerId)
        {
            var addresses = await (from ad in _commonContext.AddressEntities.AsQueryable().OrderByDescending(x => x.IsDefault)
                                   where ad.CustomerId == customerId && ad.KycId == null
                                   select new AddressLookUp
                                   {
                                       Id = ad.Id,
                                       FavoriteName = ad.FavoriteName + (string.IsNullOrEmpty(ad.AddressType) ? ""
                                                : $" ({ad.AddressType})")
                                   }).ToListAsync();
            return addresses;
        }
        public async Task<List<CountryWithBanks>> CountryWithBanks(string country)
        {
            _logger.Information(CommonLoggers.PayeeCountryWithBanksExecutionStartedInService);
            var bankList = await _commonContext.countryWityBanksEntities
         .Where(x => x.Country == country && x.Status == 1 && x.Provider.ToLower() != "mesta")
         .Select(x => new CountryWithBanks
         {
             Name = x.BankName,
             Code = x.MestaBankCode
         })
         .Distinct()
         .ToListAsync();

            //if (!bankList.Any() || bankList.All(b => string.IsNullOrWhiteSpace(b.Name)))
            //{
            //    throw new DomainException($"No banks are available in {country}");
            //}
            _logger.Information(CommonLoggers.PayeeCountryWithBanksExecutionCompleted);
            return bankList;
        }
        public async Task<ApiResponse<object>> GetBranches(string bankname)
        {
            var bankcode = await _commonContext.countryWityBanksEntities
                .Where(x => x.BankName == bankname && x.Provider.ToLower() != "mesta" && x.Provider.ToLower() != "easylink")
                .Select(x => new
                {
                    x.EasyLinkBankCode,
                    x.Country
                })
                .FirstOrDefaultAsync();
            if (bankcode == null)
            {
                return new ApiResponse<object>
                {
                    data = new List<object>()
                };
            }
            var countryCode = await _commonContext.CountryEntity.Where(x => x.Name == bankcode.Country).Select(x => x.IsoThree).FirstOrDefaultAsync();
            var request = new BranchRequest
            {
                country = countryCode,
                bank_code = bankcode.EasyLinkBankCode
            };
            ApiResponse<object> apiResponse = new ApiResponse<object>();
            using var httpClient = new HttpClient();

            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            string nonce = Guid.NewGuid().ToString("N");
            string apiPath = "/data/branch-list";
            string baseUrl = "http://sandbox.easylink.id:9080";
            string url = $"{baseUrl}{apiPath}";

            var bodyParams = new Dictionary<string, object>
            {
                { "country", request.country },
                { "bank_code", request.bank_code }
            };

            var headerParams = new Dictionary<string, object>
            {
                { "X-EasyLink-AppKey",  _configuration.GetSection("EasyLink_AppKey").Value },
                { "X-EasyLink-Nonce", nonce },
                { "X-EasyLink-Timestamp", timestamp }
            };

            string signature = GenerateSignatureDetailed(headerParams, new Dictionary<string, object>());
            var accessToken = await GetAccessToken();

            var content = new StringContent(JsonConvert.SerializeObject(bodyParams), Encoding.UTF8, "application/json");

            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            httpClient.DefaultRequestHeaders.Add("X-EasyLink-AppKey", headerParams["X-EasyLink-AppKey"].ToString());
            httpClient.DefaultRequestHeaders.Add("X-EasyLink-Nonce", nonce);
            httpClient.DefaultRequestHeaders.Add("X-EasyLink-Timestamp", timestamp.ToString());
            httpClient.DefaultRequestHeaders.Add("X-EasyLink-Sign", signature);

            var response = await httpClient.PostAsync(url, content);
            string responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var apiResult = JsonConvert.DeserializeObject<ApiResponse<List<BranchVM>>>(responseContent);

                if (apiResult?.data != null && apiResult.data.Any())
                {
                    apiResponse.data = apiResult.data
                                .Select(b => new Branches
                                {
                                    Code = b.BranchCode,
                                    Name = b.BranchName
                                })
                                .ToList();
                }
                else
                {
                    apiResponse.data = new List<object>();
                }

            }
            else
            {
                //apiResponse.code = (int)response.StatusCode;
                //apiResponse.message = $"HTTP Error: {response.ReasonPhrase}";
            }

            return apiResponse;

        }

        public string GenerateSignatureDetailed(Dictionary<string, object> headerParams, Dictionary<string, object> bodyParams)
        {
            string privateKey = @"-----BEGIN PRIVATE KEY-----

                MIIEvgIBADANBgkqhkiG9w0BAQEFAASCBKgwggSkAgEAAoIBAQCwx1bQIP7x/1/3

                qGDK3+ssj2+AZQ7Y5SA5qAkySxb9c7CHuE8Z+j2KJBWMagAvWr9YyZFbKuB/wWiJ

                FSPA3v/IGQforuKizs+bkhkAwGDX+Ccf82aCMTKWdnAP3VXNMsVTlknQfTePbHou

                1Lp1ZYjt9nN64NxLJNUyjkO5DZ7Wfp+bh38kocczCl0Wh5ukLuF9cKDICxnSYglU

                1OxyNLHp2ZLF3QsE9AX79vtZjK+t/FBCDy9DaaZusZyyewmbxlTPbjVZl1zR8Ax3

                sEqVmZw+cytZNdeAbvhES8jFwuGPy7oivyEAcBxSUOsczqc+DzkgkeFhtUCLJaXj

                rVO9qJiZAgMBAAECggEAAwRCq31FzHoaE+zoJfBpjcAu2/346qy//qvhw7jf4qF7

                sn005O0XMsARUKPhk1sCuZ44qWv30X0mN5gRZjH1tZYTw2byUCGkDb02bd81+iTu

                bo9crvSAHJFW+u0ux7hJ3L+m3qtuoxK1CHzWZ7jhV2ETVY0c6dQ3St5+Mlwm7Yen

                DCCwuI8OCU2Eb1oOcwMDGzccCkTDXyfJiNksQv/d2klrV4HJXT57Jgsbz/jiU5/m

                GwrvmB2M3e3OMfhFXUhK6D9UTdOwhSvszkAigagTO9BlIoPeh12Qv4UpqbF9K+vG

                09gqHH3AsYmf70mcWYsW3fPMdacWx2bMxyWfAfyUDwKBgQDswpVQSqoq7abOT69p

                MrgGpqW0TcP7JlEzRZzyFsCeGMC/zJVOQTGQPm6Pb5kkRBP8Zdm1o0J9fgXsx+e/

                Y9gomXxdP5wgVSWC/JiCcYCEYP2ax36wvA5JM+950zxBdjeRdQaByf0s8XZsZxIv

                2Ldx+pgXlZSgEAKo94FsJhHjuwKBgQC/JPAXk6EtGpIq6+Fh7QSBSMWRVceJjsc/

                gW22mA1ACuIBDM5ZEY7drMvmggPkX/a+vZMqNzs53h9WsaaOWu7+8X8RcI8QRlcT

                LWiso147Yy1Oobzt8cLw1rqkQ7yhHi9iAixkyhOA/rXTvH6yBrhU9pID70DrH45F

                jB52OchNuwKBgQDX3HEWS3zqttKmt7BOUZfHOJlL0rskeML/5DA76NKlUhwqwvQ9

                7OKriMB0tmMB1bADJzlfigJNOGFeiMSakwW5vnbM7foC4J7a1kKWa7Wo/GU8gTbZ

                HBxKUbe9cwI1DPuM+w17uBXErEI0g6TpSsW2fau9lPt1FCPYuhCd8ffNkQKBgBVz

                lMpglBcWw06z2ECANCA6RYnxAYrLjkrvQJvcZqhIUGLjyAiw8sKoEN4Wu08XAf8Y

                EXsMZcYxynyVRWb2h5nvCl6vri6aZk1NrFCrqPirQbtwZV6i4kjbIGks/O9sDs9G

                BStujk/MxiU0I1fhbzCB15M/d56rlPDzL7v+8h7fAoGBAI2QUi23fgkrXjNYaCir

                x528H1wr+qKo2L0AtoYzq+rNOLNrxcsQsgQP1T/qsqach3zI0Sy2lTEuUhQ1VepL

                aJMUhsAgVpwn072C20WqEgyD0v6eHXPsgjjfXZMCsy4zewPcSWpcOJY15HXI4TKv

                6+mCs8l5gdRjNAQLSuluzrf0

                -----END PRIVATE KEY-----";
            var bodyDict = JsonConvert.DeserializeObject<Dictionary<string, object>>(JsonConvert.SerializeObject(bodyParams));

            var allParams = headerParams.Concat(bodyParams).ToDictionary(x => x.Key, x => x.Value);
            var sortedParams = allParams.OrderBy(kvp => kvp.Key, StringComparer.Ordinal).ToList();

            var parameterString = string.Join("&", sortedParams.Select(kvp =>
                $"{kvp.Key}={Uri.EscapeDataString(kvp.Value?.ToString() ?? "")}"
            ));

            var appKey = "ad3f4632-2226-4fb8-9f29-eb44aaa6c149";
            var stringToSign = $"{appKey}{parameterString}{appKey}";

            using var rsa = RSA.Create();
            rsa.ImportFromPem(privateKey);

            var dataBytes = Encoding.UTF8.GetBytes(stringToSign);
            var signatureBytes = rsa.SignData(dataBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

            return Convert.ToBase64String(signatureBytes);
        }

        private async Task<string> GetAccessToken()
        {
            string appId = "ERShFBl3REdW5HFB";
            string appSecret = "o3WvJLPcz06T39XBf3CsDd8IIj0en8Pc";
            string baseUrl = "http://sandbox.easylink.id:9080";

            using var client = new HttpClient();
            var requestBody = new
            {
                app_id = appId,
                app_secret = appSecret
            };

            var json = JsonConvert.SerializeObject(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"{baseUrl}/get-access-token", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var responseObj = JsonConvert.DeserializeObject<ApiResponse<string>>(responseContent);
                return responseObj?.data ?? throw new Exception("Access token is null.");
            }
            else
            {
                throw new Exception($"HTTP Error (Access Token): {response.StatusCode} - {response.ReasonPhrase}");
            }
        }



        public async Task<MobileVersionsVM> MobileVersions()
        {
            _logger.Verbose(CommonLoggers.MobileversionCalledinservice);
            _logger.Debug(CommonLoggers.RetrievingMobileversioninservice);

            MobileVersionsVM mobileVersion = new();
            var mobileVersions = await _commonContext.mobileVersionsEntities.FirstOrDefaultAsync();
            if (mobileVersions != null)
            {
                mobileVersion.Id = mobileVersions.Id;
                mobileVersion.jsonVersion = mobileVersions.JsonVersion;
                return mobileVersion;
            }
            _logger.Information(CommonLoggers.MobileversionExecutionCompleted);
            return null;


        }


        public async Task<UpdateMobileVersion> UpdateMobileVersion(Guid Id, UpdateMobileVersion updateMobileVersion)
        {
            _logger.Verbose(CommonLoggers.UpdateMobileversionCalledinservice);
            _logger.Debug(CommonLoggers.ValidatingUpdateMobileversioninservice);
            var mobileVersionsEntity = await _commonContext.mobileVersionsEntities.Where(a => a.Id == Id).FirstOrDefaultAsync();
            if (mobileVersionsEntity != null)
            {
                mobileVersionsEntity = FillUpdateMobileVersion2MobileVersionsEntity(updateMobileVersion, mobileVersionsEntity);
                _commonContext.mobileVersionsEntities.Update(mobileVersionsEntity);
                await _commonContext.SaveChangesAsync();
            }
            _logger.Information(CommonLoggers.UpdateMobileversionExecutionCompleted);
            return updateMobileVersion;

        }

        private static MobileVersionsEntity FillUpdateMobileVersion2MobileVersionsEntity(UpdateMobileVersion updateMobileVersion, MobileVersionsEntity mobileVersionsEntity)
        {
            mobileVersionsEntity.JsonVersion = updateMobileVersion.JsonVersions;
            mobileVersionsEntity.ModifiedBy = updateMobileVersion.ModifiedBy;
            return mobileVersionsEntity;
        }

        public async Task<TermsAndConditions> TermsAndConditions(string type)
        {

            if (string.IsNullOrWhiteSpace(type))
            {
                return new TermsAndConditions { TemplateContent = string.Empty };
            }

            var result = await _commonContext.templateEntities
                .AsNoTracking()
                .Where(t => t.Type.ToLower() == type)
                .Select(t => new TermsAndConditions
                {
                    TemplateContent = t.TemplateContent ?? string.Empty,
                    RenderTarget = t.Action
                })
                .FirstOrDefaultAsync();

            if (result != null && !string.IsNullOrEmpty(result.TemplateContent))
            {
                var config = await _commonContext.TenantConfigurations.FirstOrDefaultAsync(c => c.Name.ToLower() == "metafconfiguration" && c.Status);
                if (config != null)
                {
                    var email = JsonConvert.DeserializeObject<SupportEmailVM>(config.ValueorJson);
                    result.TemplateContent = result.TemplateContent.Replace("{{supportemail}}", email?.SupportEmail);
                }
            }
            else
            {
                result = new TermsAndConditions { TemplateContent = string.Empty };
            }
            return result;
        }


        public async Task<int> UnReadCount(Guid customerId)
        {

            _logger.Information(LoggerMessages.UnReadCountExecutionStartedInService, customerId);

            var count = await _commonContext.NotificationEntities
                    .Where(x => x.CustomerId == customerId && x.NotificationType.ToLower() == "customer" && (x.IsRead != true || x.IsRead == null))
                    .CountAsync();

            _logger.Information(LoggerMessages.UnReadCountExecutionCompleted);
            await _commonContext.SaveChangesAsync();
            return count;

        }

        public async Task<Dictionary<string, List<ProviderBalanceResponse>>> GetProviderBalanceAsync(string feature)
        {
            if (string.IsNullOrWhiteSpace(feature))
                return new Dictionary<string, List<ProviderBalanceResponse>>();

            feature = feature.ToLower();

            var query = _commonContext.providerBalancesEntities.AsQueryable();

            if (feature.ToLower() != "all")
                query = query.Where(x => x.ModuleName.ToLower() == feature);

            var data = await query
                .Select(x => new
                {
                    ModuleName = x.ModuleName.ToLower(),
                    x.ProviderName,
                    x.ProviderBalance,
                    x.DBBalance,
                    x.ProviderBalanceDetails,
                    x.DBBalanceDetails,
                    x.LastFetchedAt
                })
                .ToListAsync();



            var grouped = data
                .GroupBy(x => x.ModuleName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(p => new ProviderBalanceResponse
                    {
                        Name = p.ProviderName,
                        Balance = (decimal)p.ProviderBalance,
                        DatabaseBalance = p.DBBalance == null ? null : p.DBBalance,
                        ProviderDetails = string.IsNullOrWhiteSpace(p.ProviderBalanceDetails)
                    ? null
                    : JsonConvert.DeserializeObject<List<ProviderCoinDetail>>(p.ProviderBalanceDetails),

                        DatabaseDetails = string.IsNullOrWhiteSpace(p.DBBalanceDetails)
                    ? null
                    : JsonConvert.DeserializeObject<List<DbCoinDetail>>(p.DBBalanceDetails),

                        LastFetchedDate = p.LastFetchedAt
                    }).OrderBy(x => x.Name).ToList()
                );

            return grouped;
        }

        public async Task<string> GetFiatPayeesRecipient(string ScreenName)
        {
            var data = await _commonContext.configurationsListEntities.Where(x => x.ModuleName == "PayeeRecipient" && x.Code == "PayeeRecipient" && x.ScreenName.ToLower() == ScreenName.ToLower() && x.Status == true).Select(x => x.JsonData).FirstOrDefaultAsync();
            return data;
        }

        public async Task<List<JsonViewModel>> UniversityLookups(string country)
        {
            var universities = CountryWiseUniversity.GetUniversities(country);


            var result = universities
                .Select(u => new JsonViewModel
                {
                    Id = Guid.NewGuid(),
                    Name = u
                })
                .ToList();

            return await Task.FromResult(result);
        }
    }
}


