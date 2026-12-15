namespace ApiBureau.Devyce.Api.Dtos;

/// <summary>
/// A short-lived link to a call recording, from <c>GET /Organizations/{organizationId}/Calls/{callId}/Recording</c>.
/// </summary>
/// <remarks>
/// Download <see cref="Url"/> before <see cref="ExpiresAt"/> and without the API key; do not store it, ask for a new
/// one each time the recording is needed.
/// </remarks>
public class RecordingLinkDto
{
    /// <summary>
    /// Temporary link to the audio file.
    /// </summary>
    public required string Url { get; set; }

    /// <summary>
    /// When <see cref="Url"/> stops working, at least an hour after the request.
    /// </summary>
    public DateTimeOffset ExpiresAt { get; set; }
}