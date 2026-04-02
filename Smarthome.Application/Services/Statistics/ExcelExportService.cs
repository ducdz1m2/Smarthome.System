using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;

namespace Smarthome.Application.Services.Statistics
{
    public interface IExcelExportService
    {
        byte[] CreateStyledReport(string title, Action<ExcelWorksheet, int> dataFillAction);
        void StyleHeader(ExcelRange range);
        void StyleSectionTitle(ExcelRange range);
        void StyleDataCell(ExcelRange range, bool isCurrency = false, bool isNumber = false);
        void StyleTableHeader(ExcelRange range);
        void AddAlternateRowColor(ExcelRange range, int rowIndex);
        void AddTotalRow(ExcelRange range);
    }

    public class ExcelExportService : IExcelExportService
    {
        public byte[] CreateStyledReport(string title, Action<ExcelWorksheet, int> dataFillAction)
        {
            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Báo cáo");
            
            // Set default font
            ws.Cells.Style.Font.Name = "Segoe UI";
            ws.Cells.Style.Font.Size = 11;
            
            // Title row
            ws.Cells[1, 1].Value = title;
            ws.Cells[1, 1].Style.Font.Bold = true;
            ws.Cells[1, 1].Style.Font.Size = 18;
            ws.Cells[1, 1].Style.Font.Color.SetColor(Color.FromArgb(31, 41, 55)); // Dark gray
            
            // Export date
            ws.Cells[2, 1].Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}";
            ws.Cells[2, 1].Style.Font.Italic = true;
            ws.Cells[2, 1].Style.Font.Color.SetColor(Color.Gray);
            
            // Fill data starting from row 4
            dataFillAction(ws, 4);
            
            // Auto fit columns
            ws.Cells.AutoFitColumns();
            
            // Set print area and page setup
            ws.PrinterSettings.PaperSize = ePaperSize.A4;
            ws.PrinterSettings.Orientation = eOrientation.Portrait;
            ws.PrinterSettings.FitToPage = true;
            
            return package.GetAsByteArray();
        }

        public void StyleHeader(ExcelRange range)
        {
            range.Style.Font.Bold = true;
            range.Style.Font.Size = 12;
            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
            range.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(59, 130, 246)); // Blue-500
            range.Style.Font.Color.SetColor(Color.White);
            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
        }

        public void StyleSectionTitle(ExcelRange range)
        {
            range.Style.Font.Bold = true;
            range.Style.Font.Size = 13;
            range.Style.Font.Color.SetColor(Color.FromArgb(37, 99, 235)); // Blue-600
            range.Style.Border.Bottom.Style = ExcelBorderStyle.Medium;
            range.Style.Border.Bottom.Color.SetColor(Color.FromArgb(59, 130, 246));
        }

        public void StyleTableHeader(ExcelRange range)
        {
            range.Style.Font.Bold = true;
            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
            range.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(243, 244, 246)); // Gray-100
            range.Style.Font.Color.SetColor(Color.FromArgb(55, 65, 81)); // Gray-700
            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Top.Color.SetColor(Color.FromArgb(209, 213, 219));
            range.Style.Border.Bottom.Color.SetColor(Color.FromArgb(209, 213, 219));
            range.Style.Border.Left.Color.SetColor(Color.FromArgb(209, 213, 219));
            range.Style.Border.Right.Color.SetColor(Color.FromArgb(209, 213, 219));
        }

        public void StyleDataCell(ExcelRange range, bool isCurrency = false, bool isNumber = false)
        {
            range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Top.Color.SetColor(Color.FromArgb(229, 231, 235));
            range.Style.Border.Bottom.Color.SetColor(Color.FromArgb(229, 231, 235));
            range.Style.Border.Left.Color.SetColor(Color.FromArgb(229, 231, 235));
            range.Style.Border.Right.Color.SetColor(Color.FromArgb(229, 231, 235));
            
            if (isCurrency)
            {
                range.Style.Numberformat.Format = "#,##0\"₫\"";
                range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
            }
            else if (isNumber)
            {
                range.Style.Numberformat.Format = "#,##0";
                range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
            }
            else
            {
                range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            }
            
            range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
        }

        public void AddAlternateRowColor(ExcelRange range, int rowIndex)
        {
            if (rowIndex % 2 == 0)
            {
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(249, 250, 251)); // Gray-50
            }
        }

        public void AddTotalRow(ExcelRange range)
        {
            range.Style.Font.Bold = true;
            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
            range.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(254, 243, 199)); // Amber-100
            range.Style.Border.Top.Style = ExcelBorderStyle.Medium;
            range.Style.Border.Top.Color.SetColor(Color.FromArgb(245, 158, 11));
        }
    }
}
