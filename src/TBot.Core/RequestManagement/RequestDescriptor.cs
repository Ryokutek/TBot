using TBot.Core.RequestManagement.Models;
using TBot.Core.RequestOptions.Structure;

namespace TBot.Core.RequestManagement;

public class RequestDescriptor
{
    public HttpMethod Method { get; private set; }
    public string Endpoint { get; private set; }
    public List<Header> Headers { get; private set; }
    public List<QueryParameter> QueryParameters { get; private set; }
    public List<Content> Contents { get; private set; }

    private readonly List<(Stream Stream, long Position)> _seekableStreams;
    private readonly bool _isRepeatable;
    
    private RequestDescriptor(
        HttpMethod method, 
        string endpoint,
        List<Header> headers, 
        List<QueryParameter> queryParameters, 
        List<Content> contents)
    {
        Method = method;
        Endpoint = endpoint;
        Headers = headers;
        QueryParameters = queryParameters;
        Contents = contents;

        var streams = contents.Select(content => content.Value).OfType<Stream>().ToList();
        _isRepeatable = streams.All(stream => stream.CanSeek);
        _seekableStreams = streams.Where(stream => stream.CanSeek).Select(stream => (stream, stream.Position)).ToList();
    }

    public bool TryRewind()
    {
        if (!_isRepeatable) {
            return false;
        }

        foreach (var (stream, position) in _seekableStreams) {
            stream.Position = position;
        }

        return true;
    }
    
    public static RequestDescriptor CreatePost(string endpoint, BaseOptions options)
    {
        return Create(HttpMethod.Post, endpoint, options.ToParameters().ToList(), contents: options.GetContents().ToList());
    }
    
    public static RequestDescriptor CreatePost(
        string endpoint,
        List<QueryParameter> queryParameters,
        List<Header>? headers = null,
        List<Content>? contents = null)
    {
        return Create(HttpMethod.Post, endpoint, queryParameters, headers, contents);
    }
    
    public static RequestDescriptor Create(
        HttpMethod method, 
        string endpoint,
        List<QueryParameter> queryParameters,
        List<Header>? headers = null,
        List<Content>? contents = null)
    {
        return new RequestDescriptor(
            method, 
            endpoint, 
            headers ?? new List<Header>(), 
            queryParameters,
            contents ?? new List<Content>());
    }
}