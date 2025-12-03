namespace coursework;

[QueryProperty(nameof(HikeId), "Id")] // Menerima ID jika mode Edit
public partial class HikeEntryPage : ContentPage
{
    DatabaseService _dbService;
    Hike _currentHike; // Menyimpan data yang sedang diedit

    public HikeEntryPage()
    {
        InitializeComponent();
        _dbService = new DatabaseService();
        _currentHike = new Hike();
    }

    // Properti untuk menerima ID dari halaman List (Fitur Edit)
    public string HikeId
    {
        set
        {
            LoadHike(value);
        }
    }

    private async void LoadHike(string id)
    {
        int hikeId = int.Parse(id);
        var hikes = await _dbService.GetHikesAsync();
        var hike = hikes.Find(h => h.Id == hikeId);

        if (hike != null)
        {
            _currentHike = hike;
            // Isi form dengan data yang ada
            NameEntry.Text = hike.Name;
            LocationEntry.Text = hike.Location;
            HikeDatePicker.Date = hike.Date;
            ParkingSwitch.IsToggled = hike.Parking;
            LengthEntry.Text = hike.Length.ToString();
            DifficultyPicker.SelectedItem = hike.Difficulty;
            DescEntry.Text = hike.Description;
            this.Title = "Edit Hike"; // Ubah judul halaman
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameEntry.Text) || string.IsNullOrWhiteSpace(LocationEntry.Text))
        {
            await DisplayAlert("Error", "Name and Location are required", "OK");
            return;
        }

        // Update object _currentHike dengan data baru dari form
        _currentHike.Name = NameEntry.Text;
        _currentHike.Location = LocationEntry.Text;
        _currentHike.Date = HikeDatePicker.Date;
        _currentHike.Parking = ParkingSwitch.IsToggled;
        _currentHike.Length = double.TryParse(LengthEntry.Text, out double l) ? l : 0;
        _currentHike.Difficulty = DifficultyPicker.SelectedItem?.ToString();
        _currentHike.Description = DescEntry.Text;

        await _dbService.SaveHikeAsync(_currentHike);
        await DisplayAlert("Success", "Hike saved successfully!", "OK");

        // Bersihkan form setelah simpan (jika ini tambah baru)
        if (this.Title == "Add New Hike")
            OnClearClicked(sender, e);
        else
            await Shell.Current.GoToAsync(".."); // Kembali ke list jika mode edit
    }

    private void OnClearClicked(object sender, EventArgs e)
    {
        _currentHike = new Hike(); // Reset object
        NameEntry.Text = string.Empty;
        LocationEntry.Text = string.Empty;
        LengthEntry.Text = string.Empty;
        DescEntry.Text = string.Empty;
        HikeDatePicker.Date = DateTime.Now;
        ParkingSwitch.IsToggled = false;
        DifficultyPicker.SelectedIndex = -1;
        this.Title = "Add New Hike";
    }
}