using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Toarnbeike.Immutable.Abstractions.Persistence;
using Toarnbeike.Immutable.SourceGeneration.Extensions;

namespace Toarnbeike.Immutable.SourceGeneration.TypeInformation;

internal sealed record DataContextInfo : TypeInfo
{
    public ImmutableArray<WriteModelInfo> WriteModels { get; init; }
    public int Version { get; }

    private DataContextInfo(INamedTypeSymbol symbol) : base(symbol)
    {
        Version = symbol.GetAttributeProperty<DataContextAttribute, int>(attr => attr.Version);
    }

    public DataContextInfo(string name, string @namespace, ImmutableArray<WriteModelInfo> writeModels)
        : base(name, @namespace)
    {
        WriteModels = writeModels;
    }
    
    public static DataContextInfo Create(INamedTypeSymbol symbol) => new(symbol);
}