using System.Linq;
using Microsoft.CodeAnalysis;

namespace VpBridge.SourceGen;

internal static class Extensions
{
    public static AttributeData? FindAttribute(this ISymbol symbol, string displayName)
    {
        return symbol
            .GetAttributes()
            .FirstOrDefault(a => a.AttributeClass?.ToDisplayString() == displayName);
    }

    public static AttributeData? FindReturnAttribute(this IMethodSymbol symbol, string displayName)
    {
        return symbol
            .GetReturnTypeAttributes()
            .FirstOrDefault(a => a.AttributeClass?.ToDisplayString() == displayName);
    }

    public static AttributeData? FindTypeAttribute(this ISymbol symbol, string displayName)
    {
        return symbol switch
        {
            IMethodSymbol m => m.FindReturnAttribute(displayName),
            IParameterSymbol p => p.FindAttribute(displayName),
            _ => null,
        };
    }

    public static ITypeSymbol? GetParameterType(this ISymbol symbol)
    {
        return symbol switch
        {
            IMethodSymbol m => m.ReturnType,
            IParameterSymbol p => p.Type,
            _ => null,
        };
    }
}
