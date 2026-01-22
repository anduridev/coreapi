namespace Core.API.Utils
{
    public class FiatRepublicRemaks
    {
        public static string GetBusinessErrorMessage(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return null;

            List<string> errors = new List<string>();

            if (json.Contains("business.registrationNumber"))
            {
                errors.Add("Invalid business registration number");
            }

            if (json.Contains("business.registeredAddress.country"))
            {
                errors.Add("Invalid business registered country");
            }
            if (errors.Count > 0)
            {
                return string.Join(", ", errors);
            }

            return null;
        }


        public static string NormalizeEasyLinkReason(string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
                return reason;

            var lower = reason.ToLower();

            if (lower.Contains("balance not enough") ||
                lower.Contains("account balance not enough") ||
                lower.Contains("insufficient") ||
                lower.Contains("not enough"))
            {
                return "Insufficient balance";
            }

            // ✅ Bank validation / bank_id mapping
            if (lower.Contains("bank_id") ||
                lower.Contains("bank id") ||
                lower.Contains("invalid bank") ||
                lower.Contains("bank details") ||
                lower.Contains("must be string") && lower.Contains("bank"))
            {
                return "Invalid bank details. Please select a valid bank.";
            }

            // ✅ Account number mapping
            if (lower.Contains("account number") ||
                lower.Contains("branch code") ||
                lower.Contains("routing"))
            {
                return "Invalid bank account details. Please verify and try again.";
            }

            return reason; // ✅ return original if no match
        }


    }
}
