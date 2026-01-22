namespace Core.API.Infra
{
    public class AyolinxChannels
    {
        private static readonly Dictionary<string, string> ChannelMap = new Dictionary<string, string>
        {
            { "EMONEY_DANA_SNAP", "DANA" },
            { "VIRTUAL_ACCOUNT_MANDIRI", "Virtual Account" },
            { "VIRTUAL_ACCOUNT_BNI", "Virtual Account" },
            { "VIRTUAL_ACCOUNT_BRI", "Virtual Account" }
        };

        public static string GetChannelType(string channelName)
        {
            if (ChannelMap.TryGetValue(channelName, out var channelType))
            {
                return channelType;
            }
            return "Unknown";
        }
    }
}