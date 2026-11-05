using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;

namespace VpBridge.SourceGen;

partial class ComInterfaceGenerator : IIncrementalGenerator
{
    private static readonly InputTypeInfo BoolInfo = new("bool", "bool", RefKind.None, SpecialTypeKind.Bool);
    private static readonly InputTypeInfo ByteInfo = new("byte", "byte", RefKind.None);
    private static readonly InputTypeInfo IntInfo = new("int", "int", RefKind.None);
    private static readonly InputTypeInfo NIntInfo = new("nint", "nint", RefKind.None);
    private static readonly InputTypeInfo HResultInfo = new("VpBridge.HResult", "VpBridge.HResult", RefKind.None, SpecialTypeKind.HResult);
    private static readonly InputTypeInfo StringInfo = new("string?", "string?", RefKind.None, SpecialTypeKind.String);
    private static readonly InputTypeInfo CharPointerInfo = new("char*", "char*", RefKind.None);
    private static readonly InputMarshallerInfo BoolMarshaller = new(
                BoolMarshallerName,
                BoolInfo,
                ByteInfo,
                null,
                new("ToNative"),
                new("ToNative"),
                new("ToManaged"),
                new("ToManaged"),
                null,
                null);
    private static readonly InputMarshallerInfo UnicodeMarshaller = new(
            UnicodeMarshallerName,
            StringInfo,
            CharPointerInfo,
            null,
            null,
            new("ToNativeOut", MarshalMethodFlags.UseWrapper),
            new("ToManaged"),
            new("ToManaged"),
            null,
            null);

    private record class InputInfo(
        string Namespace,
        string TypeName,
        string? BaseTypeNamespace,
        string? BaseTypeName,
        bool GeneratesStruct,
        EquatableArray<InputMethodInfo> Methods,
        Guid Guid,
        EquatableArray<DiagnosticInfo> Diagnostics
        );

    private record class InputMethodInfo(
        string Name,
        bool CustomMarshal,
        InputTypeInfo ReturnManagedType,
        InputTypeInfo ReturnNativeType,
        InputMarshallerInfo? ReturnMarshaller,
        EquatableArray<InputParameterInfo> Parameters
        )
    {
        public bool HasReturnType => ReturnManagedType.ParameterString != "void";
        public bool HasOutConversion => Parameters.Any(parameter =>
            parameter is { Marshaller.ManagedOut: { }, ManagedType.RefKind: RefKind.Ref or RefKind.Out });
        public IEnumerable<InputParameterInfo> OutParameters => Parameters.Where(parameter =>
            parameter.ManagedType.RefKind == RefKind.Out);
    }

    private record class InputParameterInfo(
        string Name,
        InputTypeInfo ManagedType,
        InputTypeInfo NativeType,
        InputTypeInfo? CountType,
        string? CountName,
        bool CountFront,
        InputMarshallerInfo? Marshaller
        )
    {
        public bool HasCustomMarshalling =>
            ManagedType.RefKind != RefKind.None ||
            Marshaller is { };
    }

    private record class InputTypeInfo(
        string ParameterString,
        string FullName,
        RefKind RefKind,
        SpecialTypeKind Kind = SpecialTypeKind.None,
        TypeFlags Flags = TypeFlags.None
        )
    {
        public bool IsPinnable => Kind is SpecialTypeKind.String or SpecialTypeKind.Span or SpecialTypeKind.ReadOnlySpan;
        public bool IsDisposable => Flags.HasFlag(TypeFlags.Disposable);
        public bool IsNonNullableReference => Flags.HasFlag(TypeFlags.NonNullableReference);
        public bool IsPointer => FullName.EndsWith("*");
        public string Bang => IsNonNullableReference ? "!" : "";
    }

    private enum SpecialTypeKind
    {
        None,
        Bool,
        String,
        HResult,
        Span,
        ReadOnlySpan,
    }

    [Flags]
    private enum TypeFlags
    {
        None = 0,
        Disposable = 1,
        NonNullableReference = 2,
    }

    private record InputMarshallerInfo(
            string FullName,
            InputTypeInfo ManagedType,
            InputTypeInfo NativeType,
            InputTypeInfo? CountType,
            InputMarshalMethodInfo? NativeIn,
            InputMarshalMethodInfo? NativeOut,
            InputMarshalMethodInfo? ManagedIn,
            InputMarshalMethodInfo? ManagedOut,
            InputMarshalMethodInfo? ReleaseNative,
            InputMarshalMethodInfo? NativeCount);

    private record InputMarshalMethodInfo(
        string Name,
        MarshalMethodFlags Flags = MarshalMethodFlags.None)
    {
        public bool IsDisposable => Flags.HasFlag(MarshalMethodFlags.Disposable);
        public bool UseBuffer => Flags.HasFlag(MarshalMethodFlags.UseBuffer);
        public bool UseWrapper => Flags.HasFlag(MarshalMethodFlags.UseWrapper);
        public string AdditionalArguments =>
            (UseWrapper ? ", self.GetManagedWrapper()" : "") +
            (UseBuffer ? ", stackalloc byte[256]" : "");
    }

    [Flags]
    private enum MarshalMethodFlags
    {
        None = 0,
        Disposable = 1,
        UseBuffer = 2,
        UseWrapper = 4,
    }

    private static InputInfo GetInputInfo(GeneratorAttributeSyntaxContext context, CancellationToken ct)
    {
        var symbol = (INamedTypeSymbol)context.TargetSymbol;
        var diagnostics = new List<DiagnosticInfo>();
        var interfaceLocation = symbol.Locations.FirstOrDefault(l => l.SourceTree == context.TargetNode.SyntaxTree);

        if (symbol.TypeKind != TypeKind.Interface ||
            symbol.IsGenericType ||
            symbol.ContainingType is not null ||
            symbol.ContainingNamespace.IsGlobalNamespace)
        {
            AddDiagnostic(diagnostics, InvalidDeclarationRule, interfaceLocation, symbol.Name);
        }

        var guid = default(Guid);
        var attribute = symbol.FindAttribute(GuidAttributeName);
        if (attribute is null)
        {
            AddDiagnostic(diagnostics, MissingGuidRule, interfaceLocation, symbol.Name);
        }
        else
        {
            var guidString = attribute.ConstructorArguments.FirstOrDefault().Value as string;
            if (!Guid.TryParse(guidString, out guid))
            {
                var attributeLocation = attribute.ApplicationSyntaxReference?.GetSyntax(ct).GetLocation() ?? interfaceLocation;
                AddDiagnostic(diagnostics, InvalidGuidRule, attributeLocation, symbol.Name, guidString ?? "null");
            }
        }

        var baseInterface = symbol.Interfaces.Length == 1 ? symbol.Interfaces[0] : null;
        if (baseInterface is null || !IsComInterface(baseInterface))
        {
            AddDiagnostic(diagnostics, InvalidBaseInterfaceRule, interfaceLocation, symbol.Name);
        }

        // 生成対象は、名前が重複しない抽象インスタンスメソッドのみ
        var members = symbol.GetMembers();
        var methodNameCounts = members
            .OfType<IMethodSymbol>()
            .Where(m => m.MethodKind == MethodKind.Ordinary)
            .GroupBy(m => m.Name)
            .ToDictionary(g => g.Key, g => g.Count());
        var methods = new List<IMethodSymbol>();
        foreach (var member in members)
        {
            switch (member)
            {
                case IMethodSymbol { AssociatedSymbol: not null }:
                    // プロパティ・イベントのアクセサーは、プロパティ・イベント自体で報告する
                    continue;

                case IMethodSymbol { MethodKind: MethodKind.Ordinary, IsStatic: false, IsAbstract: true } method
                    when methodNameCounts[method.Name] == 1:
                    methods.Add(method);
                    break;

                default:
                    AddDiagnostic(diagnostics, UnsupportedMemberRule, member.Locations.FirstOrDefault(), member.Name);
                    break;
            }
        }

        var @namespace = symbol.ContainingNamespace.ToDisplayString();
        var typeInfoCache = new Dictionary<string, InputTypeInfo>()
        {
            ["bool"] = BoolInfo,
            ["byte"] = ByteInfo,
            ["int"] = IntInfo,
            ["string?"] = StringInfo,
            ["char*"] = CharPointerInfo,
            ["VpBridge.HResult"] = HResultInfo,
        };
        var marshallerInfoCache = new Dictionary<string, InputMarshallerInfo>()
        {
            [BoolMarshallerName] = BoolMarshaller,
            [UnicodeMarshallerName] = UnicodeMarshaller,
        };

        // ジェネレータの発動条件なので、必ず存在する
        var fcomAttr = symbol.FindAttribute(FullAttributeName)!;
        var generatesStruct = fcomAttr.ConstructorArguments.Length > 0 &&
            (fcomAttr.ConstructorArguments[0].Value as bool? ?? false);

        return new InputInfo(
            Namespace: @namespace,
            TypeName: symbol.Name,
            BaseTypeNamespace: baseInterface?.ContainingNamespace.ToDisplayString() switch
            {
                "VpBridge.Interop" => null,
                var ns when ns == @namespace => null,
                var ns => ns + ".",
            },
            BaseTypeName: baseInterface?.Name,
            GeneratesStruct: generatesStruct,
            Methods: [.. methods.Select(m => GetMethodInfo(m, diagnostics, typeInfoCache, marshallerInfoCache))],
            Guid: guid,
            Diagnostics: [.. diagnostics]
            );
    }

    private static InputMethodInfo GetMethodInfo(
        IMethodSymbol m,
        List<DiagnosticInfo> diagnostics,
        Dictionary<string, InputTypeInfo> typeInfoCache,
        Dictionary<string, InputMarshallerInfo> marshallerInfoCache)
    {
        var methodLocation = m.Locations.FirstOrDefault();
        if (m.IsGenericMethod)
        {
            AddDiagnostic(diagnostics, UnsupportedMethodRule, methodLocation, m.Name, "ジェネリックメソッドは使用できません");
        }

        if (m.ReturnsByRef || m.ReturnsByRefReadonly)
        {
            AddDiagnostic(diagnostics, UnsupportedMethodRule, methodLocation, m.Name, "ref 戻り値は使用できません");
        }

        var returnManagedType = GetTypeInfo(m.ReturnType, m.RefKind);
        var (returnMarshaller, _, _) = GetMarshallerInfo(m, returnManagedType, marshallerInfoCache);
        ValidateMarshalling(diagnostics, m, $"メソッド '{m.Name}' の戻り値", m.ReturnType, returnManagedType, returnMarshaller, isReturn: true);

        return new InputMethodInfo(
            m.Name,
            m.FindAttribute(CustomMarshalAttributeName) is { },
            returnManagedType,
            GetNativeType(returnManagedType, returnMarshaller, typeInfoCache),
            returnMarshaller,
            [.. m.Parameters
                .Select(p =>
                {
                    if (p.RefKind is not (RefKind.None or RefKind.In or RefKind.Ref or RefKind.Out))
                    {
                        AddDiagnostic(diagnostics, UnsupportedMethodRule, p.Locations.FirstOrDefault(), m.Name,
                            $"引数 '{p.Name}' の修飾子 '{p.RefKind}' は使用できません");
                    }

                    var managedType = GetTypeInfo(p.Type, p.RefKind);
                    var (marshaller, countName, countFront) = GetMarshallerInfo(p, managedType, marshallerInfoCache);
                    var countType = GetCountType(managedType, marshaller, typeInfoCache);
                    ValidateMarshalling(diagnostics, p, $"メソッド '{m.Name}' の引数 '{p.Name}'", p.Type, managedType, marshaller, isReturn: false);
                    return new InputParameterInfo(
                        p.Name,
                        managedType,
                        GetNativeType(managedType, marshaller, typeInfoCache),
                        countType,
                        countType is null ? null : (countName ?? p.Name + "Count"),
                        countFront,
                        marshaller);
                }),
            ]);
    }

    private static bool IsComInterface(ITypeSymbol type) =>
        type is { Name: "IUnknown", ContainingNamespace.Name: "VpBridge" } ||
        type.FindAttribute(FullAttributeName) is not null;

    private static InputTypeInfo GetTypeInfo(ITypeSymbol symbol, RefKind refKind)
    {
        var typeName = symbol.ToDisplayString();
        var kind = symbol switch
        {
            { SpecialType: SpecialType.System_Boolean } => SpecialTypeKind.Bool,
            { SpecialType: SpecialType.System_String } => SpecialTypeKind.String,
            { Name: "HResult", ContainingNamespace.Name: "VpBridge" } => SpecialTypeKind.HResult,
            { Name: "Span", ContainingNamespace.Name: "System" } => SpecialTypeKind.Span,
            { Name: "ReadOnlySpan", ContainingNamespace.Name: "System" } => SpecialTypeKind.ReadOnlySpan,
            _ => SpecialTypeKind.None,
        };

        var flags = TypeFlags.None;
        if (!symbol.IsRefLikeType &&
            (symbol.SpecialType == SpecialType.System_IDisposable ||
             symbol.AllInterfaces.Any(i => i.SpecialType == SpecialType.System_IDisposable)))
        {
            flags |= TypeFlags.Disposable;
        }

        if (symbol.IsReferenceType && symbol.NullableAnnotation == NullableAnnotation.NotAnnotated)
        {
            flags |= TypeFlags.NonNullableReference;
        }

        return new(GetParameterString(typeName, refKind), typeName, refKind, kind, flags);
    }

    private static InputTypeInfo GetTypeInfo(string typeName, RefKind refKind, Dictionary<string, InputTypeInfo> cache)
    {
        var parameterString = GetParameterString(typeName, refKind);

        if (!cache.TryGetValue(parameterString, out var typeInfo))
        {
            typeInfo = new(parameterString, typeName, refKind);
            cache.Add(parameterString, typeInfo);
        }

        return typeInfo;
    }

    private static string GetParameterString(string typeName, RefKind refKind) => refKind switch
    {
        RefKind.In => "in " + typeName,
        RefKind.Out => "out " + typeName,
        RefKind.Ref => "ref " + typeName,
        _ => typeName,
    };

    private static (InputMarshallerInfo? marshaller, string? countName, bool countFront) GetMarshallerInfo(
        ISymbol symbol, InputTypeInfo managedType, Dictionary<string, InputMarshallerInfo> cache)
    {
        var attr = symbol.FindTypeAttribute(MarshalByAttributeName);

        if (attr is null || attr.ConstructorArguments[0].Value is not INamedTypeSymbol marshallerSymbol)
        {
            if (symbol.GetParameterType() is INamedTypeSymbol type)
            {
                // パラメータまたは戻り値の型が COM インターフェイスの場合
                if (IsComInterface(type))
                {
                    var fullName = type.ToDisplayString();
                    var marshallerName = $"ComObjectMarshaller<{fullName}>";
                    if (!cache.TryGetValue(marshallerName, out var marshallerInfo))
                    {
                        marshallerInfo = new("ComObjectMarshaller", managedType, NIntInfo, null,
                            new("ToNativeIn", MarshalMethodFlags.Disposable),
                            null,
                            new($"ToManagedIn<{fullName.TrimEnd('?')}>", MarshalMethodFlags.Disposable),
                            null, null, null);
                        cache[marshallerName] = marshallerInfo;
                    }

                    return (marshallerInfo, null, false);
                }
                else if (type is { Name: "ComRef", ContainingNamespace.Name: "VpBridge" })
                {
                    var argType = type.TypeArguments[0];
                    var fullName = argType.ToDisplayString();
                    var marshallerName = $"ComObjectMarshaller<{type.ToDisplayString()}>";
                    if (!cache.TryGetValue(marshallerName, out var marshallerInfo))
                    {
                        marshallerInfo = new("ComObjectMarshaller", managedType, NIntInfo, null,
                            null,
                            new("ToNativeOut"),
                            null,
                            new($"ToManagedOut<{fullName.TrimEnd('?')}>"),
                            new("ReleaseNative"),
                            null);
                        cache[marshallerName] = marshallerInfo;
                    }

                    return (marshallerInfo, null, false);
                }
            }

            return managedType.Kind switch
            {
                SpecialTypeKind.Bool => (BoolMarshaller, null, false),
                SpecialTypeKind.String => (UnicodeMarshaller, null, false),
                _ => (null, null, false),
            };
        }

        {
            var fullName = marshallerSymbol.ToDisplayString();
            if (!cache.TryGetValue(fullName, out var marshallerInfo))
            {
                marshallerInfo = new(fullName, managedType, managedType, null, null, null, null, null, null, null);
                foreach (var method in marshallerSymbol.GetMembers().OfType<IMethodSymbol>())
                {
                    switch (method.Name)
                    {
                        case "ToManaged":
                            var toManaged = new InputMarshalMethodInfo("ToManaged", GetMarshalMethodFlags(method));
                            marshallerInfo = marshallerInfo with
                            {
                                NativeType = GetTypeInfo(method.Parameters[0].Type, RefKind.None),
                                ManagedIn = marshallerInfo.ManagedIn ?? toManaged,
                                ManagedOut = marshallerInfo.ManagedOut ?? toManaged,
                            };
                            break;
                        case "ToManagedIn":
                            marshallerInfo = marshallerInfo with
                            {
                                NativeType = GetTypeInfo(method.Parameters[0].Type, RefKind.None),
                                ManagedIn = new InputMarshalMethodInfo("ToManagedIn", GetMarshalMethodFlags(method)),
                            };
                            break;
                        case "ToManagedOut":
                            marshallerInfo = marshallerInfo with
                            {
                                NativeType = GetTypeInfo(method.Parameters[0].Type, RefKind.None),
                                ManagedOut = new InputMarshalMethodInfo("ToManagedOut", GetMarshalMethodFlags(method)),
                            };
                            break;
                        case "ToNative":
                            var toNative = new InputMarshalMethodInfo("ToNative", GetMarshalMethodFlags(method));
                            marshallerInfo = marshallerInfo with
                            {
                                NativeIn = marshallerInfo.NativeIn ?? toNative,
                                NativeOut = marshallerInfo.NativeOut ?? toNative,
                            };
                            break;
                        case "ToNativeIn":
                            marshallerInfo = marshallerInfo with
                            {
                                NativeIn = new("ToNativeIn", GetMarshalMethodFlags(method)),
                            };
                            break;
                        case "ToNativeOut":
                            marshallerInfo = marshallerInfo with
                            {
                                NativeOut = new("ToNativeOut", GetMarshalMethodFlags(method)),
                            };
                            break;
                        case "ReleaseNative":
                            marshallerInfo = marshallerInfo with
                            {
                                ReleaseNative = new("ReleaseNative"),
                            };
                            break;
                        case "GetNativeCount":
                            marshallerInfo = marshallerInfo with
                            {
                                CountType = GetTypeInfo(method.ReturnType, RefKind.None),
                                NativeCount = new("GetNativeCount"),
                            };
                            break;
                    }
                }
                cache[fullName] = marshallerInfo;
            }

            string? countName = null;
            var countFront = false;
            foreach (var arg in attr.NamedArguments)
            {
                if (arg.Key == "CountName") countName = arg.Value.Value as string;
                else if (arg.Key == "CountFront") countFront = arg.Value.Value is bool val && val;
            }

            return (marshallerInfo, countName, countFront);
        }
    }

    private static MarshalMethodFlags GetMarshalMethodFlags(IMethodSymbol method)
    {
        var result = MarshalMethodFlags.None;
        if (method.ReturnType.IsRefLikeType &&
            method.ReturnType.GetMembers("Dispose").Any() &&
            method.ReturnType.GetMembers("Value").Any())
        {
            result |= MarshalMethodFlags.Disposable;
        }

        if (method.Parameters.Length > 1)
        {
            foreach (var parameter in method.Parameters.Skip(1))
            {
                result |= parameter.Type.ToDisplayString() switch
                {
                    "VpBridge.Interop.ManagedComWrapper" => MarshalMethodFlags.UseWrapper,
                    "System.Span<byte>" => MarshalMethodFlags.UseBuffer,
                    _ => MarshalMethodFlags.None,
                };
            }
        }

        return result;
    }

    private static InputTypeInfo GetNativeType(InputTypeInfo managedType, InputMarshallerInfo? marshaller, Dictionary<string, InputTypeInfo> cache)
    {
        return managedType switch
        {
            { RefKind: RefKind.None } when marshaller is { } => marshaller.NativeType,
            _ when marshaller is { } => GetTypeInfo(marshaller.NativeType.FullName + "*", RefKind.None, cache),
            { Kind: SpecialTypeKind.HResult, RefKind: RefKind.None } => IntInfo,
            { RefKind: RefKind.None } => managedType,
            _ => GetTypeInfo(managedType.FullName + "*", RefKind.None, cache),
        };
    }

    private static InputTypeInfo? GetCountType(InputTypeInfo managedType, InputMarshallerInfo? marshaller, Dictionary<string, InputTypeInfo> cache)
    {
        return (managedType, marshaller) switch
        {
            ({ RefKind: RefKind.None }, { CountType: { } countType }) => countType,
            ({ }, { CountType: { } countType }) when marshaller is { } => GetTypeInfo(countType.FullName + "*", RefKind.None, cache),
            _ => null,
        };
    }
}
