using CVSite.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using CVSite.Service.Models;

namespace CVSite.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GitHubController : ControllerBase
    {
        private readonly IGitHubService _gitHubService;

        public GitHubController(IGitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        [HttpGet("portfolio")]
        public async Task<IActionResult> GetPortfolio()
        {
            var portfolio = await _gitHubService.GetPortfolio();
            return Ok(portfolio);
        }

        [HttpGet("search")]
public async Task<IActionResult> SearchRepositories([FromQuery] RepositorySearchModel search)
{
    var results = await _gitHubService.SearchRepositories(search);
    return Ok(results);
}
    }
}