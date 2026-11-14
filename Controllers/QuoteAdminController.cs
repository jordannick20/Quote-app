using Microsoft.AspNetCore.Mvc;
using QuoteGeneratorAPI.Models;
using MySqlConnector;

namespace QuoteGeneratorAPI.Controllers;

public class QuoteAdminController : Controller
{

    public IActionResult Index()
    {
        string CONNECTION_STRING =
            "Server=localhost;Database=app_db;Uid=root;Pwd=secret;";

        AdminViewModel model = new();

        using var connection = new MySqlConnection(CONNECTION_STRING);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, quote FROM tblQuote";

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            model.Quotes.Add(new Quote
            {
                QuoteText = reader.GetString("quote")

            });
        }

        return View(model);
    }
}