using prbd_2324_a02.Model;
using PRBD_Framework;
using System.Text.RegularExpressions;
using System.Windows.Input;
using System.Windows.Input;
using System.Security.Policy;
using System.Text.RegularExpressions;

namespace prbd_2324_a02.ViewModel
{
    internal class SignupViewModel : ViewModelCommon {
        public ICommand SignupCommand { get; set; }
        public ICommand SignupDebug { get; set; }
        private string _email;
        public string Email {
            get => _email;
            set => Console.WriteLine(Email);
        }
        private string _fullName;
        public string FullName {
            get => _fullName;
            set => Console.WriteLine(FullName);
        }
        private string _iban;
        public string Iban {
            get => _iban;
            set => Console.WriteLine(Iban);
        }
        private string _password ;
        public string Password {
            get => _password;
            set => Console.WriteLine(Password);
        }
        private string _confirmPassword ;
        public string ConfirmPassword {
            get => _confirmPassword;
            set => Console.WriteLine(ConfirmPassword);
        }


        public SignupViewModel() : base() {
            SignupCommand = new RelayCommand(SignupAction, () => _email != null && _password != null && !HasErrors);
            SignupDebug = new RelayCommand<object>((param) => DebugAction(param));

    }

        private void DebugAction(object param) {
            Console.WriteLine("Le paramètre est : " + param?.ToString());
            var user = Context.Users.FirstOrDefault(u => u.FullName == param);
            if (user != null) {
                NotifyColleagues(App.Messages.MSG_SIGNUP, user);
            }
        }

        private void SignupAction() {
            if (Validate()) {
                var user = Context.Users.FirstOrDefault(u => u.Email == Email);
                NotifyColleagues(App.Messages.MSG_SIGNUP, user);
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
            } else if (!Regex.IsMatch(Email, _goodMail)) {
                AddError(nameof(Email), "Email not valide");
            } else if (user == null) {
                AddError(nameof(Email), "Doesn't exist");
            } else {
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

