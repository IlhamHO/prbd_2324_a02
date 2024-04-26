using System.Windows.Controls;
using prbd_2324_a02.Model;
using prbd_2324_a02.ViewModel;
using PRBD_Framework;

namespace prbd_2324_a02.View

{
    public partial class TricountViewDetailView : UserControlBase
    {
        private readonly TricountViewDetailViewModel viewModel;
        public TricountViewDetailView(Tricount tricount) 
        {
            InitializeComponent();
            DataContext = viewModel = new TricountViewDetailViewModel(tricount);
        }
    }
}