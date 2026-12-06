using MindAttic.Ideas.Abstractions;

namespace IdeaCms.Tests;

/// <summary>IdeaBase.SafeUrl: unsafe schemes (including control-char-obfuscated ones) become "#" (IDEA-T7).</summary>
[TestFixture]
public class SafeUrlTests
{
    private sealed class Probe : IdeaBase
    {
        public static string Safe(string? url) => SafeUrl(url);
    }

    [TestCase("javascript:alert(1)")]
    [TestCase("JavaScript:alert(1)")]
    [TestCase("JAVASCRIPT:alert(1)")]
    [TestCase("data:text/html,<script>alert(1)</script>")]
    [TestCase("DATA:text/html;base64,AAAA")]
    [TestCase("vbscript:msgbox(1)")]
    [TestCase("VbScript:msgbox(1)")]
    [TestCase("   javascript:alert(1)")]
    [TestCase("\t\n javascript:alert(1)")]
    [TestCase("java\tscript:alert(1)")]
    [TestCase("java\nscript:alert(1)")]
    [TestCase("java\rscript:alert(1)")]
    [TestCase("java\r\n\tscript:alert(1)")]
    [TestCase("\u0001javascript:alert(1)")]
    [TestCase("jav\u0000ascript:alert(1)")]
    [TestCase("da\tta:text/html,x")]
    [TestCase("vb\nscript:x")]
    public void Unsafe_ReturnsHash(string url) => Assert.That(Probe.Safe(url), Is.EqualTo("#"));

    [TestCase("/path/page")]
    [TestCase("#anchor")]
    [TestCase("./rel")]
    [TestCase("../up")]
    [TestCase("page.html")]
    [TestCase("http://example.com/a?b=1")]
    [TestCase("https://example.com")]
    [TestCase("HTTPS://EXAMPLE.COM")]
    [TestCase("mailto:a@b.com")]
    [TestCase("tel:+15551234567")]
    [TestCase("/javascript:not-a-scheme")]
    [TestCase("https://example.com/?q=javascript:x")]
    public void Safe_PassesThroughUnchanged(string url) => Assert.That(Probe.Safe(url), Is.EqualTo(url));

    [Test]
    public void Null_ReturnsHash() => Assert.That(Probe.Safe(null), Is.EqualTo("#"));

    [Test]
    public void Empty_And_Whitespace_AreNotUnsafe()
    {
        Assert.That(Probe.Safe(""), Is.EqualTo(""));
        Assert.That(Probe.Safe("  "), Is.EqualTo("  "));
    }
}
