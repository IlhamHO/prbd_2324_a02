using prbd_2324_a02.Model;
using System;
using PRBD_Framework;
using System.Diagnostics.Eventing.Reader;
using System.Windows.Input;
using System.Security.Policy;
using System.Text.RegularExpressions;
using prbd_2324_a02.View;


namespace prbd_2324_a02.ViewModel
{
    public class LoginViewModel : ViewModelCommon {

        //Attribut
        public ICommand LoginCommand { get; set; }
        public ICommand LoginDebug { get; set; }
        public ICommand NavigateToSignupCommand {get; set;}
    public string Title => "Projet Tricount 2023/2024";

        private string _email;

        public string Email {
            get => _email;
            set => SetProperty(ref _email, value, () => Validate());
        }

        private string _password = "";

        public string Password {
            get => _password;
            set => SetProperty(ref _password, value, () => Validate());
        }

        //Constructeurs

        public LoginViewModel(): base() {
            LoginCommand = new RelayCommand(LoginAction, () => _email != null && _password != null && !HasErrors);
            LoginDebug = new RelayCommand<object>((param) => DebugAction(param));
            NavigateToSignupCommand = new RelayCommand(NavigateToSignup);
        }

        private void NavigateToSignup() {
            // Ouvrir la fenêtre de Signup
            SignupView signupView = new SignupView();
            signupView.Show();
        }

        //Méthodes

        private void DebugAction(object param) {
            Console.WriteLine("Le paramètre est : " + param?.ToString());
            var user = Context.Users.FirstOrDefault(u => u.FullName == param);
            if(user != null) {
                NotifyColleagues(App.Messages.MSG_LOGIN, user);
            }
        }

        private void LoginAction() {
            if(Validate()) {
                var user = Context.Users.FirstOrDefault(u => u.Email == Email);
                NotifyColleagues(App.Messages.MSG_LOGIN, user);
            }
        }

        private void PrintHashPassword() {
            Console.WriteLine(SecretHasher.Hash(Password));
        }

        private void PrintEmail() {
            Console.WriteLine(Email);
        }

        public override bool Validate() {
            PrintHashPassword();
            PrintEmail();

            ClearErrors();

            var user = Context.Users.FirstOrDefault(u => u.Email == Email);

            string _goodMail = @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$";

            if (string.IsNullOrEmpty(Email)) {
                AddError(nameof(Email), "required");
            } else if (Email.Length < 8) {
                AddError(nameof(Email), "Lenght must be >= 8");
            }else if(!Regex.IsMatch(Email, _goodMail)) {
                AddError(nameof(Email), "Email not valide");
            }else if (user == null){
                AddError(nameof(Email), "Doesn't exist");
            }else {
                if (string.IsNullOrEmpty(Password))
                    AddError(nameof(Password), "required");
                else if (Password.Length < 3)
                    AddError(nameof(Password), "length must be >= 8");
                else if (!SecretHasher.Verify(Password, user.HashedPassword))
                    AddError(nameof(Password), "wrong password");
            }

            return !HasErrors;
        }

        protected override void OnRefreshData() {
            base.OnRefreshData();
        }
    }
}

