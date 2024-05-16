using prbd_2324_a02.Model;
using PRBD_Framework;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace prbd_2324_a02.ViewModel
{
    class ListOperationsViewModel : ViewModelCommon
    {
        
         //Propriétés
            private ObservableCollection<TricountCardViewModel> _tricounts;
            public ObservableCollection<TricountCardViewModel> Tricounts {
                get => _tricounts;
                set => SetProperty(ref _tricounts, value);
            }

            private string _filter = "";
            public string Filter {
                get => _filter;
                set => SetProperty(ref _filter, value, ApplyFilterAction);
            }

            public ICommand ClearFilter { get; set; }
            public ICommand NewTricount { get; set; }
            public ICommand DisplayTricountDetails { get; set; }

            //Constructeur

            public ListOperationsViewModel() : base() {
                ApplyFilterAction();

                ClearFilter = new RelayCommand(() => Filter = "");
                NewTricount = new RelayCommand(() => {
                    NotifyColleagues(App.Messages.MSG_NEWTRICOUNT, new Tricount());
                    Console.WriteLine("New tricount");
                });
                DisplayTricountDetails = new RelayCommand<TricountCardViewModel>(vm => {
                    NotifyColleagues(App.Messages.MSG_DISPLAY_TRICOUNT, vm.Tricount);
                });
                Register<Tricount>(App.Messages.MSG_TRICOUNT_CHANGED, tricount => {
                    ApplyFilterAction();
                });

            }

            //Méthodes
            private void ApplyFilterAction() {
                // SANS PRISE EN COMPTE DE LA CASSE
                var query = from tricount in CurrentUser.OtherTricounts
                            where tricount.TitleTricount.IndexOf(Filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                  tricount.Description.IndexOf(Filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                  tricount.Operations.Any(o => o.TitleOperation.IndexOf(Filter, StringComparison.OrdinalIgnoreCase) >= 0) ||
                                  tricount.Participants.Any(p => p.FullName.IndexOf(Filter, StringComparison.OrdinalIgnoreCase) >= 0)
                            orderby tricount.Operations.Any() ? tricount.Operations.Max(o => o.OperationDate) : tricount.CreateAtTricount descending
                            select tricount;
                Tricounts = new ObservableCollection<TricountCardViewModel>(query.Select(t => new TricountCardViewModel(t)));

                // AVEC LA CASSE
                // var query = from tricount in CurrentUser.OtherTricounts where
                //             tricount.TitleTricount.Contains(Filter) ||
                //             tricount.Description.Contains(Filter) ||
                //             tricount.Operations.Any(o => o.TitleOperation.Contains(Filter)) ||
                //             tricount.Participants.Any(p => p.FullName.Contains(Filter))                        
                //     orderby tricount.Operations.Any() ? tricount.Operations.Max(o => o.OperationDate) : tricount.CreateAtTricount descending        
                //     select tricount;
                // Tricounts = new ObservableCollection<TricountCardViewModel>(query.Select(t => new TricountCardViewModel(t)));
            }

            protected override void OnRefreshData() {
                //plus tard
            }
        }




    }


