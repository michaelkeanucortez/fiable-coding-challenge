using Microsoft.Playwright;

namespace ABNLookupAutomation.PageObjects
{
    public class BusinessDetailsPage : BasePage
    {
        // Updated selectors for ABN Lookup business details
        private const string BusinessNameHeader = "h1, h2, .business-name, .entity-name, .company-name";
        private const string ABNDisplay = ".abn-number, .abn-display, .entity-abn, .abn";
        private const string BusinessStatus = ".business-status, .status, .entity-status, .state";
        private const string BusinessType = ".business-type, .entity-type, .company-type, .type";
        private const string RegistrationDate = ".registration-date, .date-registered, .reg-date, .registered";
        private const string BusinessAddress = ".business-address, .address, .location, .addr";
        private const string GSTStatus = ".gst-status, .gst, .gst-registered";
        private const string DGRStatus = ".dgr-status, .dgr, .dgr-endorsed";
        private const string ErrorMessage = ".error, .alert-error, .error-message";
        private const string NotFoundMessage = ".not-found, .no-entity, .entity-not-found, .no-results";

        public BusinessDetailsPage(IPage page) : base(page) { }

        public async Task<bool> IsBusinessDetailsPageDisplayed()
        {
            await WaitForPageLoad();
            return await IsElementVisible(BusinessNameHeader) || await IsElementVisible(ABNDisplay);
        }

        public async Task<bool> IsBusinessNotFoundMessageDisplayed()
        {
            return await IsElementVisible(NotFoundMessage);
        }

        public async Task<bool> IsErrorMessageDisplayed()
        {
            return await IsElementVisible(ErrorMessage);
        }

        public async Task<string> GetBusinessName()
        {
            if (await IsElementVisible(BusinessNameHeader))
            {
                return await GetElementText(BusinessNameHeader);
            }
            return string.Empty;
        }

        public async Task<string> GetABN()
        {
            if (await IsElementVisible(ABNDisplay))
            {
                var abnText = await GetElementText(ABNDisplay);
                // Extract just the numbers and format consistently
                return ExtractABNFromText(abnText);
            }
            return string.Empty;
        }

        public async Task<string> GetBusinessStatus()
        {
            if (await IsElementVisible(BusinessStatus))
            {
                return await GetElementText(BusinessStatus);
            }
            return string.Empty;
        }

        public async Task<string> GetBusinessType()
        {
            if (await IsElementVisible(BusinessType))
            {
                return await GetElementText(BusinessType);
            }
            return string.Empty;
        }

        public async Task<string> GetRegistrationDate()
        {
            if (await IsElementVisible(RegistrationDate))
            {
                return await GetElementText(RegistrationDate);
            }
            return string.Empty;
        }

        public async Task<string> GetBusinessAddress()
        {
            if (await IsElementVisible(BusinessAddress))
            {
                return await GetElementText(BusinessAddress);
            }
            return string.Empty;
        }

        public async Task<string> GetGSTStatus()
        {
            if (await IsElementVisible(GSTStatus))
            {
                return await GetElementText(GSTStatus);
            }
            return string.Empty;
        }

        public async Task<string> GetDGRStatus()
        {
            if (await IsElementVisible(DGRStatus))
            {
                return await GetElementText(DGRStatus);
            }
            return string.Empty;
        }

        public async Task<string> GetErrorMessage()
        {
            if (await IsErrorMessageDisplayed())
            {
                return await GetElementText(ErrorMessage);
            }
            return string.Empty;
        }

        public async Task<string> GetNotFoundMessage()
        {
            if (await IsBusinessNotFoundMessageDisplayed())
            {
                return await GetElementText(NotFoundMessage);
            }
            return string.Empty;
        }

        public async Task<bool> IsABNDisplayedCorrectly(string expectedABN)
        {
            var displayedABN = await GetABN();
            var normalizedExpected = NormalizeABN(expectedABN);
            var normalizedDisplayed = NormalizeABN(displayedABN);
            
            return normalizedExpected.Equals(normalizedDisplayed, StringComparison.OrdinalIgnoreCase);
        }

        public async Task<bool> IsBusinessNameDisplayed()
        {
            var businessName = await GetBusinessName();
            return !string.IsNullOrWhiteSpace(businessName);
        }

        public async Task<bool> IsBusinessStatusDisplayed()
        {
            var status = await GetBusinessStatus();
            return !string.IsNullOrWhiteSpace(status);
        }

        public async Task<bool> IsBusinessTypeDisplayed()
        {
            var businessType = await GetBusinessType();
            return !string.IsNullOrWhiteSpace(businessType);
        }

        public async Task<bool> IsRegistrationDateDisplayed()
        {
            var registrationDate = await GetRegistrationDate();
            return !string.IsNullOrWhiteSpace(registrationDate);
        }

        public async Task<bool> IsBusinessAddressDisplayed()
        {
            var address = await GetBusinessAddress();
            return !string.IsNullOrWhiteSpace(address);
        }

        public async Task<bool> IsGSTStatusDisplayed()
        {
            var gstStatus = await GetGSTStatus();
            return !string.IsNullOrWhiteSpace(gstStatus);
        }

        public async Task<bool> IsDGRStatusDisplayed()
        {
            var dgrStatus = await GetDGRStatus();
            return !string.IsNullOrWhiteSpace(dgrStatus);
        }

        private string ExtractABNFromText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // Extract only digits from the text
            var digits = new string(text.Where(char.IsDigit).ToArray());
            
            // Format as ABN if we have 11 digits
            if (digits.Length == 11)
            {
                return FormatABN(digits);
            }
            
            return digits;
        }

        private string NormalizeABN(string abn)
        {
            if (string.IsNullOrWhiteSpace(abn))
                return string.Empty;

            // Remove all non-digit characters
            return new string(abn.Where(char.IsDigit).ToArray());
        }

        private string FormatABN(string abn)
        {
            if (string.IsNullOrWhiteSpace(abn) || abn.Length != 11)
                return abn;

            // Format as XX XXX XXX XXX
            return $"{abn.Substring(0, 2)} {abn.Substring(2, 3)} {abn.Substring(5, 3)} {abn.Substring(8, 3)}";
        }

        public async Task<BusinessDetails> GetBusinessDetails()
        {
            return new BusinessDetails
            {
                BusinessName = await GetBusinessName(),
                ABN = await GetABN(),
                Status = await GetBusinessStatus(),
                BusinessType = await GetBusinessType(),
                RegistrationDate = await GetRegistrationDate(),
                Address = await GetBusinessAddress(),
                GSTStatus = await GetGSTStatus(),
                DGRStatus = await GetDGRStatus()
            };
        }
    }

    public class BusinessDetails
    {
        public string BusinessName { get; set; } = string.Empty;
        public string ABN { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string BusinessType { get; set; } = string.Empty;
        public string RegistrationDate { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string GSTStatus { get; set; } = string.Empty;
        public string DGRStatus { get; set; } = string.Empty;
    }
}