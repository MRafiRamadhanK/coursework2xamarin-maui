namespace coursework;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    // Fungsi yang dijalankan saat tombol Start diklik
    private async void OnStartClicked(object sender, EventArgs e)
    {
        // Navigasi ke Tab dengan route "HikesListTab" (Halaman List)
        // "//" berarti kita mereset tumpukan navigasi dan pindah ke jalur utama lain
        await Shell.Current.GoToAsync("//HikesListTab");
    }
}