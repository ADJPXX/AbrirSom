using System.Diagnostics;

namespace Abrirsom;

public static class Program
{
    public static void Main(string[] args)
    {
        var abrirSom = Process.Start(new ProcessStartInfo
        {
            FileName = "ms-settings:apps-volume",
            UseShellExecute = true
        });
        
        abrirSom?.WaitForExit();
    }
}