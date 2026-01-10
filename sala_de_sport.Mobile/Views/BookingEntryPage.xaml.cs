using sala_de_sport.Mobile.Models;
using sala_de_sport.Mobile.Data;
using System.Linq;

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
            var bookings = await _restService.RefreshDataAsync();

            classPicker.ItemsSource = bookings
                .Select(b => b.GymClass)
                .Where(g => g != null)
                .DistinctBy(g => g.ID)
                .ToList();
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