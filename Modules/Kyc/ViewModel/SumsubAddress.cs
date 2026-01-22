using System.Runtime;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace Core.API.Modules.Kyc.ViewModel
{
    public class SumsubAddress
    {
        public List<ApplicantAddress> addresses { get; set; }
    }

    public class ApplicantAddress
    {
        public string street { get; set; }
        public string town { get; set; }
        public string country { get; set; }
        public string postCode { get; set; }
    }

    public class SumsubWalletAddressScore
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string currency { get; set; }
        public string WalletAddress { get; set; }
        public string ScreenName { get; set; }
    }


    public class Sumsubscore
    {
        public string currency { get; set; }
        public string address { get; set; }
        public string direction { get; set; }
        public string tokenId { get; set; }
    }

    public class SubmitSumsubScrore
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string Direction { get; set; }
    }

    public class ReScoreSumsubTransaction
    {
        public List<Guid> Ids { get; set; }
        public List<string> kytTxnId { get; set; }
        public double? RiskScore { get; set; }
        public string ModifiedBy { get; set; }
        public string ScreenName { get; set; }
    }

    public class Addresss
    {
        public string? country { get; set; }
        public string? postCode { get; set; }
        public string? town { get; set; }
        public string? street { get; set; }
        public string? subStreet { get; set; }
        public string? state { get; set; }
    }

    public class PaymentMethod
    {
        public string type { get; set; }
        public string accountId { get; set; }
        public string issuingCountry { get; set; }
    }


    public class CounterPaymentMethod
    {
        public string type { get; set; }
        public string accountId { get; set; }
        public string issuingCountry { get; set; }
    }


    public class Applicant
    {
        public Addresss? address { get; set; }
        public PaymentMethod? paymentMethod { get; set; }
        public AdminInstitutionInfo? institutionInfo { get; set; }
        public Device? device { get; set; }
        public string externalUserId { get; set; }
        public string fullName { get; set; }
        public string type { get; set; }
    }

    public class Counterparty
    {

        public CounterPaymentMethod? paymentMethod { get; set; }
        public CounterpartyAddresss? address { get; set; }
        public TransactionInstitutionInfo? institutionInfo { get; set; }
        public string externalUserId { get; set; }
        public string fullName { get; set; }
        public string type { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
    }
    public class AdminInstitutionInfo
    {
        public string code { get; set; }
        public string name { get; set; }
    }
    public class TransactionInstitutionInfo
    {
        public string code { get; set; }
        public string name { get; set; }
    }
    public class CounterpartyAddresss
    {
        public string? country { get; set; }
        public string? postCode { get; set; }
        public string town { get; set; }
        public string street { get; set; }
        public string subStreet { get; set; }
        public string state { get; set; }
    }

    public class Infos
    {
        public string direction { get; set; }
        public double amount { get; set; }
        public string currencyType { get; set; }
        public string currencyCode { get; set; }
        public string paymentTxnId { get; set; }
        public string cryptoChain { get; set; }

        public cryptoParams? cryptoParams { get; set; }

    }
    public class cryptoParams
    {
        public string? cryptoChain { get; set; }
        public string? paymentTxnId { get; set; }
    }

    public class SumSubTransaction
    {

        public Applicant? applicant { get; set; }
        public Counterparty ?counterparty { get; set; }
        public Infos? info { get; set; }
        public string txnId { get; set; }
        public string type { get; set; }
        public string txnDate { get; set; }
    }

    public class Availabletokens
    {
        public string currency { get; set; }
        public string issuer { get; set; }
        public string name { get; set; }
        public string symbol { get; set; }
        public int tokenId { get; set; }
    }

    public class WalletRiskScore
    {
        public string id { get; set; }
        public string createdAt { get; set; }
        public string key { get; set; }
        public string clientId { get; set; }
        public string applicantId { get; set; }
        public string type { get; set; }
        public Review review { get; set; }
        public List<object> checks { get; set; }
        public List<PaymentCheck> paymentChecks { get; set; }
        public Input input { get; set; }
        public ReviewResult reviewResult { get; set; }
    }

    public class PaymentCheck
    {
        public string id { get; set; }
        public string answer { get; set; }
        public string checkType { get; set; }
        public CryptoTxnRiskScoreInfo cryptoTxnRiskScoreInfo { get; set; }
        public string createdAt { get; set; }
    }

    public class CryptoTxnInfo
    {
        public string currency { get; set; }
        public string tokenId { get; set; }
        public string address { get; set; }
        public string direction { get; set; }
    }

    public class CryptoTxnRiskScoreInfo
    {
        public string sourceType { get; set; }
        public double riskScore { get; set; }
        public string answer { get; set; }
        public TxnMonitorData txnMonitorData { get; set; }
    }

    public class Input
    {
        public CryptoTxnInfo cryptoTxnInfo { get; set; }
    }

    public class Signals
    {
        public double atm { get; set; }
        public double dark_market { get; set; }
        public double child_exploitation { get; set; }
        public double dark_service { get; set; }
        public double exchange_licensed { get; set; }
        public double exchange_unlicensed { get; set; }
        public double p2p_exchange_licensed { get; set; }
        public double p2p_exchange_unlicensed { get; set; }
        public double enforcement_action { get; set; }
        public double exchange_fraudulent { get; set; }
        public double gambling { get; set; }
        public double illegal_service { get; set; }
        public double marketplace { get; set; }
        public double miner { get; set; }
        public double mixer { get; set; }
        public double payment { get; set; }
        public double ransom { get; set; }
        public double scam { get; set; }
        public double stolen_coins { get; set; }
        public double wallet { get; set; }
        public double terrorism_financing { get; set; }
        public double liquidity_pools { get; set; }
        public double sanctions { get; set; }
        public double seized_assets { get; set; }
        public double other { get; set; }
    }

    public class TxnMonitorData
    {
        public string id { get; set; }
        public string address { get; set; }
        public string updatedAt { get; set; }
        public string fiatCode { get; set; }
        public string direction { get; set; }
        public double riskscore { get; set; }
        public Signals signals { get; set; }
        public string status { get; set; }
    }

    public class TransactionsViewmodel
    {
        public string Bankstate { get; set; }
        public string BankNetwork { get; set; }
        public string BankNetworkCode { get; set; }
        public string WalletCode { get; set; }
        public string FromWalletAddress { get; set; }
        public string ReferenceNo { get; set; }
        public string Network { get; set; }
        public string TxId { get; set; }
        public DateTime? Date { get; set; }
        public string Description { get; set; }
        public decimal? Amount { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string SourceAddress { get; set; }
        public string DestinationAddress { get; set; }
        public string Createdby { get; set; }
        public decimal? NetAmount { get; set; }
        public string Modifiedby { get; set; }
        public string AprrovedBy { get; set; }
        public string TransactionId { get; set; }
        public string SenderName { get; set; }
        public string SenderAccount { get; set; }
        public string SenderBankName { get; set; }
        public string SenderBankAddress { get; set; }
        public string SenderCountry { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string Reference { get; set; }

        public string ABARoutingCode { get; set; }
        public string SwiftRouteBICNumber { get; set; }
        public string Bic { get; set; }
        public string Iban { get; set; }
        public string UserAccountNumber { get; set; }
        public string BankType { get; set; }
        public string Line1 { get; set; }
        public string BankName { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string TransactionState { get; set; }
        public string Country { get; set; }
        public string PostCode { get; set; }
        public string BankBranch { get; set; }
        public string BeneficiaryName { get; set; }
        public string TransferType { get; set; }
        public string AddressType { get; set; }
        public string UKShortCode { get; set; }
        public string RejectReason { get; set; }
        public decimal? RequestedAmount { get; set; }
        public string ExternalAccountName { get; set; }
        public string BankAccountNumber { get; set; }
        public string? ExternalUserId { get; set; }
        public string? FullName { get; set; }
        public string? Town { get; set; }
        public string? AccountId { get; set; }
        public Guid? Id { get; set; }
        public string? AccountType { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? walletsource { get; set; }
        public string? IpAddress { get; set; }


    }

    public class SumsubSubmitTransaction
    {
        public string id { get; set; }
        public string applicantId { get; set; }
        public string shardingKey { get; set; }
        public string scope { get; set; }
        public string externalUserId { get; set; }
        public string clientId { get; set; }
        public Data data { get; set; }
        public int score { get; set; }
        public Review review { get; set; }
        public string createdAt { get; set; }
        public ScoringResult scoringResult { get; set; }
        public List<object> typedTags { get; set; }
        public string counterpartyAmlCaseId { get; set; }
        public bool txnInactive { get; set; }
    }

    public class ScoringResult
    {
        public int score { get; set; }
        public int dryScore { get; set; }
        public List<MatchedRule> matchedRules { get; set; }
        public List<object> unmatchedRules { get; set; }
        public string action { get; set; }
        public int ruleCnt { get; set; }
        public int dryRunRuleCnt { get; set; }
        public List<TagScore> tagScores { get; set; }
    }

    public class TagScore
    {
        public string tag { get; set; }
        public int score { get; set; }
        public string txnId { get; set; }
    }

    public class Data
    {
        public string txnId { get; set; }
        public string txnDate { get; set; }
        public Applicant applicant { get; set; }
        public Counterparty counterparty { get; set; }
        public string type { get; set; }
        public Info info { get; set; }
    }

    public class MatchedRule
    {
        public string id { get; set; }
        public string name { get; set; }
        public int revision { get; set; }
        public string title { get; set; }
        public int score { get; set; }
        public bool dryRun { get; set; }
        public string action { get; set; }
        public string stage { get; set; }
        public string preScoringRunnerType { get; set; }
        public EvaluatedCondition evaluatedCondition { get; set; }
        public string postScoringRunnerType { get; set; }
    }

    public class EvaluatedCondition
    {
        public List<Or> or { get; set; }
    }
    public class Or
    {
        public List<And> and { get; set; }
    }
    public class And
    {
        public string op { get; set; }
        public List<Arg> args { get; set; }
    }
    public class Arg
    {
        public string lit { get; set; }
    }
    public class SumSubStateChange
    {
        public string ReviewAnswer { get; set; }
        public string kytTxnId { get; set; }
    }
    public class SumsubStateTransaction
    {
        public string reviewAnswer { get; set; }
    }

    public class BankAddress
    {
        public string line1 { get; set; }
        public object line2 { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string postalCode { get; set; }
        public string country { get; set; }
    }

    public class BankDetails
    {
        public BankAddress bankAddress { get; set; }
        public string bankName { get; set; }
        public string accountHolderName { get; set; }
        public string country { get; set; }
        public string bic { get; set; }
        public string accountNumber { get; set; }
        public List<RoutingCode> routingCodes { get; set; }
    }

    public class RoutingCode
    {
        public string value { get; set; }
        public string type { get; set; }
    }

    public class TravelRule
    {
        public string type { get; set; }
        public TravelRuleInfo info { get; set; }
        public TravelRuleApplicant applicant { get; set; }
        public TravelRuleCounterparty counterparty { get; set; }
        public string txnId { get; set; }
        public string txnDate { get; set; }
    }

    public class TravelRuleApplicant
    {
        public string type { get; set; }
        public string externalUserId { get; set; }
        public PaymentMethod? paymentMethod { get; set; }
        public string fullName { get; set; }
        public Addresss? address { get; set; }
        public Device device { get; set; }
    }

    public class TravelRuleCounterparty
    {
        public TravelRulePaymentMethod paymentMethod { get; set; }
        public string type { get; set; }
        public string externalUserId { get; set; }
        public string fullName { get; set; }

        public TravelRuleAddress address { get; set; }
    }

    public class TravelRuleInfo
    {
        public string direction { get; set; }
        public decimal? amount { get; set; }
        public string currencyType { get; set; }
        public string currencyCode { get; set; }
    }

    public class TravelRulePaymentMethod
    {
        public string type { get; set; }
        public string accountId { get; set; }
        public string issuingCountry { get; set; }
    }

    public class TravelRuleAddress
    {
        public string street { get; set; }
        public string state { get; set; }
        public string buildingNumber { get; set; }
        public string town { get; set; }
        public string postCode { get; set; }
        public string country { get; set; }
        public string flatNumber { get; set; }
        public string subStreet { get; set; }
    }
    public class Openpaiddetails
    {
        public class Root
        {
            public string bic { get; set; }
            public string iban { get; set; }
            public string status { get; set; }
            public string bankName { get; set; }
            public string currency { get; set; }
            public object lastName { get; set; }
            public string tenantId { get; set; }
            public string accountId { get; set; }
            public object firstName { get; set; }
            public string swiftCode { get; set; }
            public string bankAddress { get; set; }
            public string bankCountry { get; set; }
            public string mobileNumber { get; set; }
            public RoutingCodes routingCodes { get; set; }
            public string accountNumber { get; set; }
            public object payInReference { get; set; }
            public string accountHolderId { get; set; }
            public string accountHolderType { get; set; }
            public object customerReference { get; set; }
            public string internalAccountId { get; set; }
            public object transactionCategory { get; set; }
            public string bankAccountHolderName { get; set; }
        }

        public class RoutingCodes
        {
        }

        public class WithdrawalGas
        {
            public string? ValutId { get; set; }
            public string? WalletAddress { get; set; }
            public string? NetWork { get; set; }
        }
        public class TravelRuleOwnershipResponse
        {
            public OwnershipData ownership { get; set; }
        }

        public class OwnershipData
        {
            public string type { get; set; }
            public string name { get; set; }
            public string walletAddress { get; set; }
            public Dictionary<string, object> extraInfo { get; set; }
        }
    }

    public class Device
    {
        public IpInfo ipInfo { get; set; }
    }
    public class IpInfo
    {
        public string ip { get; set; }
    }
}
