using System.Data;
using DelSabor.Api.Features.Sales.Pricing.Services;
using DelSabor.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Globalization;

namespace DelSabor.Api.Features.Sales.Folios;

// La abstracción permite probar los flujos sin conectar las pruebas unitarias a la base real.
public interface IFolioService
{
    Task<string> GenerateAsync(string documentType, CancellationToken ct);
}

public sealed class FolioService(DelSaborDbContext db) : IFolioService
{
    public async Task<string> GenerateAsync(string documentType, CancellationToken ct)
    {
        if (documentType is not ("COT" or "PED")) throw new ArgumentOutOfRangeException(nameof(documentType));
        var transaction = db.Database.CurrentTransaction ?? throw new InvalidOperationException("La reserva de folio requiere una transacción activa.");
        var connection = db.Database.GetDbConnection();
        await using var command = connection.CreateCommand();
        command.Transaction = transaction.GetDbTransaction();
        command.CommandText = "venta.usp_ObtenerSiguienteFolio";
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add(new SqlParameter("@TipoDocumento", SqlDbType.Char, 3) { Value = documentType });
        var year = PricingService.Today().Year;
        command.Parameters.Add(new SqlParameter("@Anio", SqlDbType.Int) { Value = year });
        var output = new SqlParameter("@Folio", SqlDbType.NVarChar, 50) { Direction = ParameterDirection.InputOutput, Value = DBNull.Value };
        command.Parameters.Add(output);
        await command.ExecuteNonQueryAsync(ct);
        var folio = output.Value is string value ? value.Trim() : null;
        var prefix = $"{documentType}-{year.ToString(CultureInfo.InvariantCulture)}-";
        if (string.IsNullOrWhiteSpace(folio) || !folio.StartsWith(prefix, StringComparison.Ordinal) || folio.Length < prefix.Length + 4 || folio.AsSpan(prefix.Length).ContainsAnyExceptInRange('0', '9'))
            throw new InvalidOperationException("El procedimiento no devolvió un folio con el formato esperado.");
        return folio;
    }
}
