using sala_de_sport.Mobile.Models;
using sala_de_sport.Mobile.Data;

namespace sala_de_sport.Mobile.Views;

public partial class BookingPage : ContentPage
{
    RestService _restService = new RestService();

    public BookingPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadBookings();
    }

    async Task LoadBookings()
    {
        try
        {
            var bookings = await _restService.RefreshDataAsync();
            listView.ItemsSource = bookings;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", "Nu s-au putut incarca datele: " + ex.Message, "OK");
        }
    }

    async void OnAddBookingClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new BookingEntryPage());
    }

    public Command<Booking> DeleteCommand => new Command<Booking>(async (booking) =>
    {
        bool confirm = await DisplayAlert("Confirmare", "Sigur stergi aceasta rezervare?", "Da", "Nu");
        if (confirm)
        {
            await _restService.DeleteBookingAsync(booking.ID);
            await LoadBookings();
        }
    });
}