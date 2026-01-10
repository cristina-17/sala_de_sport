using sala_de_sport.Mobile.Models;
using sala_de_sport.Mobile.Data;
using System.Collections.ObjectModel;
using System.Linq;

namespace sala_de_sport.Mobile.Views;

public partial class AllClassesPage : ContentPage
{
    RestService _restService = new RestService();
    ObservableCollection<GymClass> _targetList;

    public AllClassesPage(ObservableCollection<GymClass> targetList)
    {
        InitializeComponent();
        _targetList = targetList;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {

            var classes = await _restService.GetGymClassesAsync();

            allClassesList.ItemsSource = classes;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", "Nu s-au putut incarca clasele: " + ex.Message, "OK");
        }
    }

    async void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is GymClass selectedClass)
        {
            bool exists = _targetList.Any(c => c.ID == selectedClass.ID);

            if (!exists)
            {
                _targetList.Add(selectedClass);
                await DisplayAlert("Succes", "Clasa a fost adaugata la favorite!", "OK");
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Info", "Aceasta clasa este deja la favorite.", "OK");
            }

            ((ListView)sender).SelectedItem = null;
        }
    }
}