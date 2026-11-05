# VpBridge.CodeGen

VST3のC++ヘッダーファイルからC# COMインターフェイスコードを自動生成するツールです。

## 概要

このツールは、Steinberg VST3 SDKのC++ヘッダーファイル（pluginterfaces）を解析し、対応するC#のCOMインターフェイス定義を生成します。

## 使用方法

```bash
dotnet run --project VpBridge.CodeGen <input_directory> <output_directory> <replace.json>
```

### 引数

- `<input_directory>`: C++ヘッダーファイル（.h）を含むディレクトリ
- `<output_directory>`: 生成されたC#ファイル（.cs）の出力先ディレクトリ

### 使用例

```bash
# pluginterfaces\base ディレクトリを処理
dotnet run --project VpBridge.CodeGen "pluginterfaces\base" "VpBridge"

# pluginterfaces\vst ディレクトリを処理
dotnet run --project VpBridge.CodeGen "pluginterfaces\vst" "VpBridge"
```

## 生成されるコード

### 入力例 (C++)

```cpp
// ivstcomponent.h
class IComponent : public IPluginBase
{
public:
    virtual tresult PLUGIN_API getState (IBStream* state) = 0;
};

DECLARE_CLASS_IID (IComponent, 0xE831FF31, 0xF2D54301, 0x928EBBEE, 0x25697802)
```

### 出力例 (C#)

```csharp
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace VpBridge;

[Guid("E831FF31-F2D5-4301-928E-BBEE25697802")]
[GeneratedComInterface]
public partial interface IComponent
{
    [PreserveSig]
    int GetState(IBStream state);
}
```

## 変換ルール

### 型マッピング

| C++型 | C#型 |
|-------|------|
| `tresult` | `int` |
| `int32` | `int` |
| `uint32` | `uint` |
| `int64` | `long` |
| `uint64` | `ulong` |
| `TBool` | `bool` (with `[MarshalAs(UnmanagedType.I1)]`) |
| `void*` | `void*` (unsafe) |

### パラメータ方向

- `/*in*/`: 通常のパラメータ
- `/*out*/`: `out`パラメータ
- `/*inout*/`: `ref`パラメータまたは通常のパラメータ（型による）

### ポインタ処理

- `void*`: 配列/バッファとして使用されるため、常にunsafeポインタとして保持
- インターフェイスポインタ（`IXxx*`）: COMインターフェイスとして通常のパラメータ、または方向に応じて`out`
- その他のポインタ: 方向コメントに基づいて`out`パラメータに変換

### メソッド名

C++の命名規則（小文字始まり）からC#のPascalCase（大文字始まり）に変換されます。

例:
- `getState` → `GetState`
- `setBusArrangements` → `SetBusArrangements`

## 機能

- FUnknownを継承したすべてのクラスを自動検出
- DECLARE_CLASS_IIDからGUIDを抽出
- メソッドシグネチャの解析と変換
- 適切なC#属性の付与（`[Guid]`, `[GeneratedComInterface]`, `[PreserveSig]`）
- パラメータ方向の自動判定
- 型マッピング

## 制限事項

- 完全なC++パーサーではなく、VST3ヘッダーファイルの特定のパターンに特化
- DECLARE_CLASS_IIDマクロを持つクラスのみを処理
- 複雑なテンプレートやマクロは処理されない可能性がある

## 依存関係

- .NET 10.0以降
