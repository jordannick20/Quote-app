using System.ComponentModel.DataAnnotations;
using MySqlConnector;

namespace QuoteGeneratorAPI.Models;

public class AdminViewModel
{

    public AdminViewModel()
    {
        Quotes = new List<Quote>();
    }

    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string? Author { get; set; }

    [Required]
    public string? QuoteText { get; set; }

    [Url(ErrorMessage = "Please enter a valid URL")]
    [MaxLength(100)]
    public string? Permalink { get; set; }


    [Required]
    public IFormFile? ImageFile { get; set; }

    public int? SelectedQuoteId { get; set; }

    public string? UploadedFilename { get; set; }

    public List<Quote> Quotes { get; set; } = new();

    public const int ERROR_NO_FILE = 0;
    public const int ERROR_TYPE = 1;
    public const int ERROR_SIZE = 2;
    public const int ERROR_NAME_LENGTH = 3;
    public const int ERROR_SAVE = 4;
    public const int SUCCESS = 5;
    private const int UPLOADLIMIT = 4000000;

    private string _targetFolder = string.Empty;
    private string _fullPath = string.Empty;

    public AdminViewModel(IWebHostEnvironment env, string targetFolder)
    {
        _targetFolder = targetFolder;

        _fullPath = Path.Combine(env.WebRootPath, _targetFolder);

        if (!Directory.Exists(_fullPath))
        {
            Directory.CreateDirectory(_fullPath);
        }
    }

    public int Upload(IFormFile file)
    {
        if (file != null)
        {
            string contentType = file.ContentType;

            if ((contentType == "image/png") || (contentType == "image/jpeg") || (contentType == "image/gif"))
            {

                long size = file.Length;

                if ((size > 0) && (size < UPLOADLIMIT))
                {

                    string filename = Path.GetFileName(file.FileName);


                    // check to make sure filename is under 100 characters
                    if (filename.Length <= 100)
                    {

                        string uniqueFilename = DateTime.Now.Ticks.ToString() + Path.GetExtension(filename);

                        UploadedFilename = uniqueFilename;

                        //Waiting for the file to be written to the server
                        try
                        {
                            using FileStream stream = new FileStream(Path.Combine(_fullPath, uniqueFilename), FileMode.Create);

                            file.CopyTo(stream);



                            return AdminViewModel.SUCCESS;
                        }
                        catch
                        {
                            // if error occurs while uploading then return false;

                            return AdminViewModel.ERROR_SAVE;
                        }
                    }
                    else
                    {
                        return AdminViewModel.ERROR_NAME_LENGTH;
                    }
                }
                else
                {
                    return AdminViewModel.ERROR_SIZE;
                }
            }
            else
            {
                return AdminViewModel.ERROR_TYPE;
            }
        }

        return AdminViewModel.ERROR_NO_FILE;

    }
    public async Task LoadQuotes()
    {
        Quotes.Clear();

        string CONNECTION_STRING =
            "Server=localhost;Database=app_db;Uid=root;Pwd=secret;";

        using var connection = new MySqlConnection(CONNECTION_STRING);

        await connection.OpenAsync();

        using var command = connection.CreateCommand();

        command.CommandText = "SELECT id, quote FROM tblQuote";

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            Quotes.Add(new Quote
            {
                Id = reader.GetInt32("id"),
                QuoteText = reader.GetString("quote")
            });
        }
    }
}