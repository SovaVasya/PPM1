namespace PPM1
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            // Фокус на поле поиска
            SearchEntry.Focus();
        }
    }
}