# Kiota.GitHub

A GitHub REST API client for .NET, generated with [Kiota](https://learn.microsoft.com/openapi/kiota/) from GitHub's official [OpenAPI description](https://github.com/github/rest-api-description). It's regenerated daily, and a new version is published to NuGet whenever the generated code changes.

> This is a community package. It isn't published by Microsoft or GitHub; it uses Microsoft's Kiota generator and GitHub's published API description.

```shell
dotnet add package Kiota.GitHub
```

```csharp
using GitHub.Client;

var client = GitHubClientFactory.Create(Environment.GetEnvironmentVariable("GITHUB_TOKEN")!);

var repository = await client.Repos["dotnet"]["runtime"].GetAsync();
Console.WriteLine($"{repository?.FullName} has {repository?.StargazersCount} stars.");
```

`GitHubClient` covers the whole REST API through typed request builders (`client.Repos[owner][repo].Pulls[number].Files`), with models in `GitHub.Models`. It's trimming- and Native AOT-compatible.

`GitHubClientFactory.Create` adds:

- Bearer token authentication.
- The `X-GitHub-Api-Version: 2022-11-28` header and a `Kiota.GitHub` user agent.
- Retries for rate-limited responses (up to three) when GitHub asks for a wait of one minute or less. Longer waits return the rate-limited response immediately instead of stalling your process.

## Versioning

Versions follow SemVer, decided automatically when a release is published:

- **Major:** the public API broke compared with the previous release, for example GitHub removed or renamed an endpoint, model, or property. Package validation (API compatibility) detects this.
- **Minor:** anything else, including new endpoints and models.

Each release notes the [rest-api-description](https://github.com/github/rest-api-description) commit and Kiota version it was generated from; `src/Kiota.GitHub/Generated/kiota-lock.json` records both.

## Contributing

Everything under `src/Kiota.GitHub/Generated` is generated; don't edit it by hand. To regenerate locally:

```shell
./eng/Update-Client.ps1                # latest description
./eng/Update-Client.ps1 -Commit <sha>  # a specific rest-api-description commit
```

Fixes to authentication, headers, or retries belong in `src/Kiota.GitHub/Client`.

## License

[MIT](LICENSE). The GitHub REST API description is published by GitHub under the MIT License. The approach follows [octokit/dotnet-sdk](https://github.com/octokit/dotnet-sdk), which is no longer updated.
