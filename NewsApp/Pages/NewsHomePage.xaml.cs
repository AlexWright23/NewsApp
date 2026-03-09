using NewsApp.Models;

namespace NewsApp.Pages;

public partial class NewsHomePage : ContentPage
{
    public List<Category> CategoryList { get; set; } = new()
    {
        new Category(){Name="World", ImageUrl="world.png"},
        new Category(){Name="Nation", ImageUrl="nation.png"},
        new Category(){Name="Business", ImageUrl="business.png"},
        new Category(){Name="Technology", ImageUrl="technology.png"},
        new Category(){Name="Entertainment", ImageUrl="entertainment.png"},
        new Category(){Name="Sports", ImageUrl="sports.png"},
        new Category(){Name="Science", ImageUrl="science.png"},
        new Category(){Name="Health", ImageUrl="health.png"},
    };

    public NewsHomePage()
    {
        InitializeComponent();
        CvCategories.ItemsSource = CategoryList;
        CvCategories.SelectionChanged += CvCategories_SelectionChanged;
    }

    private async void CvCategories_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection == null || e.CurrentSelection.Count == 0)
            return;

        var selectedCategory = e.CurrentSelection[0] as Category;
        if (selectedCategory == null)
            return;

        await Navigation.PushAsync(new NewsListPage(selectedCategory.Name));
        CvCategories.SelectedItem = null;
    }
}