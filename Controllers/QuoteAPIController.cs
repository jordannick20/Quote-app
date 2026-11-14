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
    [Route("quotes")]
    public ActionResult<List<Quote>> Get()
    {
        string CONNECTION_STRING = "Server=localhost;Database=app_db;Uid=root;Pwd=secret;";

        List<Quote> quotes = new();

        using var connection = new MySqlConnection(CONNECTION_STRING);
        {
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM tblQuote";

            using var reader = command.ExecuteReader();
            {
                while (reader.Read())
                {
                    quotes.Add(new Quote
                    {
                        Id = reader.GetInt32("id"),
                        Author = reader.GetString("author"),
                        QuoteText = reader.GetString("quote"),
                        Permalink = reader.GetString("permalink"),
                        Image = reader.GetString("image")
                    });
                }
            }
        }
        return quotes;
    }
    [HttpDelete]
    [Route("quotes/{id}")]
    public ActionResult Delete(int id)
    {
        string CONNECTION_STRING = "Server=localhost;Database=app_db;Uid=root;Pwd=secret;";

        using var connection = new MySqlConnection(CONNECTION_STRING);

        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM tblQuote WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);

        int rowsAffected = command.ExecuteNonQuery();

        if (rowsAffected > 0)
        {
            return Ok();
        }

        return NotFound();
    }
}