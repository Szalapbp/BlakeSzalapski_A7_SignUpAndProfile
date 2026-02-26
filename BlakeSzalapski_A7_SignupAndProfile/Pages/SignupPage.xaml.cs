using System.Web;

namespace BlakeSzalapski_A7_SignUpAndProfile.Pages;

public partial class SignupPage : ContentPage
{
    public SignupPage()
    {
        InitializeComponent();
    }

    private async void OnSignupClicked(object sender, EventArgs e)
    {
        string? username = UsernameEntry.Text?.Trim();
        string? email = EmailEntry.Text?.Trim();
        string password = PasswordEntry.Text;
        string confirm = ConfirmEntry.Text;

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(confirm))
        {
            ErrorLabel.Text = "All fields are required.";
            return;
        }

        if (password != confirm)
        {
            ErrorLabel.Text = "Passwords do not match.";
            return;
        }

        ErrorLabel.Text = "";

        string encodedUsername = HttpUtility.UrlEncode(username);
        string encodedEmail = HttpUtility.UrlEncode(email);

        await Shell.Current.GoToAsync($"//profile?username={encodedUsername}&email={encodedEmail}");
    }
}
