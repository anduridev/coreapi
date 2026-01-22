using Newtonsoft.Json;

namespace Core.API.Modules.Common.ViewModel
{
    public class ProviderBalanceResponse
    {
        public string? Name { get; set; }

        public decimal? Balance { get; set; }

        public decimal? DatabaseBalance { get; set; }

        public DateTime? LastFetchedDate { get; set; }

        public List<ProviderCoinDetail>? ProviderDetails { get; set; }

        public List<DbCoinDetail>? DatabaseDetails { get; set; }

    }

    public class ProviderCoinDetail

    {

        public string Coin { get; set; }

        public decimal? Balance { get; set; }

    }

    public class DbCoinDetail
    {
        public string Coin { get; set; }

        public decimal? Balance { get; set; }
        public decimal? InBaseCurrency { get; set; }

    }

    public class NarviAccountBalanceResponse
    {
        public string pid { get; set; }
        public string number { get; set; }
        public decimal balance { get; set; }
        public string currency { get; set; }
        public string name { get; set; }
        public string kind { get; set; }
    }










    public class StraitsXCallbackDto
    {
        public string EventName { get; set; }   // e.g. "authorization"
        public string Status { get; set; }      // e.g. "approved" / "declined"
        public string TransactionId { get; set; }
        public string CardId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public DateTime EventTime { get; set; }
    }
    public class StraitsXAuthRequestDto
    {
        public string? Amount { get; set; }
        public string? Currency { get; set; }
        public string? Transaction_Type { get; set; }
        public string? Transaction_Id { get; set; }
        public string? Card_Opaque_Id { get; set; }
        public string? Customer_Opaque_Id { get; set; }
        public MetadataDto Metadata { get; set; }
        public bool? Is_Card_Present_Transaction { get; set; }
        public bool? Is_3ds_Transaction { get; set; }
        public string? Transaction_Channels { get; set; }
    }

    public class MetadataDto
    {
        public string? Masked_Card_Number { get; set; }               // ISO8583 - masked card
        public string? Processing_Code { get; set; }                  // Field 3
        public string? Transaction_Amount { get; set; }               // Field 4
        public string? Amount_Account { get; set; }                   // Field 5
        public string? Amount_Cardholder_Billing { get; set; }        // Field 6
        public string? Transmission_Date { get; set; }                // Field 7
        public string? Conversion_Rate_Cardholder { get; set; }       // Field 9
        public string? Conversion_Rate_Account { get; set; }          // Field 10
        public string? Systems_Trace_Audit_Number { get; set; }       // Field 11
        public string? Time_Local_Transaction { get; set; }           // Field 12
        public string? Date_Expiration { get; set; }                  // Field 14
        public string? Settlement_Date { get; set; }                  // Field 15
        public string? Merchant_Type { get; set; }                    // Field 18
        public string? Point_Of_Service_Date_Code { get; set; }       // Field 22
        public string? Function_Code { get; set; }                    // Field 24
        public string? Acquiring_Institution_Id_Code { get; set; }    // Field 32
        public string? Retrieval_Reference_Number { get; set; }       // Field 37
        public string? Authorization_Code_Response { get; set; }      // Field 38
        public string? Response_Code { get; set; }                    // Field 39
        public string? Card_Acceptor_Terminal_Identification { get; set; }  // Field 41
        public string? Card_Acceptor_Id_Code { get; set; }            // Field 42
        public string? Card_Acceptor_Name_Location { get; set; }      // Field 43
        public string? Additional_Data { get; set; }                  // Field 48
        public string? Currency_Code_Transaction { get; set; }        // Field 49
        public string? Currency_Code_Account { get; set; }            // Field 50
        public string? Currency_Code_Cardholder_Billing { get; set; } // Field 51
        public string? Additional_Amounts { get; set; }               // Field 54
        public string? Emv_Data { get; set; }                         // Field 55
        public string? Additional_Amounts_Counters { get; set; }      // Field 61
        public string? Mini_Statement_Data { get; set; }              // Field 62
        public string? Account_Balance { get; set; }                  // Field 63
        public string? Primary_Mac_Data { get; set; }                 // Field 64
        public string? Action_Code { get; set; }                      // Field 91
        public string? Replacement_Amounts { get; set; }              // Field 95
        public string? Svfe_Issuer_Institution_Id { get; set; }       // Field 100
        public string? Account_Identification { get; set; }           // Field 102
        public string? Account_Id_2 { get; set; }                     // Field 103
        public string? Private_Data { get; set; }                     // Field 124
        public string? Secondary_Mac_Data { get; set; }               // Field 128
    }


    public class StraitsXAuthResponseDto
    {
        [JsonProperty("currency_code")]
        public string CurrencyCode { get; set; }

        [JsonProperty("ledger_balance")]
        public string LedgerBalance { get; set; }

        [JsonProperty("available_balance")]
        public string AvailableBalance { get; set; }

        [JsonProperty("transaction_id")]
        public string TransactionId { get; set; }

        [JsonProperty("remarks")]
        public string Remarks { get; set; }
    }

    public class StraitsXAuthErrorDto
    {
        [JsonProperty("error_code")]
        public string ErrorCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    public class AuthorizationRequest
    {
        public string amount { get; set; }
        public string currency { get; set; }
        public string transaction_type { get; set; }
        public string transaction_id { get; set; }
        public string card_opaque_id { get; set; }
        public string customer_opaque_id { get; set; }
        public MetadatasDto metadata { get; set; }
    }


  

    public class MetadatasDto
    {
        public string? masked_card_number { get; set; }
        public string? processing_code { get; set; }
        public string? transaction_amount { get; set; }
        public string? amount_account { get; set; }
        public string? amount_cardholder_billing { get; set; }
        public string? transmission_date { get; set; }
        public string? conversion_rate_cardholder { get; set; }
        public string? conversion_rate_account { get; set; }
        public string? systems_trace_audit_number { get; set; }
        public string? time_local_transaction { get; set; }
        public string? date_expiration { get; set; }
        public string? settlement_date { get; set; }
        public string? merchant_type { get; set; }
        public string? point_of_service_date_code { get; set; }
        public string? function_code { get; set; }
        public string? acquiring_institution_id_code { get; set; }
        public string? retrieval_reference_number { get; set; }
        public string? authorization_code_response { get; set; }
        public string? response_code { get; set; }
        public string? card_acceptor_terminal_identification { get; set; }
        public string? card_acceptor_id_code { get; set; }
        public string? card_acceptor_name_location { get; set; }
        public string? additional_data { get; set; }
        public string? currency_code_transaction { get; set; }
        public string? currency_code_account { get; set; }
        public string? currency_code_cardholder_billing { get; set; }
        public string? additional_amounts { get; set; }
        public string? emv_data { get; set; }
        public string? additional_amounts_counters { get; set; }
        public string? mini_statement_data { get; set; }
        public string? account_balance { get; set; }
        public string? primary_mac_data { get; set; }
        public string? action_code { get; set; }
        public string? replacement_amounts { get; set; }
        public string? svfe_issuer_institution_id { get; set; }
        public string? account_identification { get; set; }
        public string? account_id_2 { get; set; }
        public string? private_data { get; set; }
        public string? secondary_mac_data { get; set; }
        public bool is_incremental { get; set; }
    }
    public class ConsumeRequestDto
    {
        public string? Payload { get; set; }
        public string? ResponseCode { get; set; }
        public string? DeductAmountList { get; set; }
    }



}

