namespace Adita.Varesma.Application.Abstractions.Documents;

public interface ISpreadsheetExporter
{
    #region Methods

    byte[] ExportToExcel<T>(
        IEnumerable<T> data,
        string sheetName = "Sheet1");

    byte[] ExportToCsv<T>(
        IEnumerable<T> data);

    #endregion Methods
}