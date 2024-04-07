using prbd_2324_a02.Model;
using System;
using PRBD_Framework;
using System.Diagnostics.Eventing.Reader;
using System.Windows.Input;
using System.Security.Policy;


namespace prbd_2324_a02.ViewModel
{
    public class LoginViewModel : ViewModelCommon {

        //Attribut
        public ICommand LoginCommand { get; set; }
        public ICommand LoginDebug {  get; set; }
        public string Title => "Projet Tricount 2023/2024";

        private string _email;
        public string Email {
            get => _email;
            set => SetProperty(ref _email, value, () => Validate());
        }

        private string _password;
        public string Password {
            get => _password;
            set => SetProperty(ref _password, value, () => Validate());
        }

        //Constructeurs

        public LoginViewModel(): base() {
            LoginCommand = new RelayCommand(LoginAction, () => _email != null && _password != null && !HasErrors);
            LoginDebug = new RelayCommand<object>((param) => DebugAction(param));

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

        private void HashPassword() {
            Console.WriteLine(SecretHasher.Hash(Password));
        }
        
        public override bool Validate() {
            HashPassword();
            ClearErrors();

            var user = Context.Users.FirstOrDefault(u => u.Email == Email);

            if (string.IsNullOrEmpty(Email)) {
                AddError(nameof(Email), "required");
            } else if (Email.Length < 8) { 
                AddError(nameof(Email), "Lenght must be >= 8");
            } else if (user == null){
                AddError(nameof(Email), "Doesn't exist");
            }else {
                if (string.IsNullOrEmpty(Password))
                    AddError(nameof(Password), "required");
                else if (Password.Length < 3)
                    AddError(nameof(Password), "length must be >= 8");
                else if (SecretHasher.Verify(Password, user.HashedPassword))
                    AddError(nameof(Password), "wrong password");
            }

            return !HasErrors;
        }

        protected override void OnRefreshData() {
            base.OnRefreshData();
        }
    }
}

