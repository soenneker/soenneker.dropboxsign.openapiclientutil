using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.DropboxSign.HttpClients.Abstract;
using Soenneker.DropboxSign.OpenApiClientUtil.Abstract;
using Soenneker.DropboxSign.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.DropboxSign.OpenApiClientUtil;

///<inheritdoc cref="IDropboxSignOpenApiClientUtil"/>
public sealed class DropboxSignOpenApiClientUtil : IDropboxSignOpenApiClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<DropboxSignOpenApiClient> _client;

    public DropboxSignOpenApiClientUtil(IDropboxSignOpenApiHttpClient httpClientUtil, IConfiguration configuration)
    {
        _client = new AsyncSingleton<DropboxSignOpenApiClient>(httpClientUtil, static async (state, token) =>
        {
            var clientProvider = (IDropboxSignOpenApiHttpClient)state;
            HttpClient httpClient = await clientProvider.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient);

            return new DropboxSignOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<DropboxSignOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
