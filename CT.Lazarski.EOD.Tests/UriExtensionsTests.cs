using System;
using System.Web;
using CT.Lazarski.EOD.Extensions;
using NUnit.Framework;

namespace CT.Lazarski.EOD.Tests;

[TestFixture]
public class UriExtensionsTests
{
    [Test]
    public void AddParameter_PreservesExistingQueryAndAddsValue()
    {
        var original = new Uri("https://example.invalid/invoices?existing=one#section");
        var result = original.AddParameter("key", "value with spaces & symbols");
        var query = HttpUtility.ParseQueryString(result.Query);
        Assert.Multiple(() =>
        {
            Assert.That(query["existing"], Is.EqualTo("one"));
            Assert.That(query["key"], Is.EqualTo("value with spaces & symbols"));
            Assert.That(result.Fragment, Is.EqualTo("#section"));
            Assert.That(original.Query, Is.EqualTo("?existing=one"));
        });
    }

    [Test]
    public void AddParameter_AllowsRepeatedName()
    {
        var result = new Uri("https://example.invalid/?id=first").AddParameter("id", "second");
        var values = HttpUtility.ParseQueryString(result.Query).GetValues("id");
        Assert.That(values, Is.EqualTo(new[] { "first", "second" }));
    }
}
