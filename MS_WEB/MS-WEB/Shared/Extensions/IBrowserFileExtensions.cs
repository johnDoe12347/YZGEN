using Microsoft.AspNetCore.Components.Forms;

namespace MS_WEB.Shared.Extensions
{
    public static class IBrowserFileExtensions
    {
        public static bool IsExcel(this IBrowserFile file)
            => Path.GetExtension(file.Name).ToLower() == ".xlsx";
    }
}
