using CVSite.Service.Interfaces;
using CVSite.Service.Models;
using Microsoft.Extensions.Caching.Memory;

namespace CVSite.Service.Decorators
{
    public class GitHubServiceCachingDecorator : IGitHubService
    {
        private readonly IGitHubService _inner;
        private readonly IMemoryCache _cache;

        private const string PortfolioKey = "GitHubPortfolio";
        private const string ActivityKey = "GitHubLatestActivity";

        public GitHubServiceCachingDecorator(
            IGitHubService inner,
            IMemoryCache cache)
        {
            _inner = inner;
            _cache = cache;
        }

        public async Task<List<RepositoryModel>> GetPortfolio()
        {
            var latestActivity = await _inner.GetLatestActivityId();

            var cachedActivity = _cache.Get<string>(ActivityKey);
            var cachedPortfolio = _cache.Get<List<RepositoryModel>>(PortfolioKey);

            if (cachedPortfolio == null || cachedActivity != latestActivity)
            {
                cachedPortfolio = await _inner.GetPortfolio();

                _cache.Set(PortfolioKey, cachedPortfolio);
                _cache.Set(ActivityKey, latestActivity);
            }

            return cachedPortfolio;
        }

        public Task<string?> GetLatestActivityId()
        {
            return _inner.GetLatestActivityId();
        }

        public Task<List<RepositoryModel>> SearchRepositories(
            RepositorySearchModel search)
        {
            return _inner.SearchRepositories(search);
        }
    }
}