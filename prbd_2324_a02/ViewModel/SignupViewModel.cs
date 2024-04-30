using prbd_2324_a02.Model;
using PRBD_Framework;
using System.Text.RegularExpressions;
using System.Windows.Input;
using System.Windows.Input;
using System.Security.Policy;
using System.Text.RegularExpressions;
using prbd_2324_a02.View;
using System.Windows;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace prbd_2324_a02.ViewModel
{
    internal class SignupViewModel : ViewModelCommon
    {
        public ICommand SignupCommand { get; set; }

        private string _email;

        public string Email {
            get => _email;
            set => SetProperty(ref _email, value, () => ValidateEmail());
        }
    
        private string _fullName;

        public string FullName {
            get => _fullName;
            set => SetProperty(ref _fullName, value, () => ValidateFullName());
        }

        private string _iban;

        public string Iban {
            get => _iban;
            set => SetProperty(ref _iban, value, () => ValidateIban());
        }

        private string _password;

        public string Password {
            get => _password;
            set => SetProperty(ref _password, value, () => ValidatePassword());
        }
        
        private string _confirmPassword;

        public string ConfirmPassword {
            get => _confirmPassword;
            set => SetProperty(ref _confirmPassword, value, () => IsPasswordMatched());
        }

        public SignupViewModel() : base() {
             SignupCommand = new RelayCommand(SignupAction);

        }

        private void DebugAction(object param) {

        }

        private void SignupAction() {
            if (this.Validate()) {
                using (var context = new PridContext()) {
                    if (context.Users.Any(u => u.Email == this.Email)) {
                        MessageBox.Show("User with this email already exists. Please use a different email address.");
                         return;
                        //Console.WriteLine("ok");

                    }

                    // Création d'un nouvel utilisateur
                    User user = new User {
                        Email =this.Email,
                        FullName = this.FullName,
                        Iban =this.Iban,
                        HashedPassword = SecretHasher.Hash(this.Password)
                    };

                    // Ajout de l'utilisateur à la base de données
                    context.Add(user);
                    context.SaveChanges();
                    RaisePropertyChanged();
                    //NotifyColleagues(App.Messages.MSG_USER_ADDED, User);
                }
            
                MessageBox.Show("Registration successful!");

                // Fermer la fenêtre d'inscription
                CloseCurrentWindow();
            }
        }

        private void CloseCurrentWindow() {
            Application.Current.Windows.OfType<Window>().SingleOrDefault(w => w.DataContext == this)?.Close();
        }

      
       private void PrintHashConfirmPassword() {
            Console.WriteLine(SecretHasher.Hash(ConfirmPassword));
        }

        private void PrintEmail() {

            Console.WriteLine(Email);

        }
        
        private void PrintFullName() {
            Console.WriteLine(FullName);
        }
        
        private void PrintIban() {
            Console.WriteLine(Iban);
        }

        public bool ValidateEmail() {
            
            PrintEmail();
            string _goodMail = @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$";
            if (Errors.ContainsKey(nameof(Email))) {
                ClearErrors(nameof(Email));
            }

            if (string.IsNullOrEmpty(Email)) {
                AddError(nameof(Email), "required");
            } else if (Email.Length < 8) {
                AddError(nameof(Email), "Lenght must be >= 8");
            } else if (!Regex.IsMatch(Email, _goodMail)) {
                AddError(nameof(Email), "Email not valide");
            }
            return GetErrors(nameof(Email)) == null;
        }

        public bool ValidateFullName() {
           
            PrintFullName();
            string _goodFullName = @"^[a-zA-Z\s]+$";
            if (Errors.ContainsKey(nameof(FullName))) {
                ClearErrors(nameof(FullName));
            }

            if (string.IsNullOrEmpty(FullName)) {
                AddError(nameof(FullName), "required");
            } else if (FullName.Length < 3) {
                AddError(nameof(FullName), "Lenght must be >= 3 ");
            } else if (!Regex.IsMatch(FullName, _goodFullName)) {
                AddError(nameof(FullName), "FullName should only contain letters");
            }
            return GetErrors(nameof(FullName)) == null;

        }

        public bool ValidateIban() {
           
            PrintIban();
            if (Errors.ContainsKey(nameof(Iban))) { 
                ClearErrors(nameof(Iban)); 
            }
           

            string _goodIban = @"^[A-Za-z]{2}\d{2}[A-Za-z\d]{4}\d{7}([A-Za-z\d]?){0,16}$";

            if (string.IsNullOrEmpty(Iban)) {
                AddError(nameof(Iban), "required");
            } else if (!Regex.IsMatch(Iban, _goodIban)) {
                AddError(nameof(Iban), "Invalid Iban");
            }

            return GetErrors(nameof(Iban)) == null;
        }

        // a utiliser pour change Password 
        
        public bool ValidatePassword() {
            string _digit = @"\d";
            string _capitalLetter = "[A-Z]";
            string _specialChar = @"[!@#$%^&*()_+{}\[\]:;<>,.?~\-]";

            if (Errors.ContainsKey(nameof(Password))) {
                ClearErrors(nameof(Password));
            }

            if (Password == null && string.IsNullOrEmpty(Password)) {
                AddError(nameof(Password), "Password can't be empty.");
            } else if (Password.Length < 8) {
                AddError(nameof(Password), "Length must be >=8");
            } else if (!Regex.IsMatch(Password, _digit)) {
                AddError(nameof(Password), "Password must contain a number");
            } else if (!Regex.IsMatch(Password, _capitalLetter)) {
                AddError(nameof(Password), "Password must contain at Least one capital letter.");
            } else if (!Regex.IsMatch(Password, _specialChar)) {
                AddError(nameof(Password), "Password must contain at leat one special character.");
            }

            return GetErrors(nameof(Password)) == null;
        }
        
        public bool IsPasswordMatched() {

            if (Errors.ContainsKey(nameof(ConfirmPassword))) {
                ClearErrors(nameof(ConfirmPassword));
            }
            if (Password != ConfirmPassword) {
                AddError(nameof(ConfirmPassword), "The password doesn't match. Please try again !");
            }
            return GetErrors(nameof(ConfirmPassword)) == null;
        }

        public override bool Validate() {

            ValidateEmail();
            ValidateFullName();
            ValidateIban();
            if (ValidatePassword()) {
                IsPasswordMatched();
            }

            return !HasErrors;

        }

    }
}
    

