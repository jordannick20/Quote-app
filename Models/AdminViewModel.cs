using System.ComponentModel.DataAnnotations;

namespace QuoteGeneratorAPI.Models;

public class AdminViewModel
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string? Author { get; set; }

    [Required]
    public string? QuoteText { get; set; }

    [Url]
    public string? Permalink { get; set; }

    [Required]
    public IFormFile? ImageFile { get; set; }

    public int SelectedQuoteId { get; set; }

    public List<Quote> Quotes { get; set; } = new();
}