namespace quiz.Pages;

public partial class Question1 : ContentPage
{
	public Question1()
	{
		InitializeComponent();
	}
    protected async override void OnAppearing()
    {
        base.OnAppearing();
        string? name = await SecureStorage.Default.GetAsync("name");
        Label1.Text = name;
    }

    private async Task Button_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RadioButton());
    }
}