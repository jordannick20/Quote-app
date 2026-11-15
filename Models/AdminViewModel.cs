using System.ComponentModel.DataAnnotations;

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

    [Url]
    [Required]
    [MaxLength(100)]
    public string? Permalink { get; set; }


    [Required]
    public IFormFile? ImageFile { get; set; }

    public int? SelectedQuoteId { get; set; }

    public List<Quote> Quotes { get; set; } = new();

    public const int ERROR_NO_FILE = 0;
    public const int ERROR_TYPE = 1;
    public const int ERROR_SIZE = 2;
    public const int ERROR_NAME_LENGTH = 3;
    public const int ERROR_SAVE = 4;
    public const int SUCCESS = 5;
    private const int UPLOADLIMIT = 4194304;

    private string _targetFolder = string.Empty;
    // path to the upload folder
    private string _fullPath = string.Empty;

    public AdminViewModel(IWebHostEnvironment env, string targetFolder)
    {
        // initialization
        _targetFolder = targetFolder;

        // check to see if web app's root folder has an "uploads" folder - if not create it
        _fullPath = Path.Combine(env.WebRootPath, _targetFolder);

        if (!Directory.Exists(_fullPath))
        {
            Directory.CreateDirectory(_fullPath);
        }
    }

    public int Upload(IFormFile file)
    {
        // If no file is found don't do anything
        if (file != null)
        {
            // checking to see what type of file has been uploaded
            string contentType = file.ContentType;

            if ((contentType == "image/png") || (contentType == "image/jpeg") || (contentType == "image/gif"))
            {

                // getting the size of the file
                long size = file.Length;

                if ((size > 0) && (size < UPLOADLIMIT))
                {

                    // grab filename of selected file
                    string filename = Path.GetFileName(file.FileName);

                    // check to make sure filename is under 100 characters
                    if (filename.Length <= 100)
                    {
                        FileStream stream = new FileStream(Path.Combine(_fullPath, filename), FileMode.Create);

                        //Waiting for the file to be written to the server
                        try
                        {
                            file.CopyTo(stream);

                            stream.Close();

                            return AdminViewModel.SUCCESS;
                        }
                        catch
                        {
                            // if error occurs while uploading then return false;
                            stream.Close();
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
        else
        {
            return AdminViewModel.ERROR_NO_FILE;
        }
    }

}