// Поточні налаштування збирача
using System.Runtime;

var settings = GC.GetConfigurationVariables();

Console.WriteLine($"ядер процесора:    {Environment.ProcessorCount}");
Console.WriteLine($"Server GC:         {GCSettings.IsServerGC}");
Console.WriteLine($"Background GC:     {settings["ConcurrentGC"]}");
Console.WriteLine($"LatencyMode:       {GCSettings.LatencyMode}");
Console.WriteLine($"поріг LOH, байтів: {settings["LOHThreshold"]}");
