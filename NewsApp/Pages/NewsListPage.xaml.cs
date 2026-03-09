using NewsApp.Models;
using NewsApp.Services;

namespace NewsApp.Pages;

public partial class NewsListPage : ContentPage
{
    private readonly string _categoryName;
    private readonly List<Article> _articles = new();

    public NewsListPage(string categoryName)
    {
        InitializeComponent();
        _categoryName = categoryName;
        Title = categoryName;
        CvNews.SelectionChanged += CvNews_SelectionChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_articles.Count == 0)
        {
            await LoadNewsAsync();
        }
    }

    private async Task LoadNewsAsync()
    {
        try
        {
            var apiService = new ApiService();
            var newsResult = await apiService.GetNews(_categoryName);

            if (newsResult?.Articles != null)
            {
                _articles.Clear();
                _articles.AddRange(newsResult.Articles);
                CvNews.ItemsSource = null;
                CvNews.ItemsSource = _articles;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Unable to load news: {ex.Message}", "OK");
        }
    }

    private async void CvNews_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection == null || e.CurrentSelection.Count == 0)
            return;

        var selectedArticle = e.CurrentSelection[0] as Article;
        if (selectedArticle == null)
            return;

        await Navigation.PushAsync(new NewsDetailPage(selectedArticle));
        CvNews.SelectedItem = null;
    }
}