using System.Text.Json;

namespace VpBridge.CodeGen;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length < 3)
        {
            Console.WriteLine("Usage: VpBridge.CodeGen <input_directory> <output_directory> <type_mapping_json>");
            Console.WriteLine("Example: VpBridge.CodeGen pluginterfaces\\vst VpBridge nameReplace.json");
            return;
        }

        string inputDir = args[0];
        string outputPath = args[1];
        string typeMappingFile = args[2];

        if (!Directory.Exists(inputDir))
        {
            Console.WriteLine($"Error: Input directory '{inputDir}' does not exist.");
            return;
        }

        if (!File.Exists(typeMappingFile))
        {
            Console.WriteLine($"Error: Type mapping file '{typeMappingFile}' does not exist.");
            return;
        }

        var outputDirectory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDirectory) && !Directory.Exists(outputDirectory))
        {
            Directory.CreateDirectory(outputDirectory);
        }

        // Load custom type mappings if provided
        Dictionary<string, TypeMappingInfo> customTypeMappings;
        Dictionary<string, MemberMappingInfo> custumMemberMappings;
        try
        {
            (customTypeMappings, custumMemberMappings) = TypeMappingInfo.LoadMappings(typeMappingFile);
            Console.WriteLine($"Loaded {customTypeMappings.Count} custom type mappings from '{typeMappingFile}'");
            Console.WriteLine($"Loaded {custumMemberMappings.Count} custom member mappings from '{typeMappingFile}'");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading type mapping file: {ex.Message}");
            return;
        }

        var cppHeaderLoader = new CppHeaderLoader(customTypeMappings);
        var generator = new CsCodeGenerator(customTypeMappings, custumMemberMappings);

        var headerFiles = Directory.GetFiles(inputDir, "*.h", SearchOption.AllDirectories);

        var interfaces = new List<InterfaceInfo>();
        var structs = new List<StructInfo>();
        var enums = new List<EnumInfo>();

        foreach (var headerFile in headerFiles)
        {
            Console.WriteLine($"Processing: {headerFile}");

            interfaces.AddRange(cppHeaderLoader.LoadInterfaces(headerFile));
            structs.AddRange(cppHeaderLoader.LoadStructs(headerFile));
            enums.AddRange(cppHeaderLoader.LoadEnums(headerFile));

        }
        generator.GenerateCSharpFile(interfaces.DistinctBy(e => e.Name).OrderBy(e => e.Name), outputPath);
        generator.GenerateCSharpFile(structs.DistinctBy(e => e.Name).OrderBy(e => e.Name), outputPath);
        generator.GenerateCSharpFile(enums.DistinctBy(e => e.Name).OrderBy(e => e.Name), outputPath);

        Console.WriteLine("Code generation completed.");
    }
}
