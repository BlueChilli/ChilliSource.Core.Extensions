using System;
using System.Globalization;
using ChilliSource.Core.Extensions;
using Xunit;

namespace Tests;

public class StringHelperExtensionTests
{
    [Theory]
    [InlineData("John Smith", false, "John")]
    [InlineData("John Paul Smith", false, "John Paul")]
    [InlineData("John Paul Smith", true, "John")]
    [InlineData("Smith, John Paul", false, "John Paul")]
    [InlineData("Smith, John Paul", true, "John")]
    [InlineData("Smith", false, null)]
    [InlineData("Smith,", false, null)]
    [InlineData("", false, null)]
    [InlineData(null, false, null)]
    public void GetFirstName_ReturnsFirstNames(string fullName, bool dropMiddleNames, string expected)
    {
        Assert.Equal(expected, fullName.GetFirstName(dropMiddleNames));
    }

    [Theory]
    [InlineData("John Smith", "Smith")]
    [InlineData("John Paul Smith", "Smith")]
    [InlineData("Smith, John", "Smith")]
    [InlineData("Smith", "Smith")]
    [InlineData(", John", null)]
    [InlineData("", null)]
    [InlineData(null, null)]
    public void GetLastName_ReturnsLastName(string fullName, string expected)
    {
        Assert.Equal(expected, fullName.GetLastName());
    }

    [Theory]
    [InlineData("Acme Pty Ltd", true)]
    [InlineData("ACME PTY LTD", true)]
    [InlineData("Acme Pty Ltd.", true)]
    [InlineData("Acme Ptyx", false)]
    [InlineData("Ltdx Acme", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void ContainsWords_MatchesWholeWordsIgnoringCase(string s, bool expected)
    {
        Assert.Equal(expected, s.ContainsWords("Pty", "Ltd"));
    }

    [Fact]
    public void ContainsWords_MatchesWordsLiterally()
    {
        Assert.True("We use C++ here".ContainsWords("C++"));
        Assert.True("Acme Ltd. trading".ContainsWords("Ltd."));
        Assert.False("Acme Ltdx trading".ContainsWords("Ltd."));
        Assert.False("abc".ContainsWords(".*"));
        Assert.False("a (b".ContainsWords("("));
    }

    [Fact]
    public void ContainsWords_NoUsableWords_ReturnsFalse()
    {
        Assert.False("Acme".ContainsWords());
        Assert.False("Acme".ContainsWords(null, ""));
        Assert.False("Acme".ContainsWords((string[])null));
    }

    [Theory]
    [InlineData("Acme Pty Ltd", true)]
    [InlineData("Acme Pty Ltd.", true)]
    [InlineData("Acme Ltd Pty Limited", false)]
    [InlineData("AcmeLtd", false)]
    [InlineData(null, false)]
    public void EndsWithWords_MatchesLastWholeWordLiterally(string s, bool expected)
    {
        Assert.Equal(expected, s.EndsWithWords("Ltd", "Ltd."));
    }

    [Fact]
    public void EndsWithWords_EscapesRegexCharacters()
    {
        Assert.True("Acme (Aust)".EndsWithWords("(Aust)"));
        Assert.False("Acme Ltd".EndsWithWords("L.d"));
    }

    [Theory]
    [InlineData("Jane@Example.COM", "example.com")]
    [InlineData("jane@sub.example.com", "sub.example.com")]
    [InlineData("example.com", "example.com")]
    [InlineData("", null)]
    [InlineData(null, null)]
    public void EmailDomain_ReturnsLowerCaseDomain(string email, string expected)
    {
        Assert.Equal(expected, email.EmailDomain());
    }

    [Fact]
    public void AdditionalRecipient_JoinsNonEmptyValues()
    {
        Assert.Equal("a@x.com;b@x.com;c@x.com", StringExtensions.AdditionalRecipient("a@x.com", "b@x.com", null, "", "c@x.com"));
        Assert.Equal("b@x.com", StringExtensions.AdditionalRecipient(null, null, "b@x.com"));
        Assert.Equal("b@x.com", StringExtensions.AdditionalRecipient("", "b@x.com"));
        Assert.Equal("a@x.com", StringExtensions.AdditionalRecipient("a@x.com"));
        Assert.Equal("a@x.com", StringExtensions.AdditionalRecipient("a@x.com", (string[])null));
        Assert.Null(StringExtensions.AdditionalRecipient(null, null, ""));
    }

    [Fact]
    public void ExtractGuid_ReturnsFirstGuid()
    {
        var text = "order 3f2504e0-4f89-41d3-9a0c-0305e82c3301 then 6ba7b810-9dad-11d1-80b4-00c04fd430c8";
        Assert.Equal(Guid.Parse("3f2504e0-4f89-41d3-9a0c-0305e82c3301"), text.ExtractGuid());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("no guid here")]
    [InlineData("3F2504E0-4F89-41D3-9A0C-0305E82C3301")]
    [InlineData("3f2504e0-4f89-61d3-9a0c-0305e82c3301")]
    public void ExtractGuid_NoLowerCaseGuid_ReturnsNull(string text)
    {
        Assert.Null(text.ExtractGuid());
    }

    [Theory]
    [InlineData("$ 89.17", 89.17)]
    [InlineData("$1,234.50", 1234.50)]
    [InlineData("AUD 12", 12)]
    [InlineData("-$5.25", -5.25)]
    [InlineData("($5.25)", -5.25)]
    [InlineData("  42  ", 42)]
    public void TryParseCurrency_ParsesFormattedAmounts(string text, double expected)
    {
        Assert.True(text.TryParseCurrency(out var value));
        Assert.Equal((decimal)expected, value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]
    [InlineData("1.2.3")]
    public void TryParseCurrency_InvalidText_ReturnsFalseAndZero(string text)
    {
        Assert.False(text.TryParseCurrency(out var value));
        Assert.Equal(0m, value);
    }

    [Fact]
    public void TryParseCurrency_UsesCultureSeparators()
    {
        Assert.True("1.234,50 €".TryParseCurrency(out var value, CultureInfo.GetCultureInfo("de-DE")));
        Assert.Equal(1234.50m, value);
    }
}
