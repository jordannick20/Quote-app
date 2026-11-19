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

    [HttpPost]
    public ActionResult Delete(AdminViewModel model)
    {
        string CONNECTION_STRING = "Server=localhost;Database=app_db;Uid=root;Pwd=secret;";

        using var connection = new MySqlConnection(CONNECTION_STRING);

        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM tblQuote WHERE id = @id";
        command.Parameters.AddWithValue("@id", model.SelectedQuoteId);

        command.ExecuteNonQuery();

        TempData["Delete"] = "Delete successful";

        return RedirectToAction("Index");
    }

    public IActionResult AddQuote()
    {
        AdminViewModel quote = new AdminViewModel();

        return View(quote);
    }

    [HttpPost]
    public async Task<ActionResult> AddQuote(AdminViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        string CONNECTION_STRING = "Server=localhost;Database=app_db;Uid=root;Pwd=secret;";

        using var connection = new MySqlConnection(CONNECTION_STRING);

        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = @"
        INSERT INTO tblQuote
        (author, quote, permalink, image)
        VALUES
        (@author, @quote, @permalink, @image)";

        int result = model.Upload(model.ImageFile);

        if (result != AdminViewModel.SUCCESS)
        {

            if (result == 0)
                TempData["message"] = "Error no file";
            if (result == 1)
                TempData["message"] = "Wrong file type";
            if (result == 2)
                TempData["message"] = "Error file to big";
            if (result == 3)
                TempData["message"] = "Error name to long";
            if (result == 4)
                TempData["message"] = "Error Save";

            return RedirectToAction("Index");
        }

        command.Parameters.AddWithValue("@author", model.Author);
        command.Parameters.AddWithValue("@quote", model.QuoteText);
        command.Parameters.AddWithValue("@permalink", model.Permalink);
        command.Parameters.AddWithValue("@image", model.UploadedFilename);

        command.ExecuteNonQuery();

        TempData["message"] = "Quote Successfully added";

        return RedirectToAction("Index");
    }
}