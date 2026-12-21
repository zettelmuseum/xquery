using System.Diagnostics;
using Saxon.Api;

internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            PrintUsage();
            return 2;
        }

        string? queryFile = null;
        string? queryText = null;
        string? sourceFile = null;
        string? outputFile = null;
        bool showTiming = false;

        try
        {
            for (int i = 0; i < args.Length; i++)
            {
                string arg = args[i];

                if (arg is "-h" or "--help" or "-?")
                {
                    PrintUsage();
                    return 0;
                }
                if (arg is "--version" or "version")
                {
                    var p = new Processor();
                    Console.WriteLine($"{p.ProductTitle} {p.ProductVersion}");
                    return 0;
                }
                if (arg == "-t")
                {
                    showTiming = true;
                    continue;
                }

                if (arg.StartsWith("-qs:", StringComparison.Ordinal))
                {
                    queryText = arg[4..];
                    continue;
                }
                if (arg == "-qs")
                {
                    queryText = NextValue(args, ref i, arg);
                    continue;
                }
                if (arg.StartsWith("-q:", StringComparison.Ordinal))
                {
                    queryFile = arg[3..];
                    continue;
                }
                if (arg == "-q")
                {
                    queryFile = NextValue(args, ref i, arg);
                    continue;
                }
                if (arg.StartsWith("-s:", StringComparison.Ordinal))
                {
                    sourceFile = arg[3..];
                    continue;
                }
                if (arg == "-s")
                {
                    sourceFile = NextValue(args, ref i, arg);
                    continue;
                }
                if (arg.StartsWith("-o:", StringComparison.Ordinal))
                {
                    outputFile = arg[3..];
                    continue;
                }
                if (arg == "-o")
                {
                    outputFile = NextValue(args, ref i, arg);
                    continue;
                }

                throw new ArgumentException($"Unknown option or unexpected argument: {arg}");
            }

            if ((queryFile is null) == (queryText is null))
                throw new ArgumentException("Specify exactly one query using -q:FILE or -qs:EXPRESSION.");

            var timer = Stopwatch.StartNew();
            var processor = new Processor();
            var compiler = processor.NewXQueryCompiler();
            compiler.XQueryLanguageVersion = "3.1";

            XQueryExecutable executable;
            if (queryFile is not null)
            {
                string fullQueryPath = Path.GetFullPath(queryFile);
                compiler.BaseUri = new Uri(fullQueryPath);
                using FileStream queryStream = File.OpenRead(fullQueryPath);
                executable = compiler.Compile(queryStream);
            }
            else
            {
                string currentDirectory = Path.GetFullPath(".") + Path.DirectorySeparatorChar;
                compiler.BaseUri = new Uri(currentDirectory);
                executable = compiler.Compile(queryText!);
            }

            XQueryEvaluator evaluator = executable.Load();

            if (sourceFile is not null)
            {
                string fullSourcePath = Path.GetFullPath(sourceFile);
                var documentBuilder = processor.NewDocumentBuilder();
                evaluator.ContextItem = documentBuilder.Build(new Uri(fullSourcePath));
            }

            Stream output = outputFile is null || outputFile == "-"
                ? Console.OpenStandardOutput()
                : File.Create(outputFile);

            using (output)
            {
                Serializer serializer = processor.NewSerializer(output);
                serializer.SetOutputProperty(Serializer.OMIT_XML_DECLARATION, "yes");
                evaluator.Run(serializer);
                output.Flush();
            }

            timer.Stop();
            if (showTiming)
            {
                Console.Error.WriteLine($"{processor.ProductTitle} {processor.ProductVersion}");
                Console.Error.WriteLine($"Query completed in {timer.ElapsedMilliseconds} ms");
            }

            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"xquery-cli: {ex.Message}");
            return 1;
        }
    }

    private static string NextValue(string[] args, ref int index, string option)
    {
        if (index + 1 >= args.Length)
            throw new ArgumentException($"Missing value for {option}.");
        return args[++index];
    }

    private static void PrintUsage()
    {
        Console.WriteLine("xquery-cli - SaxonCS-HE XQuery 3.1");
        Console.WriteLine("Usage:");
        Console.WriteLine("  xquery-cli -q:FILE [-s:XMLFILE] [-o:FILE] [-t]");
        Console.WriteLine("  xquery-cli -qs:EXPRESSION [-s:XMLFILE] [-o:FILE] [-t]");
        Console.WriteLine("  xquery-cli --version");
        Console.WriteLine();
        Console.WriteLine("Options:");
        Console.WriteLine("  -q:FILE       Read the XQuery from a file");
        Console.WriteLine("  -qs:EXPR      Read the XQuery expression from the command line");
        Console.WriteLine("  -s:XMLFILE    Set the XML document as the context item");
        Console.WriteLine("  -o:FILE       Write the result to a file (default: stdout)");
        Console.WriteLine("  -t            Print product version and elapsed time to stderr");
        Console.WriteLine("  -h, --help    Show this help");
    }
}
