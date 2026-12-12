
using CVSite.Service.Models;

namespace CVSite.Service.Interfaces
{
    public interface IGitHubService
    {
        Task<List<RepositoryModel>> GetPortfolio();

        Task<List<RepositoryModel>> SearchRepositories(
            RepositorySearchModel search);

            Task<string?> GetLatestActivityId();
    }
}
