using System.ComponentModel.DataAnnotations;

namespace QuoteGeneratorAPI.Models;

public class Quote
{

    public string? Author { get; set; }

    public int Id { get; set; }

    public string? QuoteText { get; set; }

    public string? Permalink { get; set; }

    public string? Image { get; set; }


}



