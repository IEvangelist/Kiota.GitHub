// Copyright (c) David Pine. All rights reserved.
// Licensed under the MIT License.

// Published with Native AOT in CI, then run: sends requests through the generated request builders and
// deserializes generated models, proving Kiota's serialization survives trimming. No network is used.

using System.Net;
using System.Text;
using GitHub.Client;

var client = GitHubClientFactory.Create("aot-token", new StubHandler());

var repository = await client.Repos["octo"]["repo"].GetAsync();
var comment = await client.Repos["octo"]["repo"].Issues.Comments[2310943199].GetAsync();

if (repository is not { FullName: "octo/repo", Owner.Login: "octo" } || comment?.Id != 2310943199)
{
    Console.Error.WriteLine("[FAIL] Generated models did not round-trip under Native AOT.");
    return 1;
}

Console.WriteLine($"[OK] {repository.FullName} comment={comment.Id}");
return 0;

internal sealed class StubHandler : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.Headers.Authorization?.Parameter != "aot-token")
        {
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.Unauthorized));
        }

        var json = request.RequestUri!.AbsolutePath.Contains("/comments/", StringComparison.Ordinal)
            ? """{ "id": 2310943199 }"""
            : """{ "full_name": "octo/repo", "owner": { "login": "octo" } }""";
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        });
    }
}
