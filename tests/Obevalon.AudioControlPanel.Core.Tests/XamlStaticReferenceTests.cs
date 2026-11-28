// SPDX-License-Identifier: GPL-3.0-or-later
using System.Reflection;
using System.Text.RegularExpressions;

namespace Obevalon.AudioControlPanel.Core.Tests;

/// <summary>
/// XAML does not type-convert {x:Static} values, so a string member bound to a Uri property
/// (e.g. Hyperlink.NavigateUri) fails at runtime only. Catch it here instead.
/// </summary>
public partial class XamlStaticReferenceTests
{
    [Fact]
    public void AppInfoReferences_ExistAndHaveTheRightType()
    {
        var root = FindRepositoryRoot();
        var xamlFiles = Directory.GetFiles(Path.Combine(root, "src", "Obevalon.AudioControlPanel"), "*.xaml", SearchOption.AllDirectories);
        var checkedReferences = 0;

        foreach (var file in xamlFiles)
        {
            foreach (Match match in AppInfoReference().Matches(File.ReadAllText(file)))
            {
                var property = match.Groups["property"].Value;
                var member = match.Groups["member"].Value;
                var type = MemberType(member);

                Assert.True(type is not null, $"{Path.GetFileName(file)}: AppInfo.{member} does not exist");
                var expected = property == "NavigateUri" ? typeof(Uri) : typeof(string);
                Assert.True(type == expected, $"{Path.GetFileName(file)}: {property} needs {expected.Name}, AppInfo.{member} is {type!.Name}");
                checkedReferences++;
            }
        }

        Assert.True(checkedReferences > 0);
    }

    private static Type? MemberType(string name)
    {
        var member = typeof(AppInfo).GetMember(name, BindingFlags.Public | BindingFlags.Static).SingleOrDefault();
        return member switch
        {
            FieldInfo field => field.FieldType,
            PropertyInfo prop => prop.PropertyType,
            _ => null,
        };
    }

    private static string FindRepositoryRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "ObevalonAudioControlPanel.slnx")))
        {
            dir = dir.Parent;
        }

        return dir?.FullName ?? throw new InvalidOperationException("Repository root not found.");
    }

    [GeneratedRegex("""(?<property>[A-Za-z.]+)="\{x:Static core:AppInfo\.(?<member>\w+)\}""")]
    private static partial Regex AppInfoReference();
}
