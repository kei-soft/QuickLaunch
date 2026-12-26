using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace QuickLaunch;

/// <summary>런처 항목 하나. 종류(폴더/웹/파일)는 Target에서 그때그때 판단한다.</summary>
public sealed class Item
{
    public string Name { get; set; } = "";
    /// <summary>폴더·파일 경로 또는 http(s) 주소.</summary>
    public string Target { get; set; } = "";
    public string Args { get; set; } = "";
    public string Group { get; set; } = "";

    [System.Text.Json.Serialization.JsonIgnore] public bool IsUrl => Target.Contains("://");
    [System.Text.Json.Serialization.JsonIgnore] public string GroupName => string.IsNullOrWhiteSpace(Group) ? "기본" : Group.Trim();
    [System.Text.Json.Serialization.JsonIgnore] public string Glyph => IsUrl ? "\uE774" : "\uED25"; // 지구본 / 폴더 (아이콘을 못 얻었을 때)

    ImageSource? icon; bool iconTried;
    /// <summary>탐색기와 같은 연결 아이콘. 웹 주소거나 실패하면 null → Glyph를 보여 준다.</summary>
    [System.Text.Json.Serialization.JsonIgnore] public ImageSource? Icon
    {
        get
        {
            if (iconTried || IsUrl) return icon;
            iconTried = true;
            try
            {
                using var ic = System.Drawing.Icon.ExtractAssociatedIcon(Target.TrimEnd('\\')) ;
                if (ic != null)
                {
                    icon = Imaging.CreateBitmapSourceFromHIcon(ic.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                    icon.Freeze();
                }
            }
            catch { } // 없는 경로 등 → 글리프로 대체
            return icon;
        }
    }

    /// <summary>실행. 실패하면 이유를 돌려준다(null이면 성공).</summary>
    public string? Launch()
    {
        try
        {
            var psi = new ProcessStartInfo(Target) { UseShellExecute = true, Arguments = Args };
            if (!IsUrl && File.Exists(Target)) psi.WorkingDirectory = Path.GetDirectoryName(Target) ?? "";
            else if (!IsUrl && !Directory.Exists(Target)) return $"경로를 찾을 수 없습니다:\n{Target}";
            Process.Start(psi);
            return null;
        }
        catch (Exception e) { return e.Message; }
    }

    /// <summary>탐색기에서 위치 보기 (웹 주소는 해당 없음).</summary>
    public void Reveal()
    {
        if (IsUrl) return;
        if (Directory.Exists(Target)) Process.Start("explorer.exe", $"\"{Target}\"");
        else if (File.Exists(Target)) Process.Start("explorer.exe", $"/select,\"{Target}\"");
    }
}

/// <summary>%APPDATA%\QuickLaunch\data.json 한 파일에 항목과 설정을 저장한다.</summary>
sealed class Data
{
    public bool DarkMode { get; set; }
    public List<Item> Items { get; set; } = [];

    static string FilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "QuickLaunch", "data.json");

    public static Data Load()
    {
        try { return JsonSerializer.Deserialize<Data>(File.ReadAllText(FilePath)) ?? new(); }
        catch { return new(); } // 없거나 손상 → 빈 상태
    }

    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
    }
}
