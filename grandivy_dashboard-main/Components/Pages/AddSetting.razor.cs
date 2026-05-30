using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;

namespace Grandivydashboard.Components.Pages
{
    public partial class AddSetting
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
        protected IConfiguration Configuration { get; set; }
        [Inject]
        public AppDbService lotoService { get; set; }
        private const string BucketName = "loto-images";
        private IAmazonS3 s3Client;

        protected override async Task OnInitializedAsync()
        {
            setting = new Grandivydashboard.Models.App.Setting();
            // // Get credentials from configuration
            // var accessKey = Configuration["Aws:AccessKey"];
            // var secretKey = Configuration["Aws:SecretKey"];
            // var region = Configuration["Aws:Region"];

            // // Create credentials object
            // var credentials = new BasicAWSCredentials(accessKey, secretKey);

            // // Create S3 client with credentials
            // s3Client = new AmazonS3Client(credentials, Amazon.RegionEndpoint.GetBySystemName(region));
        }
        protected bool errorVisible;
        protected Grandivydashboard.Models.App.Setting setting;
        protected string logoFileName;
        protected long? logoFileSize;
        protected string logo;
        protected string bannerFileName;
        protected long? bannerFileSize;
        protected string banner;
        [Inject]
        protected SecurityService Security { get; set; }

        protected async Task FormSubmit()
        {
            try
            {
                await lotoService.CreateSetting(setting);
                NavigationManager.NavigateTo($"/settings");
            }
            catch (Exception ex)
            {
                errorVisible = true;
            }
        }

        protected async Task CancelButtonClick(MouseEventArgs args)
        {
            NavigationManager.NavigateTo($"/settings");
        }
        private async Task LogoOnChange(string value, string name)
        {
            Console.WriteLine($"{name} value changed to {value}");

            if (!string.IsNullOrEmpty(value))
            {
                try
                {
                    // Validate file size
                    if (logoFileSize > 5 * 1024 * 1024) // 5MB limit
                    {
                        Console.WriteLine("File size exceeds 5MB limit.");
                        setting.Logo = null;
                        logoFileName = null;
                        return;
                    }

                    // Extract the base64 data
                    if (value.Contains("base64,"))
                    {
                        var base64Data = value.Substring(value.IndexOf("base64,") + 7);
                        var fileBytes = Convert.FromBase64String(base64Data);

                        // Upload to S3
                        setting.Logo = await UploadToS3(fileBytes, logoFileName);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing file: {ex.Message}");
                    setting.Logo = null;
                    logoFileName = null;
                }
            }
        }

        private void LogoOnError(UploadErrorEventArgs args, string name)
        {
            Console.WriteLine($"Error uploading file: {args.Message}");
            setting.Logo = null;
            logoFileName = null;
        }

        private async Task BannerOnChange(string value, string name)
        {
            Console.WriteLine($"{name} value changed to {value}");

            if (!string.IsNullOrEmpty(value))
            {
                try
                {
                    // Validate file size
                    if (bannerFileSize > 5 * 1024 * 1024) // 5MB limit
                    {
                        Console.WriteLine("File size exceeds 5MB limit.");
                        setting.Banner = null;
                        bannerFileName = null;
                        return;
                    }

                    // Extract the base64 data
                    if (value.Contains("base64,"))
                    {
                        var base64Data = value.Substring(value.IndexOf("base64,") + 7);
                        var fileBytes = Convert.FromBase64String(base64Data);

                        // Upload to S3
                        setting.Banner = await UploadToS3(fileBytes, bannerFileName);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing file: {ex.Message}");
                    setting.Banner = null;
                    bannerFileName = null;
                }
            }
        }

        private void BannerOnError(UploadErrorEventArgs args, string name)
        {
            Console.WriteLine($"Error uploading file: {args.Message}");
            setting.Banner = null;
            bannerFileName = null;
        }

        private async Task<string> UploadToS3(byte[] fileBytes, string fileName)
        {
            try
            {
                // Generate a unique file name
                var fileExtension = Path.GetExtension(fileName);
                var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";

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
    }
}