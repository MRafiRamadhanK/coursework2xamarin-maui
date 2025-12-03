namespace coursework;

public partial class HikesListPage : ContentPage
{
    DatabaseService _dbService;

    public HikesListPage()
    {
        InitializeComponent();
        _dbService = new DatabaseService();
    }

    // Dipanggil setiap kali halaman ini muncul
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        HikesCollection.ItemsSource = await _dbService.GetHikesAsync();
    }

    // Fungsi Delete
    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var swipeItem = sender as SwipeItem;
        var hike = swipeItem.CommandParameter as Hike;

        bool confirm = await DisplayAlert("Confirm", $"Delete {hike.Name}?", "Yes", "No");
        if (confirm)
        {
            await _dbService.DeleteHikeAsync(hike);
            OnAppearing(); // Refresh list
        }
    }

    // Fungsi Edit (Tap pada item)
    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Hike selectedHike)
        {
            // Pindah ke halaman Entry tapi bawa ID data yang dipilih
            await Shell.Current.GoToAsync($"{nameof(HikeEntryPage)}?Id={selectedHike.Id}");
        }
        // Hapus seleksi supaya bisa diklik lagi
        HikesCollection.SelectedItem = null;
    }
}