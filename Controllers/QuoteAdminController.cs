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

    public async Task<IActionResult> Index()
    {
        AdminViewModel model = new(_environment, "uploads");

        await model.LoadQuotes();

        return View(model);
    }

    [HttpPost]
    public async Task<ActionResult> Delete(AdminViewModel model)
    {
        string CONNECTION_STRING =
            "Server=localhost;Database=app_db;Uid=root;Pwd=secret;";

        using var connection = new MySqlConnection(CONNECTION_STRING);
        await connection.OpenAsync();

        string? imageFile = null;

        using (var selectCommand = connection.CreateCommand())
        {
            selectCommand.CommandText =
                "SELECT image FROM tblQuote WHERE id = @id";

            selectCommand.Parameters.AddWithValue("@id",
                model.SelectedQuoteId);

            imageFile = selectCommand.ExecuteScalar()?.ToString();
        }

        using (var deleteCommand = connection.CreateCommand())
        {
            deleteCommand.CommandText =
                "DELETE FROM tblQuote WHERE id = @id";

            deleteCommand.Parameters.AddWithValue("@id",
                model.SelectedQuoteId);

            await deleteCommand.ExecuteNonQueryAsync();
        }

        if (!string.IsNullOrEmpty(imageFile))
        {
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), imageFile);

            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }

        TempData["Delete"] = "Delete successful";

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> AddQuote()
    {
        AdminViewModel model = new AdminViewModel(_environment, "uploads");

        await model.LoadQuotes();

        return View(model);
    }

    [HttpPost]
    public async Task<ActionResult> AddQuote(AdminViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await model.LoadQuotes();
            return View("Index", model);
        }

        string CONNECTION_STRING = "Server=localhost;Database=app_db;Uid=root;Pwd=secret;";

        using var connection = new MySqlConnection(CONNECTION_STRING);

        await connection.OpenAsync();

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

        await command.ExecuteNonQueryAsync();

        TempData["message"] = "Quote Successfully added";

        return RedirectToAction("Index");
    }
}