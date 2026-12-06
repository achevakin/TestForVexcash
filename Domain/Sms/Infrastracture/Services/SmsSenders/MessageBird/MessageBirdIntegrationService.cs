using Domain.Sms.Infrastracture.Services.SmsSenders.MessageBird.Interfaces;
using Domain.Sms.Infrastracture.Services.SmsSenders.MessageBird.Models;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Domain.Sms.Infrastracture.Services.SmsSenders.MessageBird;

/// <inheritdoc cref="IMessageBirdIntegrationService"/>
internal class MessageBirdIntegrationService : IMessageBirdIntegrationService
{
    internal const string HttpClientName = "MessageBird";

    private const string MessagesUrl = "https://rest.messagebird.com/messages";
    private const string AuthorizationScheme = "AccessKey";
    internal const string AccessKey = "";
    private const string JsonMediaType = "application/json";
    private const int MaxRecipientCount = 50;
    private const int MaxPhoneNumberDigits = 15;
    private const int MaxAlphanumericOriginatorLength = 11;

    private const bool RetryOnTooManyRequests = true;
    private const int MaxRetryCount = 3;
    private const int InitialRetryDelayMilliseconds = 250;
    private const double RetryBackoffMultiplier = 2;
    private const int MinRetryJitterMilliseconds = 0;
    private const int MaxRetryJitterMilliseconds = 100;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    private readonly IHttpClientFactory _httpClientFactory;

    /// <summary>
    /// Initializes the integration with the factory for the named MessageBird HTTP client.
    /// </summary>
    /// <param name="httpClientFactory">The factory used to obtain an HTTP client for each SMS operation.</param>
    public MessageBirdIntegrationService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    /// <inheritdoc />
    public async Task<MessageBirdSmsResponse> CreateMessageAsync(
        MessageBirdSmsRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateRequest(request);

        var payload = JsonSerializer.Serialize(request with
        {
            RecipientList = request.RecipientList is { Count: > 0 } ? request.RecipientList : null,
            GroupIdList = request.GroupIdList is { Count: > 0 } ? request.GroupIdList : null,
        }, JsonOptions);

        using var httpClient = _httpClientFactory.CreateClient(HttpClientName);
        var response = await SendRequestAsync(httpClient, payload, cancellationToken);
        var retryCount = 0;
        while (RetryOnTooManyRequests
            && response.StatusCode == HttpStatusCode.TooManyRequests
            && retryCount < MaxRetryCount)
        {
            response.Dispose();

            var backoff = InitialRetryDelayMilliseconds * Math.Pow(RetryBackoffMultiplier, retryCount);
            var jitter = Random.Shared.Next(MinRetryJitterMilliseconds, MaxRetryJitterMilliseconds + 1);
            await Task.Delay(TimeSpan.FromMilliseconds(backoff + jitter), cancellationToken);

            response = await SendRequestAsync(httpClient, payload, cancellationToken);
            retryCount++;
        }

        using (response)
        {
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            return CreateResponse(response.StatusCode, responseBody, retryCount);
        }
    }

    /// <summary>
    /// Sends one authenticated request to create an SMS message in MessageBird.
    /// </summary>
    /// <param name="httpClient">The MessageBird HTTP client for the current operation.</param>
    /// <param name="payload">The serialized SMS request body.</param>
    /// <param name="cancellationToken">Cancels the HTTP request.</param>
    /// <returns>The HTTP response. The caller is responsible for disposing it.</returns>
    /// <exception cref="InvalidOperationException">The MessageBird access key is missing.</exception>
    private static async Task<HttpResponseMessage> SendRequestAsync(
        HttpClient httpClient,
        string payload,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(AccessKey))
        {
            throw new InvalidOperationException("The MessageBird access key is required to create an SMS message.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, MessagesUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue(AuthorizationScheme, AccessKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(JsonMediaType));
        request.Content = new StringContent(payload, Encoding.UTF8, JsonMediaType);

        return await httpClient.SendAsync(request, cancellationToken);
    }

    /// <summary>
    /// Validates the sender, message body, and recipient phone numbers or group IDs before sending the request.
    /// </summary>
    /// <param name="request">The SMS request to validate.</param>
    /// <exception cref="ArgumentNullException">The request is null.</exception>
    /// <exception cref="ArgumentException">The request contains missing or invalid SMS parameters.</exception>
    private static void ValidateRequest(MessageBirdSmsRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Originator, nameof(request.Originator));
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Body, nameof(request.Body));

        if (!IsInternationalPhoneNumber(request.Originator)
            && (request.Originator.Length > MaxAlphanumericOriginatorLength
                || !request.Originator.All(char.IsAsciiLetterOrDigit)))
        {
            throw new ArgumentException(
                $"The originator must be an international phone number or an alphanumeric name of up to {MaxAlphanumericOriginatorLength} characters.",
                nameof(request.Originator));
        }

        if (request.RecipientList is not { Count: > 0 } && request.GroupIdList is not { Count: > 0 })
        {
            throw new ArgumentException("Specify at least one recipient phone number or group ID.", nameof(request));
        }

        if (request.RecipientList is { Count: > MaxRecipientCount })
        {
            throw new ArgumentException($"A request may contain at most {MaxRecipientCount} recipient phone numbers.", nameof(request.RecipientList));
        }

        if (request.RecipientList?.Any(number => !IsInternationalPhoneNumber(number)) == true)
        {
            throw new ArgumentException("Recipient phone numbers must be in international format.", nameof(request.RecipientList));
        }

        if (request.GroupIdList?.Any(string.IsNullOrWhiteSpace) == true)
        {
            throw new ArgumentException("Group IDs must not be empty.", nameof(request.GroupIdList));
        }
    }

    /// <summary>
    /// Checks for one to fifteen ASCII digits with a nonzero leading digit and an optional plus prefix.
    /// </summary>
    /// <param name="number">The phone number to check.</param>
    /// <returns>Whether the number matches the expected international format.</returns>
    private static bool IsInternationalPhoneNumber(string? number)
    {
        if (string.IsNullOrEmpty(number))
        {
            return false;
        }

        var digits = number[0] == '+' ? number.AsSpan(1) : number.AsSpan();
        return digits.Length is > 0 and <= MaxPhoneNumberDigits
            && digits[0] is >= '1' and <= '9'
            && !digits.ContainsAnyExceptInRange('0', '9');
    }

    /// <summary>
    /// Builds the final result and deserializes the MessageBird response when it has the expected JSON structure.
    /// </summary>
    /// <param name="statusCode">The HTTP status of the final attempt.</param>
    /// <param name="body">The text of the final response body.</param>
    /// <param name="retryCount">The number of requests made after the initial attempt.</param>
    /// <returns>The HTTP outcome with the original JSON object and typed data when available.</returns>
    private static MessageBirdSmsResponse CreateResponse(HttpStatusCode statusCode, string body, int retryCount)
    {
        JsonObject? providerDataJson = null;
        MessageBirdSmsResponseData? vendorData = null;

        if (!string.IsNullOrWhiteSpace(body))
        {
            try
            {
                var json = JsonSerializer.Deserialize<JsonElement>(body);
                if (json.ValueKind == JsonValueKind.Object)
                {
                    providerDataJson = JsonObject.Create(json);
                    vendorData = json.Deserialize<MessageBirdSmsResponseData>(JsonOptions);
                }
            }
            catch (JsonException)
            {
                // The HTTP result is still available when the body cannot be deserialized.
            }
        }

        return new MessageBirdSmsResponse(statusCode, vendorData, retryCount, providerDataJson ?? new JsonObject());
    }
}
