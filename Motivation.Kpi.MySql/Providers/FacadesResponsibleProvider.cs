using Calabonga.OperationResults;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Motivation.Contracts.Constants;
using Motivation.Contracts.Dto.CalculateDto;
using Motivation.KpiExternalSourceCalculator.Interfaces;
using MySqlConnector;

namespace Motivation.KpiMySqlProviders.Providers;

public sealed class FacadesResponsibleProvider : IExternalKpiDataProvider
{
    private const string ConnectionStringName = "MatrixMySqlConnectionString";
    private readonly IConfiguration _configuration;
    private readonly ILogger<FacadesResponsibleProvider> _logger;
    private readonly Dictionary<string, Dictionary<string, List<double?>>> _dateCache = new(StringComparer.Ordinal);

    public FacadesResponsibleProvider(
        IConfiguration configuration,
        ILogger<FacadesResponsibleProvider> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public string SourceKey => ExternalSourceKeys.FacadesResponsible;

    public async Task<Operation<decimal, string>> GetValueAsync(
        KpiCalculationTask task,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(task.EmployeeFullName))
            return Operation.Error("EmployeeFullName is missing in KpiCalculationTask.");

        if (!task.TargetValidTo.HasValue)
            return Operation.Error("TargetValidTo is missing in KpiCalculationTask.");

        var datePrefix = task.TargetValidTo.Value.ToString("yyyy-MM-dd");
        var loadResult = await LoadDateBatchAsync(datePrefix, cancellationToken);
        if (!loadResult.Ok)
            return Operation.Error(loadResult.Error);

        var managerName = task.EmployeeFullName.Trim();
        if (!loadResult.Result.TryGetValue(managerName, out var values) || values.Count == 0)
        {
            _logger.LogWarning(
                "No records found in matrix.facades_responsible for manager '{Manager}' and date '{Date}'.",
                managerName,
                datePrefix);
            return Operation.Error($"No external data found for '{managerName}' on {datePrefix}.");
        }

        if (values.Count > 1)
        {
            _logger.LogWarning(
                "Multiple ({Count}) records found in matrix.facades_responsible for manager '{Manager}' and date '{Date}'. Taking first value.",
                values.Count,
                managerName,
                datePrefix);
        }

        var rawValue = values[0];
        if (!rawValue.HasValue)
        {
            _logger.LogWarning(
                "Null value in matrix.facades_responsible for manager '{Manager}' and date '{Date}'. Treating as 0.",
                managerName,
                datePrefix);
            return 0m;
        }

        return Convert.ToDecimal(rawValue.Value);
    }

    private async Task<Operation<Dictionary<string, List<double?>>, string>> LoadDateBatchAsync(
        string datePrefix,
        CancellationToken cancellationToken)
    {
        if (_dateCache.TryGetValue(datePrefix, out var cached))
            return cached;

        var connectionString = _configuration.GetConnectionString(ConnectionStringName);
        if (string.IsNullOrWhiteSpace(connectionString))
            return Operation.Error($"Connection string '{ConnectionStringName}' is not configured.");

        try
        {
            var batch = new Dictionary<string, List<double?>>(StringComparer.OrdinalIgnoreCase);

            await using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);

            const string sql = """
                SELECT manager, value
                FROM matrix.facades_responsible
                WHERE date_order LIKE CONCAT(@datePrefix, '%')
                ORDER BY id
                """;

            await using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@datePrefix", datePrefix);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                var manager = reader.IsDBNull(0) ? null : reader.GetString(0).Trim();
                if (string.IsNullOrWhiteSpace(manager))
                    continue;

                double? val = reader.IsDBNull(1) ? null : reader.GetDouble(1);

                if (!batch.TryGetValue(manager, out var list))
                {
                    list = [];
                    batch[manager] = list;
                }
                list.Add(val);
            }

            _dateCache[datePrefix] = batch;
            return batch;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to query matrix.facades_responsible for date '{Date}'.", datePrefix);
            return Operation.Error($"MySQL query error: {ex.Message}");
        }
    }
}
