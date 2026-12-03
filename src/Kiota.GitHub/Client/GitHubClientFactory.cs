// Copyright (c) David Pine. All rights reserved.
// Licensed under the MIT License.

using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace GitHub.Client;

/// <summary>Creates authenticated <see cref="GitHubClient"/> instances for the GitHub REST API.</summary>
public static class GitHubClientFactory
{
    /// <summary>
    /// Creates a <see cref="GitHubClient"/> that authenticates with <paramref name="token"/>, sends the
    /// <c>X-GitHub-Api-Version</c> and user-agent headers GitHub expects, and retries short rate-limit waits.
    /// </summary>
    /// <param name="token">A GitHub token, such as <c>GITHUB_TOKEN</c> in Actions or a personal access token.</param>
    /// <param name="innerHandler">
    /// Optional handler that sends requests. Supply one to use a proxy or a test double; defaults to Kiota's handler.
    /// </param>
    /// <exception cref="ArgumentException"><paramref name="token"/> is null, empty, or whitespace.</exception>
    public static GitHubClient Create(string token, HttpMessageHandler? innerHandler = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);

        IList<DelegatingHandler> handlers =
        [
            .. KiotaClientFactory.CreateDefaultHandlers(),
            new GitHubHeadersHandler(),
            new GitHubRateLimitHandler(),
        ];
        var httpClient = KiotaClientFactory.Create(handlers, innerHandler);
        var adapter = new HttpClientRequestAdapter(
            new BaseBearerTokenAuthenticationProvider(new StaticTokenProvider(token)),
            httpClient: httpClient);

        return new GitHubClient(adapter);
    }
}
