using WypozyczalniaSamochodow.Services;

namespace WypozyczalniaSamochodow
{
    public partial class App : Application
    {
        public static DatabaseService Baza { get; private set; }

        public App()
        {
            InitializeComponent();

            Baza = new DatabaseService();
        }

        protected override Window CreateWindow(
            IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}