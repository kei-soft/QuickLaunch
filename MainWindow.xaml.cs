using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.ComponentModel;
using System.Windows.Data;
using System.Windows.Input;

namespace QuickLaunch;

public partial class MainWindow : Window
{
    readonly Data data = Data.Load();
    readonly ObservableCollection<Item> items;
    readonly ICollectionView view;

    public MainWindow()
    {
        InitializeComponent();
        Theme.Apply(data.DarkMode);
        ThemeBtn.Content = data.DarkMode ? "라이트" : "다크";

        items = new(data.Items);
        view = CollectionViewSource.GetDefaultView(items);
        view.GroupDescriptions.Add(new PropertyGroupDescription(nameof(Item.GroupName)));
        view.Filter = o => o is Item i && Matches(i, SearchBox.Text);
        List.ItemsSource = view;
        Loaded += (_, _) => { SearchBox.Focus(); UpdateEmpty(); };
    }

    static bool Matches(Item i, string q) =>
        q.Length == 0 || i.Name.Contains(q, StringComparison.CurrentCultureIgnoreCase)
        || i.Target.Contains(q, StringComparison.CurrentCultureIgnoreCase) || i.GroupName.Contains(q, StringComparison.CurrentCultureIgnoreCase);

    #region 저장·갱신

    void Commit()
    {
        data.Items = [.. items];
        data.Save();
        view.Refresh();
        UpdateEmpty();
    }

    void UpdateEmpty() => EmptyText.Visibility = items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

    IEnumerable<string> Groups => items.Select(i => i.GroupName).Distinct();

    #endregion

    #region 추가·편집·삭제

    void OnAdd(object s, RoutedEventArgs e) => Add(new Item());

    void Add(Item it)
    {
        if (new EditDialog(it, Groups, true) { Owner = this }.ShowDialog() != true) return;
        items.Add(it); Commit();
    }

    void Edit(Item it)
    {
        if (new EditDialog(it, Groups, false) { Owner = this }.ShowDialog() != true) return;
        Commit();
    }

    /// <summary>탐색기에서 폴더·파일, 브라우저에서 링크를 끌어다 놓으면 바로 등록.</summary>
    void OnDrop(object s, DragEventArgs e)
    {
        var added = new List<string>();
        if (e.Data.GetData(DataFormats.FileDrop) is string[] paths) added.AddRange(paths);
        else if (e.Data.GetData(DataFormats.UnicodeText) is string t && t.StartsWith("http")) added.Add(t.Trim());
        foreach (var p in added)
            items.Add(new Item { Name = EditDialog.DefaultName(p), Target = p });
        if (added.Count > 0) Commit();
    }

    #endregion

    #region 실행

    void Launch(Item it)
    {
        var err = it.Launch();
        if (err != null) MessageBox.Show(this, err, "실행할 수 없습니다", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    void OnRowClick(object s, MouseButtonEventArgs e) { if (((ListBoxItem)s).DataContext is Item it) Launch(it); }

    void OnRowRightDown(object s, MouseButtonEventArgs e) => ((ListBoxItem)s).IsSelected = true;

    void OnListKey(object s, KeyEventArgs e)
    {
        if (List.SelectedItem is not Item it) return;
        if (e.Key == Key.Enter) Launch(it);
        else if (e.Key == Key.Delete) Delete(it);
    }

    void OnSearch(object s, TextChangedEventArgs e) => view.Refresh();

    /// <summary>검색창에서 Enter → 첫 결과 실행, ↓ → 목록으로 이동.</summary>
    void OnSearchKey(object s, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && view.Cast<Item>().FirstOrDefault() is { } first) { Launch(first); e.Handled = true; }
        else if (e.Key == Key.Escape) SearchBox.Clear();
    }

    #endregion

    #region 우클릭 메뉴

    Item? Selected => List.SelectedItem as Item;

    void OnMenuLaunch(object s, RoutedEventArgs e) { if (Selected is { } it) Launch(it); }
    void OnMenuEdit(object s, RoutedEventArgs e) { if (Selected is { } it) Edit(it); }
    void OnMenuReveal(object s, RoutedEventArgs e) => Selected?.Reveal();
    void OnMenuDelete(object s, RoutedEventArgs e) { if (Selected is { } it) Delete(it); }

    void Delete(Item it)
    {
        if (MessageBox.Show(this, $"'{it.Name}' 항목을 목록에서 삭제할까요?\n(실제 파일은 지워지지 않습니다)", "삭제", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        items.Remove(it); Commit();
    }

    #endregion

    void OnToggleTheme(object s, RoutedEventArgs e)
    {
        data.DarkMode = !data.DarkMode;
        Theme.Apply(data.DarkMode);
        ThemeBtn.Content = data.DarkMode ? "라이트" : "다크";
        data.Save();
    }
}
