using System.IO;

namespace RelayTerm;

// Builds the POSIX commands that the SFTP menu types into the command box.
internal static class ShellCommands
{
    private static readonly string[] Tarballs = [".tar.gz", ".tgz", ".tar.bz2", ".tar.xz", ".tar"];
    // Java archives are zip files.
    private static readonly string[] Zips = [".zip", ".jar", ".war", ".ear"];

    // Single quotes stop every shell expansion. Control characters would act as key presses.
    private static string Quote(string value) => value.Any(char.IsControl)
        ? throw new ArgumentException("이름에 제어 문자가 있어 명령으로 만들 수 없습니다.")
        : "'" + value.Replace("'", @"'\''") + "'";

    private static string Child(string directory, string name) => directory.TrimEnd('/') + "/" + name;

    private static string? Extension(string name) => Tarballs.Concat(Zips)
        .FirstOrDefault(e => name.Length > e.Length && name.EndsWith(e, StringComparison.OrdinalIgnoreCase));

    private static bool Zip(string name) => Zips.Any(e => name.EndsWith(e, StringComparison.OrdinalIgnoreCase));

    internal static bool IsArchive(string name) => Extension(Path.GetFileName(name)) != null;

    // Only the formats the compress menu creates; the others are just read.
    internal static bool CanCompress(string name) => IsArchive(name) &&
        new[] { ".tar.gz", ".tgz", ".tar", ".zip" }.Any(e => name.EndsWith(e, StringComparison.OrdinalIgnoreCase));

    internal static string Vi(string path) => "vi " + Quote(path);

    internal static string List(string path) => (Zip(path) ? "unzip -l " : "tar -tvf ") + Quote(path);

    // mkdir fails on an existing folder, so nothing is ever overwritten.
    internal static string Extract(string directory, string name)
    {
        var folder = Quote(Child(directory, name[..^Extension(name)!.Length]));
        var source = Quote(Child(directory, name));
        return $"mkdir {folder} && " + (Zip(name) ? $"unzip -n {source} -d {folder}" : $"tar -xf {source} -C {folder}");
    }

    internal static string Compress(string directory, string archive, IEnumerable<string> names)
    {
        var target = Quote(Child(directory, archive));
        // "./" keeps a name that starts with '-' from being read as a zip option.
        if (Zip(archive))
            return $"(cd {Quote(directory)} && zip -r {target} {string.Join(' ', names.Select(n => Quote(n.StartsWith('-') ? "./" + n : n)))})";
        var mode = archive.EndsWith(".tar", StringComparison.OrdinalIgnoreCase) ? "-cf" : "-czf";
        return $"tar {mode} {target} -C {Quote(directory)} -- {string.Join(' ', names.Select(Quote))}";
    }

    // Binary files contain NUL bytes. UTF-16 text does too, but announces itself with a BOM.
    internal static bool IsText(ReadOnlySpan<byte> content) =>
        content is [0xFF, 0xFE, ..] or [0xFE, 0xFF, ..] || !content.Contains((byte)0);
}
