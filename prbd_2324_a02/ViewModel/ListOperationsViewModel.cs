using PRBD_Framework;
using prbd_2324_a02.Model;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;

namespace prbd_2324_a02.ViewModel
{
    public class ListOperationsViewModel : ViewModelCommon
    {
        private Tricount _tricount;
        
        public Tricount Tricount {
            get => _tricount;
            set => SetProperty(ref _tricount, value);
        }

        private List<Operation> _operations;
        
        public List<Operation> Operations {
            get => _operations;
            set => SetProperty(ref _operations, value.OrderByDescending(op => op.OperationDate).ToList());
        }

        public ICommand AddOperation { get; set; }

        private ICommand _editOperationDC;
        
        public ICommand EditOperationDC {
            get {
                if (_editOperationDC == null) {
                    _editOperationDC = new RelayCommand<Operation>(EditOperationExecute);
                }
                return _editOperationDC;
            }
        }
        
        public Boolean NoOperations { 
            get => Operations.Count > 0;
        }

        public ICommand EditOperationCommand { get; set; }

        public ListOperationsViewModel(Tricount tricount) {
            Tricount = tricount;
            LoadOperations();
            AddOperation = new RelayCommand(AddOperationExcute);
            EditOperationCommand = new RelayCommand<Operation>(EditOperationExecute);
            Register<Tricount>(App.Messages.MSG_TRICOUNT_CHANGED, tricount => {
                Tricount = tricount;
            });
           
        }

        private void LoadOperations() {
            using (var context = new PridContext()) {
                Operations = context.Operations
                                    .Where(op => op.TricountId == Tricount.TricountId)
                                    .OrderByDescending(op => op.OperationDate)
                                    .ThenByDescending(o => o.OperationId)
                                    .ToList();
            }
        }

        private void AddOperationExcute() {
            if (App.ShowDialog<DialogAddOperationViewModel, Tricount, PridContext>(Tricount, CurrentUser, 0, true) is Tricount tricount) {
                RefreshOperation();
            }
        }
        
        private void EditOperationExecute(object parameter) {
            // a modifier  editOperation 
            if (parameter != null && parameter is Operation selectedItem) {
                Console.WriteLine($"J'ai cliqué sur : {selectedItem.TitleOperation} / {selectedItem.OperationId}");
                if (App.ShowDialog<DialogAddOperationViewModel, Tricount, PridContext>(Tricount, CurrentUser, selectedItem.OperationId, false) is Tricount tricount) {
                    Console.WriteLine(tricount.TitleTricount);
                    RefreshOperation();
                }
            }
        }

        public void RefreshOperation() {
            Operations = Tricount.Operations.OrderBy(o => o.OperationDate).ThenByDescending(o => o.OperationId).ToList();
        }

    }
}
