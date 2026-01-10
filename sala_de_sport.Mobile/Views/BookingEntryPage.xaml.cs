using sala_de_sport.Mobile.Models;
using sala_de_sport.Mobile.Data;

namespace sala_de_sport.Mobile.Views;

public partial class BookingEntryPage : ContentPage
{
    RestService _restService = new RestService();

    public BookingEntryPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            var classes = await _restService.GetGymClassesAsync();

            if (classes.Count == 0)
            {
                await DisplayAlert("Info", "Nu exista clase definite in baza de date.", "OK");
            }

            classPicker.ItemsSource = classes;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", "Nu s-au putut incarca clasele: " + ex.Message, "OK");
        }
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var selectedClass = (GymClass)classPicker.SelectedItem;

        if (selectedClass == null)
        {
            await DisplayAlert("Atentie", "Selecteaza o clasa!", "OK");
            return;
        }

        var newBooking = new Booking
        {
            GymClassID = selectedClass.ID,
            Data = datePicker.Date.Add(timePicker.Time)
        };

        try
        {
            await _restService.SaveBookingAsync(newBooking);
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", "Salvare esuata: " + ex.Message, "OK");
        }
    }
}