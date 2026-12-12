using Octokit;
using Microsoft.Extensions.Options;
using CVSite.Service.Options;
using CVSite.Service.Interfaces;
using CVSite.Service.Models;

namespace CVSite.Service.Services
{
    public class GitHubService:IGitHubService
    {
        private readonly GitHubClient _client;
        private readonly string _username;

        public GitHubService(IOptions<GitHubOptions> options)
        {
            var settings = options.Value;

            _username = settings.Username;

            _client = new GitHubClient(
                new ProductHeaderValue("CVSite"))
            {
                Credentials = new Credentials(settings.Token)
            };
        }

         public async Task<List<RepositoryModel>> GetPortfolio()
{

    var repositories = await _client.Repository.GetAllForUser(_username);
    var result = new List<RepositoryModel>();
   foreach (var repo in repositories)
{
    var languages = await _client.Repository.GetAllLanguages(_username, repo.Name);

  var commits = await _client.Repository.Commit.GetAll(
    _username,
    repo.Name,
    new ApiOptions
    {
        PageSize = 1,
        PageCount = 1
    }
);
var pullRequests = await _client.PullRequest.GetAllForRepository(
    _username,
    repo.Name,
    new ApiOptions
    {
        PageSize = 100,
        PageCount = 1
    }
);

    var model = new RepositoryModel
    {
        Name = repo.Name,
        Description = repo.Description,
        HtmlUrl = repo.HtmlUrl,
        Homepage = repo.Homepage,
        Stars = repo.StargazersCount,
        Languages = languages.ToDictionary(
            lang => lang.Name,
            lang => lang.NumberOfBytes
        ),
        LastCommit = commits.FirstOrDefault()?.Commit.Author.Date,
        PullRequests = pullRequests.Count
    };

    result.Add(model);
}
return result;
}

public async Task<List<RepositoryModel>> SearchRepositories(RepositorySearchModel search)
{
    var request = new SearchRepositoriesRequest(
        search.Name ?? ""
    );

    request.In = new[] { InQualifier.Name };

   if (Enum.TryParse<Language>(search.Language, true, out var language))
    request.Language = language;

    if (!string.IsNullOrWhiteSpace(search.Username))
        request.User = search.Username;

    var results = await _client.Search.SearchRepo(request);

    return results.Items.Select(repo => new RepositoryModel
    {
        Name = repo.Name,
        Description = repo.Description,
        HtmlUrl = repo.HtmlUrl,
        Homepage = repo.Homepage,
        Stars = repo.StargazersCount
    }).ToList();
}

                public async Task<bool> TestConnection()
{
    var user = await _client.User.Get(_username);

    return user != null;
}

public async Task<string?> GetLatestActivityId()
{
    var events = await _client.Activity.Events.GetAllUserPerformed(
        _username,
        new ApiOptions
        {
            PageSize = 1,
            PageCount = 1
        });

    return events.FirstOrDefault()?.Id.ToString();
}


    }



}