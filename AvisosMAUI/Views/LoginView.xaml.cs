using AvisosMAUI.ViewModels;

namespace AvisosMAUI.Views;

public partial class LoginView : ContentPage
{
    public LoginView(LoginViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
