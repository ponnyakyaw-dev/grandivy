using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using Grandivydashboard.Models.App;
using Amazon.S3;
using Amazon.Runtime;
using Amazon.S3.Model;

namespace Grandivydashboard.Components.Pages
{
    public partial class EditGame
    {
        [Inject]
        protected IJSRuntime JSRuntime { get; set; }

        [Inject]
        protected NavigationManager NavigationManager { get; set; }

        [Inject]
        protected DialogService DialogService { get; set; }

        [Inject]
        protected TooltipService TooltipService { get; set; }

        [Inject]
        protected ContextMenuService ContextMenuService { get; set; }

        [Inject]
        protected NotificationService NotificationService { get; set; }
        [Inject]
        public AppDbService lotoService { get; set; }

        [Inject]
        protected IConfiguration Configuration { get; set; }

        [Parameter]
        public Guid Id { get; set; }

        protected override async Task OnInitializedAsync()
        {
            game = await lotoService.GetGameById(Id);

            // Get credentials from configuration
            var accessKey = Configuration["Aws:AccessKey"];
            var secretKey = Configuration["Aws:SecretKey"];
            var region = Configuration["Aws:Region"];

            // Create credentials object
            var credentials = new BasicAWSCredentials(accessKey, secretKey);

            // Create S3 client with credentials
            s3Client = new AmazonS3Client(credentials, Amazon.RegionEndpoint.GetBySystemName(region));
        }
        protected bool errorVisible;
        protected Grandivydashboard.Models.App.Game game;
        protected GameType selectedGameType { get; set; }
        protected GameStatus selectedGameStatus { get; set; }

        [Inject]
        protected SecurityService Security { get; set; }
        protected string fileName;
        protected long? fileSize;
        private const string BucketName = "grandivy";
        private IAmazonS3 s3Client;
        protected string image;

        private async Task OnChange(string value, string name)
        {
            Console.WriteLine($"{name} value changed to {value}");

            if (!string.IsNullOrEmpty(value))
            {
                try
                {
                    // Validate file size
                    if (fileSize > 5 * 1024 * 1024) // 5MB limit
                    {
                        Console.WriteLine("File size exceeds 5MB limit.");
                        game.Image = null;
                        fileName = null;
                        return;
                    }

                    // Extract the base64 data
                    if (value.Contains("base64,"))
                    {
                        var base64Data = value.Substring(value.IndexOf("base64,") + 7);
                        var fileBytes = Convert.FromBase64String(base64Data);

                        // Upload to S3
                        game.Image = await UploadToS3(fileBytes, fileName);
                    }
                }
                catch (Exception ex)
                {
                    // Console.WriteLine($"Error processing file: {ex.Message}");
                    game.Image = null;
                    fileName = null;
                }
            }
        }

        private void OnError(UploadErrorEventArgs args, string name)
        {
            // Console.WriteLine($"Error uploading file: {args.Message}");
            game.Image = null;
            fileName = null;
        }

        private async Task<string> UploadToS3(byte[] fileBytes, string fileName)
        {
            try
            {
                // Generate a unique file name
                var fileExtension = Path.GetExtension(fileName);
                var uniqueFileName = $"cms/{Guid.NewGuid()}{fileExtension}";

                // Prepare the upload request
                var putRequest = new PutObjectRequest
                {
                    BucketName = BucketName,
                    Key = uniqueFileName,
                    InputStream = new MemoryStream(fileBytes),
                    ContentType = GetContentType(fileExtension)
                };

                // Upload to S3
                await s3Client.PutObjectAsync(putRequest);

                // Return the S3 URL
                return $"https://{BucketName}.s3.amazonaws.com/{uniqueFileName}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error uploading to S3: {ex.Message}");
                throw;
            }
        }

        private string GetContentType(string fileExtension)
        {
            return fileExtension.ToLower() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                _ => "application/octet-stream"
            };
        }

        protected async Task FormSubmit()
        {
            try
            {
                game.Status = selectedGameStatus;
                game.GameType = selectedGameType;
                await lotoService.UpdateGame(Id, game);
                // DialogService.Close(game);
                NavigationManager.NavigateTo("/games");
            }
            catch (Exception ex)
            {
                errorVisible = true;
            }
        }

        protected async Task CancelButtonClick(MouseEventArgs args)
        {
            // DialogService.Close(null);
            NavigationManager.NavigateTo($"games");
        }
    }
}