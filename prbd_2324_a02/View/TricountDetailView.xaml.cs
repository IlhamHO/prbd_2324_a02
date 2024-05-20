
using prbd_2324_a02.Model;
using prbd_2324_a02.ViewModel;
using PRBD_Framework;
using System.Windows.Controls;
using System.Windows.Input;


namespace prbd_2324_a02.View
{
    public partial class TricountDetailView : UserControlBase
    {
        private readonly TricountDetailViewModel viewModel;
        
        public TricountDetailView(Tricount tricount, bool isNew, bool isEdit)
        {
            InitializeComponent();
            DataContext = viewModel = new TricountDetailViewModel(tricount, isNew, isEdit);
        }
        
    }
}
