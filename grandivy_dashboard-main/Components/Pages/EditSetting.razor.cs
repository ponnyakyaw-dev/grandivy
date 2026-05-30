using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;

namespace Grandivydashboard.Components.Pages
{
    public partial class EditSetting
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

        [Parameter]
        public Guid Id { get; set; }

        protected bool errorVisible;
        protected Grandivydashboard.Models.App.Setting setting;

        [Inject]
        protected IConfiguration Configuration { get; set; }

        [Inject]
        protected SecurityService Security { get; set; }

        private const string BucketName = "grandivy";
        private IAmazonS3 s3Client;

        protected string logoFileName;
        protected long? logoFileSize;
        protected string logo;

        protected string bannerFileName;
        protected long? bannerFileSize;
        protected string banner;

        protected string bannerFileName2;
        protected long? bannerFileSize2;
        protected string banner2;

        protected string ercQrFileName;
        protected long? ercQrFileSize;
        protected string ercQr;

        protected string trcQrFileName;
        protected long? trcQrFileSize;
        protected string trcQr;

        protected override async Task OnInitializedAsync()
        {
            setting = await lotoService.GetSettingById(Id);
            // Get credentials from configuration
            var accessKey = Configuration["Aws:AccessKey"];
            var secretKey = Configuration["Aws:SecretKey"];
            var region = Configuration["Aws:Region"];

            // Create credentials object
            var credentials = new BasicAWSCredentials(accessKey, secretKey);

            // Create S3 client with credentials
            s3Client = new AmazonS3Client(credentials, Amazon.RegionEndpoint.GetBySystemName(region));
        }

        protected async Task FormSubmit()
        {
            try
            {
                await lotoService.UpdateSetting(Id, setting);
                // DialogService.Close(setting);
                NavigationManager.NavigateTo($"/settings");
            }
            catch (Exception ex)
            {
                errorVisible = true;
            }
        }

        protected async Task CancelButtonClick(MouseEventArgs args)
        {
            // DialogService.Close(null);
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
        private async Task BannerOnChange2(string value, string name)
        {
            Console.WriteLine($"{name} value changed to {value}");

            if (!string.IsNullOrEmpty(value))
            {
                try
                {
                    // Validate file size
                    if (bannerFileSize2 > 5 * 1024 * 1024) // 5MB limit
                    {
                        Console.WriteLine("File size exceeds 5MB limit.");
                        setting.BannerTwo = null;
                        bannerFileName2 = null;
                        return;
                    }

                    // Extract the base64 data
                    if (value.Contains("base64,"))
                    {
                        var base64Data = value.Substring(value.IndexOf("base64,") + 7);
                        var fileBytes = Convert.FromBase64String(base64Data);

                        // Upload to S3
                        setting.BannerTwo = await UploadToS3(fileBytes, bannerFileName2);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing file: {ex.Message}");
                    setting.BannerTwo = null;
                    bannerFileName2 = null;
                }
            }
        }

        private void BannerOnError(UploadErrorEventArgs args, string name)
        {
            Console.WriteLine($"Error uploading file: {args.Message}");
            setting.Banner = null;
            bannerFileName = null;
        }

        private void BannerOnError2(UploadErrorEventArgs args, string name)
        {
            Console.WriteLine($"Error uploading file: {args.Message}");
            setting.BannerTwo = null;
            bannerFileName2 = null;
        }
        private async Task ErcQrOnChange(string value, string name)
        {
            Console.WriteLine($"{name} value changed to {value}");

            if (!string.IsNullOrEmpty(value))
            {
                try
                {
                    // Validate file size
                    if (ercQrFileSize > 5 * 1024 * 1024) // 5MB limit
                    {
                        Console.WriteLine("File size exceeds 5MB limit.");
                        setting.ERCQrCode = null;
                        ercQrFileName = null;
                        return;
                    }

                    // Extract the base64 data
                    if (value.Contains("base64,"))
                    {
                        var base64Data = value.Substring(value.IndexOf("base64,") + 7);
                        var fileBytes = Convert.FromBase64String(base64Data);

                        // Upload to S3
                        setting.ERCQrCode = await UploadToS3(fileBytes, ercQrFileName);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing file: {ex.Message}");
                    setting.ERCQrCode = null;
                    bannerFileName = null;
                }
            }
        }

        private async Task TrcQrOnChange(string value, string name)
        {
            Console.WriteLine($"{name} value changed to {value}");

            if (!string.IsNullOrEmpty(value))
            {
                try
                {
                    // Validate file size
                    if (trcQrFileSize > 5 * 1024 * 1024) // 5MB limit
                    {
                        Console.WriteLine("File size exceeds 5MB limit.");
                        setting.TRCQrCode = null;
                        trcQrFileName = null;
                        return;
                    }

                    // Extract the base64 data
                    if (value.Contains("base64,"))
                    {
                        var base64Data = value.Substring(value.IndexOf("base64,") + 7);
                        var fileBytes = Convert.FromBase64String(base64Data);

                        // Upload to S3
                        setting.TRCQrCode = await UploadToS3(fileBytes, trcQrFileName);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing file: {ex.Message}");
                    setting.TRCQrCode = null;
                    bannerFileName = null;
                }
            }
        }

        private void QrOnError(UploadErrorEventArgs args, string name)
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
    }
}