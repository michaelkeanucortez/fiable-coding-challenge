namespace ABNLookupAutomation.Utilities
{
    public static class TestDataProvider
    {
        // Valid ABNs for testing
        public static readonly Dictionary<string, string> ValidABNs = new()
        {
            { "53004085616", "Microsoft Pty Ltd" },
            { "13007540047", "Commonwealth Bank of Australia" },
            { "87004473471", "Woolworths Group Limited" },
            { "33051775556", "Telstra Corporation Limited" },
            { "16001329657", "BHP Group Limited" }
        };

        // Invalid ABNs for negative testing
        public static readonly List<string> InvalidABNs = new()
        {
            "123456789",      // Too short
            "12345678901234", // Too long
            "12ABC5678901",   // Contains letters
            "00000000000",    // All zeros
            "99999999999"     // Non-existent ABN
        };

        // Valid business names for testing
        public static readonly List<string> ValidBusinessNames = new()
        {
            "Microsoft",
            "Commonwealth Bank",
            "Woolworths",
            "Telstra",
            "BHP",
            "Qantas",
            "ANZ Bank",
            "Westpac"
        };

        // Invalid business names for negative testing
        public static readonly List<string> InvalidBusinessNames = new()
        {
            "xyz123invalidcompany456",
            "nonexistentbusinessname2024",
            "invalidcompany999"
        };

        // Test data for boundary testing
        public static readonly Dictionary<string, string> BoundaryTestData = new()
        {
            { "VeryLongBusinessName", new string('A', 200) },
            { "SingleChar", "A" },
            { "SpecialCharacters", "Test@#$%^&*()_+Business" },
            { "NumbersOnly", "123456789" },
            { "MixedCase", "TeSt BuSiNeSs NaMe" }
        };

        public static string GetRandomValidABN()
        {
            var random = new Random();
            var abnKeys = ValidABNs.Keys.ToArray();
            return abnKeys[random.Next(abnKeys.Length)];
        }

        public static string GetRandomValidBusinessName()
        {
            var random = new Random();
            return ValidBusinessNames[random.Next(ValidBusinessNames.Count)];
        }

        public static string GetRandomInvalidABN()
        {
            var random = new Random();
            return InvalidABNs[random.Next(InvalidABNs.Count)];
        }

        public static string GetRandomInvalidBusinessName()
        {
            var random = new Random();
            return InvalidBusinessNames[random.Next(InvalidBusinessNames.Count)];
        }

        public static string FormatABN(string abn)
        {
            if (string.IsNullOrWhiteSpace(abn) || abn.Length != 11)
                return abn;

            return $"{abn.Substring(0, 2)} {abn.Substring(2, 3)} {abn.Substring(5, 3)} {abn.Substring(8, 3)}";
        }

        public static string FormatABNWithHyphens(string abn)
        {
            if (string.IsNullOrWhiteSpace(abn) || abn.Length != 11)
                return abn;

            return $"{abn.Substring(0, 2)}-{abn.Substring(2, 3)}-{abn.Substring(5, 3)}-{abn.Substring(8, 3)}";
        }

        public static bool IsValidABNFormat(string abn)
        {
            if (string.IsNullOrWhiteSpace(abn))
                return false;

            // Remove all non-digit characters
            var digits = new string(abn.Where(char.IsDigit).ToArray());
            
            // Check if we have exactly 11 digits
            return digits.Length == 11;
        }
    }
}