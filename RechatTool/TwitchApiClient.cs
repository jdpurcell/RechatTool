using System;
using System.IO;
using System.Net.Http;
using System.Security.Authentication;

namespace RechatTool;

internal class TwitchApiClient : IDisposable {
	private readonly HttpClient _httpClient =
		new(
			new HttpClientHandler {
				// Twitch returns empty GraphQL data on some systems when using TLS 1.3
				SslProtocols = SslProtocols.Tls12
			}
		);

	public void Dispose() {
		_httpClient.Dispose();
	}

	public string Request(string url, string content) {
		using HttpRequestMessage request = new(HttpMethod.Post, url);
		request.Headers.Add("Client-ID", "kd1unb4b3q4t58fwlpcbzcbnm76a8fp");
		request.Content = new StringContent(content);
		using HttpResponseMessage response =
#if NETFRAMEWORK
			AsyncHelper.RunSync(() => _httpClient.SendAsync(request));
#else
			_httpClient.Send(request);
#endif
		using StreamReader responseStream =
#if NETFRAMEWORK
			new(AsyncHelper.RunSync(() => response.Content.ReadAsStreamAsync()));
#else
			new(response.Content.ReadAsStream());
#endif
		return responseStream.ReadToEnd();
	}
}
