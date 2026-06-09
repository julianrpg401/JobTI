using Microsoft.Extensions.Configuration;

namespace WebAppRazor.Extensions
{
    public static class StoragePathResolver
    {
        public static string GetUploadsRoot(IConfiguration configuration)
        {
            var configured = configuration["Storage:UploadsRootPath"];
            if (!string.IsNullOrWhiteSpace(configured))
            {
                return configured;
            }

            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "JobTI",
                "uploads");
        }
    }
}
