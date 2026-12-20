using System.Text;
using MediathekArr.Controllers;
using MediathekArrLib.Utilities;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace MediathekArrLib.Tests;

public class Base64UrlTests
{
    private const string Title = "Jeff.Bridges.analoges.Abenteuer.-.Jeff.Bridges‘.analoges.Abenteuer.GERMAN.1080p.WEB.h264.NO.MATCH-MEDiATHEK";
    private const string Url = "https://example.com/video";

    [Fact]
    public void Encode_ProducesQuerySafeBase64AndRoundTrips()
    {
        var encoded = Base64Url.Encode(Title);

        Assert.DoesNotContain("+", encoded);
        Assert.DoesNotContain("/", encoded);
        Assert.DoesNotContain("=", encoded);
        Assert.Equal(Title, Base64Url.Decode(encoded));
        Assert.Contains("+", Convert.ToBase64String(Encoding.UTF8.GetBytes(Title)));
    }

    [Fact]
    public void FakeNzbDownload_AcceptsBase64UrlTitle()
    {
        var controller = new TController(null!, null!);

        var result = controller.FakeNzbDownload(Base64Url.Encode(Url), Base64Url.Encode(Title));

        var file = Assert.IsType<FileContentResult>(result);
        var content = Encoding.UTF8.GetString(file.FileContents);
        Assert.Contains($"<!-- {Title} -->", content);
        Assert.Contains($"<!-- {Url} -->", content);
    }

    [Fact]
    public void FakeNzbDownload_AcceptsLegacyBase64WhosePlusBecameSpace()
    {
        var controller = new TController(null!, null!);
        var legacyTitle = Convert.ToBase64String(Encoding.UTF8.GetBytes(Title)).Replace('+', ' ');
        var legacyUrl = Convert.ToBase64String(Encoding.UTF8.GetBytes(Url));

        var result = controller.FakeNzbDownload(legacyUrl, legacyTitle);

        var file = Assert.IsType<FileContentResult>(result);
        var content = Encoding.UTF8.GetString(file.FileContents);
        Assert.Contains($"<!-- {Title} -->", content);
    }

    [Fact]
    public void FakeNzbDownload_RejectsInvalidBase64()
    {
        var controller = new TController(null!, null!);

        var result = controller.FakeNzbDownload(Base64Url.Encode(Url), "not valid base64!");

        Assert.IsType<BadRequestObjectResult>(result);
    }
}
