string[] all = Environment.GetCommandLineArgs();
Console.WriteLine($"args.Length = {args.Length}, GetCommandLineArgs().Length = {all.Length}");
Console.WriteLine($"GetCommandLineArgs()[0] закінчується на: {Path.GetFileName(all[0])}");
for (int i = 1; i < all.Length; i++)
{
    Console.WriteLine($"[{i}] {all[i]}");
}
