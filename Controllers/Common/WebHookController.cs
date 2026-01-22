using Azure.Messaging.ServiceBus;
using Core.API.Modules.Common.ViewModel;
using Core.API.Modules.Kyc.ViewModel;
using Core.API.Modules.Transaction.View_Model;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using NeoBankContainers.Services.Core.API.Modules.Common.Infra;
using NeoBankContainers.Services.Core.API.Modules.Common.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Modules.Transaction.View_Model;
using NeoBankContainers.Services.Core.API.Modules.Transaction.ApplicationSerivce;
using NeoBankContainers.Services.Core.API.Modules.Transaction.View_Model;
using NeoBankContainers.Services.Core.API.Modules.Wallet.AppicationService;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Infra;
using Nethereum.BlockchainProcessing.BlockStorage.Entities;
using Nethereum.Merkle.Patricia;
using Newtonsoft.Json;
using Org.BouncyCastle.Tls.Crypto;
using RestSharp;
using Stripe;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Twilio.TwiML.Messaging;
using Yellowblock.OtherParties;
using Yellowblock.OtherParties.Infra;
using Yellowblock.OtherParties.ViewModels;
using Yellowblock.Utils;
using Yellowblock.Utils.Infrastructure.Exceptions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using ILogger = Serilog.ILogger;

namespace NeoBankContainers.Services.Core.API.Controllers.Common
{
    public class WebHookController : ControllerBase
    {
        private readonly ITransactionApplicationService _transactionAppService;
        private readonly IWalletApplicationService _walletApplicationService;
        private readonly ILogger _logger;
        private readonly IConfiguration _configuration;

        public WebHookController(ITransactionApplicationService transactionAppService, IWalletApplicationService walletApplicationService, ILogger logger, IPaymentProviderService mestaProviderService, IConfiguration configuration)
        {
            _transactionAppService = transactionAppService;
            _walletApplicationService = walletApplicationService;
            _logger = logger;
            _configuration = configuration;
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/Deposit/Crypto/fireblockcallbackasync")]

        public async Task<IActionResult> FireBlockCallbackAsync()
        {
            _logger.Information(CommonConstants.Deposit_Crypto_Fireblockcallbackasync_Method_Request_Came);

            string payload;
            using (var reader = new StreamReader(Request.Body, Encoding.UTF8))
            {
                payload = await reader.ReadToEndAsync();
            }

            var connectionString = CommonConnection.DBConnection;

            using (var connection = new SqlConnection(connectionString))
            {
                const string insertQuery = @"
            INSERT INTO Callbacklogs (CreatorUserId, CreationTime, Source, Payload)
            VALUES (@CreatorUserId, GETDATE(), @Source, @Payload)";

                using (var cmd = new SqlCommand(insertQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@CreatorUserId", 1);
                    cmd.Parameters.AddWithValue("@Source", "FireBlocks");
                    cmd.Parameters.AddWithValue("@Payload", payload);

                    await connection.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
            }
            if ((CommonConnection.Provider.ToLower() == "dfns" && payload.Contains("wallet.")) || (payload.ToLower().Contains("transaction") || payload.ToLower().Contains("external_wallet")))
            {
                var id = _configuration.GetSection("depositandwithdrawqueue:ServiceBusPublisher").Value;
                await using var client = new ServiceBusClient(_configuration.GetSection("depositandwithdrawqueue:ServiceBusPublisher").Value);
                var sender = client.CreateSender(_configuration.GetSection("depositandwithdrawqueue:ServiceBusQueue").Value);
                var topic = _configuration.GetSection("depositandwithdrawqueue:ServiceBusQueue").Value;
                var subscription = _configuration.GetSection("depositandwithdrawqueue:ServiceBusPublisher").Value;
                var message = new ServiceBusMessage(payload)
                {
                    SessionId = "GlobalDepositandWithdrawals",
                    ContentType = "application/json", // Optional but good practice
                    MessageId = Guid.NewGuid().ToString() // Optional: for tracking
                };
                await sender.SendMessageAsync(message);
            }
            return Ok();
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/UtilaCallbackAsync")]
        public async Task<IActionResult> UtilaCallbackAsync()
        {
            string payload = null;
            try
            {
                _logger.Information(CommonConstants.Deposit_Crypto_Fireblockcallbackasync_Method_Request_Came);


                using (var reader = new StreamReader(Request.Body, Encoding.UTF8))
                {
                    payload = await reader.ReadToEndAsync();
                }

                var connectionString = CommonConnection.DBConnection;

                using (var connection = new SqlConnection(connectionString))
                {
                    const string insertQuery = @"
            INSERT INTO Callbacklogs (CreatorUserId, CreationTime, Source, Payload)
            VALUES (@CreatorUserId, GETDATE(), @Source, @Payload)";

                    using (var cmd = new SqlCommand(insertQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@CreatorUserId", 1);
                        cmd.Parameters.AddWithValue("@Source", "Utila");
                        cmd.Parameters.AddWithValue("@Payload", payload);

                        await connection.OpenAsync();
                        await cmd.ExecuteNonQueryAsync();
                    }

                }
                await Utilapayload(payload);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.Message + payload);
            }

            return Ok();
        }
        private async Task<bool> Utilapayload(string payload)
        {
            _logger.Information(CommonConstants.Fireblockspayload_Method_Request_Came, payload);

            if (string.IsNullOrEmpty(payload))
            {
                return false;
            }

            //Sathosi
            var transactionDatas = JsonConvert.DeserializeObject<UtilaTransactionModel>(payload);
            var cleanDestinationAddress = transactionDatas?.transaction?.transfers?.FirstOrDefault()?.sourceAddress?.value.Trim();

            var isPayee = await _walletApplicationService.GetPayeeDetailsBySourceAddress(cleanDestinationAddress);

            if (isPayee != null)
            {
                await _transactionAppService.SaveDepositUtilaSathoshiCryptoTransaction(transactionDatas, (Guid)isPayee.CustomerId, isPayee.Id);
            }

            if (!string.IsNullOrEmpty(payload) && payload.Contains("TRANSACTION_STATE_UPDATED"))
            {
                var transactionData = JsonConvert.DeserializeObject<UtilaPayload>(payload);

                await _transactionAppService.UtilaDeposit(transactionData);
            }


            _logger.Information(CommonConstants.Fireblockspayload_Method_Executed_Successfully);
            return true;
        }


        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/Crypto/callbackapi")]

        public async Task<IActionResult> CallbackAsync()
        {
            using var reader = new StreamReader(Request.Body);
            var payload = await reader.ReadToEndAsync();

            _logger.Information(CommonConstants.Deposit_Crypto_Inabitcallbackasync_Method_Request_Came);

            if (CommonConnection.Provider.ToLower() == "dfns" && payload.Contains("wallet."))
            {
                await Dfnspayload(payload);
            }
            else
            {
                await Fireblockspayload(payload);
            }

            return Ok();
        }





        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/Crypto/dfnscallbackasync")]
        public async Task<IActionResult> Dfnscallbackasync()
        {
            _logger.Information(CommonConstants.Deposit_Crypto_Inabitcallbackasync_Method_Request_Came);
            string payload;
            using (var reader = new StreamReader(Request.Body, Encoding.UTF8))
            {
                payload = await reader.ReadToEndAsync();
            }

            const string query = @"INSERT INTO Callbacklogs (CreatorUserId, CreationTime, Source, Payload)         
                                    VALUES (@CreatorUserId, GETDATE(), @Source, @Payload)";

            using (var connection = new SqlConnection(CommonConnection.DBConnection))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CreatorUserId", 1);
                command.Parameters.AddWithValue("@Source", "DFNS");
                command.Parameters.AddWithValue("@Payload", payload);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
            }

            //await using var client = new ServiceBusClient(_configuration.GetValue<string>("azurequeue:ServiceBusPublisher"));
            //var sender = client.CreateSender(_configuration.GetValue<string>("azurequeue:ServiceBusQueue"));

            //var message = new ServiceBusMessage(payload)
            //{
            //    SessionId = Guid.NewGuid().ToString()
            //};
            //await sender.SendMessageAsync(message);

            var id = _configuration.GetSection("depositandwithdrawqueue:ServiceBusPublisher").Value;
            await using var client = new ServiceBusClient(_configuration.GetSection("depositandwithdrawqueue:ServiceBusPublisher").Value);
            var sender = client.CreateSender(_configuration.GetSection("depositandwithdrawqueue:ServiceBusQueue").Value);
            var topic = _configuration.GetSection("depositandwithdrawqueue:ServiceBusQueue").Value;
            var subscription = _configuration.GetSection("depositandwithdrawqueue:ServiceBusPublisher").Value;
            var message = new ServiceBusMessage(payload)
            {
                SessionId = "GlobalDepositandWithdrawals",
                ContentType = "application/json", // Optional but good practice
                MessageId = Guid.NewGuid().ToString() // Optional: for tracking
            };
            await sender.SendMessageAsync(message);

            await dfnsRestData(payload, "");
            return Ok();
        }


        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/PhotonPay")]
        public async Task<IActionResult> PhotonPay()
        {

            _logger.Information(CommonConstants.Deposit_Crypto_Fireblockcallbackasync_Method_Request_Came);
            string payload = string.Empty;
            using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8))
            {
                payload = await reader.ReadToEndAsync();
                string ConString = CommonConnection.DBConnection;
                try
                {
                    using (SqlConnection connection = new SqlConnection(ConString))
                    {
                        var Source = "PhotonPay";
                        var CreatorUserId = 1;
                        string query = "insert into Callbacklogs values('" + CreatorUserId + "',GetDate(),'" + Source + "','" + payload + "')";
                        SqlCommand cmd = new SqlCommand(query, connection);
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        connection.Close();
                    }
                }
                catch (DomainException ex)
                {
                    var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                    _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                    throw new DomainException(ex.Message);
                }
                catch (ExchangeSystemException ex)
                {
                    var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                    _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                    throw new ExchangeSystemException(ex.Message);
                }

            }
            var obj = new
            {
                roger = true
            };
            return Ok(obj);
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/Crypto/arcanacallbackasync")]
        public async Task<IActionResult> Arcanacallbackasync()
        {
            string json = string.Empty;
            string payload = string.Empty;
            using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8))
            {
                payload = await reader.ReadToEndAsync();
                string ConString = CommonConnection.DBConnection;
                try
                {
                    using (SqlConnection connection = new SqlConnection(ConString))
                    {
                        var Source = "Arcana";
                        var CreatorUserId = 1;
                        string query = "insert into Callbacklogs values('" + CreatorUserId + "',GetDate(),'" + Source + "','" + payload + "')";
                        SqlCommand cmd = new SqlCommand(query, connection);
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        connection.Close();
                    }
                    await Arcanspayload(payload);
                }
                catch (DomainException ex)
                {
                    var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                    _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                    throw new DomainException(ex.Message);
                }
                catch (ExchangeSystemException ex)
                {
                    var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                    _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                    throw new ExchangeSystemException(ex.Message);
                }

            }
            return Ok(json);
        }



        [AllowAnonymous]
        [HttpPost("api/v1/Crypto/arcanadepositcallbackasync")]
        public async Task<IActionResult> arcanadepositcallbackasync()
        {
            string json = string.Empty;
            string payload = string.Empty;
            using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8))
            {
                payload = await reader.ReadToEndAsync();
                var callbackData = JsonConvert.DeserializeObject<ArcanaDepositCryptoDto>(payload);
                string ConString = CommonConnection.DBConnection;
                try
                {
                    using (SqlConnection connection = new SqlConnection(ConString))
                    {
                        var Source = "Arcana Deposit";
                        var CreatorUserId = 1;
                        Guid Id = Guid.NewGuid();
                        string type = "Moralis";
                        string appName = "Web3";
                        string txHash = callbackData?.txs?.FirstOrDefault()?.hash ?? "";
                        var amount = callbackData?.erc20Transfers?.FirstOrDefault()?.valueWithDecimals ?? "";
                        var status = callbackData?.confirmed == true ? "Completed" : "Pending";
                        string query = "insert into Callbacklogs values('" + CreatorUserId + "',GetDate(),'" + Source + "','" + payload + "')";

                        string web3CallbackQuery = $@"INSERT INTO Web3CallBackLogs (Id, AppName, Type, TxHash, Amount, Payload, Status, CreatedDate)VALUES('{Id}', '{appName}', '{type}', '{txHash}', '{amount}', '{payload}', '{status}', GETDATE())";


                        SqlCommand cmd = new SqlCommand(query, connection);
                        SqlCommand web3Cmd = new SqlCommand(web3CallbackQuery, connection);
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        web3Cmd.ExecuteNonQuery();
                        connection.Close();
                    }
                    await Arcanadepositpayload(payload);
                }
                catch (DomainException ex)
                {
                    var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                    _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                }
                catch (ExchangeSystemException ex)
                {
                    var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                    _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                }

            }
            return Ok(json);
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/Crypto/arcanapaymentlink")]
        public async Task<IActionResult> arcanapaymentlink()
        {
            string json = string.Empty;
            string payload = string.Empty;
            using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8))
            {
                payload = await reader.ReadToEndAsync();
                string ConString = CommonConnection.DBConnection;
                try
                {
                    using (SqlConnection connection = new SqlConnection(ConString))
                    {
                        var Source = "Web3Payments";
                        var CreatorUserId = 1;
                        string query = "insert into Callbacklogs values('" + CreatorUserId + "',GetDate(),'" + Source + "','" + payload + "')";
                        SqlCommand cmd = new SqlCommand(query, connection);
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        connection.Close();
                    }
                    await Arcanadepositpayload(payload);
                }
                catch (DomainException ex)
                {
                    var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                    _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                    throw new DomainException(ex.Message);
                }
                catch (ExchangeSystemException ex)
                {
                    var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                    _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                    throw new ExchangeSystemException(ex.Message);
                }

            }
            return Ok(json);
        }

        private async Task<bool> Arcanspayload(string payload)
        {
            try
            {
                if (!string.IsNullOrEmpty(payload))
                {
                    var transactiondatas = JsonConvert.DeserializeObject<ArcanaModel>(payload);
                    string jwtPayload = transactiondatas.data;
                    var handler = new JwtSecurityTokenHandler();
                    var jsonToken = handler.ReadToken(jwtPayload) as JwtSecurityToken;
                    var jsonpayload = jsonToken.Claims.ToList();
                    WebhookData webhookData = new WebhookData();
                    webhookData = FetchPayloadToDto(jsonpayload, webhookData);
                    if (webhookData != null && !string.IsNullOrEmpty(webhookData.id) && Guid.Parse(webhookData.id) != Guid.Empty)
                    {
                        await _walletApplicationService.SaveBuyOrSell(webhookData);
                    }
                }
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }

            return true;
        }



        private async Task<bool> Arcanadepositpayload(string payload)
        {
            try
            {
                if (!string.IsNullOrEmpty(payload))
                {
                    try
                    {
                        var transactiondatas = JsonConvert.DeserializeObject<ArcanaDepositCryptoDto>(payload);
                        if (transactiondatas != null)
                        {
                            await _walletApplicationService.SaveArcanaDepositCrypto(transactiondatas);
                        }
                    }
                    catch
                    {
                        return true;
                    }
                }
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
            }

            return true;
        }

        private static WebhookData FetchPayloadToDto(List<Claim> jsonpayload, WebhookData webhookData)
        {
            foreach (var jsondata in jsonpayload.Select(c => c.Value).ToList())
            {
                var data = JsonConvert.DeserializeObject<WebhookData>(jsondata);
                if (!string.IsNullOrEmpty(data.id) && Guid.Parse(data.id) != Guid.Empty)
                {
                    return webhookData = data;
                }
            }
            return webhookData;
        }
        private async Task<bool> Fireblockspayload(string payload)
        {
            try
            {
                _logger.Information(CommonConstants.Fireblockspayload_Method_Request_Came, payload);
                if (!string.IsNullOrEmpty(payload) && (payload.ToLower().Contains("transaction_status_updated") || payload.ToLower().Contains("transaction.status.updated")))
                {
                    var transactiondata = JsonConvert.DeserializeObject<DepositTransferModel>(payload);
                    var SourceType = transactiondata.data.source.Type;
                    var DestinationType = transactiondata.data.destination.type;
                    if (transactiondata?.data?.status.ToUpper() == "COMPLETED" && transactiondata?.data?.subStatus.ToUpper() == "CONFIRMED" && transactiondata?.data?.operation?.ToUpper() == "TRANSFER")
                    {

                        #region Deposit Crypto


                        // sathoshi test
                        //var isPayee = await _walletApplicationService.GetPayeeDetailsBySourceAddress(transactiondata?.data?.sourceAddress);
                        var cleanDestinationAddress = transactiondata?.data?.sourceAddress?.Trim();

                        var isPayee = await _walletApplicationService.GetPayeeDetailsBySourceAddress(cleanDestinationAddress);

                        if (isPayee != null && DestinationType == "VAULT_ACCOUNT" && string.IsNullOrEmpty(transactiondata.data.note) && transactiondata.data.destination.name == "Sathoshi Test")
                        {
                            await _transactionAppService.SaveDepositSathoshiCryptoTransaction(transactiondata, (Guid)isPayee.CustomerId, isPayee.Id);
                        }

                        // customer deposit crypto
                        if (DestinationType == "VAULT_ACCOUNT" && string.IsNullOrEmpty(transactiondata.data.note) && transactiondata.data.destination.name != "Sathoshi Test")
                        {
                            await _transactionAppService.CryptoDeposit(transactiondata);
                        }
                        // We are Taking Comissions from User to Deposit Sweep Comission
                        else if (SourceType == "VAULT_ACCOUNT" && transactiondata.data.note == "FISRT TIME GAS FILL STATION")
                        {
                            await _transactionAppService.FillAdminDepositSweepComission(transactiondata);
                        }
                        // moving deposit crypto fee (comissions) to comissions wallet and update hash in tx comissions table
                        else if (SourceType == "VAULT_ACCOUNT" && transactiondata.data.note == "DEPOSIT SWEEP COMMISSIONS")
                        {
                            await _transactionAppService.ComissionTransactionHashUpdate(transactiondata);
                        }

                        else if (SourceType == "VAULT_ACCOUNT" && transactiondata.data.note == "SWEEPING FROM CUSTOMER VAULT TO COLLECTION VAULT")
                        {
                            await _transactionAppService.CryptoSweepTransactionHashUpdate(transactiondata);
                        }

                        else if (SourceType == "VAULT_ACCOUNT" && transactiondata.data.note.Contains("Filling Gas Amount from gas Station to Vault Account"))
                        {
                            await _transactionAppService.CryptoGasUpdate(transactiondata);
                        }
                        #endregion Deposit Crypto


                        #region Withdraw Crypto

                        // customer withdraw from wallet to external (below for hash update only in transaction table)
                        else if (SourceType == "VAULT_ACCOUNT" && transactiondata.data.note == "WALLETS WITHDRAW FROM FBVAULT2EXTERNAL")
                        {
                            CallBackTransferModel callBackTransferModel = new();
                            callBackTransferModel.externalTxId = transactiondata.data.externalTxId;
                            callBackTransferModel.TransactionHas = transactiondata.data.txHash;
                            callBackTransferModel.status = transactiondata.data.status;
                            callBackTransferModel.subStatus = transactiondata.data.subStatus;
                            callBackTransferModel.operation = transactiondata.data.operation;
                            callBackTransferModel.feeCurrency = transactiondata.data.feeCurrency;
                            callBackTransferModel.networkFee = transactiondata.data.networkFee != null ? Convert.ToDecimal(transactiondata.data.networkFee) : 0.0M;
                            await _transactionAppService.CryptoWithdrawTransactionHashUpdate(callBackTransferModel);
                        }
                        // moving withdraw crypto fee (comissions) to comissions wallet and update hash in tx comissions table
                        else if (SourceType == "VAULT_ACCOUNT" && transactiondata.data.note == "WITHDRAW SWEEP COMMISSIONS")
                        {
                            await _transactionAppService.ComissionTransactionHashUpdate(transactiondata);
                        }

                        else if (SourceType == "VAULT_ACCOUNT" && transactiondata.data.note == "BatchPayOut WITHDRAW FROM FBVAULT2EXTERNAL")
                        {
                            await _transactionAppService.BatchPauoutTransactionHashUpdate(transactiondata);
                        }

                        else if (SourceType == "VAULT_ACCOUNT" && transactiondata.data.note == "UPGRADE MEMBERSHIP")
                        {
                            await _transactionAppService.MemberShipCryptoWithdrawTransactionHashUpdate(transactiondata);
                        }
                        else if (SourceType == "VAULT_ACCOUNT" && transactiondata.data.note == "Bank Account Creation")
                        {
                            await _transactionAppService.BankAccountCreationCryptoWithdrawTransactionHashUpdate(transactiondata);
                        }

                        #endregion Withdraw Crypto

                        #region Card Creation
                        // for direct payment to merchant present no need this (no merchant involvement)
                        else if (SourceType == "VAULT_ACCOUNT" && transactiondata.data.note == "PAYMENT FROM FB2PROVIDERWALLET")
                        {
                            CallBackTransferModel callBackTransferModel = new();
                            callBackTransferModel.externalTxId = transactiondata.data.externalTxId;
                            callBackTransferModel.TransactionHas = transactiondata.data.txHash;
                            callBackTransferModel.status = transactiondata.data.status;
                            callBackTransferModel.subStatus = transactiondata.data.subStatus;
                            callBackTransferModel.operation = transactiondata.data.operation;
                            callBackTransferModel.feeCurrency = transactiondata.data.feeCurrency;
                            callBackTransferModel.networkFee = transactiondata.data.networkFee != null ? Convert.ToDecimal(transactiondata.data.networkFee) : 0.0M;
                            await _walletApplicationService.CustomerApplyCard(callBackTransferModel);
                        }
                        else if (SourceType == "VAULT_ACCOUNT" && transactiondata.data.note == "PAYMENT FROM FB2HYPERPAYWALLET WITHOUT FIRST RECHARGE")
                        {
                            await _walletApplicationService.CustomerApplyCardFirstRechangre(transactiondata);
                        }
                        //CARD FIRST RECHARGE FEE
                        else if (SourceType == "VAULT_ACCOUNT" && transactiondata.data.note == "CARD FIRST RECHARGE FEE")
                        {
                            await _transactionAppService.ComissionTransactionHashUpdate(transactiondata);
                        }
                        // CARD FEE COMMISSIONS
                        else if (SourceType == "VAULT_ACCOUNT" && transactiondata.data.note == "CARD FEE COMMISSIONS")
                        {
                            await _transactionAppService.ComissionTransactionHashUpdate(transactiondata);
                        }
                        #endregion Card Creation





                        #region Card Recharge
                        //trasnfer to merchant address to recharge card and here we are updating the hash in tx table
                        else if (SourceType == "VAULT_ACCOUNT" && transactiondata.data.note == "CARD RECHARGE FROM FB TO MERCHANT ADDRESS")
                        {
                            CallBackTransferModel callBackTransferModel = new();
                            callBackTransferModel.externalTxId = transactiondata.data.externalTxId;
                            callBackTransferModel.TransactionHas = transactiondata.data.txHash;
                            callBackTransferModel.status = transactiondata.data.status;
                            callBackTransferModel.subStatus = transactiondata.data.subStatus;
                            callBackTransferModel.operation = transactiondata.data.operation;
                            callBackTransferModel.feeCurrency = transactiondata.data.feeCurrency;
                            callBackTransferModel.networkFee = transactiondata.data.networkFee != null ? Convert.ToDecimal(transactiondata.data.networkFee) : 0.0M;
                            await _transactionAppService.CryptoWithdrawTransactionHashUpdate(callBackTransferModel);
                        }
                        //Card Recharge Time Comission moving to comossion wallet and hash update here in tx comission table
                        else if (SourceType == "VAULT_ACCOUNT" && transactiondata.data.note == "CARD RECHARGE FEE")
                        {
                            await _transactionAppService.ComissionTransactionHashUpdate(transactiondata);
                        }


                        #endregion Card Recharge

                        #region Mesta

                        if (!string.IsNullOrEmpty(transactiondata.data.note) && transactiondata.data.note == "PAYMENTS PAYOUT TRANSACTIONS")
                        {
                            await _transactionAppService.FiatPayOut(transactiondata);
                        }

                        #endregion Mesta
                        // card creation amount sweeping from customer wallet to card wallet while creation of card 
                        else if (SourceType == "VAULT_ACCOUNT" && transactiondata.data.note == "CARD FEE TO CARDS WALLET")
                        {
                            await _transactionAppService.ComissionTransactionHashUpdate(transactiondata);
                        }
                        else if (SourceType == "VAULT_ACCOUNT" && transactiondata.data.note == "REVERT_BACK_FUNDS")
                        {
                            await _transactionAppService.RevertBackFunds(transactiondata);
                        }
                    }
                    if ((transactiondata?.data?.status.ToUpper() == "FAILED" || transactiondata?.data?.status.ToUpper() == "BLOCKED") && transactiondata?.data?.operation?.ToUpper() == "TRANSFER")
                    {
                        if (SourceType == "VAULT_ACCOUNT" && transactiondata.data.note == "WALLETS WITHDRAW FROM FBVAULT2EXTERNAL")
                        {
                            await _transactionAppService.FailedTransactionCountUpdate(transactiondata);
                        }
                    }
                }
                if (!string.IsNullOrEmpty(payload) && (payload.ToUpper().Contains("EXTERNAL_WALLET_ASSET_ADDED") || payload.ToUpper().Contains("EXTERNAL_WALLET.ASSET.ADDED")))
                {
                    var ExternalWalletModel = JsonConvert.DeserializeObject<ExternalWalletModel>(payload);
                    await _transactionAppService.ExternalWallet(ExternalWalletModel);

                }
                _logger.Information(CommonConstants.Fireblockspayload_Method_Executed_Successfully);
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }

            return true;
        }


        #region Hyperpay transaction callback


        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpPost]
        //[Route("api/v1/hyperpaycallbackasync")] //cardscallbackasync
        [Route("api/v1/cardscallbackasync")]
        public async Task<IActionResult> CardsCallbackAsync()
        {
            try
            {
                var json = new
                {
                    Status = 200,
                    Message = "success",
                    Data = new { }
                };
                string payload = string.Empty;
                using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8))
                {
                    payload = await reader.ReadToEndAsync();
                    string ConString = CommonConnection.DBConnection;
                    try
                    {
                        using (SqlConnection connection = new SqlConnection(ConString))
                        {
                            payload = payload.Replace("'", "");
                            var Source = "Naramax";
                            var CreatorUserId = 1;
                            string query = "insert into Callbacklogs values('" + CreatorUserId + "',GetDate(),'" + Source + "','" + payload + "')";
                            SqlCommand cmd = new SqlCommand(query, connection);
                            connection.Open();
                            cmd.ExecuteNonQuery();
                            connection.Close();
                        }
                        await using var client = new ServiceBusClient(_configuration.GetSection("cardsactionqueue:ServiceBusPublisher").Value);
                        ServiceBusSender sender = client.CreateSender(_configuration.GetSection("cardsactionqueue:ServiceBusQueue").Value);
                        //var message = new ServiceBusMessage(payload)
                        //{
                        //    SessionId = Guid.NewGuid().ToString()
                        //};
                        var message = new ServiceBusMessage(payload)
                        {
                            SessionId = "CardsActions",
                            ContentType = "application/json", // Optional but good practice
                            MessageId = Guid.NewGuid().ToString() // Optional: for tracking
                        };
                        await sender.SendMessageAsync(message);
                        //await HyperPay(payload);
                    }
                    catch (DomainException ex)
                    {
                        var additionalProperties = new { ErrorCode = ErrorCode.Cards };
                        _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                        throw new DomainException(ex.Message);
                    }
                    catch (ExchangeSystemException ex)
                    {
                        var additionalProperties = new { ErrorCode = ErrorCode.Cards };
                        _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                        throw new ExchangeSystemException(ex.Message);
                    }
                }
                return Ok(json);
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Cards };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Cards };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }
        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/Crypto/cardscallbacks")]
        public async Task<IActionResult> cardscallbacks()
        {

            using var reader = new StreamReader(Request.Body);
            var payload = await reader.ReadToEndAsync();
            _logger.Information(CommonConstants.Deposit_Crypto_Inabitcallbackasync_Method_Request_Came);
            try
            {

                await cardscallbacks(payload);
                return Ok();
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }

        }
        public async Task<bool> cardscallbacks(string payload)
        {
            WebhookRes res = JsonConvert.DeserializeObject<WebhookRes>(payload);
            if (res?.NotifyType?.ToLower() == "createcard")
            {
                await _walletApplicationService.UpdateCardDetails(payload);
            }
            else if (res?.NotifyType?.ToLower() == "kycstatus")
            {
                await _walletApplicationService.UpdatekyCstatusCardDetails(payload);
            }
            else if (res?.NotifyType.ToUpper() == "RECHARGE")
            {
                await _transactionAppService.UpdateDeposit(payload);
            }
            else if (res?.NotifyType?.ToLower() == "operation")
            {
                await _walletApplicationService.UpdateCardStatus(payload);
            }
            else if (res?.NotifyType?.ToLower() == "consume")
            {
                await _transactionAppService.CardTransactionsDetils(payload);
            }
            else if (res?.NotifyType?.ToLower() == "fee")
            {
                await _transactionAppService.CardTransactionsDetils(payload);
            }
            else if (res?.NotifyType?.ToLower() == "withdraw")
            {
                await _transactionAppService.CardTransactionsDetils(payload);
            }
            else if (res?.NotifyType?.ToLower() == "settlement")
            {
                await _transactionAppService.CardTransactionsDetils(payload);
            }
            else if (res?.NotifyType?.ToLower() == "refund")
            {
                await _transactionAppService.CardTransactionsRefundDetils(payload);
            }
            else if (res?.NotifyType?.ToLower() == "AUTH_3ds")
            {
                await _transactionAppService.Auth3dsTransactionsDetils(payload);
            }
            else if (res?.NotifyType?.ToUpper() == "OPT_CODE")
            {
                await _transactionAppService.SendOtp(payload);
            }
            else if (payload.Contains("cardPin"))
            {
                await _transactionAppService.cardPin(payload);
            }
            else if (res?.NotifyType?.ToUpper() == "CARD_FEE_PATCH")
            {
                await _transactionAppService.PatchFeeTransaction(payload);
            }

            return true;
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/transactionStatus")]
        public async Task<IActionResult> transactionStatus()
        {
            try
            {
                return Ok(await _transactionAppService.transactionStatus());
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Cards };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Cards };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }



        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/HypertransactionStatus")]
        public async Task<IActionResult> HypertransactionStatus()
        {
            try
            {
                return Ok(await _transactionAppService.HypertransactionStatus());
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Cards };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Cards };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }




        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/updatecardstatus/{cardTradeNo}")]
        public IActionResult CardStatusUpdate(string cardTradeNo)
        {
            try
            {
                return Ok(_walletApplicationService.CardStatusUpdate(cardTradeNo));
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }


        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/UpdateCardDetails")]
        public async Task<IActionResult> UpdateCardDetails()
        {
            try
            {
                return Ok(await _walletApplicationService.UpdateCardDetailsforCustomer());
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }


        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/Provider/MerchantBalance")]
        public async Task<IActionResult> MerchantBalanceWasabi()
        {
            return Ok(await _walletApplicationService.MerchantBalanceWasabi());
        }



        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/Customer/PendingTransactions/{TranscationId}")]
        public async Task<IActionResult> CustomerPendingTransactions(Guid? TranscationId)
        {
            try
            {
                return Ok(await _transactionAppService.CustomerPendingTransactions(TranscationId));
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }


        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/Customer/WithdrawPendingTransactions/{TranscationId}")]
        public async Task<IActionResult> WithdrawPendingTransactions(Guid? TranscationId)
        {
            try
            {
                return Ok(await _transactionAppService.WithdrawPendingTransactions(TranscationId));
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }



        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/Customer/TopUpPendingTransactions/{TranscationId}")]
        public async Task<IActionResult> TopUpPendingTransactions(Guid? TranscationId)
        {
            try
            {
                return Ok(await _transactionAppService.TopUpPendingTransactions(TranscationId));
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }






        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/mestacallbackasync")]
        public async Task<IActionResult> MestaCallbackAsync()
        {
            try
            {
                var json = new
                {
                    Status = 200,
                    Message = "success",
                    Data = new { }
                };
                string payload = string.Empty;
                using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8))
                {
                    payload = await reader.ReadToEndAsync();
                    string ConString = CommonConnection.DBConnection;
                    try
                    {
                        using (SqlConnection connection = new SqlConnection(ConString))
                        {
                            payload = payload.Replace("'", "");
                            var Source = "Mesta";
                            var CreatorUserId = 1;
                            string query = "insert into Callbacklogs values('" + CreatorUserId + "',GetDate(),'" + Source + "','" + payload + "')";
                            SqlCommand cmd = new SqlCommand(query, connection);
                            connection.Open();
                            cmd.ExecuteNonQuery();
                            connection.Close();
                        }

                        //var id = _configuration.GetSection("mestaAzureQueue:ServiceBusPublisher").Value;
                        //await using var client = new ServiceBusClient(_configuration.GetSection("mestaAzureQueue:ServiceBusPublisher").Value);
                        //var sender = client.CreateSender(_configuration.GetSection("mestaAzureQueue:ServiceBusQueue").Value);
                        //var message = new ServiceBusMessage(payload)
                        //{
                        //    SessionId = Guid.NewGuid().ToString()
                        //};
                        //await sender.SendMessageAsync(message);

                        await mestacallback(payload);

                        return Ok();

                    }


                    catch (DomainException ex)
                    {
                        var additionalProperties = new { ErrorCode = ErrorCode.Mesta };
                        _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                        throw new DomainException(ex.Message);
                    }
                    catch (ExchangeSystemException ex)
                    {
                        var additionalProperties = new { ErrorCode = ErrorCode.Mesta };
                        _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                        throw new ExchangeSystemException(ex.Message);
                    }
                }
                return Ok(json);
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Mesta };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Mesta };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }


        //[ApiExplorerSettings(IgnoreApi = true)]
        //[AllowAnonymous]
        //[HttpPost]
        //[Route("api/v1/mestaCallBackApi")]
        //public async Task<IActionResult> mestacallbackapi()
        //{
        //    using var reader = new StreamReader(Request.Body);
        //    var payload = await reader.ReadToEndAsync();

        //    _logger.Information(CommonConstants.Mesta_callBack_request_came);
        //    await mestacallback(payload);


        //    return Ok();
        //}
        private async Task mestacallback(string payload)
        {
            MestaCommonCallbackRes res = JsonConvert.DeserializeObject<MestaCommonCallbackRes>(payload);

            string type = res?.Entity?.Type?.ToLower();
            string status = res?.Entity?.Data?.Status;

            if (type.ToLower() == "beneficiary")
            {
                await _walletApplicationService.UpdateMestaBeneficiaryStatus(res);
            }
            else if (type?.ToLower() == "sender")
            {
                await _walletApplicationService.UpdateMestaSenderStatus(res);
            }
            else if (type.ToLower() == "order")
            {
                await _walletApplicationService.UpdateMestaOrderStatus(res);
            }
        }
        #endregion


        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/Crypto/inabitcallbackasync")]
        public async Task<IActionResult> Inabitcallbackasync()
        {
            _logger.Information(CommonConstants.Deposit_Crypto_Inabitcallbackasync_Method_Request_Came);
            string payload = string.Empty;
            using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8))
            {
                payload = await reader.ReadToEndAsync();
                string ConString = CommonConnection.DBConnection;
                try
                {
                    using (SqlConnection connection = new SqlConnection(ConString))
                    {
                        var Source = "Inabit";
                        var CreatorUserId = 1;
                        string query = "insert into Callbacklogs values('" + CreatorUserId + "',GetDate(),'" + Source + "','" + payload + "')";
                        SqlCommand cmd = new SqlCommand(query, connection);
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        connection.Close();
                    }
                    InabitModel inabitModel = new InabitModel();
                    inabitModel.approved = true;
                    return Ok(inabitModel);

                }
                catch (DomainException ex)
                {
                    var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                    _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                    throw new DomainException(ex.Message);
                }
                catch (ExchangeSystemException ex)
                {
                    var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
                    _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                    throw new ExchangeSystemException(ex.Message);
                }

            }
        }


        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/Crypto/inabit/validation")]
        public Task<IActionResult> Inabitcallbackvalidationasync()
        {
            _logger.Information(CommonConstants.Deposit_Crypto_Inabitcallbackasync_Method_Request_Came);
            InabitModel inabitModel = new InabitModel();
            inabitModel.approved = true;
            return Task.FromResult<IActionResult>(Ok(inabitModel));
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/fiatrepubliccallback")]
        public async Task<IActionResult> FiatRepublicCallBack()
        {
            string payload = string.Empty;
            try
            {
                using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8))
                {
                    payload = await reader.ReadToEndAsync();
                }
                string ConString = CommonConnection.DBConnection;
                using (SqlConnection connection = new SqlConnection(ConString))
                {
                    var Source = "FiatRepublic";
                    var CreatorUserId = 1;
                    string query = "insert into Callbacklogs values('" + CreatorUserId + "',GetDate(),'" + Source + "','" + payload + "')";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();
                }
                await FiatRepublicPayload(payload);
                return Ok("Success");
            }
            catch (Exception ex)
            {
                throw new DomainException(ex.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/narvicallbackasync")]
        public async Task<IActionResult> NarviCallBackAsync()
        {
            string payload = string.Empty;
            try
            {
                using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8))
                {
                    payload = await reader.ReadToEndAsync();
                }
                string ConString = CommonConnection.DBConnection;
                using (SqlConnection connection = new SqlConnection(ConString))
                {
                    var Source = "Narvi";
                    var CreatorUserId = 1;
                    string query = "insert into Callbacklogs values('" + CreatorUserId + "',GetDate(),'" + Source + "','" + payload + "')";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();
                }
                await NarviPayload(payload);
                return Ok("Success");
            }
            catch (Exception ex)
            {
                throw new DomainException(ex.Message);
            }
        }

        private async Task FiatRepublicPayload(string payload)
        {
            if (!string.IsNullOrEmpty(payload) && payload.Contains("VIRTUAL_ACCOUNT.UPDATED"))
            {
                await _transactionAppService.ChangeBankStatus(payload);
            }
            else if (!string.IsNullOrEmpty(payload) && payload.Contains("PAYMENT.STATUS_UPDATED"))
            {
                var jsonObject = JsonConvert.DeserializeObject<BankDepositViewmodel>(payload);
                if (jsonObject != null)
                {
                    if (jsonObject.data.status == "COMPLETED" && jsonObject.data.direction == "PAYIN")
                    {
                        await _transactionAppService.BankDeposit(jsonObject);
                    }
                    else if (jsonObject.data.direction == "PAYOUT")
                    {
                        await _transactionAppService.BankWithdraw(jsonObject);
                    }
                }
            }
            else if (!string.IsNullOrEmpty(payload) && payload.Contains("PAYEE.STATUS_UPDATED"))
            {
                var jsonObject = JsonConvert.DeserializeObject<PayeeCallBackData>(payload);
                if (jsonObject != null)
                {
                    if (jsonObject.data.status == "ACTIVE" || jsonObject.data.status == "REJECTED")
                    {
                        await _transactionAppService.UpdatePayeeStatus(jsonObject.data.id, jsonObject.data.status);
                    }
                }
            }
            else if (!string.IsNullOrEmpty(payload) && (payload.Contains("INDIVIDUAL_END_USER.STATUS_UPDATED") || payload.Contains("BUSINESS_END_USER.STATUS_UPDATED")))
            {
                var jsonObject = JsonConvert.DeserializeObject<EnduserCallBackData>(payload);
                if (jsonObject != null)
                {
                    if (jsonObject.data.status == "ACTIVE")
                    {
                        await _transactionAppService.UpdateEnduserStatus(jsonObject.data.id, jsonObject.data.status);
                    }
                }
            }
        }
        private async Task NarviPayload(string payload)
        {

            if (!string.IsNullOrEmpty(payload))
            {
                var jsonObject = JsonConvert.DeserializeObject<WalletDepositViewModel>(payload);
                if (jsonObject != null)
                {
                    await _transactionAppService.WalletDeposit(jsonObject);
                }
            }

        }
        private async Task dfnsRestData(string req, string HEADERS)
        {
            try
            {
                var client = new RestClient("https://coreapi.inaramax.com");
                var request = new RestRequest("/api/v1/Crypto/dfnscallbackasync", RestSharp.Method.Post);
                request.AddHeader("X-WSB-CATEGORY", HEADERS);
                request.AddParameter("application/json", req, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);
            }
            catch
            {

            }
        }
        private async Task<bool> Dfnspayload(string payload)
        {
            _logger.Information(CommonConstants.Fireblockspayload_Method_Request_Came, payload);

            if (string.IsNullOrEmpty(payload))
            {
                return false;
            }

            // sathoshi test
            var transactionDatas = JsonConvert.DeserializeObject<DfnsDepositTransfer>(payload);
            var cleanDestinationAddress = transactionDatas?.data?.blockchainEvent?.from?.Trim();

            var isPayee = await _walletApplicationService.GetPayeeDetailsBySourceAddress(cleanDestinationAddress);

            if (isPayee != null)
            {
                await _transactionAppService.SaveDFNSDepositSathoshiCryptoTransaction(transactionDatas, (Guid)isPayee.CustomerId, isPayee.Id);
            }

            if (!string.IsNullOrEmpty(payload) && payload.Contains("wallet.blockchainevent.detected"))
            {
                var transactionData = JsonConvert.DeserializeObject<DfnsDepositTransfer>(payload);
                if (transactionData?.data?.blockchainEvent?.direction.ToLower() == "in")
                {
                    await _transactionAppService.DfnsDeposit(transactionData);
                }
            }

            if (!string.IsNullOrEmpty(payload) && payload.Contains("wallet.transfer.confirmed"))
            {
                var transactionData = JsonConvert.DeserializeObject<DfnsWithdrawTransfer>(payload);
                if (transactionData != null)
                    await _transactionAppService.DfnsWithdrawTransactionHashUpdate(transactionData);
            }

            if (!string.IsNullOrEmpty(payload) && (payload.Contains("wallet.transfer.failed") || payload.Contains("wallet.transfer.rejected")))
            {
                var transactionData = JsonConvert.DeserializeObject<DfnsWithdrawTransfer>(payload);
                if (transactionData != null)
                    await _transactionAppService.DfnsWithdrawTransactionReject(transactionData);
            }

            _logger.Information(CommonConstants.Fireblockspayload_Method_Executed_Successfully);
            return true;
        }


        //[AllowAnonymous]
        //[HttpPost]
        //[Route("sumsubcallbackasync")]
        //public async Task<IActionResult> SumsubcallBackAsync()
        //{

        //    string json = string.Empty;
        //    using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8))
        //    {
        //        string payload = await reader.ReadToEndAsync();
        //        SqlConnection connection = new SqlConnection(CommonConnection.DBConnection);
        //        var Source = "Sumsub";

        //        // string query = "insert into Callbacklogs values('" + CreatorUserId + "',GetDate(),'" + Source + "','" + payload + "')";
        //        var CreatorUserId = 1;
        //        string query = "insert into Callbacklogs values('" + CreatorUserId + "',GetDate(),'" + Source + "','" + payload.ToString() + "')";
        //        SqlCommand cmd = new SqlCommand(query, connection);
        //        connection.Open();
        //        cmd.ExecuteNonQuery();
        //        connection.Close();

        //        SumsubViewModel sumsub = JsonConvert.DeserializeObject<SumsubViewModel>(payload);
        //        if (sumsub != null)
        //        {

        //        }
        //    }

        //    return Ok(json);

        //}
        #region Activity
        [AllowAnonymous]
        [HttpPost("activity/fillgas")]
        public async Task ActivityFillgas(WithdrawalGas withdrawalGas)
        {
            await _transactionAppService.ActivityFillgas(withdrawalGas);
        }
        #endregion

        [AllowAnonymous]
        [HttpPost]
        [Route("v1/ayolinxcallbackasync")]
        public async Task<IActionResult> AyolinxcallbackAsync()
        {

            string payload = string.Empty;
            using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8))
            {
                payload = await reader.ReadToEndAsync();
                string ConString = CommonConnection.DBConnection;

                using (SqlConnection connection = new SqlConnection(ConString))
                {
                    var Source = "Ayolinx";
                    var CreatorUserId = 1;
                    string query = "insert into Callbacklogs values('" + CreatorUserId + "',GetDate(),'" + Source + "','" + payload + "')";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();
                }
            }
            await AyolinxPayload(payload);
            return Ok("Success");
        }
        private async Task AyolinxPayload(string payload)
        {
            if (!string.IsNullOrEmpty(payload) && (payload.Contains("EMONEY_DANA_SNAP") || payload.Contains("VIRTUAL_ACCOUNT_BNI") || payload.Contains("VIRTUAL_ACCOUNT_BRI") || payload.Contains("VIRTUAL_ACCOUNT_MANDIRI")))
            {
                await _transactionAppService.DepositFiat(payload);
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("v1/easylinkcallbackasync")]
        public async Task<IActionResult> EasylinkscallbackAsync()
        {

            string payload = string.Empty;
            using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8))
            {
                payload = await reader.ReadToEndAsync();
                string ConString = CommonConnection.DBConnection;

                using (SqlConnection connection = new SqlConnection(ConString))
                {
                    var Source = "EasyLink";
                    var CreatorUserId = 1;
                    string query = "insert into Callbacklogs values('" + CreatorUserId + "',GetDate(),'" + Source + "','" + payload + "')";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();
                }
            }
            var transactionData = JsonConvert.DeserializeObject<EasyLinkResponse>(payload);
            await _transactionAppService.EasylinkTransfer(transactionData);
            return Ok("Success");
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("v1/aveniacallbackasync")]
        public async Task<IActionResult> AveniacallbackAsync()
        {
            string payload;

            // Read JSON payload
            using (var reader = new StreamReader(Request.Body, Encoding.UTF8))
            {
                payload = await reader.ReadToEndAsync();
            }

            string conString = CommonConnection.DBConnection;

            try
            {
                await using var connection = new SqlConnection(conString);

                const string query = @"
            INSERT INTO CallbackLogs (CreatorUserId, CreationTime, Source, Payload)
            VALUES (@CreatorUserId, GETDATE(), @Source, @Payload);";

                await using var cmd = new SqlCommand(query, connection);

                // Matches SQL VALUES (1, GETDATE(), 'Avenia', @Json)
                cmd.Parameters.Add("@CreatorUserId", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@Source", SqlDbType.VarChar, 50).Value = "Avenia";
                cmd.Parameters.Add("@Payload", SqlDbType.VarChar, -1).Value = payload; // VARCHAR(MAX)

                await connection.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
            catch (SqlException ex)
            {
                return BadRequest($"SQL Error {ex.Number}: {ex.Message}");
            }

            await _transactionAppService.AveniaTransfer(payload);

            return Ok("Success");
        }


        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/OpenpaydAccountStatuscallback")]
        public async Task<IActionResult> OpenpaydAccountStatuscallback()
        {
            string payload = string.Empty;
            try
            {
                using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8))
                {
                    payload = await reader.ReadToEndAsync();
                }
                string ConString = CommonConnection.DBConnection;
                using (SqlConnection connection = new SqlConnection(ConString))
                {
                    var Source = "OpenpaydAccoutStatus";
                    var CreatorUserId = 1;
                    string query = "insert into Callbacklogs values('" + CreatorUserId + "',GetDate(),'" + Source + "','" + payload + "')";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();
                }
                await OpenpaydAccountStatusPayload(payload);
                return Ok("Success");
            }
            catch (Exception ex)
            {
                throw new DomainException(ex.Message);
            }
        }

        private async Task OpenpaydAccountStatusPayload(string payload)
        {
            _logger.Information(CommonConstants.OpenpaydAccountStatuspayload_Method_Request_Came, payload);
            OpenpaydAccountStatus model = new OpenpaydAccountStatus();
            model = JsonConvert.DeserializeObject<OpenpaydAccountStatus>(payload);

            await _transactionAppService.OpenpaydAccountStatus(model);
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/OpenpaydDepositCallback")]
        public async Task<IActionResult> OpenpaydDepositCallback()
        {
            string payload = string.Empty;
            try
            {
                using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8))
                {
                    payload = await reader.ReadToEndAsync();
                }
                string ConString = CommonConnection.DBConnection;
                using (SqlConnection connection = new SqlConnection(ConString))
                {
                    var Source = "OpenpaydDeposit";
                    var CreatorUserId = 1;
                    string query = "insert into Callbacklogs values('" + CreatorUserId + "',GetDate(),'" + Source + "','" + payload + "')";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();
                }
                await OpenpaydDepositPayload(payload);
                return Ok("Success");
            }
            catch (Exception ex)
            {
                throw new DomainException(ex.Message);
            }
        }

        private async Task<bool> OpenpaydDepositPayload(string payload)
        {
            _logger.Information(CommonConstants.OpenpaydDepositPayload_Method_Request_Came, payload);
            OpenpaydPayIn model = new OpenpaydPayIn();
            model = JsonConvert.DeserializeObject<OpenpaydPayIn>(payload);

            var data = await _transactionAppService.SavePendingDepositswithModel(model);

            return data;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/OpenpaydWithdrawCallback")]
        public async Task<IActionResult> OpenpaydWithdrawCallback()
        {
            string payload = string.Empty;
            try
            {
                using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8))
                {
                    payload = await reader.ReadToEndAsync();
                }
                string ConString = CommonConnection.DBConnection;
                using (SqlConnection connection = new SqlConnection(ConString))
                {
                    var Source = "OpenpaydWithdraw";
                    var CreatorUserId = 1;
                    string query = "insert into Callbacklogs values('" + CreatorUserId + "',GetDate(),'" + Source + "','" + payload + "')";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();
                }
                await OpenpaydWithdrawPayload(payload);
                return Ok("Success");
            }
            catch (Exception ex)
            {
                throw new DomainException(ex.Message);
            }
        }




        private async Task OpenpaydWithdrawPayload(string payload)
        {
            OpenpaydPayoutModel model = new OpenpaydPayoutModel();
            model = JsonConvert.DeserializeObject<OpenpaydPayoutModel>(payload);
            await Task.Delay(3000);
            await _transactionAppService.OpenpaydWithdraw(model, payload);
        }



        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/raincallbackasync")]
        public async Task<IActionResult> raincallbackasync()
        {
            try
            {
                var response = "";
                using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8))
                {
                    string payload = await reader.ReadToEndAsync();
                    payload = payload.Replace("'", "");
                    string? conString = CommonConnection.DBConnection;
                    try
                    {
                        var Source = ProviderConstants.rain;
                        Guid id = Guid.NewGuid();
                        using (SqlConnection connection = new SqlConnection(conString))
                        {
                            var CreatorUserId = 1;
                            string query = "insert into Callbacklogs values('" + CreatorUserId + "',GetDate(),'" + Source + "','" + payload + "')";
                            SqlCommand cmd = new SqlCommand(query, connection);
                            connection.Open();
                            cmd.ExecuteNonQuery();
                            connection.Close();
                        }
                        try
                        {
                            var body = JsonConvert.DeserializeObject<RainCallBackDto<RainCallBackDtos>>(payload);
                            var resource = body?.resource;
                            var action = body?.action;
                            switch (resource.ToLower())
                            {
                                case "user":
                                    var UpdateUserStatus = JsonConvert.DeserializeObject<RainCallBackDto<UserStatusDto>>(payload);

                                    switch (action)
                                    {

                                        case "updated":
                                            await _transactionAppService.UpdateUserStatus(UpdateUserStatus.body);
                                            break;

                                        default:
                                            break;
                                    }
                                    break;
                                case "card":
                                    var UpdateCardStatus = JsonConvert.DeserializeObject<RainCallBackDto<UserStatusDto>>(payload);

                                    switch (action)
                                    {

                                        case "updated":
                                            await _transactionAppService.UpdateUserStatus(UpdateCardStatus.body);
                                            break;

                                        default:
                                            break;
                                    }
                                    break;
                                case "contract":

                                    break;
                                case "company":
                                    var UpdateUserStatuss = JsonConvert.DeserializeObject<RainCallBackDto<UserStatusDto>>(payload);

                                    switch (action)
                                    {

                                        case "updated":
                                            //await _transactionAppService.UpdateUserStatus(UpdateUserStatuss.body);
                                            break;

                                        default:
                                            // _logger.Warning(LogMessages.UnknownWebhookAction, action);
                                            break;
                                    }
                                    break;
                                case "transaction":
                                    var callBackDto = JsonConvert.DeserializeObject<RainCallBackDto<RainBody>>(payload);

                                    switch (action)
                                    {

                                        case "requested":
                                            await _transactionAppService.HandleRequested(callBackDto.body, callBackDto?.body?.type);
                                            break;

                                        case "created":
                                            await _transactionAppService.HandleCreated(callBackDto?.body, callBackDto?.body?.type);
                                            break;

                                        case "updated":
                                            await _transactionAppService.HandleUpdated(callBackDto?.body, callBackDto?.body?.type);
                                            break;

                                        case "completed":
                                            await _transactionAppService.HandleCompleted(callBackDto?.body, callBackDto?.body?.type);
                                            break;

                                        case "reversal":
                                        case "authorization.reversal":
                                            await _transactionAppService.HandleReversal(callBackDto?.body, callBackDto?.body?.type);
                                            break;

                                        case "refund.created":
                                            await _transactionAppService.HandleRefundCreated(callBackDto?.body, callBackDto?.body?.type);
                                            break;

                                        case "refund.completed":
                                            await _transactionAppService.HandleRefundCompleted(callBackDto?.body, callBackDto?.body?.type);
                                            break;


                                        default:
                                            // _logger.Warning(LogMessages.UnknownWebhookAction, action);
                                            break;
                                    }
                                    break;


                                default:
                                    break;
                            }

                        }
                        catch
                        {
                        }
                    }
                    catch
                    {
                    }
                }
                return Ok("success");
            }
            catch
            {
                return Ok("success");
            }
        }


        [AllowAnonymous]
        [HttpGet]
        [Route("createcard/{cardid}/{customerid}")]
        public async Task<IActionResult> createcard(Guid cardid, Guid customerid)
        {
            try
            {
                await Task.Delay(3000);
                await _transactionAppService.createcard(cardid, customerid);
                return Ok("success");
            }
            catch
            {
                return Ok("success");
            }
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("UpdaterainuserStatusAndAddress/{cardId}")]
        public async Task<IActionResult> UpdaterainuserStatusAndAddress(Guid cardId)
        {
            try
            {
                await Task.Delay(2000);
                await _transactionAppService.UpdaterainuserStatusAndAddress(cardId);
                return Ok("success");
            }
            catch
            {
                return Ok("success");
            }
        }











        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/amlcallbackasync")]
        public async Task<IActionResult> AMLCallback()
        {
            string payload = string.Empty;
            try
            {
                using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8))
                {
                    payload = await reader.ReadToEndAsync();
                }
                string ConString = CommonConnection.DBConnection;
                using (SqlConnection connection = new SqlConnection(ConString))
                {
                    var Source = "AML";
                    var CreatorUserId = 1;
                    string query = "insert into Callbacklogs values('" + CreatorUserId + "',GetDate(),'" + Source + "','" + payload + "')";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();
                }
                var amlData = JsonConvert.DeserializeObject<AMLCallbackResponse>(payload);
                await _transactionAppService.UpdateAMLStatus(amlData);
                return Ok("Success");
            }
            catch (Exception ex)
            {
                throw new DomainException(ex.Message);
            }
        }














        #region StraitsX and rain Callbacks



        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/authorization")]
        public async Task<IActionResult> StraitsXAuthorization()
        {
            try
            {
                //string apiKey = "a3f4c0b8123e4f7f9d92b0e5a7c5d881";
                string apiKey = _configuration["StraitsXApiKey"]; ;
                using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8))
                {
                    string payload = await reader.ReadToEndAsync();
                    payload = payload.Replace("'", "");
                    string? conString = CommonConnection.DBConnection;
                    var authHeader = Request.Headers["Authorization"].ToString();
                    if (string.IsNullOrWhiteSpace(authHeader) || authHeader != $"Bearer {apiKey}")
                    {
                        return Unauthorized(new
                        {
                            error = new
                            {
                                error_code = "CARD0005",
                                message = "Unauthorized",
                                description = "Invalid or missing API key"
                            }
                        });
                    }
                    try
                    {

                        var Source = "straitsx";
                        Guid id = Guid.NewGuid();
                        using (SqlConnection connection = new SqlConnection(conString))
                        {
                            var CreatorUserId = 1;

                            string query = "insert into Callbacklogs values('" + CreatorUserId + "',GetDate(),'" + Source + "','" + payload + "')";

                            SqlCommand cmd = new(query, connection);
                            connection.Open();
                            cmd.ExecuteNonQuery();
                            connection.Close();
                        }
                        var request = JsonConvert.DeserializeObject<AuthorizationRequest>(payload);
                        var response = await _walletApplicationService.straitsxcallbackasync(payload, id, Source);
                        return Ok(response);

                    }
                    catch
                    {
                        return StatusCode(500, new
                        {
                            error = new
                            {
                                error_code = "CARD0000",
                                message = "Internal Server Error",
                                description = "Unexpected error"
                            }
                        });
                    }
                }

            }
            catch
            {
                return StatusCode(500, new
                {
                    error = new
                    {
                        error_code = "CARD0000",
                        message = "Internal Server Error",
                        description = "Unexpected error"
                    }
                });
            }
        }







        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/webhook")]
        public async Task<IActionResult> ReceiveWebhook()
        {
            string? conString = CommonConnection.DBConnection;
            string webhookSecret = "f84c29e4a12c4c88b7e84b3e3e741fc1";

            // Read raw request body (no modifications!)
            string requestBody;
            using (var reader = new StreamReader(Request.Body, Encoding.UTF8))
            {
                requestBody = await reader.ReadToEndAsync();
            }

            // Get the X-COP-Signature-256 header
            if (!Request.Headers.TryGetValue("X-COP-Signature-256", out var signatureHeader))
            {
                return Unauthorized("Missing signature header");
            }

            // Extract the raw signature (remove "sha256=" prefix)
            string receivedSignature = signatureHeader.ToString().Replace("sha256=", "").Trim();

            // Compute signature from body
            string computedSignature = ComputeHmacSha256(requestBody, webhookSecret);

            // Compare signatures
            if (!string.Equals(computedSignature, receivedSignature, StringComparison.OrdinalIgnoreCase))
            {
                return Unauthorized("Invalid signature");
            }

            // Now log the payload safely (after verifying)
            string payloadToLog = requestBody.Replace("'", "");  // Basic SQL injection protection
            Guid id = Guid.NewGuid();
            var source = "straitsx";
            var creatorUserId = 1;
            using (SqlConnection connection = new SqlConnection(conString))
            {
                var CreatorUserId = 1;
                string query = "insert into Callbacklogs values('" + creatorUserId + "',GetDate(),'" + source + "','" + payloadToLog + "')";
                SqlCommand cmd = new(query, connection);
                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();
            }

            return Ok(new { message = "Webhook received and verified" });
        }

        private string ComputeHmacSha256(string data, string secret)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(secret);
            byte[] dataBytes = Encoding.UTF8.GetBytes(data);

            using (var hmac = new HMACSHA256(keyBytes))
            {
                byte[] hashBytes = hmac.ComputeHash(dataBytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }


        #endregion StraitsX and rain Callbacks







        [AllowAnonymous]
        [HttpPost]
        [Route("wasabicallbackasync")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<IActionResult> wasabicallbackasync()
        {
            var response = new
            {
                success = true,
                code = 200,
                msg = "Success",
                data = (object?)null
            };
            try
            {
                using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8))
                {
                    string payload = await reader.ReadToEndAsync();
                    payload = payload.Replace("'", "");
                    string? conString = CommonConnection.DBConnection;
                    try
                    {
                        var Source = "wasabi";
                        Guid id = Guid.NewGuid();
                        var category = "";
                        try
                        {
                            category = Request.Headers["X-WSB-CATEGORY"].ToString();

                            Source = category + " " + Source;
                        }
                        catch
                        {
                        }
                        using (SqlConnection connection = new SqlConnection(conString))
                        {
                            var CreatorUserId = 1;
                            string query = "insert into Callbacklogs values('" + CreatorUserId + "',GetDate(),'" + Source + "','" + payload + "')";
                            SqlCommand cmd = new(query, connection);
                            connection.Open();
                            cmd.ExecuteNonQuery();
                            connection.Close();
                        }

                        switch (category.ToLower())
                        {
                            case "card_transaction":
                                await _transactionAppService.HandleCardTransaction(payload, id, Source);
                                break;
                            case "card_auth_transaction":
                                await _transactionAppService.HandleAuthTransaction(payload, id, Source);
                                break;
                            case "card_fee_patch":
                                await _transactionAppService.HandleFeePatch(payload, id, Source);
                                break;
                            case "card_3ds":
                                await _transactionAppService.Handle3ds(payload, id, Source);
                                break;
                            case "card_holder":
                                await _transactionAppService.HandleCardHolder(payload, id, Source);
                                break;
                            case "physical_card":
                                await _transactionAppService.HandlePhysicalCardEvent(payload, id, Source);
                                break;
                            case "work":
                                await _transactionAppService.HandleWorkEvent(payload, id, Source);
                                break;
                            case "wallet_transaction":
                                await _transactionAppService.HandlewalletransactionEvent(payload, id, Source);
                                break;
                            default:
                                break;
                        }
                        if (CommonConnection.Env.ToUpper() == "PRD" || CommonConnection.Env.ToUpper() == "STG")
                        {
                            await RestData(payload, category);
                        }






                        return Ok(response);
                    }
                    catch
                    {
                    }
                }
                return Ok(response);
            }
            catch
            {
                return Ok(response);
            }
        }

        private async Task RestData(string req, string HEADERS)
        {
            try
            {
                var client = new RestClient("https://cardsapi.artha.work");
                var request = new RestRequest("/api/v1/wasabicallbackasync", RestSharp.Method.Post);
                request.AddHeader("X-WSB-CATEGORY", HEADERS);
                request.AddParameter("application/json", req, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);
            }
            catch
            {

            }
        }


        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/CardCreation")]
        public async Task<IActionResult> CardCreation([FromBody] CardCreationModel cardCreation)
        {
            try
            {
                return Ok(await _transactionAppService.CardCreation(cardCreation));
            }
            catch (Exception ex)
            {
                throw new DomainException(ex.Message);
            }
        }




        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/aquanowcallbackasync")]
        public async Task<IActionResult> AquanowCallbackAsync()
        {
            string payload = string.Empty;
            try
            {
                using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8))
                {
                    payload = await reader.ReadToEndAsync();
                }
                string ConString = CommonConnection.DBConnection;
                using (SqlConnection connection = new SqlConnection(ConString))
                {
                    var Source = "Aquanow";
                    var CreatorUserId = 1;
                    string query = "insert into Callbacklogs values('" + CreatorUserId + "',GetDate(),'" + Source + "','" + payload + "')";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();
                }
                return Ok("Success");
            }
            catch (Exception ex)
            {
                throw new DomainException(ex.Message);
            }
        }


        [AllowAnonymous]
        [HttpPost]
        [Route("api/v1/stripeCallbackasync")]
        public async Task<IActionResult> StripeCallbackasync()
        {
            string payload = string.Empty;
            try
            {
                using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8))
                {
                    payload = await reader.ReadToEndAsync();
                }
                string ConString = CommonConnection.DBConnection;
                using (SqlConnection connection = new SqlConnection(ConString))
                {
                    var Source = "Stripe";
                    var CreatorUserId = 1;
                    string query = "insert into Callbacklogs values('" + CreatorUserId + "',GetDate(),'" + Source + "','" + payload + "')";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();
                }
                var StripeData = JsonConvert.DeserializeObject<stripeCallbackResponse>(payload);
                await _transactionAppService.StripeCallbackAsync(StripeData);
                return Ok("Success");
            }
            catch (Exception ex)
            {
                throw new DomainException(ex.Message);
            }
        }
    }



    


    public class CardCreationModel
    {
        public Guid WalletId { get; set; }
    }


    public class OpenpaydPayIn
    {
        public string id { get; set; }
        public Fees fee { get; set; }
        public string type { get; set; }
        public Amount amount { get; set; }
        public string status { get; set; }
        public string shortId { get; set; }
        public object idNumber { get; set; }
        public string senderBic { get; set; }
        public string senderIban { get; set; }
        public string senderName { get; set; }
        public object paymentType { get; set; }
        public object senderAddress { get; set; }
        public string transactionId { get; set; }
        public string accountHolderId { get; set; }
        public string internalAccountId { get; set; }
        public object senderInformation { get; set; }
        public List<object> senderRoutingCodes { get; set; }
        public string senderAccountNumber { get; set; }
        public DateTime transactionDateTime { get; set; }
        public string transactionReference { get; set; }
        public object beneficiaryAccountHolderName { get; set; }
        public bool? AccountType { get; set; }
    }
    public class Amount
    {
        public decimal? value { get; set; }
        public string currency { get; set; }
    }
    public class Fees
    {
        public decimal value { get; set; }
        public string currency { get; set; }
    }
    public class InternalTransferVM
    {
        public string DestinationId { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public string Currency { get; set; }
        public string ReasonofTransfer { get; set; }
        public string TransferBy { get; set; }
        public Documents documents { get; set; }
        public string TransferType { get; set; }
    }
    public class Documents
    {
        public string id { get; set; }
        public object customerId { get; set; }
        public bool status { get; set; }
        public string state { get; set; }
        public List<Detail> details { get; set; }
    }
    public class Detail
    {
        public string id { get; set; }
        public string documentId { get; set; }
        public string documentName { get; set; }
        public bool status { get; set; }
        public int recorder { get; set; }
        public string remarks { get; set; }
        public bool isChecked { get; set; }
        public string state { get; set; }
        public string path { get; set; }
    }
    public class OpenpaydAccountStatus
    {
        public string bic { get; set; }
        public string iban { get; set; }
        public string status { get; set; }
        public string bankName { get; set; }
        public string currency { get; set; }
        public string lastName { get; set; }
        public string tenantId { get; set; }
        public string accountId { get; set; }
        public string firstName { get; set; }
        public string swiftCode { get; set; }
        public string bankAddress { get; set; }
        public string bankCountry { get; set; }
        public string mobileNumber { get; set; }
        public object routingCodes { get; set; }
        public string accountNumber { get; set; }
        public object payInReference { get; set; }
        public string accountHolderId { get; set; }
        public string accountHolderType { get; set; }
        public object customerReference { get; set; }
        public string internalAccountId { get; set; }
        public object transactionCategory { get; set; }
        public string bankAccountHolderName { get; set; }
    }
    public class OpenpaydPayoutModel
    {
        public string id { get; set; }
        public string type { get; set; }
        public object fxRate { get; set; }
        public string reason { get; set; }
        public object source { get; set; }
        public string status { get; set; }
        public string comment { get; set; }
        public string shortId { get; set; }
        public string accountId { get; set; }
        public object buyAmount { get; set; }
        public object checkedBy { get; set; }
        public string createdBy { get; set; }
        public object fixedSide { get; set; }
        public object sellAmount { get; set; }
        public SourceInfo sourceInfo { get; set; }
        public object checkedDate { get; set; }
        public DateTime createdDate { get; set; }
        public object destination { get; set; }
        public string paymentDate { get; set; }
        public string paymentType { get; set; }
        public DateTime updatedDate { get; set; }
        public string feeReference { get; set; }
        public object bulkPaymentId { get; set; }
        public object failureReason { get; set; }
        public object midMarketRate { get; set; }
        public string transactionId { get; set; }
        public string accountHolderId { get; set; }
        public DestinationInfo destinationInfo { get; set; }
        public object exchangeShortId { get; set; }
        public object referenceAmount { get; set; }
        public string complianceStatus { get; set; }
        public string transactionCategory { get; set; }
        public object openBankingRequestId { get; set; }
        public string transactionReference { get; set; }
        public object exchangeTransactionId { get; set; }
        public object originalTransactionId { get; set; }
        public object originalTransactionType { get; set; }
        public object originalTransactionShortId { get; set; }
        public Fee? fee { get; set; }
    }
    public class Fee
    {
        public decimal value { get; set; }
        public string? currency { get; set; }
    }
    public class WebhookRes
    {
        public string TaskId { get; set; }
        public string NotifyType { get; set; }
        public string CardId { get; set; }
        public string Status { get; set; }
        public string Remarks { get; set; }
    }

    public class MestaCommonCallbackRes
    {
        public string Id { get; set; }
        public string Event { get; set; }
        public MestaEntity Entity { get; set; }
    }

    public class MestaEntity
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public MestaData Data { get; set; }
    }

    public class MestaData
    {
        public string Id { get; set; }
        public string Status { get; set; }
        public string SenderId { get; set; }
        public string BeneficiaryId { get; set; }
        public string SourceCurrency { get; set; }
        public string TargetCurrency { get; set; }
        public string AcceptedQuoteId { get; set; }
        public string BeneficiaryName { get; set; }
        public string PaymentMethodId { get; set; }
        public string AwaitingFundsExpiresAt { get; set; }
        public string AcceptedGrossSourceAmount { get; set; }
        public string CreatedAt { get; set; }
        public string UpdatedAt { get; set; }
    }

    public class InabitModel
    {
        public bool approved { get; set; }
    }
    public class Root
    {
        public string? type { get; set; }
        public string? tenantId { get; set; }
        public long? timestamp { get; set; }
        public TransactionData? data { get; set; }
    }
    public class TransactionData
    {
        public string? id { get; set; }
        public long? createdAt { get; set; }
        public long? lastUpdated { get; set; }
        public string? assetId { get; set; }
        public Party? source { get; set; }
        public Party? destination { get; set; }
        public decimal? amount { get; set; }
        public decimal? networkFee { get; set; }
        public decimal? netAmount { get; set; }
        public string? sourceAddress { get; set; }
        public string? destinationAddress { get; set; }
        public string? destinationAddressDescription { get; set; }
        public string? destinationTag { get; set; }
        public string? status { get; set; }
        public string? txHash { get; set; }
        public string? subStatus { get; set; }
        public List<string>? signedBy { get; set; }
        public string? createdBy { get; set; }
        public string? rejectedBy { get; set; }
        public decimal? amountUSD { get; set; }
        public string? addressType { get; set; }
        public string? note { get; set; }
        public string? exchangeTxId { get; set; }
        public decimal? requestedAmount { get; set; }
        public string? feeCurrency { get; set; }
        public string? operation { get; set; }
        public string? customerRefId { get; set; }
        public int? numOfConfirmations { get; set; }
        public AmountInfo? amountInfo { get; set; }
        public FeeInfo? feeInfo { get; set; }
        public List<object>? destinations { get; set; }
        public string? externalTxId { get; set; }
        public BlockInfo? blockInfo { get; set; }
        public List<object>? signedMessages { get; set; }
        public string? assetType { get; set; }
    }
    public class Party
    {
        public string? id { get; set; }
        public string? type { get; set; }
        public string? name { get; set; }
        public string? subType { get; set; }
    }
    public class AmountInfo
    {
        public string? amount { get; set; }
        public string? requestedAmount { get; set; }
        public string? netAmount { get; set; }
        public string? amountUSD { get; set; }
    }
    public class FeeInfo
    {
        public string? networkFee { get; set; }
    }
    public class BlockInfo
    {
        public string? blockHeight { get; set; }
        public string? blockHash { get; set; }
    }
    public class AMLCallbackResponse
    {
        public string address { get; set; }
        public string uid { get; set; }
        public string status { get; set; }
    }
    public class stripeCallbackResponse
    {
        public string? Id { get; set; }
        public string? Object { get; set; }
        public string? Api_Version { get; set; }
        public long Created { get; set; }
        public StripeEventData Data { get; set; }
        public bool? Livemode { get; set; }
        public int Pending_Webhooks { get; set; }
        public StripeRequest Request { get; set; }
        public string Type { get; set; }
    }
    public class StripeEventData
    {
        public PaymentIntentViewModel Object { get; set; }
    }
    public class PaymentIntentViewModel
    {
        public string Id { get; set; }
        public string Object { get; set; }
        public long Amount { get; set; }
        public long Amount_Capturable { get; set; }
        public long Amount_Received { get; set; }
        public string Currency { get; set; }
        public string Client_Secret { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string Capture_Method { get; set; }
        public string Confirmation_Method { get; set; }
        public long Created { get; set; }
        public bool Livemode { get; set; }

        public List<string> Payment_Method_Types { get; set; }

        public PaymentMethodOptions Payment_Method_Options { get; set; }
        public AutomaticPaymentMethods Automatic_Payment_Methods { get; set; }
    }
    public class AutomaticPaymentMethods
    {
        public bool Enabled { get; set; }
        public string Allow_Redirects { get; set; }
    }
    public class PaymentMethodOptions
    {
        public CardOptions Card { get; set; }
        public KlarnaOptions Klarna { get; set; }
        public AmazonPayOptions Amazon_Pay { get; set; }
    }
    public class CardOptions
    {
        public string Request_Three_D_Secure { get; set; }
    }
    public class KlarnaOptions
    {
        public string Preferred_Locale { get; set; }
    }
    public class AmazonPayOptions
    {
        public string Express_Checkout_Element_Session_Id { get; set; }
    }
    public class StripeRequest
    {
        public string Id { get; set; }
        public string Idempotency_Key { get; set; }
    }
}
