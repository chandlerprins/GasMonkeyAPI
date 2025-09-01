using FirebaseAdmin.Messaging;

namespace GasMonkeyAPI.Services
{
    public class FcmService
    {
        public async Task SendPushToTokensAsync(IEnumerable<string> tokens, string title, string body)
        {
            var tokenList = tokens.Where(t => !string.IsNullOrWhiteSpace(t)).ToList();
            if (!tokenList.Any()) return;

            var message = new MulticastMessage
            {
                Tokens = tokenList,
                Notification = new Notification { Title = title, Body = body },
                Android = new AndroidConfig { Priority = Priority.High }
            };

            var result = await FirebaseMessaging.DefaultInstance.SendMulticastAsync(message);
            // result.SuccessCount / FailureCount available for logging
        }
    }
}
