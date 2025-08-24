using Core.Entities;
using Microsoft.AspNetCore.Http;
namespace Web.ViewModels
{
    public class PortfolioViewModel : EntityBase
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public IFormFile  File { get; set; }
    }
}
