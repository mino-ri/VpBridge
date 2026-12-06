using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;

namespace VpBridge.ModelGenerator;

partial class ModelSourceGenerator
{
    private static string GetParameterTypeName(ParameterInput parameter)
    {
        return parameter.ParameterType switch
        {
            ParameterType.Numeric when parameter.StepCount is null => "ContinuousAudioParameter",
            ParameterType.Numeric => "DiscreteAudioParameter",
            ParameterType.Boolean => "BoolAudioParameter",
            ParameterType.EnumList => "StringListAudioParameter",
            _ => "AudioParameter",
        };
    }

    private static void Emit(SourceProductionContext context, ModelInput input)
    {
        var sb = new StringBuilder();

        sb.AppendLine($"#nullable enable");
        sb.AppendLine($"using VpBridge;");
        sb.AppendLine();
        sb.AppendLine($"namespace {input.Namespace};");

        EmitUnit(sb, input.Model, input.IsPublic, [], input.ClassName, input.ModelName);

        context.AddSource($"{input.ClassName}.g.cs", sb.ToString());
    }

    private static void EmitUnit(StringBuilder sb, UnitInput input, bool isPublic, HashSet<string> writtenUnit, string? className = null, string? modelName = null)
    {
        if (!writtenUnit.Add(input.InterfaceName))
        {
            return;
        }

        // className は、ルートユニットのみ指定される
        var baseClass = className is null ? "AudioUnit" : "AudioModel";

        sb.AppendLine();
        sb.AppendLine($"{(isPublic ? "public " : "")}partial class {className ?? input.ClassName} : {baseClass}, {input.InterfaceName}");
        sb.AppendLine($"{{");

        foreach (var parameter in input.Parameters)
        {
            sb.AppendLine($"    public {GetParameterTypeName(parameter)} {parameter.PropertyName}Parameter {{ get; }}");
        }

        sb.AppendLine();

        // プロパティ定義
        foreach (var parameter in input.Parameters)
        {
            switch (parameter.ParameterType)
            {
                case ParameterType.Numeric:
                    var doubleConversion = parameter.Type == "double" ? "" : $"({parameter.Type})";
                    var doubleConversionBack = parameter.Type == "double" ? "" : $"(double)";
                    sb.AppendLine($"    public {parameter.Type} {parameter.PropertyName} {{ get => {doubleConversion}{parameter.PropertyName}Parameter.Value; set => {parameter.PropertyName}Parameter.Value = {doubleConversionBack}value; }}");
                    break;

                case ParameterType.Boolean:
                    var boolConversion = parameter.Type == "bool" ? "" : $"({parameter.Type})";
                    var boolConversionBack = parameter.Type == "bool" ? "" : $"(bool)";
                    sb.AppendLine($"    public {parameter.Type} {parameter.PropertyName} {{ get => {boolConversion}{parameter.PropertyName}Parameter.Value; set => {parameter.PropertyName}Parameter.Value = {boolConversionBack}value; }}");
                    break;

                case ParameterType.EnumList:
                    sb.AppendLine($"    public {parameter.Type} {parameter.PropertyName} {{ get => ({parameter.Type})(int){parameter.PropertyName}Parameter.PlainValue; set => {parameter.PropertyName}Parameter.PlainValue = (double)(int)value; }}");
                    break;
            }
        }

        if (input.Units.Length > 0)
        {
            sb.AppendLine();
            foreach (var unit in input.Units)
            {
                sb.AppendLine($"    public {unit.ClassName} {unit.Name} {{ get; }}");
            }

            sb.AppendLine();
            foreach (var unit in input.Units)
            {
                sb.AppendLine($"    {unit.InterfaceName} {input.InterfaceName}.{unit.Name} => {unit.Name};");
            }
        }

        sb.AppendLine();

        // コンストラクタ
        string offsetText;
        if (className is null)
        {
            offsetText = "parameterIdOffset + ";
            sb.AppendLine($"    public {input.ClassName}(int unitId, uint parameterIdOffset, string name, AudioUnit parent) : base(unitId, name, parent)");
        }
        else
        {
            offsetText = "";
            sb.AppendLine($"    public {className}() : base({modelName})");
        }

        sb.AppendLine($"    {{");

        foreach (var parameter in input.Parameters)
        {
            switch (parameter.ParameterType)
            {
                case ParameterType.Numeric when parameter.StepCount is null:
                    sb.Append($"        {parameter.PropertyName}Parameter = new ContinuousAudioParameter(this, {offsetText}{parameter.Id}, {parameter.Title}, {parameter.DefaultPlainValue}");
                    sb.Append($", {parameter.Minimum}, {parameter.Maximum}");
                    if (parameter.DigitCount is { }) sb.Append($", digitCount: {parameter.DigitCount}");
                    break;

                case ParameterType.Numeric:
                    sb.Append($"        {parameter.PropertyName}Parameter = new DiscreteAudioParameter(this, {offsetText}{parameter.Id}, {parameter.Title}, {parameter.DefaultPlainValue}");
                    sb.Append($", {parameter.Minimum}, {parameter.Maximum}, {parameter.StepCount}");
                    if (parameter.DigitCount is { }) sb.Append($", digitCount: {parameter.DigitCount}");
                    break;

                case ParameterType.Boolean:
                    sb.Append($"        {parameter.PropertyName}Parameter = new BoolAudioParameter(this, {offsetText}{parameter.Id}, {parameter.Title}, {parameter.DefaultPlainValue}");
                    break;

                case ParameterType.EnumList:
                    sb.Append($"        {parameter.PropertyName}Parameter = new StringListAudioParameter(this, {offsetText}{parameter.Id}, {parameter.Title}, [");
                    sb.Append(string.Join(", ", parameter.List.Select(p => $"\"{p}\"")));
                    sb.Append($"], {parameter.DefaultPlainValue}");
                    break;
            }

            if (parameter.ShortTitle is { }) sb.Append($", shortTitle: {parameter.ShortTitle}");
            if (parameter.Units is { }) sb.Append($", units: {parameter.Units}");
            if (parameter.ParameterFlags is { }) sb.Append($", flags: {parameter.ParameterFlags.Replace("VpBridge.Metadata.VstParameterFlags", "ParameterFlags")}");
            sb.AppendLine(");");
        }

        if (input.Units.Length > 0)
        {
            sb.AppendLine();
            foreach (var unit in input.Units)
            {
                sb.AppendLine($"        {unit.Name} = new {unit.ClassName}({unit.Id}, {offsetText}{unit.ParameterIdOffset}, \"{unit.Name}\", this);");
            }
        }

        sb.AppendLine($"    }}");
        sb.AppendLine($"}}");

        foreach (var unit in input.Units)
        {
            EmitUnit(sb, unit, isPublic, writtenUnit);
        }
    }
}
