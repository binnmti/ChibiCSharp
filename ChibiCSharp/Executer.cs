using System.Diagnostics;

namespace ChibiCSharp;

public static class Executer
{
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(5);

    // TODO:実行ファイルのパスを指定した方がよさげ。フルパスがおかしい。。
    public static string Run(string assembly)
    {
        var name = $"ChibiCSharp{Guid.NewGuid():N}";
        File.WriteAllText($"{name}.cil", assembly);
        try
        {
            using var ilasm = Start("ilasm.exe", $"{name}.cil");
            ilasm.WaitForExit();
            if (ilasm.ExitCode != 0) return "実行できないコードです";

            using var exe = Start($"{name}.exe", "");
            if (exe.WaitForExit(Limit)) return exe.ExitCode.ToString();
            exe.Kill();
            exe.WaitForExit();
            return "5秒で終わらなかったので止めました";
        }
        finally
        {
            File.Delete($"{name}.cil");
            File.Delete($"{name}.exe");
        }
    }

    private static Process Start(string exeName, string arguments)
        => Process.Start(new ProcessStartInfo(exeName)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            Arguments = arguments,
        })!;
}
