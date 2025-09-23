using System.Collections.Immutable;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Toarnbeike.Immutable.Abstractions.Models;
using Toarnbeike.Immutable.Abstractions.Persistence;
using Toarnbeike.Immutable.SourceGeneration.Generators;
using Toarnbeike.Immutable.SourceGeneration.TypeInformation;

namespace Toarnbeike.Immutable.SourceGeneration;

/// <summary>
/// Generates a partial implementation of an Entity{TKey},
/// given that the entity contains an [Aggregate] attribute.
/// Provides private constructors and static factory methods. 
/// </summary>
[Generator]
[ExcludeFromCodeCoverage]
public class ToarnbeikeImmutableGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        //if (!Debugger.IsAttached) Debugger.Launch();
        var writeModels = GetWriteModels(context.SyntaxProvider);
        
        var valueObjects = GetValueObjects(context.SyntaxProvider);
        var dataContextsWithWriteModels = GetDataContexts(context.SyntaxProvider, writeModels);

        // WriteModelGenerator
        context.RegisterSourceOutput(writeModels, static (spc, writeModel) =>
            spc.AddSource(WriteModelGenerator.FileName(writeModel!),
                SourceText.From(WriteModelGenerator.Execute(writeModel!), Encoding.UTF8)));
        
        // DataContextGenerator
        context.RegisterSourceOutput(dataContextsWithWriteModels, static (spc, dataContext) =>
            spc.AddSource(DataContextGenerator.FileName(dataContext!),
                SourceText.From(DataContextGenerator.Execute(dataContext!), Encoding.UTF8)));
        
        // ValueObjectGenerator
        context.RegisterSourceOutput(valueObjects, static (spc, valueObject) =>
            spc.AddSource(ValueObjectGenerator.FileName(valueObject!),
                SourceText.From(ValueObjectGenerator.Execute(valueObject!), Encoding.UTF8)));
    }

    private static IncrementalValuesProvider<WriteModelInfo?> GetWriteModels(SyntaxValueProvider syntax) =>
        syntax
            .ForAttributeWithMetadataName(
                typeof(WriteModelAttribute).FullName!,
                predicate: static (node, _) => true,
                transform: (ctx, _) => WriteModelInfo.Create((INamedTypeSymbol)ctx.TargetSymbol))
            .Where(static model => model is not null);
    
    private static IncrementalValuesProvider<DataContextInterfaceInfo?> GetDataContexts(
        SyntaxValueProvider syntax, IncrementalValuesProvider<WriteModelInfo?> writeModels) =>
        syntax
            .ForAttributeWithMetadataName(
                typeof(DataContextAttribute).FullName!,
                predicate: static (node, _) => true,
                transform: (ctx, _) => DataContextInterfaceInfo.Create((INamedTypeSymbol)ctx.TargetSymbol))
            .Where(static dataContext => dataContext is not null)
            .Combine(writeModels.Collect())
            .Select(DataContextInterfaceInfo? (tuple, _) =>
            {
                var (dataContext, modelArray) = tuple;
                ImmutableArray<WriteModelInfo> modelsInNamespace = 
                    [
                        ..modelArray
                            .Where(model => model?.Namespace.StartsWith(dataContext.Namespace) ?? false)
                            .Select(model => model!)
                    ];

                if (modelsInNamespace.Any())
                {
                    return dataContext with {WriteModels = modelsInNamespace};
                }
                
                return null;
            })
            .Where(static dataContext => dataContext is not null);
    
    private static IncrementalValuesProvider<ValueObjectInfo?> GetValueObjects(SyntaxValueProvider syntax) =>
        syntax
            .ForAttributeWithMetadataName(
                typeof(ValueObjectAttribute).FullName!,
                predicate: static (node, _) => true,
                transform: (ctx, _) => ValueObjectInfo.Create((INamedTypeSymbol)ctx.TargetSymbol))
            .Where(static valueObject => valueObject is not null);
    
    private static IncrementalValuesProvider<EntityKeyInfo?> GetEntityKeys(SyntaxValueProvider syntax) =>
        syntax
            .ForAttributeWithMetadataName(
                typeof(ModelKeyAttribute).FullName!,
                predicate: static (node, _) => node is RecordDeclarationSyntax,
                transform: static (ctx, _) => EntityKeyInfo.Create((INamedTypeSymbol)ctx.TargetSymbol))
            .Where(static m => m is not null);
}