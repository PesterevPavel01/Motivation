using Calabonga.OperationResults;
using Motivation.AnalyticsCore.Domain.ValueObjects;

namespace Motivation.AnalyticsCore.Application.Services.Helpers;

public static class CodeValueHelper
{
    public static Operation<CodeValue[], string> CreateDistinct(IEnumerable<string> rawCodes)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var result = new List<CodeValue>();

        foreach (var rawCode in rawCodes)
        {
            if (!seen.Add(rawCode ?? string.Empty))
            {
                continue;
            }

            var codeResult = CodeValue.Create(rawCode!);
            if (!codeResult.Ok)
            {
                return Operation.Error(codeResult.Error);
            }

            result.Add(codeResult.Result);
        }

        return result.ToArray();
    }
}