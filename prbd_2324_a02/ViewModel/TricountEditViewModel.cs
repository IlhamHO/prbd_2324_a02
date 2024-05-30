using prbd_2324_a02.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PRBD_Framework;
namespace prbd_2324_a02.ViewModel
{
    public class TricountEditViewModel : ViewModelCommon
    {
        //Attribut
        public event Action<bool> EditModeChanged;
        public event Action ValueChanged;
        public Tricount Tricount { get; set; }
        private bool _isNew;
        public bool IsNew {
            get => _isNew;
            set => SetProperty(ref _isNew, value);
        }
        private string _titleTricount;
        public string TitleTricount {
            get => string.IsNullOrEmpty(Tricount.TitleTricount) ? "" : Tricount.TitleTricount;
            set {
                SetProperty(ref _titleTricount, value, () => Validate());
                //  RaisePropertyChanged(nameof(TitleTricount)); // Raise PropertyChanged event for TitleTricount
            }
        }
        private string _description;
        public string Description {
            get => string.IsNullOrEmpty(Tricount.Description) ? "" : Tricount.Description;
            set => SetProperty(Tricount.Description, value, Tricount, (m, v) => m.Description = v);
        }
        private DateTime _selectedDateTime;
        public DateTime SelectedDateTime {
            get => _selectedDateTime;
            set {
                SetProperty(ref _selectedDateTime, value);
                Validate();
            }
        }
        public TricountEditViewModel(Tricount tricount, bool isNew) {
            Tricount = tricount;
            IsNew = isNew;
        }
        private bool IsTitleDuplicate(string title) {
            // Check if the title already exists in the collection of Tricounts for the specified user
            if (App.Context.Tricounts.Any(t => t.TitleTricount.Equals(title, StringComparison.OrdinalIgnoreCase) && t.Creator == CurrentUser)) {
                return true;
            }
            return false;
        }
        private bool ValidateTitleTricount() {
            if (string.IsNullOrEmpty(TitleTricount)) {
                AddError(nameof(TitleTricount), "required");
            } else if (IsTitleDuplicate(TitleTricount)) {
                AddError(nameof(TitleTricount), "Title must be unique");
            }
            return !HasErrors;
        }
        private bool ValidateDate() {
            if (SelectedDateTime > DateTime.Now || SelectedDateTime < Tricount.CreateAtTricount)
                AddError(nameof(SelectedDateTime), "Bad Date");
            return true;
        }
        public override bool Validate() {
            ClearErrors();
            ValidateTitleTricount();
            ValidateDate();
            RaisePropertyChanged(nameof(HasErrors));
            return !HasErrors;
        }
    }
}