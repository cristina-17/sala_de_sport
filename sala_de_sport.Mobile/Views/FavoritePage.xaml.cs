using System.Collections.ObjectModel;
using sala_de_sport.Mobile.Models;

namespace sala_de_sport.Mobile.Views;

public partial class FavoritePage : ContentPage
{
    // Lista care se actualizeaza automat pe ecran
    public ObservableCollection<GymClass> FavoriteClasses { get; set; } = new ObservableCollection<GymClass>();

    public FavoritePage()
    {
        InitializeComponent();
        favListView.ItemsSource = FavoriteClasses;
        CheckEmptyState();
    }

    // Navigam catre pagina de selectie
    async void OnAddClicked(object sender, EventArgs e)
    {
        // Trimitem lista curenta catre pagina noua ca sa putem adauga in ea
        await Navigation.PushAsync(new AllClassesPage(FavoriteClasses));
    }

    // Stergem elementul din lista
    void OnDeleteClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var gymClass = (GymClass)button.CommandParameter;

        FavoriteClasses.Remove(gymClass);
        CheckEmptyState();
    }

    void CheckEmptyState()
    {
        bool isEmpty = FavoriteClasses.Count == 0;
        emptyLabel.IsVisible = isEmpty;
        favListView.IsVisible = !isEmpty;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CheckEmptyState();
    }
}