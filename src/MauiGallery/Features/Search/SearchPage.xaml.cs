namespace MauiGallery.Features.Search;

public sealed partial class SearchPage : ContentPage
{
    public SearchPage(SearchViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    // The results update as you type, so the Search key only puts the keyboard away; on iOS nothing else would.
    private void OnSearchButtonPressed(object? sender, EventArgs e) => (sender as SearchBar)?.Unfocus();
}
