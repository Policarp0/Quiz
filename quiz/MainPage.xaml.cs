using quiz.Pages;

namespace quiz
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void BtnStart_Clicked(object sender, EventArgs e)
        {
            string name = await DisplayPromptAsync("Quem é você", "Digite seu nome", "confirmar", "cancelar");
            if (string.IsNullOrEmpty(name)) { return; }
            await SecureStorage.Default.SetAsync("name", name);
            await Navigation.PushAsync(new Question1());


        }
            
    }
}
