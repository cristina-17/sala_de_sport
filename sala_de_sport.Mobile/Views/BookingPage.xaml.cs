using sala_de_sport.Mobile.Views;
using sala_de_sport.Mobile.Models;
using sala_de_sport.Mobile.Data;
using Plugin.LocalNotification;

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
        await CheckGymProximity();
    }

    async Task LoadBookings()
    {
        var bookings = await _restService.RefreshDataAsync();
        listView.ItemsSource = bookings;
        CheckForReminders(bookings);
    }

    private void CheckForReminders(List<Booking> bookings)
    {
        foreach (var b in bookings)
        {
            if (b.Data.Date == DateTime.Today.AddDays(1))
            {
                var request = new NotificationRequest
                {
                    Title = "Reminder Sal?",
                    Description = $"Mâine ai clasa {b.GymClass?.Nume}!",
                    Schedule = { NotifyTime = DateTime.Now.AddSeconds(5) }
                };
                LocalNotificationCenter.Current.Show(request);
            }
        }
    }

    private async Task CheckGymProximity()
    {
        try
        {
            var location = await Geolocation.Default.GetLocationAsync();
            if (location != null)
            {
                Location gymLoc = new Location(46.7712, 23.5923);
                double distance = Location.CalculateDistance(location, gymLoc, DistanceUnits.Kilometers);

                if (distance < 1.0)
                {
                    var req = new NotificationRequest { Title = "E?ti aproape!", Description = "Treci pe la sal??" };
                    await LocalNotificationCenter.Current.Show(req);
                }
            }
        }
        catch { }
    }

    async void OnAddBookingClicked(object sender, EventArgs e)
    {
    }
}