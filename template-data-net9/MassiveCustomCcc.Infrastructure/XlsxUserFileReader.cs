using ClosedXML.Excel;
using MassiveCustomCcc.Domain.Entities;
using MassiveCustomCcc.Domain.Interfaces;

namespace MassiveCustomCcc.Infrastructure
{
    public class XlsxUserFileReader : IUserFileReader
    {
        private readonly string _filePath = @"C:\Users\Mauro\Downloads";
        private readonly string _fileName = "data msivo.xlsx";

        private const string ColName       = "Nombre cliente";
        private const string ColPhone      = "Teléfono móvil";
        private const string ColProcessId  = "Process Id";
        private const string ColCai        = "ID de los recursos en Comarch";
        private const string ColAddress    = "Dirección";
        private const string ColDepartment = "Departamento";
        private const string ColCity       = "Ciudad";
        private const string ColRequest    = "Número de petición";
        private const string ColAtis       = "Número de pedido ATIS";

        public Task<IEnumerable<User>> ReadUsersAsync()
        {
            var fullPath = Path.Combine(_filePath, _fileName);
            var users = new List<User>();

            using var workbook = new XLWorkbook(fullPath);
            var worksheet = workbook.Worksheets.First();
            var usedRange = worksheet.RangeUsed();

            var headerRow = usedRange.Row(1);
            var colIndex = BuildColumnIndex(headerRow);

            foreach (var row in usedRange.RowsUsed().Skip(1))
            {
                users.Add(new User
                {
                    Name      = GetCell(row, colIndex, ColName),
                    Phone     = GetCell(row, colIndex, ColPhone),
                    ProcessId = GetCell(row, colIndex, ColProcessId),
                    Cai       = GetCell(row, colIndex, ColCai),
                    Address   = GetCell(row, colIndex, ColAddress),
                    Deparment = GetCell(row, colIndex, ColDepartment),
                    City      = GetCell(row, colIndex, ColCity),
                    Request   = GetCell(row, colIndex, ColRequest),
                    Atis      = GetCell(row, colIndex, ColAtis),
                });
            }

            return Task.FromResult<IEnumerable<User>>(users);
        }

        private static Dictionary<string, int> BuildColumnIndex(IXLRangeRow headerRow)
        {
            return headerRow.Cells().ToDictionary(
                cell => cell.GetString().Trim(),
                cell => cell.Address.ColumnNumber);
        }

        private static string GetCell(IXLRangeRow row, Dictionary<string, int> colIndex, string header)
        {
            return colIndex.TryGetValue(header, out var colNumber)
                ? row.WorksheetRow().Cell(colNumber).GetString()
                : string.Empty;
        }
    }
}
