using System.Text.Json;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NotesService.Data;
using NotesService.Tests.Infrastructure;

namespace NotesService.Tests;

/// <summary>
/// How the API's JSON settings read a note status. No endpoint accepts a status until update
/// (piece 4), so these check the app's configured serializer options directly.
/// </summary>
public class NoteStatusJsonTests(NotesApiFactory factory) : IClassFixture<NotesApiFactory>
{
    private JsonSerializerOptions ApiJsonOptions =>
        factory.Services.GetRequiredService<IOptions<JsonOptions>>().Value.SerializerOptions;

    [Theory]
    [InlineData("1")]
    [InlineData("\"archived\"")]
    public void Deserialize_IntegerOrUnknownStatus_Throws(string json)
    {
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<NoteStatus>(json, ApiJsonOptions));
    }

    [Fact]
    public void Deserialize_LowercaseStatusName_ReadsStatus()
    {
        var status = JsonSerializer.Deserialize<NoteStatus>("\"published\"", ApiJsonOptions);

        Assert.Equal(NoteStatus.Published, status);
    }
}
