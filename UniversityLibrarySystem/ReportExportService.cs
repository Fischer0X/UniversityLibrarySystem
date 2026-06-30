using System.Data;
using System.IO;
using System.Text;
using UniversityLibrarySystem.Validation;

namespace UniversityLibrarySystem.Services
{
    public class ReportExportService
    {
        public ValidationResult ExportToCsv(DataTable table, string filePath)
        {
            ValidationResult result = new ValidationResult();

            if (table == null)
            {
                result.AddError("No report data to export.");
                return result;
            }

            if (table.Rows.Count == 0)
            {
                result.AddError("Report has no rows to export.");
                return result;
            }

            if (string.IsNullOrWhiteSpace(filePath))
            {
                result.AddError("Export file path is required.");
                return result;
            }

            StringBuilder builder = new StringBuilder();

            for (int i = 0; i < table.Columns.Count; i++)
            {
                builder.Append(EscapeCsv(table.Columns[i].ColumnName));

                if (i < table.Columns.Count - 1)
                    builder.Append(",");
            }

            builder.AppendLine();

            foreach (DataRow row in table.Rows)
            {
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    builder.Append(EscapeCsv(row[i].ToString()));

                    if (i < table.Columns.Count - 1)
                        builder.Append(",");
                }

                builder.AppendLine();
            }

            File.WriteAllText(filePath, builder.ToString(), Encoding.UTF8);

            return result;
        }

        private string EscapeCsv(string value)
        {
            if (value == null)
                return string.Empty;

            value = value.Replace("\"", "\"\"");

            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
                return "\"" + value + "\"";

            return value;
        }
    }
}