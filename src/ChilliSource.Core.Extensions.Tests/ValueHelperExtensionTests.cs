using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ChilliSource.Core.Extensions;
using Newtonsoft.Json;
using Xunit;

namespace Tests;

public class ValueHelperExtensionTests
{
    [Fact]
    public void ToFormattedDate_FormatsDayMonthNameYear()
    {
        var culture = System.Globalization.CultureInfo.CurrentCulture;
        try
        {
            System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
            Assert.Equal("05 March 2024", new DateTime(2024, 3, 5, 13, 45, 0).ToFormattedDate());
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentCulture = culture;
        }
    }

    [Fact]
    public void SetTime_KeepsDateAndOffset()
    {
        var date = new DateTimeOffset(2024, 3, 5, 13, 45, 30, TimeSpan.FromHours(10));
        var result = date.SetTime(9);
        Assert.Equal(new DateTimeOffset(2024, 3, 5, 9, 0, 0, TimeSpan.FromHours(10)), result);
        Assert.Equal(TimeSpan.FromHours(10), result.Offset);
    }

    [Fact]
    public void SetTime_InvalidHour_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => DateTimeOffset.UtcNow.SetTime(24));
    }

    [Fact]
    public void Bool_Formatting()
    {
        Assert.Equal("Yes", true.AsYesOrNo());
        Assert.Equal("No", false.AsYesOrNo());
        Assert.Equal("true", true.AsJS());
        Assert.Equal("false", false.AsJS());
        Assert.Equal("TRUE", ((bool?)true).AsTrueFalse());
        Assert.Equal("FALSE", ((bool?)false).AsTrueFalse());
        Assert.Null(((bool?)null).AsTrueFalse());
    }

    [Theory]
    [InlineData(5, 1, 10, true)]
    [InlineData(1, 1, 10, false)]
    [InlineData(10, 1, 10, false)]
    [InlineData(-1, 1, 10, false)]
    [InlineData(1.5, 1, 2, true)]
    public void Between_ExcludesBounds(double value, double min, double max, bool expected)
    {
        Assert.Equal(expected, value.Between(min, max));
    }

    [Fact]
    public void TryGetFirstValue_ReturnsFirstExistingKey()
    {
        IReadOnlyDictionary<string, int> dictionary = new Dictionary<string, int> { ["b"] = 2, ["c"] = 3 };

        Assert.True(dictionary.TryGetFirstValue(new[] { "a", null, "c", "b" }, out var value));
        Assert.Equal(3, value);

        Assert.True(dictionary.TryGetFirstValue(out value, "x", "b"));
        Assert.Equal(2, value);
    }

    [Fact]
    public void TryGetFirstValue_NoMatch_ReturnsFalseAndDefault()
    {
        IReadOnlyDictionary<string, int> dictionary = new Dictionary<string, int> { ["b"] = 2 };

        Assert.False(dictionary.TryGetFirstValue(new[] { "a" }, out var value));
        Assert.Equal(0, value);
        Assert.False(dictionary.TryGetFirstValue((IEnumerable<string>)null, out value));
        Assert.False(dictionary.TryGetFirstValue(out value));
    }

    [Fact]
    public void TryGetFirstValue_NullDictionary_Throws()
    {
        IReadOnlyDictionary<string, int> dictionary = null;
        Assert.Throws<ArgumentNullException>(() => dictionary.TryGetFirstValue(out _, "a"));
    }

    [Fact]
    public void LoadEmbeddedResource_ReadsResourceBytes()
    {
        var bytes = ResourceHelper.LoadEmbeddedResource(typeof(ValueHelperExtensionTests), "Tests.Resources.EmbeddedSample.txt");
        Assert.Equal("embedded resource content", Encoding.UTF8.GetString(bytes));
    }

    [Fact]
    public void LoadEmbeddedResource_MissingResource_Throws()
    {
        Assert.Throws<FileNotFoundException>(() => ResourceHelper.LoadEmbeddedResource(typeof(ValueHelperExtensionTests), "Tests.Missing.txt"));
    }

    [Theory]
    [InlineData("https://example.com/path", "https://example.com/path?a=1&b=x%20y")]
    [InlineData("https://example.com/path?z=0", "https://example.com/path?z=0&a=1&b=x%20y")]
    public void BuildUrl_AddsParametersToQuery(string url, string expected)
    {
        var result = url.BuildUrl(new { a = 1, b = "x y", c = (string)null, d = "" });
        Assert.Equal(new Uri(expected), new Uri(result));
    }

    [Fact]
    public void BuildUrl_EncodesReservedCharacters()
    {
        var result = new Uri("https://example.com/".BuildUrl(new { q = "a&b=c" }));
        Assert.Equal("?q=a%26b%3Dc", result.Query);
    }

    [Fact]
    public void BuildUrl_SameKeyInUrlAndParameters_KeepsBoth()
    {
        var result = new Uri("https://example.com/?a=1".BuildUrl(new { a = 2 }));
        Assert.Equal("?a=1&a=2", result.Query);
    }

    [Fact]
    public void BuildUrl_NullParameters_ReturnsUrlUnchanged()
    {
        Assert.Equal("not even a url", "not even a url".BuildUrl(null));
    }

    private class UnixDates
    {
        [JsonConverter(typeof(UnixMillisecondsConverter))]
        public DateTime Date { get; set; }

        [JsonConverter(typeof(UnixMillisecondsConverter))]
        public DateTimeOffset Offset { get; set; }

        [JsonConverter(typeof(UnixMillisecondsConverter))]
        public DateTime? Nullable { get; set; }
    }

    [Fact]
    public void UnixMillisecondsConverter_RoundTrips()
    {
        var model = new UnixDates
        {
            Date = new DateTime(2024, 3, 5, 1, 2, 3, 456, DateTimeKind.Utc),
            Offset = new DateTimeOffset(2024, 3, 5, 11, 2, 3, 456, TimeSpan.FromHours(10)),
            Nullable = null
        };

        var json = JsonConvert.SerializeObject(model);
        Assert.Equal("{\"Date\":1709600523456,\"Offset\":1709600523456,\"Nullable\":null}", json);

        var result = JsonConvert.DeserializeObject<UnixDates>(json);
        Assert.Equal(model.Date, result.Date);
        Assert.Equal(model.Offset, result.Offset);
        Assert.Equal(TimeSpan.Zero, result.Offset.Offset);
        Assert.Null(result.Nullable);
    }

    [Fact]
    public void UnixMillisecondsConverter_ReadsStringsAndNullable()
    {
        var result = JsonConvert.DeserializeObject<UnixDates>("{\"Date\":\"0\",\"Offset\":1000,\"Nullable\":1709600523456}");
        Assert.Equal(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc), result.Date);
        Assert.Equal(new DateTimeOffset(1970, 1, 1, 0, 0, 1, TimeSpan.Zero), result.Offset);
        Assert.Equal(new DateTime(2024, 3, 5, 1, 2, 3, 456, DateTimeKind.Utc), result.Nullable);
    }

    [Fact]
    public void UnixMillisecondsConverter_RejectsInvalidValues()
    {
        Assert.Throws<JsonSerializationException>(() => JsonConvert.DeserializeObject<UnixDates>("{\"Date\":-1}"));
        Assert.Throws<JsonSerializationException>(() => JsonConvert.DeserializeObject<UnixDates>("{\"Date\":\"abc\"}"));
        Assert.Throws<JsonSerializationException>(() => JsonConvert.DeserializeObject<UnixDates>("{\"Date\":null}"));
        Assert.Throws<JsonSerializationException>(() => JsonConvert.SerializeObject(new UnixDates { Date = new DateTime(1969, 12, 31, 0, 0, 0, DateTimeKind.Utc) }));
    }

    [Fact]
    public void UnixMillisecondsConverter_AsGlobalConverter_HandlesNullableDates()
    {
        var settings = new JsonSerializerSettings { Converters = { new UnixMillisecondsConverter() } };
        var json = JsonConvert.SerializeObject(new { Date = (DateTime?)new DateTime(1970, 1, 1, 0, 0, 1, DateTimeKind.Utc) }, settings);
        Assert.Equal("{\"Date\":1000}", json);
    }
}
