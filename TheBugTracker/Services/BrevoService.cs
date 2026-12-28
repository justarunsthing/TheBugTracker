using TheBugTracker.Models;
using Microsoft.AspNetCore.Identity;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace TheBugTracker.Services
{
    public class BrevoService : IEmailSender, IEmailSender<ApplicationUser>
    {
        private const string SendEmailUrl = "https://api.brevo.com/v3/smtp/email";

        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _brevoKey;
        private readonly string _fromAddress;
        private readonly string _fromName;

        public BrevoService(IConfiguration config, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;

            // IConfiguration by default looks in Environment variables/user secrets/appsettings
            _brevoKey = config["Brevo:ApiKey"]
                ?? throw new InvalidOperationException("Brevo:ApiKey not found in config!");

            _fromAddress = config["MailSettings:Mail"]
                ?? throw new InvalidOperationException("MailSettings:Mail not found in config!");

            _fromName = config["MailSettings:DisplayName"]
                ?? throw new InvalidOperationException("MailSettings:DisplayName not found in config!");
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // Matches & removes any HTML tags as we don't know if user can display system generated HTML
            string plainTextContent = Regex.Replace(htmlMessage, "<[a-zA-Z/].*?>", "").Trim();
            List<string> emails = [.. email.Split(";", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)];

            var payload = new
            {
                sender = new { email = _fromAddress, name = _fromName },
                to = emails.Select(e => new { email = e }),
                subject,
                htmlContent = htmlMessage,
                textContent = plainTextContent
            };

            HttpClient client = _httpClientFactory.CreateClient();
            using HttpRequestMessage request = new(HttpMethod.Post, SendEmailUrl);
            request.Headers.TryAddWithoutValidation("api-key", _brevoKey);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            request.Content = JsonContent.Create(payload);

            using HttpResponseMessage response = await client.SendAsync(request);

            if (response.IsSuccessStatusCode == false)
            {
                Console.WriteLine("******** EMAIL SERVICE ERROR ********");
                Console.WriteLine(await response.Content.ReadAsStringAsync());
                Console.WriteLine("******** EMAIL SERVICE ERROR ********");

                throw new BadHttpRequestException("Brevo email could not be sent!");
            }
        }

        public Task SendConfirmationLinkAsync(ApplicationUser user, string email, string confirmationLink) =>
            SendEmailAsync(email, "Confirm your email", $"Please confirm your account by <a href='{confirmationLink}'>clicking here</a>.");

        public Task SendPasswordResetLinkAsync(ApplicationUser user, string email, string resetLink) =>
            SendEmailAsync(email, "Reset your password", $"Please reset your password by <a href='{resetLink}'>clicking here</a>.");

        public Task SendPasswordResetCodeAsync(ApplicationUser user, string email, string resetCode) =>
            SendEmailAsync(email, "Reset your password", $"Please reset your password using the following code: {resetCode}");
    }
}
