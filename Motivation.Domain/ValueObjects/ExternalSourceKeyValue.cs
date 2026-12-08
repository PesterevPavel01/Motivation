using Calabonga.OperationResults;
using Motivation.Domain.Entities.Base;

namespace Motivation.Domain.ValueObjects;

public class ExternalSourceKeyValue : ValueObject
{
    public const int MaxLength = 100;

    private ExternalSourceKeyValue(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static Operation<ExternalSourceKeyValue, string> Create(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return Operation.Error("ExternalSourceKey is null or empty.");

        if (key.Length > MaxLength)
            return Operation.Error("ExternalSourceKey length is greater than Max value.");

        return new ExternalSourceKeyValue(key.Trim());
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
