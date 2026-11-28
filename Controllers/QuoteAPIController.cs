using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using QuoteGeneratorAPI.Models;
using System.Text.Json;
using MySqlConnector;

namespace quoteGeneratorAPI.Controllers;

// attribute is required for Web APIs
[ApiController]
// disabling CORs for requests / responses of public Web API - eliminates CORs errors if this web API is used with a client side web app
// [DisableCors]

public class QuoteAPIController : ControllerBase
{

    // set to get instead of HttpPost
    [HttpGet]
    // the URL routing - Web APIs must have one
    [Route("/quotes/{count}")]
    public async Task<ActionResult<List<Quote>>> Get(int count)
    {
        string CONNECTION_STRING = Environment.GetEnvironmentVariable("MYSQL_CONNECTION")!;

        List<Quote> quotes = new();

        using var connection = new MySqlConnection(CONNECTION_STRING);
        {
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"SELECT *FROM tblQuote ORDER BY RAND() LIMIT @count";

            command.Parameters.AddWithValue("@count", count);

            using var reader = await command.ExecuteReaderAsync();
            {
                while (await reader.ReadAsync())
                {
                    quotes.Add(new Quote
                    {
                        Id = reader.GetInt32("id"),
                        Author = reader.GetString("author"),
                        QuoteText = reader.GetString("quote"),
                        Permalink = reader.IsDBNull(reader.GetOrdinal("permalink")) ? "" : reader.GetString("permalink"),
                        Image = reader.GetString("image")
                    });
                }
            }
        }
        return Ok(quotes);
    }
}