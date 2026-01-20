using System.Threading.Tasks;

namespace ChefSim8.Helpers
{
    public static class ExtensionMethods
    {
        public static bool CheckType(this IFormFile file,string type = "image")
        {
            return file.ContentType.Contains(type);
        }

        public static bool CheckSize(this IFormFile file,int mb)
        {
            return file.Length < mb * 1024 * 1024;
        }

        public static async Task<string> FileUploadAsync(this IFormFile file,string folderPath)
        {
            var uniqueFileName = Guid.NewGuid().ToString() + file.FileName;
            var uniqueImagePath=Path.Combine(folderPath,uniqueFileName);
            FileStream stream = new(uniqueImagePath, FileMode.Create);
            await file.CopyToAsync(stream);
            return uniqueFileName;
        } 

        public static void DeletePath(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
