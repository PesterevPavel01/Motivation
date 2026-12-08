namespace Motivation.Contracts.Constants;

public static class ExternalSourceKeys
{
    public const string FacadesResponsible = "facades_responsible";

    public static IReadOnlyList<ExternalSourceOption> All { get; } =
    [
        new(FacadesResponsible, "Ответственные за фасады (Matrix MySQL)")
    ];
}

public sealed record ExternalSourceOption(string Key, string Title);
