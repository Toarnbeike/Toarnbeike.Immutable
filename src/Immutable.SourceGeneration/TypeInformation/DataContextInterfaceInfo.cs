using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace Toarnbeike.Immutable.SourceGeneration.TypeInformation;

internal sealed record DataContextInterfaceInfo : TypeInfo
{
    public ImmutableArray<WriteModelInfo> WriteModels { get; init; }

    private DataContextInterfaceInfo(INamedTypeSymbol symbol) : base(symbol) {}

    public DataContextInterfaceInfo(string name, string @namespace, ImmutableArray<WriteModelInfo> writeModels)
        : base(name, @namespace)
    {
        WriteModels = writeModels;
    }
    
    public static DataContextInterfaceInfo Create(INamedTypeSymbol symbol) => new(symbol);
}