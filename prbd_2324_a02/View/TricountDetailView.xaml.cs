
using prbd_2324_a02.Model;
using prbd_2324_a02.ViewModel;
using PRBD_Framework;
using System.Windows;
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
            if (viewModel != null) {
                viewModel.RequestClose += OnRequestClose;
            }
            if(isNew){
                viewModel.EditTricountExecute();
            }
        }

        private void OnRequestClose() {
            var tabItem = this.Parent as TabItem;
            if (tabItem != null) {
                var tabControl = tabItem.Parent as TabControl;
                if (tabControl != null) {
                    tabControl.Items.Remove(tabItem);
                }
            }
        }

    }
}
