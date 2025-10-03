using DiffPlex;
using DiffPlex.DiffBuilder;
using DiffPlex.DiffBuilder.Model;

internal static class LocApp
{
    private const string BASE_FILE = @"C:\Users\braya\source\repos\ReporteLoC\ReporteLoC\Sample_base.txt";
    private const string CURRENT_FILE = @"C:\Users\braya\source\repos\ReporteLoC\ReporteLoC\Sample.txt";


    public static void Main()
    {
        Console.WriteLine("=== LOC ===");

        if (!File.Exists(BASE_FILE) || !File.Exists(CURRENT_FILE))
        {
            Console.WriteLine("Error: no se encontraron los archivos.");
            return;
        }

        var (locsBase, loccsBase, totalBase) = ContarLineas(BASE_FILE);
        var (locsActual, loccsActual, totalActual) = ContarLineas(CURRENT_FILE);
        var (agregadas, eliminadas, modificadas) = CompararArchivos(BASE_FILE, CURRENT_FILE);

        Console.WriteLine("\n== Resultados ==");
        Console.WriteLine(">> Archivo BASE");
        Console.WriteLine($"LOCs: {locsBase}, Comentarios: {loccsBase}, Total: {totalBase}");

        Console.WriteLine("\n>> Archivo ACTUAL");
        Console.WriteLine($"LOCs: {locsActual}, Comentarios: {loccsActual}, Total: {totalActual}");

        Console.WriteLine("\n>> Comparación");
        Console.WriteLine($"Agregadas : {agregadas}");
        Console.WriteLine($"Eliminadas: {eliminadas}");
        Console.WriteLine($"Modificadas: {modificadas}");
        Console.WriteLine($"LOcm total (modificaciones): {agregadas + eliminadas + modificadas}");
    }

    private static (int locs, int loccs, int total) ContarLineas(string path)
    {
        int locs = 0, loccs = 0, total = 0;

        foreach (var rawLine in File.ReadLines(path))
        {
            var line = rawLine.Trim();
            total++;

            if (string.IsNullOrEmpty(line))
                continue;

            if (line.StartsWith("//") || line.StartsWith("/*") || line.StartsWith("*"))
                loccs++;
            else
                locs++;
        }

        return (locs, loccs, total);
    }
    public static (int agregadas, int eliminadas, int modificadas) CompararArchivos(string baseFile, string newFile)
    {
        string oldText = string.Join("\n", File.ReadLines(baseFile).Select(l => l.TrimEnd()));
        string newText = string.Join("\n", File.ReadLines(newFile).Select(l => l.TrimEnd()));

        var diff = new InlineDiffBuilder(new Differ()).BuildDiffModel(oldText, newText);

        int agregadas = 0, eliminadas = 0, modificadas = 0;
        DiffPiece? prev = null;
        foreach (var line in diff.Lines)
        {
            if (line.Type == ChangeType.Inserted) agregadas++;
            else if (line.Type == ChangeType.Deleted) eliminadas++;
            else if (line.Type == ChangeType.Modified) modificadas++;

            if (prev != null && prev.Type == ChangeType.Deleted && line.Type == ChangeType.Inserted)
            {
                eliminadas--;
                agregadas--;
                modificadas++;
            }

            prev = line;
        }

        return (agregadas, eliminadas, modificadas);
    }


    //private static (int agregadas, int eliminadas, int modificadas) CompararArchivos(string baseFile, string newFile)
    //{
    //    var baseLines = File.ReadAllLines(baseFile).Select(l => l.Trim()).ToList();
    //    var newLines = File.ReadAllLines(newFile).Select(l => l.Trim()).ToList();

    //    int agregadas = 0, eliminadas = 0, modificadas = 0;
    //    int max = Math.Max(baseLines.Count, newLines.Count);

    //    for (int i = 0; i < max; i++)
    //    {
    //        string? baseLine = i < baseLines.Count ? baseLines[i] : null;
    //        string? newLine = i < newLines.Count ? newLines[i] : null;

    //        if (baseLine == null && newLine != null) agregadas++;
    //        else if (baseLine != null && newLine == null) eliminadas++;
    //        else if (baseLine != null && newLine != null && baseLine != newLine) modificadas++;
    //    }

    //    return (agregadas, eliminadas, modificadas);
    //}




}
