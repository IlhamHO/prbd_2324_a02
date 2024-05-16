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
        public ICommand EditOperationCommand { get; set; }

        public ListOperationsViewModel(Tricount tricount) {
            Tricount = tricount;
            LoadOperations();
            AddOperation = new RelayCommand(AddOperationExecute);
            EditOperationCommand = new RelayCommand<Operation>(EditOperationExecute);
        }

        private void LoadOperations() {
            using (var context = new PridContext()) {
                Operations = context.Operations
                                    .Where(op => op.TricountId == Tricount.TricountId)
                                    .OrderByDescending(op => op.OperationDate)
                                    .ToList();
            }
        }

        private void AddOperationExecute() {
            if (App.ShowDialog<DialogAddOperationViewModel, Tricount, PridContext>(Tricount, CurrentUser, 0, true) is Tricount tricount) {
                RefreshOperation();
            }
        }
        // a modifier  editOperation 
        private void EditOperationExecute(Operation operation) {
            AddOperationExecute();
            RefreshOperation();
        }
        private void RefreshOperation() {
            Operations = Tricount.Operations.OrderBy(o => o.OperationDate).ThenByDescending(o => o.OperationId).ToList();
        }
    }
}
