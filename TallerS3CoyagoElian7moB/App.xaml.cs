using TallerS3CoyagoElian7moB.View;

namespace TallerS3CoyagoElian7moB
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new VistaIngreso());

        }

       
    }
}