using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;

namespace BOQExporter
{
    public static class ExcelBOQWriter
    {
        // <summary>
        /// Converts an Excel cell address  to row and column numbers.
        /// </summary>
        private static (int Row, int Col) GetRowColFromAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Cell address is empty.");

            int row = 0, col = 0, i = 0;
            while (i < address.Length && char.IsLetter(address[i]))
            {
                col = col * 26 + (char.ToUpper(address[i]) - 'A' + 1);
                i++;
            }

            if (i >= address.Length || !int.TryParse(address.Substring(i), out row))
                throw new ArgumentException($"Invalid cell address: {address}");

            return (row, col);
        }

        /// <summary>
        /// Writes project information and quantities to an Excel BOQ file based on a template.
        /// </summary>
        /// <param name="templatePath">Path to the Excel template.</param>
        /// <param name="project">Project information including export path and logo.</param>
        /// <param name="quantities">Dictionary of BOQ quantities keyed by MasterFormat code.</param>
        public static void WriteQuantities(string templatePath, ProjectInfo project, Dictionary<string, double> quantities)
        {
            FileInfo templateFile = new FileInfo(templatePath);
            FileInfo exportFile = new FileInfo(project.ExportPath);

            if (!templateFile.Exists)
                throw new FileNotFoundException("Excel template not found.", templatePath);

            using (ExcelPackage package = new ExcelPackage(templateFile))
            {
                // Get or create BOQ worksheet
                ExcelWorksheet ws = package.Workbook.Worksheets["BOQ"] ?? package.Workbook.Worksheets.Add("BOQ");

                // Fill project header information
                ws.Cells["B1"].Value = project.Name;
                ws.Cells["B2"].Value = project.Owner;
                ws.Cells["B3"].Value = project.Consultant;
                ws.Cells["B4"].Value = project.Contractor;
                ws.Cells["B5"].Value = project.Revision;
                ws.Cells["B6"].Value = project.Date.ToShortDateString();

                if (!string.IsNullOrEmpty(project.LogoPath) && File.Exists(project.LogoPath))
                {
                    using (var fs = new FileStream(project.LogoPath, FileMode.Open, FileAccess.Read))
                    using (var img = Image.FromStream(fs))
                    {
                        var logo = ws.Drawings.AddPicture("Logo_" + Guid.NewGuid().ToString("N"), img);
                        logo.EditAs = eEditAs.OneCell;

                        // Anchor to cell C1 (zero-based: row 0, column 2)
                        logo.SetPosition(0, 0, 2, 0);

                        // Calculate width based on columns C + D
                        double totalColumnWidth = ws.Column(3).Width + ws.Column(4).Width; // 1-based index
                        int pixelWidth = (int)(totalColumnWidth * 7.5); // approximate conversion: 1 Excel unit ≈ 7.5 px
                        int pixelHeight = 80; // adjust height as needed

                        logo.SetSize(pixelWidth, pixelHeight);
                    }
                }

                if (!string.IsNullOrEmpty(project.LogoPath) && File.Exists(project.LogoPath))
                {
                    using (var fs = new FileStream(project.LogoPath, FileMode.Open, FileAccess.Read))
                    using (var img = Image.FromStream(fs))
                    {
                        var logo = ws.Drawings.AddPicture("Logo_" + Guid.NewGuid().ToString("N"), img);
                        logo.EditAs = eEditAs.OneCell;

                        // Anchor to cell C1 (zero-based: row 0, column 2)
                        logo.SetPosition(0, 0, 2, 0);

                        // Calculate width based on columns C + D
                        double totalColumnWidth = ws.Column(3).Width + ws.Column(4).Width; // 1-based index
                        int pixelWidth = (int)(totalColumnWidth * 7.5); // approximate conversion: 1 Excel unit ≈ 7.5 px
                        int pixelHeight = 80; // adjust height as needed

                        logo.SetSize(pixelWidth, pixelHeight);
                    }
                }

                // Map MasterFormat codes to Excel cells
                var quantityCells = new Dictionary<string, string>
                {
                    { "03 21 01", "D11" }, // Rebar
                    { "03 31 01", "D14" }, // Foundation
                    { "03 31 02", "D15" }, // Footings
                    { "03 31 03", "D16" }, // Columns
                    { "03 31 04", "D17" }, // Slabs
                    { "05 12 01", "D20" }, // Steel Columns
                    { "05 12 02", "D21" }, // Steel Framing
                };

                // Write quantities to corresponding cells, defaulting to 0 if missing
                foreach (var kvp in quantityCells)
                {
                    double value = quantities.ContainsKey(kvp.Key) ? quantities[kvp.Key] : 0;
                    var (row, col) = GetRowColFromAddress(kvp.Value);
                    ws.Cells[row, col].Value = value;
                } 
                // Delete existing export file if present
                if (exportFile.Exists)
                    exportFile.Delete();
                // Save new Excel file
                package.SaveAs(exportFile);
            }

            // Open exported file automatically
            Process.Start(new ProcessStartInfo
            {
                FileName = exportFile.FullName,
                UseShellExecute = true
            });
        }
    }
}
