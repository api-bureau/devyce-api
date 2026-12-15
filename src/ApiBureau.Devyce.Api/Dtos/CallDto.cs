namespace ApiBureau.Devyce.Api.Dtos;

public class CallDto
{
    public string Id { get; set; } = null!;
    public string CallerId { get; set; } = null!;
    public string CalledNumber { get; set; } = null!;
    public string OriginatingNumber { get; set; } = null!;
    public string Direction { get; set; } = null!;
    public DateTime StartTimeUtc { get; set; }
    public DateTime EndTimeUtc { get; set; }
    public int Duration { get; set; }
    public string Status { get; set; } = null!;
    public DateTime UpdateTimeUtc { get; set; }
    /// <summary>
    /// Deprecated by Devyce: these links stop working on 11 January 2027. Use <see cref="RecordingLinkUrl"/>.
    /// </summary>
    [Obsolete("Devyce stops serving these links on 11 January 2027. Use RecordingLinkUrl and CallEndpoint.GetRecordingLinkAsync.")]
    public string? RecordingUrl { get; set; }

    /// <summary>
    /// Endpoint that returns a short-lived link to the recording (<see cref="RecordingLinkDto"/>); set only when the call
    /// has a recording. It does not expire, so it is safe to store. Fetch it with <see cref="CallEndpoint.GetRecordingLinkAsync"/>,
    /// which sends the API key, rather than calling the stored address directly.
    /// </summary>
    public string? RecordingLinkUrl { get; set; }
    public string? PlatformLink { get; set; }
    public string? CallNotes { get; set; }
    public string? CallTag { get; set; }
}