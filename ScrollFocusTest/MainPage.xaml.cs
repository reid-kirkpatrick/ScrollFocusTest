namespace ScrollFocusTest
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

		protected override async void OnAppearing()
		{
			base.OnAppearing();

            await Task.Delay(1000);

            _carousel.ItemsSource = Enumerable.Range(1, 5).Select(i => $"Page {i}").ToList();
		}
	}
}
