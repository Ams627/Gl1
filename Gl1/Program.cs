using System;
using System.IO;

namespace Gl1;

public class Program
{
    private static void Main(string[] args)
    {
        try
        {
            Console.WriteLine(GetInt());
        }
        catch (Exception ex)
        {
            var fullname = System.Reflection.Assembly.GetEntryAssembly().Location;
            var progname = Path.GetFileNameWithoutExtension(fullname);
            Console.Error.WriteLine($"{progname} Error: {ex.Message}");
        }
    }

    public static int GetInt() => 10;
}
