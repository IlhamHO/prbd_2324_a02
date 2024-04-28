using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PRBD_Framework;
using prbd_2324_a02.Model;
using System.Windows;
using System.Windows.Input;

namespace prbd_2324_a02.ViewModel
{
    public class TricountDetailViewModel : ViewModelCommon
    {
        //Attribut
        private Tricount _tricount;
        public Tricount Tricount {
            get => _tricount;
            set => SetProperty(ref _tricount, value);
        }
        private bool _isNew;
        public bool IsNew {
            get => _isNew;
            set => SetProperty(ref _isNew, value);
        }

        private bool _isEdit;
        public bool IsEdit {
            get => _isEdit;
            set => SetProperty(ref _isEdit, value);
        }
        public string TitleTricount {
            get => string.IsNullOrEmpty(Tricount.TitleTricount) ? "<New Tricount>" : Tricount.TitleTricount;
        }
        public string Description {
            get => string.IsNullOrEmpty(Tricount.Description) ? "no description" : Tricount.Description;
        }
        public string CreatorFullName {
            get => Tricount.Creator != null ? Tricount.Creator.FullName : CurrentUser.FullName;
        }
        public string CreateAtTricount {
            get => Tricount.CreateAtTricount != null
                ? Tricount.CreateAtTricount.ToString("dd/MM/yyyy")
                : new DateTime().ToString("dd/MM/yyyy"); 
        }

        private string _contentButton1;
        public string ContentButton1 {
            get => _contentButton1;
            set => SetProperty(ref _contentButton1, value);
        }
        private string _contentButton2;
        public string ContentButton2 {
            get => _contentButton2;
            set => SetProperty(ref _contentButton2, value);
        }
        public ICommand DetailViewButton1 { get; set; }
        public ICommand DetailViewButton2 { get; set; }
        
        //Constructeur
        public TricountDetailViewModel(Tricount tricount, bool isNew, bool isEdit) {
            Tricount = tricount;
            IsNew = isNew;
            IsEdit = isEdit;
            ContentButton1 = ContentTextButton1();
            ContentButton2 = ContentTextButton2();

            DetailViewButton1 = new RelayCommand(() => {
                if (_contentButton1 == "Save") {
                    Console.WriteLine("Je sauve les données en base de donnée.");
                    IsNew = false;
                    IsEdit = false;
                    ContentButton1 = ContentTextButton1();
                    
                }else if (ContentButton1 == "Edit") {
                    IsEdit = true;
                    ContentButton1 = ContentTextButton1();
                }
            });
            DetailViewButton2 = new RelayCommand(() => {
                if (_contentButton2 == "Delete") {
                    Console.WriteLine("Je supprime le tricount de la db et je ferme la tabcontrol");
                    
                }else if (ContentButton1 == "Cancel") {
                    Console.WriteLine("Je ferme la tabcontrol");
                }
            });
            
            RaisePropertyChanged();
        }

        private string ContentTextButton1() {
            return (IsEdit || IsNew) ? "Save" : "Edit";
        }

        private string ContentTextButton2() {
            return (IsEdit || IsNew) ? "Delete" : "Cancel";
        }
        
        
    }
}
