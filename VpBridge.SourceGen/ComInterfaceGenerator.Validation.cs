using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace VpBridge.SourceGen;

partial class ComInterfaceGenerator : IIncrementalGenerator
{
    private static readonly DiagnosticDescriptor MissingGuidRule = new(
        "VPB0001",
        "Guid 属性がありません",
        "インターフェイス '{0}' には Guid 属性が必要です",
        DiagnosticCategory, DiagnosticSeverity.Error, true);
    private static readonly DiagnosticDescriptor InvalidGuidRule = new(
        "VPB0002",
        "Guid の形式が不正です",
        "インターフェイス '{0}' の Guid '{1}' は有効な GUID ではありません",
        DiagnosticCategory, DiagnosticSeverity.Error, true);
    private static readonly DiagnosticDescriptor InvalidDeclarationRule = new(
        "VPB0003",
        "サポートされていないインターフェイス宣言です",
        "インターフェイス '{0}' は名前空間内に直接宣言された非ジェネリックインターフェイスである必要があります",
        DiagnosticCategory, DiagnosticSeverity.Error, true);
    private static readonly DiagnosticDescriptor InvalidBaseInterfaceRule = new(
        "VPB0004",
        "基底インターフェイスが不正です",
        "インターフェイス '{0}' は IUnknown または [GeneratedFCom] が付いたインターフェイスのいずれか1つだけを継承する必要があります",
        DiagnosticCategory, DiagnosticSeverity.Error, true);
    private static readonly DiagnosticDescriptor UnsupportedMemberRule = new(
        "VPB0005",
        "サポートされていないメンバーです",
        "メンバー '{0}' はサポートされていません。インターフェイスには名前が重複しないインスタンスメソッドのみを宣言できます",
        DiagnosticCategory, DiagnosticSeverity.Error, true);
    private static readonly DiagnosticDescriptor UnsupportedMethodRule = new(
        "VPB0006",
        "サポートされていないメソッドです",
        "メソッド '{0}' はサポートされていません: {1}",
        DiagnosticCategory, DiagnosticSeverity.Error, true);
    private static readonly DiagnosticDescriptor UnsupportedTypeRule = new(
        "VPB0007",
        "マーシャリングできない型です",
        "{0} の型 '{1}' はマーシャリングできません。アンマネージ型を使用するか、MarshalBy 属性でマーシャラーを指定してください",
        DiagnosticCategory, DiagnosticSeverity.Error, true);
    private static readonly DiagnosticDescriptor MissingMarshalMethodRule = new(
        "VPB0008",
        "マーシャラーが変換方向をサポートしていません",
        "{0} に使用されるマーシャラー '{1}' は{2}をサポートしていません",
        DiagnosticCategory, DiagnosticSeverity.Error, true);
    private static readonly DiagnosticDescriptor InvalidMarshalMethodRule = new(
        "VPB0009",
        "マーシャラーメソッドをこの位置では使用できません",
        "{0} に使用されるマーシャラーメソッド '{1}.{2}' は{3}ため、この位置では使用できません",
        DiagnosticCategory, DiagnosticSeverity.Error, true);

    private enum MarshalSlot
    {
        NativeIn,
        NativeOut,
        ManagedIn,
        ManagedOut,
    }

    private record class DiagnosticInfo(DiagnosticDescriptor Descriptor, LocationInfo? Location, EquatableArray<string> MessageArgs)
    {
        public Diagnostic ToDiagnostic() => Diagnostic.Create(Descriptor, Location?.ToLocation(), [.. MessageArgs]);
    }

    private record class LocationInfo(string FilePath, TextSpan TextSpan, LinePositionSpan LineSpan)
    {
        public Location ToLocation() => Location.Create(FilePath, TextSpan, LineSpan);

        public static LocationInfo? From(Location? location)
        {
            return location?.SourceTree is not { } tree
                ? null
                : new(tree.FilePath, location.SourceSpan, location.GetLineSpan().Span);
        }
    }

    private static void AddDiagnostic(List<DiagnosticInfo> diagnostics, DiagnosticDescriptor descriptor, Location? location, params string[] args)
    {
        diagnostics.Add(new(descriptor, LocationInfo.From(location), [.. args]));
    }


    /// <summary>
    /// パラメータ・戻り値の方向に対して、マーシャラーが必要な変換メソッドを持ち、それらがその位置で使用可能であることを検証します。
    /// </summary>
    private static void ValidateMarshalling(
        List<DiagnosticInfo> diagnostics,
        ISymbol target,
        string targetName,
        ITypeSymbol type,
        InputTypeInfo managedType,
        InputMarshallerInfo? marshaller,
        bool isReturn)
    {
        var location = target.Locations.FirstOrDefault();
        if (marshaller is null)
        {
            if (type.SpecialType != SpecialType.System_Void && !type.IsUnmanagedType)
            {
                AddDiagnostic(diagnostics, UnsupportedTypeRule, location, targetName, type.ToDisplayString());
            }

            return;
        }

        if (isReturn)
        {
            Require(marshaller.ManagedOut, MarshalSlot.ManagedOut);
            Require(marshaller.NativeOut, MarshalSlot.NativeOut);
            return;
        }

        switch (managedType.RefKind)
        {
            case RefKind.Out:
                Require(marshaller.ManagedOut, MarshalSlot.ManagedOut);
                Require(marshaller.NativeOut, MarshalSlot.NativeOut);
                break;

            case RefKind.Ref:
                Require(marshaller.NativeIn, MarshalSlot.NativeIn);
                Require(marshaller.ManagedOut, MarshalSlot.ManagedOut);
                Require(marshaller.ManagedIn, MarshalSlot.ManagedIn);
                Require(marshaller.NativeOut, MarshalSlot.NativeOut);
                break;

            default:

                // string と span 系は、入力変換がなくても fixed で変換できる
                var pinnableFallback = managedType is { IsPinnable: true, RefKind: RefKind.None };
                if (!pinnableFallback || marshaller.NativeIn is { }) Require(marshaller.NativeIn, MarshalSlot.NativeIn);
                Require(marshaller.ManagedIn, MarshalSlot.ManagedIn);
                break;
        }

        void Require(InputMarshalMethodInfo? method, MarshalSlot slot)
        {
            if (method is null)
            {
                AddDiagnostic(diagnostics, MissingMarshalMethodRule, location, targetName, marshaller.FullName, GetSlotDescription(slot));
                return;
            }

            var isInputSlot = slot is MarshalSlot.NativeIn or MarshalSlot.ManagedIn;
            // ManagedIn と NativeOut は Abi_ 側 (self がある側) で呼び出される
            var isAbiSide = slot is MarshalSlot.ManagedIn or MarshalSlot.NativeOut;

            if (method.IsDisposable && !(isInputSlot && managedType.RefKind == RefKind.None))
            {
                AddDiagnostic(diagnostics, InvalidMarshalMethodRule, location, targetName, marshaller.FullName, method.Name, "Dispose が必要な値を返す");
            }

            if (method.UseWrapper && !isAbiSide)
            {
                AddDiagnostic(diagnostics, InvalidMarshalMethodRule, location, targetName, marshaller.FullName, method.Name, "ManagedComWrapper を要求する");
            }

            if (method.UseBuffer && !isInputSlot)
            {
                AddDiagnostic(diagnostics, InvalidMarshalMethodRule, location, targetName, marshaller.FullName, method.Name, "スタック上のバッファを要求する");
            }
        }
    }

    private static string GetSlotDescription(MarshalSlot slot) => slot switch
    {
        MarshalSlot.NativeIn => "マネージド→ネイティブの入力変換 (ToNativeIn / ToNative)",
        MarshalSlot.NativeOut => "マネージド→ネイティブの出力変換 (ToNativeOut / ToNative)",
        MarshalSlot.ManagedIn => "ネイティブ→マネージドの入力変換 (ToManagedIn / ToManaged)",
        _ => "ネイティブ→マネージドの出力変換 (ToManagedOut / ToManaged)",
    };
}