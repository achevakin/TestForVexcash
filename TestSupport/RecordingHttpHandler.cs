namespace TestSupport;

internal sealed class RecordingHttpHandler(Func<int, HttpResponseMessage> respond) : HttpMessageHandler
{
    public List<RecordedHttpRequest> RequestList { get; } = [];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
        var attempt = RequestList.Count;
        RequestList.Add(new RecordedHttpRequest(
            request.Method,
            request.RequestUri,
            request.Headers.Authorization?.ToString(),
            request.Headers.Accept.ToString(),
            request.Content?.Headers.ContentType?.MediaType,
            body));

        return respond(attempt);
    }
}

internal sealed record RecordedHttpRequest(
    HttpMethod Method,
    Uri? Uri,
    string? Authorization,
    string Accept,
    string? ContentType,
    string? Body);
