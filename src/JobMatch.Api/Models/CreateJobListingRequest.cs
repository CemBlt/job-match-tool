using System.ComponentModel.DataAnnotations;

namespace JobMatch.Api.Models
{
    public record CreateJobListingRequest(
        [Required, MaxLength(200)] string Title,
        [Required, MaxLength(200)] string Company,
        [Required, MaxLength(100)] string City,
        [Range(0, 999999)] decimal? Salary,
        [Required, MinLength(1)] List<string> Requirements);
}