using System.Globalization;
using TBot.Core.RequestManagement.Models;
using TBot.Core.TBot;

namespace TBot.Core.RequestManagement;

public class TelegramRequest
{
    private readonly string _token;
    private const string ApiUrl = "https://api.telegram.org";
    private const string ChatIdParameterName = "chat_id";
    
    private static string GetBaseUrl (string token) => $"{ApiUrl}/bot{token}";
    private static readonly string[] MessageEndpointPrefixes = ["/send", "/edit"];
    private readonly RequestDescriptor _requestDescriptor;

    public int MessageCount { get; private set; } = 0;
    public string ChatId { get; private set; } = string.Empty;
    public bool IsGroupChat => ChatId.StartsWith('-') || ChatId.StartsWith('@');

    private TelegramRequest(string token, RequestDescriptor requestDescriptor)
    {
        _token = token;
        _requestDescriptor = requestDescriptor;
        
        var chatIdParameter = requestDescriptor.QueryParameters.FirstOrDefault(x => x.Key == ChatIdParameterName);
        if (chatIdParameter is not null) {
            ChatId = chatIdParameter.Value!.ToString()!;
        }

        if (MessageEndpointPrefixes.Any(prefix => requestDescriptor.Endpoint.StartsWith(prefix, StringComparison.Ordinal))) {
            MessageCount = Math.Max(1, requestDescriptor.Contents.Count);
        }
    }

    public static TelegramRequest Create(string token, RequestDescriptor requestDescriptor)
    {
        return new TelegramRequest(token, requestDescriptor);
    }
    
    public HttpRequestMessage Build()
    {
        var httpRequestMessage = new HttpRequestMessage
        {
            Method = _requestDescriptor.Method
        };

        foreach (var parameter in _requestDescriptor.Headers)
        {
            httpRequestMessage.Headers.TryAddWithoutValidation(parameter.Key, parameter.Value);
        }

        var uriBuilder = new UriBuilder(GetBaseUrl(_token) + _requestDescriptor.Endpoint);

        if (_requestDescriptor.Method == HttpMethod.Get) {
            uriBuilder.Query = BuildQueryString();
        }
        else if (_requestDescriptor.Contents.Count != 0) {
            httpRequestMessage.Content = BuildMultipartContent();
        }
        else {
            httpRequestMessage.Content = new FormUrlEncodedContent(GetFields());
        }

        httpRequestMessage.RequestUri = uriBuilder.Uri;
        return httpRequestMessage;
    }

    private string BuildQueryString()
    {
        return string.Join("&", GetFields()
            .Select(field => $"{Uri.EscapeDataString(field.Key)}={Uri.EscapeDataString(field.Value)}"));
    }

    private IEnumerable<KeyValuePair<string, string>> GetFields()
    {
        return _requestDescriptor.QueryParameters
            .Where(parameter => parameter.Value is not null)
            .Select(parameter => new KeyValuePair<string, string>(parameter.Key, FormatValue(parameter.Value!)));
    }

    private static string FormatValue(object value)
    {
        return value switch
        {
            string text => text,
            bool flag => flag ? "true" : "false",
            IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
            _ => value.ToString() ?? string.Empty
        };
    }

    private MultipartFormDataContent BuildMultipartContent()
    {
        var multipartFormDataContent = new MultipartFormDataContent();

        foreach (var field in GetFields())
        {
            multipartFormDataContent.Add(new StringContent(field.Value), field.Key);
        }

        foreach (var content in _requestDescriptor.Contents)
        {
            AddContent(multipartFormDataContent, content);
        }

        return multipartFormDataContent;
    }

    private static void AddContent(MultipartFormDataContent multipartFormDataContent, Content content)
    {
        switch (content.MediaType)
        {
            case ContentHeaders.MultipartFormData:
                multipartFormDataContent.Add(new StreamContent((Stream)content.Value), content.Name, content.Name);
                break;
            case ContentHeaders.TextPlain:
                multipartFormDataContent.Add(new StringContent((content.Value as string)!), content.Name);
                break;
        }
    }
}
