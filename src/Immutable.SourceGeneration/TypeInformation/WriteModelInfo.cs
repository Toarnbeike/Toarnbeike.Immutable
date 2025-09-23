using Microsoft.CodeAnalysis;
using Toarnbeike.Immutable.Abstractions.Models;
using Toarnbeike.Immutable.SourceGeneration.Extensions;

namespace Toarnbeike.Immutable.SourceGeneration.TypeInformation;

internal record WriteModelInfo : TypeInfo
{
    public string PluralName { get; }
    public bool IsAbstract { get; }
    public EntityKeyInfo EntityKeyInfo { get; }
    public IReadOnlyList<PropertyInfo> Properties { get; }
    
    private WriteModelInfo(INamedTypeSymbol typeSymbol, EntityKeyInfo entityKeyInfo) : base(typeSymbol)
    {
        Name = typeSymbol.Name;
        Namespace = typeSymbol.ContainingNamespace!.ToDisplayString();
        PluralName = GetPluralName(typeSymbol);
        IsAbstract = typeSymbol is { IsAbstract: true, IsSealed: false }; // isSealed filters abstract classes out.
        Properties = typeSymbol.GetOrderedProperties();
        EntityKeyInfo = entityKeyInfo;
    }

    public WriteModelInfo(string name, string @namespace, EntityKeyInfo entityKeyInfo, string? pluralName = null, 
        params IReadOnlyList<PropertyInfo> properties) : base(name, @namespace)
    {
        PluralName = pluralName ?? name + "s";
        EntityKeyInfo = entityKeyInfo;
        Properties = properties;
    }
    
    /// <summary>
    /// Tries to create a new WriteModelInfo from an INamedTypeSymbol.
    /// Will work only if a couple of checks are passed:
    /// - Implements IWriteModel{TKey}
    /// - TKey can be converted into an EntityKeyInfo
    /// - Has proper namespace
    /// </summary>
    /// <returns>A new instance of the AggregateInfo if the typeSymbol is valid, otherwise null.</returns>
    public static WriteModelInfo? Create(INamedTypeSymbol typeSymbol)
    {
        var baseTypes = typeSymbol.AllInterfaces;
        var hasNameSpace = typeSymbol.ContainingNamespace is not null && !typeSymbol.ContainingNamespace.IsGlobalNamespace;
        
        var entityInterface = baseTypes.FirstOrDefault(i => i.Name == "IWriteModel" && i.TypeArguments.Length == 1);
        var hasEntity = entityInterface is not null;
        var keyInfo = entityInterface?.TypeArguments[0] is INamedTypeSymbol keyType 
            ? EntityKeyInfo.Create(keyType) 
            : null;
        
        return hasEntity && hasNameSpace && keyInfo is not null
            ? new WriteModelInfo(typeSymbol, keyInfo) 
            : null;
    }

    private static string GetPluralName(INamedTypeSymbol typeSymbol) =>
        typeSymbol.GetAttributeProperty<WriteModelAttribute, string?>(attr => attr.PluralName) ??
            typeSymbol.Name + "s";
}