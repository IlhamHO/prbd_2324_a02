using Azure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using prbd_2324_a02.Model;
using PRBD_Framework;
using System.Windows.Input;
using System.Windows.Media;


namespace prbd_2324_a02.ViewModel
{
    public class ParticipantBalanceViewModel : ViewModelCommon
    {
        public static double MaxWidth {
            get => 200.0;
        }

        private static double MinWidth = 65.0;

        public static double MaxBalance { get; set; }

        private readonly Tricount _tricount;

        public Tricount Tricount {
            get => _tricount;
            private init => SetProperty(ref _tricount, value);
        }

        private User _user;

          public User User {
              get => _user;
              private init => SetProperty(ref _user, value);
          }

          public string ParticipantBalance => Balance(Tricount);
          
          public string FullName => GetFulName();

        public Brush BalanceColor => GetBalanceColor();

        public Brush BarColor => GetBarColor();

        public double BalanceLength => GetBalanceLength();

        public Brush FullNameColor => GetFullNameColor();

        public int NumColumnBar => GetNumColumnBar();

        public int NumColumnFullName => GetNumColumnFullName();

        public string AlignmentFullName => GetAlignmentFullName();

        public string AlignmentBalance => GetAlignmentBalance();



        //Constructeur
        public ParticipantBalanceViewModel(User user, Tricount tricount) {
            Tricount = tricount;
            User = user;
        }

        
        private string GetFulName() {
            if (CurrentUser == User)
                return User.FullName + " (me)";
            return User.FullName; // Default color if balance is null
        }

        //Méthode

        private string Balance(Tricount tricount) {
            var balance = User.TricountBalance(tricount);
            return balance.HasValue ? balance.Value.ToString("0.00") + " €" : "";
        }

        private Brush GetBalanceColor() {
           /* 
            var balance = User.TricountBalance(Tricount);
            if (balance.HasValue) {
                return balance.Value == 0 ? Brushes.Green : Brushes.White;
            }
           */
            return Brushes.Black; // Default color if balance is null
        }

        private double GetBalanceLength() {
            var balance = User.TricountBalance(Tricount);
            if (balance.HasValue) {
                double scale = Math.Abs(balance.Value) / MaxBalance;
                if (scale != 0.0)
                    return Math.Max(MaxWidth * scale, MinWidth);
            }
            return 0;
        }

        private Brush GetBarColor() {
            var balance = User.TricountBalance(Tricount);
            if (balance.HasValue) {
                return balance.Value >= 0 ? Brushes.LightGreen: Brushes.LightCoral;
            }
            return Brushes.Black;
        }

        private Brush GetFullNameColor() {
            return Brushes.Black;
        }
        
        private int GetNumColumnBar() {
            var balance = User.TricountBalance(Tricount);
            if (balance.HasValue) {
                return balance.Value >= 0 ? 1 : 0;
            }
            return 0;
        }

        private int GetNumColumnFullName() {
            var balance = User.TricountBalance(Tricount);
            if (balance.HasValue) {
                return balance.Value >= 0 ? 0 : 1;
            }
            return 1;
        }

        private string GetAlignmentBalance() {
            var NumColumn = GetNumColumnBar();
            return NumColumn == 0 ? "Right" : "Left";
        }

        private string GetAlignmentFullName() {
            var NumColumn = GetNumColumnFullName();
            return NumColumn == 0 ? "Right" : "Left";
        }

    }
}
