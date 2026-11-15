using Microsoft.AspNetCore.Mvc;
using QuoteGeneratorAPI.Models;
using MySqlConnector;

namespace QuoteGeneratorAPI.Controllers;

public class QuoteAdminController : Controller
{
    private readonly IWebHostEnvironment _environment;

    public QuoteAdminController(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public IActionResult Index()
    {
        string CONNECTION_STRING =
            "Server=localhost;Database=app_db;Uid=root;Pwd=secret;";

        AdminViewModel model = new(_environment, "uploads");

        using var connection = new MySqlConnection(CONNECTION_STRING);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, quote FROM tblQuote";

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            model.Quotes.Add(new Quote
            {
                Id = reader.GetInt32("id"),
                QuoteText = reader.GetString("quote")

            });
        }

        return View(model);
    }

    public ActionResult Delete(AdminViewModel model)
    {
        string CONNECTION_STRING = "Server=localhost;Database=app_db;Uid=root;Pwd=secret;";

        using var connection = new MySqlConnection(CONNECTION_STRING);

        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM tblQuote WHERE id = @id";
        command.Parameters.AddWithValue("@id", model.SelectedQuoteId);

        command.ExecuteNonQuery();

        return RedirectToAction("Index");
    }

    public ActionResult AddQuote(AdminViewModel model)
    {
        string CONNECTION_STRING = "Server=localhost;Database=app_db;Uid=root;Pwd=secret;";

        using var connection = new MySqlConnection(CONNECTION_STRING);

        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = @"
        INSERT INTO tblQuote
        (author, quote, permalink, image)
        VALUES
        (@author, @quote, @permalink, @image)";

        command.Parameters.AddWithValue("@author", model.Author);
        command.Parameters.AddWithValue("@quote", model.QuoteText);
        command.Parameters.AddWithValue("@permalink", model.Permalink);
        command.Parameters.AddWithValue("@image", model.ImageFile?.FileName);

        command.ExecuteNonQuery();

        return RedirectToAction("Index");
    }
}