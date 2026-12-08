using Csv;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using System.Text;

namespace MS_WEB.Pages.UpdateHolidays
{
    public partial class UpdateHolidays : ComponentBase
    {
        [Inject]
        public IMsmHolidayCommandService MsmHolidayCommandService { get; set; } = null!;
        [Inject]
        public ILogger<UpdateHolidays> Logger { get; set; } = null!;

        private IBrowserFile? _selectedFile;
        private Queue<string> _messages = new();

        private async Task OnChange(InputFileChangeEventArgs args)
        {
            try
            {
                _selectedFile = args?.File;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task OnClick()
        {
            try
            {
                ShowWorkInProgressMessage();
                await SaveSelectedFileContentsAsync();
                ShowCompleteMessage();
            }
            catch (InvalidDataException ex)
            {
                ShowErrorMessage(ex);
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex);
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async ValueTask SaveSelectedFileContentsAsync()
        {
            using var stream = _selectedFile.OpenReadStream();
            using var streamReader = new StreamReader(stream, Encoding.GetEncoding("sjis"));
            var holidays = new List<MsmHoliday>();
            await foreach (var line in CsvReader.ReadAsync(streamReader))
                holidays.Add(new MsmHoliday(line));

            await MsmHolidayCommandService.SaveAsync(holidays);
        }

        private bool FileIsSelected()
            => _selectedFile is not null;

        private bool FileIsNotSelected()
            => !FileIsSelected();

        private void AddMessage(string message)
        {
            var maxCount = 5;
            if (_messages.Count >= maxCount)
                _messages.Dequeue();
            _messages.Enqueue($"[{DateTime.Now}]{message}");
        }

        private void ShowWorkInProgressMessage()
            => AddMessage("更新中です。");

        private void ShowCompleteMessage()
            => AddMessage("更新完了しました。");

        private void ShowErrorMessage(Exception exception)
            => AddMessage(exception.Message);

    }
}
