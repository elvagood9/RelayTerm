using System.Text;
using RelayTerm;

internal static partial class Program
{
    private static void FileCommands()
    {
        Check(ShellCommands.Vi("/a/it's $x") == @"vi '/a/it'\''s $x'", "shell command");
        Check(ShellCommands.List("/a/x.zip") == "unzip -l '/a/x.zip'", "shell command");
        Check(ShellCommands.List("/a/x.tar.gz") == "tar -tvf '/a/x.tar.gz'", "shell command");
        Check(ShellCommands.Extract("/a", "x.tar.gz") == "mkdir '/a/x' && tar -xf '/a/x.tar.gz' -C '/a/x'", "shell command");
        Check(ShellCommands.Extract("/", "x.ZIP") == "mkdir '/x' && unzip -n '/x.ZIP' -d '/x'", "shell command");
        Check(ShellCommands.Compress("/a", "o.tar.gz", ["-f", "b c"]) == "tar -czf '/a/o.tar.gz' -C '/a' -- '-f' 'b c'", "shell command");
        Check(ShellCommands.Compress("/a", "o.tar", ["b"]) == "tar -cf '/a/o.tar' -C '/a' -- 'b'", "shell command");
        Check(ShellCommands.Compress("/a", "o.zip", ["-f"]) == "(cd '/a' && zip -r '/a/o.zip' './-f')", "shell command");
        Check(ShellCommands.IsArchive("a.tgz") && !ShellCommands.IsArchive("a.gz") && !ShellCommands.IsArchive(".zip"), "shell command");
        Check(ShellCommands.List("/a/x.jar") == "unzip -l '/a/x.jar'", "jar list");
        Check(ShellCommands.Extract("/a", "x.WAR") == "mkdir '/a/x' && unzip -n '/a/x.WAR' -d '/a/x'", "war extract");
        Check(ShellCommands.CanCompress("a.zip") && !ShellCommands.CanCompress("a.jar") && !ShellCommands.CanCompress("a.tar.xz"), "formats");
        Reject(() => ShellCommands.Vi("/a/b\nrm -rf c"), "Control character accepted.");
    }

    private static void TextDetection()
    {
        Check(ShellCommands.IsText("hello\n한글"u8), "shell command");
        Check(ShellCommands.IsText([]), "shell command");
        Check(ShellCommands.IsText([.. Encoding.Unicode.GetPreamble(), .. Encoding.Unicode.GetBytes("a")]), "shell command");
        Check(!ShellCommands.IsText([1, 0, 2]), "shell command");
    }
}
