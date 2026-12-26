using System.IO;
using System.Windows;
using Microsoft.Win32;

namespace QuickLaunch;

public partial class EditDialog : Window
{
    readonly Item item;

    public EditDialog(Item item, IEnumerable<string> groups, bool isNew)
    {
        InitializeComponent();
        this.item = item;
        Heading.Text = isNew ? "항목 추가" : "항목 편집";
        TargetBox.Text = item.Target; NameBox.Text = item.Name; ArgsBox.Text = item.Args;
        GroupBox.ItemsSource = groups; GroupBox.Text = item.Group;
        Loaded += (_, _) => TargetBox.Focus();
    }

    void OnBrowseFile(object s, RoutedEventArgs e)
    {
        var d = new OpenFileDialog { CheckFileExists = false, DereferenceLinks = false }; // .lnk 자체를 고를 수 있게
        if (d.ShowDialog(this) == true) SetTarget(d.FileName);
    }

    void OnBrowseFolder(object s, RoutedEventArgs e)
    {
        var d = new OpenFolderDialog();
        if (d.ShowDialog(this) == true) SetTarget(d.FolderName);
    }

    void SetTarget(string path) { TargetBox.Text = path; if (string.IsNullOrWhiteSpace(NameBox.Text)) NameBox.Text = DefaultName(path); }

    /// <summary>경로면 파일(폴더)명, 주소면 호스트명.</summary>
    public static string DefaultName(string t)
    {
        if (Uri.TryCreate(t, UriKind.Absolute, out var u) && u.Scheme.StartsWith("http")) return u.Host.Replace("www.", "");
        var n = Path.GetFileNameWithoutExtension(t.TrimEnd('\\'));
        return n.Length > 0 ? n : t;
    }

    void OnSave(object s, RoutedEventArgs e)
    {
        var t = TargetBox.Text.Trim().Trim('"'); // 탐색기 "경로로 복사"의 따옴표 제거
        if (t.Length == 0) { TargetBox.Focus(); return; }
        // www.naver.com처럼 스킴 없이 입력한 웹 주소 보정: 경로가 아니고 점이 있으면 https를 붙인다
        if (!t.Contains("://") && !Path.IsPathRooted(t) && !File.Exists(t) && !Directory.Exists(t) && t.Contains('.') && !t.Contains('\\'))
            t = "https://" + t;
        item.Target = t;
        item.Name = string.IsNullOrWhiteSpace(NameBox.Text) ? DefaultName(t) : NameBox.Text.Trim();
        item.Group = GroupBox.Text.Trim(); item.Args = ArgsBox.Text.Trim();
        DialogResult = true;
    }
}
