using System;
using System.Buffers;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;

namespace VpBridge.SourceGen;

[Generator(LanguageNames.CSharp)]
public partial class ComInterfaceGenerator : IIncrementalGenerator
{
    private const string FullAttributeName = "VpBridge.SourceGen.GeneratedFComAttribute";
    private const string GuidAttributeName = "System.Runtime.InteropServices.GuidAttribute";
    private const string MarshalByAttributeName = "VpBridge.SourceGen.MarshalByAttribute";
    private const string CustomMarshalAttributeName = "VpBridge.SourceGen.CustomMarshalAttribute";
    private const string BoolMarshallerName = "VpBridge.Interop.BoolMarshaller";
    private const string UnicodeMarshallerName = "VpBridge.Interop.UnicodeMarshaller";
    private const string DiagnosticCategory = "VpBridge.SourceGen";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(c =>
        {
            c.AddEmbeddedAttributeDefinition();
            c.AddSource("GeneratedFComAttribute.g.cs", """
                #nullable enable
                using System;
                using System.Diagnostics;

                namespace VpBridge.SourceGen;

                [AttributeUsage(AttributeTargets.Interface)]
                [Conditional("VP_BRIDGE_GENERATER_VISIBLE")]
                [global::Microsoft.CodeAnalysis.Embedded]
                internal sealed class GeneratedFComAttribute(bool generatesStruct = false) : Attribute
                {
                    public bool GeneratesStruct => generatesStruct;
                }

                [AttributeUsage(AttributeTargets.Class)]
                [Conditional("VP_BRIDGE_GENERATER_VISIBLE")]
                [global::Microsoft.CodeAnalysis.Embedded]
                internal sealed class FComMarshallerAttribute : Attribute;
                
                [AttributeUsage(AttributeTargets.Method)]
                [Conditional("VP_BRIDGE_GENERATER_VISIBLE")]
                [global::Microsoft.CodeAnalysis.Embedded]
                internal sealed class CustomMarshalAttribute : Attribute;
                
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue)]
                [Conditional("VP_BRIDGE_GENERATER_VISIBLE")]
                [global::Microsoft.CodeAnalysis.Embedded]
                internal sealed class MarshalByAttribute(Type targetType) : Attribute
                {
                    public Type TargetType => targetType;
                    public string? CountName { get; set; }
                    public bool CountFront { get; set; }
                }
                """);
        });

        var inputs = context.SyntaxProvider.ForAttributeWithMetadataName(
            FullAttributeName,
            static (node, _) => true,
            GetInputInfo);

        var collected = inputs
            .Select((input, _) => (input.Namespace, input.TypeName))
            .Collect()
            .Select((names, _) => new EquatableArray<(string, string)>(names.OrderBy(s => s).ToArray()));

        context.RegisterSourceOutput(inputs, Emit);
        context.RegisterSourceOutput(collected, EmitRegister);
    }

    private static void Emit(SourceProductionContext context, InputInfo input)
    {
        if (input.Diagnostics.Length > 0)
        {
            foreach (var diagnostic in input.Diagnostics)
            {
                context.ReportDiagnostic(diagnostic.ToDiagnostic());
            }

            return;
        }

        var sb = new StringBuilder();
        sb.AppendLine("#nullable enable");
        EmitNamespaceUsing("System", input, sb);
        EmitNamespaceUsing("System.Runtime.CompilerServices", input, sb);
        EmitNamespaceUsing("System.Runtime.InteropServices", input, sb);
        EmitNamespaceUsing("VpBridge", input, sb);
        EmitNamespaceUsing("VpBridge.Interop", input, sb);
        sb.AppendLine();
        sb.AppendLine($"namespace {input.Namespace};");
        sb.AppendLine();
        sb.AppendLine($"partial interface {input.TypeName};");
        sb.AppendLine();
        EmitNativeClass(input, sb);
        if (input.GeneratesStruct)
        {
            sb.AppendLine();
            EmitNativeStruct(input, sb);
        }
        sb.AppendLine();
        EmitVtblStruct(input, sb);

        context.AddSource($"{input.Namespace}/{input.TypeName}.g.cs", sb.ToString());
    }

    private static void EmitNamespaceUsing(string ns, InputInfo input, StringBuilder sb)
    {
        if (ns != input.Namespace)
        {
            sb.AppendLine($"using {ns};");
        }
    }

    private static void EmitNativeClass(InputInfo input, StringBuilder sb)
    {
        sb.AppendLine($"internal unsafe partial class Native{input.TypeName}(ComPtr native)");
        sb.AppendLine($"    : {input.BaseTypeNamespace}Native{input.BaseTypeName}(native), INativeComWrapper<Native{input.TypeName}>, {input.TypeName}");
        sb.AppendLine("{");
        sb.AppendLine($"    static Native{input.TypeName} INativeComWrapper<Native{input.TypeName}>.Create(ComPtr comPtr) => new(comPtr);");

        foreach (var method in input.Methods)
        {
            EmitManagedMethod(input, method, sb);
        }

        sb.AppendLine("}");
    }

    private static void EmitNativeStruct(InputInfo input, StringBuilder sb)
    {
        var structName = input.TypeName.Substring(1);
        sb.AppendLine($"public unsafe readonly ref partial struct {structName} : {input.TypeName}");
        sb.AppendLine("{");
        sb.AppendLine("    private readonly ComPtr _comPtr;");
        sb.AppendLine();
        sb.AppendLine("    public readonly bool IsNull => _comPtr.IsNull;");
        sb.AppendLine();
        sb.AppendLine("    /// <summary>");
        sb.AppendLine("    /// Converts a managed object into a native COM object as a borrow.");
        sb.AppendLine("    /// </summary>");
        sb.AppendLine("    /// <param name=\"managed\">The object to be converted. You MUST keep a reference to it while it is being accessed from native code.</param>");
        sb.AppendLine($"    public {structName}({input.TypeName} managed)");
        sb.AppendLine("    {");
        sb.AppendLine("        _comPtr = ComObjectMarshaller.ToNativeOutBorrowing(managed);");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine("    private readonly void CheckObjectDisposed()");
        sb.AppendLine("    {");
        sb.AppendLine("        if (_comPtr.IsNull) throw new InvalidOperationException(\"Object is null.\");");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine($"    public readonly ComRef<{input.TypeName}> Retain()");
        sb.AppendLine("    {");
        sb.AppendLine($"        return ComRef.Wrap(ComObjectMarshaller.QueryManagedInterface<{input.TypeName}>(_comPtr))!;");
        sb.AppendLine("    }");

        foreach (var method in input.Methods)
        {
            EmitManagedMethod(input, method, sb);
        }

        sb.AppendLine("}");
    }

    private static void EmitManagedMethod(InputInfo input, InputMethodInfo method, StringBuilder sb)
    {
        sb.AppendLine();

        sb.Append($"    public{(method.CustomMarshal ? " partial" : "")} {method.ReturnManagedType.ParameterString} {method.Name}(");
        var first = true;
        foreach (var parameter in method.Parameters)
        {
            if (!first) sb.Append(", ");
            first = false;
            sb.Append($"{parameter.ManagedType.ParameterString} {parameter.Name}");
        }

        if (method.CustomMarshal)
        {
            sb.AppendLine(");");
            return;
        }

        sb.AppendLine(")");
        sb.AppendLine("    {");
        sb.AppendLine("        CheckObjectDisposed();");
        sb.AppendLine();
        if (method.HasReturnType)
        {
            sb.AppendLine($"        {method.ReturnNativeType.FullName} __return;");
        }

        // カスタムマーシャラー
        foreach (var parameter in method.Parameters)
        {
            switch (parameter)
            {
                case { Marshaller.ManagedOut: { }, ManagedType.RefKind: RefKind.Out, NativeType.FullName: var fullName }:
                    sb.AppendLine($"        {fullName.Substring(0, fullName.Length - 1)} n_{parameter.Name} = default;");
                    break;

                case { Marshaller.NativeIn: { } nativeIn, ManagedType.RefKind: not RefKind.Out }:
                    sb.AppendLine($"        {(nativeIn.IsDisposable ? "using " : "")}var n_{parameter.Name} = {parameter.Marshaller.FullName}." +
                        $"{nativeIn.Name}({parameter.Name}{nativeIn.AdditionalArguments});");
                    break;
            }

            switch (parameter)
            {
                case { Marshaller.NativeCount: { }, ManagedType.RefKind: RefKind.Out, CountType.FullName: var fullName }:
                    sb.AppendLine($"        {fullName.Substring(0, fullName.Length - 1)} n_{parameter.CountName} = default;");
                    break;

                case { Marshaller.NativeCount: { } nativeCount, ManagedType.RefKind: not RefKind.Out }:
                    sb.AppendLine($"        var n_{parameter.CountName} = {parameter.Marshaller.FullName}." +
                        $"{nativeCount.Name}({parameter.Name}{nativeCount.AdditionalArguments});");
                    break;
            }
        }

        // ポインターパラメータの固定
        foreach (var parameter in method.Parameters)
        {
            switch (parameter)
            {
                case { ManagedType: { IsPinnable: true, RefKind: RefKind.None } } and not { Marshaller.NativeIn: { } }:
                    sb.AppendLine($"        fixed ({parameter.NativeType.FullName} n_{parameter.Name} = {parameter.Name})");
                    break;

                case { ManagedType.RefKind: RefKind.In or RefKind.Ref } and not { Marshaller.NativeIn: { } } or
                     { ManagedType.RefKind: RefKind.Out } and not { Marshaller.ManagedOut: { } }:
                    sb.AppendLine($"        fixed ({parameter.NativeType.FullName} n_{parameter.Name} = &{parameter.Name})");
                    break;
            }
        }
        sb.AppendLine("        {");
        sb.Append($"            {(method.HasReturnType ? "__return = " : "")}_comPtr.GetVtbl<{input.TypeName}Vtbl>()->{method.Name}(_comPtr");
        foreach (var parameter in method.Parameters)
        {
            var prefix = parameter.ManagedType.RefKind != RefKind.None ? "&" : "";
            if (parameter.CountFront && parameter.CountName is { })
            {
                sb.Append($", {prefix}n_{parameter.CountName}");
            }

            if (!parameter.HasCustomMarshalling)
            {
                sb.Append($", {parameter.Name}");
            }
            else if (parameter.Marshaller is { })
            {
                var suffix = (parameter.Marshaller.NativeIn?.IsDisposable ?? false) ? ".Value" : "";
                sb.Append($", {prefix}n_{parameter.Name}{suffix}");
            }
            else
            {
                sb.Append($", n_{parameter.Name}");
            }

            if (!parameter.CountFront && parameter.CountName is { })
            {
                sb.Append($", {prefix}n_{parameter.CountName}");
            }
        }
        sb.AppendLine(");");
        sb.AppendLine("        }");

        // カスタムマーシャラー (out)
        if (method.HasOutConversion)
        {
            sb.AppendLine();
            if (method.ReturnManagedType.Kind == SpecialTypeKind.HResult)
            {
                // 失敗時はネイティブ側が出力を設定していない可能性があるため、変換しない
                sb.AppendLine("        if (((HResult)__return).IsSuccess)");
            }

            sb.AppendLine("        {");
            foreach (var parameter in method.Parameters)
            {
                if (parameter is { Marshaller.ManagedOut: { } managedOut, ManagedType.RefKind: RefKind.Ref or RefKind.Out })
                {
                    var countArg = parameter.CountName is null ? "" : $", n_{parameter.CountName}";
                    sb.AppendLine($"            {parameter.Name} = {parameter.Marshaller.FullName}." +
                        $"{managedOut.Name}(n_{parameter.Name}{countArg}{managedOut.AdditionalArguments}){parameter.ManagedType.Bang};");
                }
            }
            sb.AppendLine("        }");

            if (method.ReturnManagedType.Kind == SpecialTypeKind.HResult)
            {
                sb.AppendLine("        else");
                sb.AppendLine("        {");
                foreach (var parameter in method.OutParameters)
                {
                    sb.AppendLine($"            {parameter.Name} = default{parameter.ManagedType.Bang};");
                }
                sb.AppendLine("        }");
            }
        }

        if (method.HasReturnType)
        {
            sb.AppendLine();
            if (method is { ReturnMarshaller.ManagedOut: { } managedOut })
            {
                sb.AppendLine($"        return {method.ReturnMarshaller.FullName}." +
                    $"{managedOut.Name}(__return{managedOut.AdditionalArguments}){method.ReturnManagedType.Bang};");
            }
            else
            {
                sb.AppendLine($"        return __return;");
            }
        }
        sb.AppendLine("    }");
    }

    private static void EmitVtblStruct(InputInfo input, StringBuilder sb)
    {
        sb.AppendLine("[StructLayout(LayoutKind.Sequential)]");
        sb.AppendLine($"internal unsafe partial struct {input.TypeName}Vtbl : IVtbl<{input.TypeName}Vtbl>");
        sb.AppendLine("{");

        // バーチャルテーブルの定義
        var guidBytes = string.Join(", ", input.Guid.ToByteArray());

        sb.AppendLine($"    public {input.BaseTypeNamespace}{input.BaseTypeName}Vtbl Base;");

        foreach (var method in input.Methods)
        {
            sb.Append("    public delegate* unmanaged[MemberFunction]<ComPtr");
            foreach (var parameter in method.Parameters)
            {
                if (parameter.CountType is { } && parameter.CountFront) sb.Append($", {parameter.CountType.ParameterString}");
                sb.Append($", {parameter.NativeType.ParameterString}");
                if (parameter.CountType is { } && !parameter.CountFront) sb.Append($", {parameter.CountType.ParameterString}");
            }
            sb.AppendLine($", {method.ReturnNativeType.ParameterString}> {method.Name};");
        }

        sb.AppendLine();
        sb.AppendLine("    [FixedAddressValueType]");
        sb.AppendLine($"    private static readonly Guid ComIid = new([{guidBytes}], !OperatingSystem.IsWindows());");
        sb.AppendLine("    [FixedAddressValueType]");
        sb.AppendLine($"    private static readonly {input.TypeName}Vtbl Vtable = new()");
        sb.AppendLine("    {");
        sb.AppendLine($"        Base = *{input.BaseTypeNamespace}{input.BaseTypeName}Vtbl.ManagedVtbl,");
        foreach (var method in input.Methods)
        {
            sb.AppendLine($"        {method.Name} = &Abi_{method.Name},");
        }
        sb.AppendLine("    };");
        sb.AppendLine();
        sb.AppendLine("    public static Guid* Iid => (Guid*)Unsafe.AsPointer(in ComIid);");
        sb.AppendLine($"    public static {input.TypeName}Vtbl* ManagedVtbl => ({input.TypeName}Vtbl*)Unsafe.AsPointer(in Vtable);");

        foreach (var method in input.Methods)
        {
            EmitAbiMethod(input, method, sb);
        }

        sb.AppendLine("}");
    }

    private static void EmitAbiMethod(InputInfo input, InputMethodInfo method, StringBuilder sb)
    {
        sb.AppendLine();
        sb.AppendLine("    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvMemberFunction)])]");
        sb.Append($"    private static{(method.CustomMarshal ? " partial" : "")} {method.ReturnNativeType.ParameterString} Abi_{method.Name}(ComPtr self");
        foreach (var parameter in method.Parameters)
        {
            if (parameter.CountType is { } && parameter.CountFront) sb.Append($", {parameter.CountType.ParameterString} {parameter.CountName}");
            sb.Append($", {parameter.NativeType.ParameterString} {parameter.Name}");
            if (parameter.CountType is { } && !parameter.CountFront) sb.Append($", {parameter.CountType.ParameterString} {parameter.CountName}");
        }

        if (method.CustomMarshal)
        {
            sb.AppendLine(");");
            return;
        }

        sb.AppendLine(")");
        sb.AppendLine("    {");

        var returnHResult = method.ReturnManagedType.Kind == SpecialTypeKind.HResult;
        var outParameters = method.Parameters.Where(p => p.ManagedType.RefKind is RefKind.Out).ToArray();
        // 例外時に Dispose できるよう、マーシャラーで変換される Dispose 可能な出力は try の外で宣言する
        var hoistedOutParameters = outParameters.Where(p => p is { ManagedType.IsDisposable: true, Marshaller.NativeOut: { } }).ToArray();
        var argumentErrorReturnValue =
            method.ReturnManagedType switch
            {
                { Kind: SpecialTypeKind.HResult } => " HResult.InvalidArgument",
                { ParameterString: "void" } => "",
                _ => " default",
            };

        // Outパラメータ検証
        foreach (var parameter in outParameters)
        {
            sb.AppendLine($"        if ({parameter.Name} == null) return{argumentErrorReturnValue};");
            if (parameter.CountName is { })
            {
                sb.AppendLine($"        if ({parameter.CountName} == null) return{argumentErrorReturnValue};");
            }
        }

        foreach (var parameter in hoistedOutParameters)
        {
            sb.AppendLine($"        {parameter.ManagedType.FullName} m_{parameter.Name} = default{parameter.ManagedType.Bang};");
        }

        if (method.HasReturnType)
        {
            sb.AppendLine($"        {method.ReturnManagedType.ParameterString} __return = default{method.ReturnManagedType.Bang};");
        }

        sb.AppendLine("        try");
        sb.AppendLine("        {");
        // null 変数検証
        foreach (var parameter in method.Parameters)
        {
            if (!parameter.ManagedType.IsNonNullableReference) continue;
            if (parameter.NativeType.IsPointer)
            {
                sb.AppendLine($"            if ({parameter.Name} == null) throw new ArgumentNullException(nameof({parameter.Name}));");
            }
            else if (parameter.NativeType.FullName == "VpBridge.Interop.ComPtr")
            {
                sb.AppendLine($"            if ({parameter.Name}.IsNull) throw new ArgumentNullException(nameof({parameter.Name}));");
            }
        }

        // 変換
        foreach (var parameter in method.Parameters)
        {
            switch (parameter)
            {
                case { ManagedType.RefKind: not RefKind.Out, Marshaller.ManagedIn: { } managedIn }:
                    // カスタムマーシャラー
                    var pointerPrefix = parameter.ManagedType.RefKind != RefKind.None ? "*" : "";
                    var counterArg = parameter.CountName is { } c ? $", {c}" : "";
                    sb.AppendLine($"            {(managedIn.IsDisposable ? "using " : "")}var m_{parameter.Name} = {parameter.Marshaller.FullName}." +
                        $"{managedIn.Name}({pointerPrefix}{parameter.Name}{counterArg}{managedIn.AdditionalArguments});");
                    break;

                case { ManagedType.RefKind: RefKind.Out, Marshaller.NativeOut: { } }:
                    // 出力側のカスタムマーシャラーがある場合、 out var で変数を宣言するためここでは何もしない
                    break;

                case { ManagedType.RefKind: not RefKind.None }:
                    sb.AppendLine($"            ref var m_{parameter.Name} = ref Unsafe.AsRef<{parameter.ManagedType.FullName}>({parameter.Name});");
                    break;
            }
        }
        var returnPrefix = !method.HasReturnType ? "" : "__return = ";
        sb.Append($"            {returnPrefix}self.GetManaged<{input.TypeName}>().{method.Name}(");
        var first = true;
        foreach (var parameter in method.Parameters)
        {
            if (!first) sb.Append(", ");
            first = false;
            if (parameter.HasCustomMarshalling)
            {
                var parameterSuffix = ((parameter.Marshaller?.ManagedIn?.IsDisposable ?? false) ? ".Value" : "") + parameter.ManagedType.Bang;
                sb.Append(parameter.ManagedType.RefKind switch
                {
                    RefKind.In => $"in m_{parameter.Name}",
                    RefKind.Out when hoistedOutParameters.Contains(parameter) => $"out m_{parameter.Name}",
                    RefKind.Out when parameter is { Marshaller.NativeOut: { } } => $"out var m_{parameter.Name}",
                    RefKind.Out => $"out m_{parameter.Name}",
                    RefKind.Ref => $"ref m_{parameter.Name}",
                    _ => $"m_{parameter.Name}{parameterSuffix}",
                });
            }
            else
            {
                sb.Append(parameter.Name);
            }
        }
        sb.AppendLine(");");

        // カスタムマーシャラー (out)
        foreach (var parameter in method.Parameters)
        {
            if (parameter is
                {
                    Marshaller: { FullName: var fullName, NativeOut: { } nativeOut },
                    ManagedType.RefKind: RefKind.Ref or RefKind.Out,
                })
            {
                sb.AppendLine($"            *{parameter.Name} = {fullName}." +
                    $"{nativeOut.Name}(m_{parameter.Name}{nativeOut.AdditionalArguments});");

                if (parameter is { CountName: { } countName, Marshaller.NativeCount: { } nativeCount })
                {
                    sb.AppendLine($"            *{countName} = {fullName}." +
                        $"{nativeCount.Name}(m_{parameter.Name}{nativeCount.AdditionalArguments});");
                }
            }
        }
        if (method.HasReturnType)
        {
            if (method is { ReturnMarshaller.NativeOut: { } nativeOut })
            {
                sb.AppendLine($"            return {method.ReturnMarshaller.FullName}.{nativeOut.Name}(__return{nativeOut.AdditionalArguments});");
            }
            else
            {
                sb.AppendLine("            return __return;");
            }
        }
        sb.AppendLine("        }");
        sb.AppendLine($"        catch{(returnHResult ? " (Exception ex)" : "")}");
        sb.AppendLine("        {");

        // 変換済みの出力を解放してクリアし、未変換の出力を破棄する
        foreach (var parameter in outParameters)
        {
            if (parameter.Marshaller?.ReleaseNative is { } releaseNative)
            {
                sb.AppendLine($"            {parameter.Marshaller.FullName}.{releaseNative.Name}(*{parameter.Name});");
            }
            sb.AppendLine($"            *{parameter.Name} = default;");
            if (parameter.CountName is { })
            {
                sb.AppendLine($"            *{parameter.CountName} = default;");
            }
        }

        foreach (var parameter in hoistedOutParameters)
        {
            sb.AppendLine($"            m_{parameter.Name}?.Dispose();");
        }

        if (method.ReturnManagedType.IsDisposable)
        {
            sb.AppendLine("            __return?.Dispose();");
        }

        if (returnHResult)
        {
            sb.AppendLine("            return VpBridge.HResult.FromException(ex);");
        }
        else if (method.HasReturnType)
        {
            sb.AppendLine("            return default;");
        }
        sb.AppendLine("        }");

        sb.AppendLine("    }");
    }

    private static void EmitRegister(SourceProductionContext context, EquatableArray<(string Namespace, string TypeName)> input)
    {
        var registerations = input.Select(names => $"        Register<{names.Namespace}.{names.TypeName}, {names.Namespace}.Native{names.TypeName}, {names.Namespace}.{names.TypeName}Vtbl>();");
        context.AddSource($"Registrations.g.cs", $$"""
            namespace VpBridge.Interop;

            partial class ComObjectMarshaller
            {
                static ComObjectMarshaller()
                {
                    Register<VpBridge.IUnknown, VpBridge.NativeIUnknown, VpBridge.IUnknownVtbl>();
            {{string.Join("\n", registerations)}}
                }
            }
            """);
    }
}
