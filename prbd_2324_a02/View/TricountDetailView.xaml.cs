using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using prbd_2324_a02.Model;
using prbd_2324_a02.ViewModel;
using PRBD_Framework;


namespace prbd_2324_a02.View
{
    /// <summary>
    /// Logique d'interaction pour TricountDetailView.xaml
    /// </summary>
    public partial class TricountDetailView : UserControlBase
    {
        private readonly TricountDetailViewModel viewModel;
        public TricountDetailView(Tricount tricount, bool isNew)
        {
            InitializeComponent();
            DataContext = viewModel = new TricountDetailViewModel(tricount, isNew);
        }
    }
}
