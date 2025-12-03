namespace coursework;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Daftarkan Halaman Entry agar bisa diakses untuk Edit
        Routing.RegisterRoute(nameof(HikeEntryPage), typeof(HikeEntryPage));
    }
}