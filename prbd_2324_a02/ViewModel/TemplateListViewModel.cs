using PRBD_Framework;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using prbd_2324_a02.Model;
using Microsoft.EntityFrameworkCore.Metadata;
using prbd_2324_a02.View;

namespace prbd_2324_a02.ViewModel
{
    public class TemplateListViewModel : ViewModelCommon
    {
        private ObservableCollectionFast<Template> _templates;
        public ObservableCollectionFast<Template> Templates {
            get { return _templates; }
            set { SetProperty(ref _templates, value); }
        }
        public ObservableCollectionFast<DialogRepartitionViewModel> Participants { get; set; }

        //  public ObservableCollectionFast<DialogRepartitionViewModel> Participants { get; set; }
        public Tricount Tricount { get; set; }
        public User CurrentUser { get; set; }
        private bool _isNew;
        public bool IsNew {
            get => _isNew;
            set => SetProperty(ref _isNew, value);
        }

        private Template _newTemplate;
        public Template NewTemplate {
            get { return _newTemplate; }
            set { SetProperty(ref _newTemplate, value); }
        }
        public string ListTemplateIsVisible => IsVisibleListViewTemplate();

        public ICommand AddTemplateCommand { get; }
        public ICommand RemoveTemplateCommand { get; }
        public ICommand EditTemplateCommand { get; }

        public TemplateListViewModel(Tricount tricount, bool isNew) {
            Tricount = tricount;
            IsNew = isNew;
            CurrentUser = tricount.Creator;
            Participants = new ObservableCollectionFast<DialogRepartitionViewModel>();
            Templates = new ObservableCollectionFast<Template>();
            NewTemplate = new Template();
            LoadTemplates();
            AddTemplateCommand = new RelayCommand(AddTemplate, CanAddTemplate);
            RemoveTemplateCommand = new RelayCommand<Template>(RemoveTemplate);
            EditTemplateCommand = new RelayCommand<Template>(EditTemplate);
        }

        private void AddTemplate() { 
            var dialog = new DialogAddTemplatesView(Tricount, CurrentUser, Participants, true);
            dialog.ShowDialog();
        }

        private void RemoveTemplate(Template template) {
            Templates.Remove(template);
        }

        private void EditTemplate(Template template) {
            var dialogViewModel = new DialogAddTemplatesViewModel(Tricount, CurrentUser, Participants, false) {
                Template = template
            };
            var dialog = new DialogAddTemplatesView(Tricount, CurrentUser, Participants, false) {
                DataContext = dialogViewModel
            };
            dialog.ShowDialog();
        }

        private void LoadTemplates() {
            if (IsNew) {
                Templates.Clear();
            } else {
                Templates.Clear();
                foreach (var template in Tricount.Templates) {
                    Templates.Add(template);
                    // Récupérer les participants et leurs poids pour le template actuel
                    var participantsQuery = from ti in Context.Template_Items
                                            join u in Context.Users on ti.UserId equals u.UserId
                                            where ti.TemplateId == template.TemplateId
                                            select new {
                                                User = u,
                                                Weight = ti.Weight
                                            };

                    // Ajouter chaque participant à la collection Participants
                    foreach (var p in participantsQuery) {
                        var participant = p.User;
                        var weight = p.Weight;
                        //Déclenche Exception!!!!
                     //   Participants.Add(new DialogRepartitionViewModel(participant,null,false,weight));
                    }
                }
            }
        }

        private void InitializeParticipants() {
            if (Participants.Count == 0) {
                foreach (var user in Tricount.Participants) {
                    var dialogRepartitionViewModel = new DialogRepartitionViewModel(user, null, true, 1);
                    Participants.Add(dialogRepartitionViewModel);
                }
            }
        }
        private bool CanAddTemplate() {
            return IsNew ? false : true;
        }

        private string IsVisibleListViewTemplate() {
            return IsNew ? "Collapsed" : "Visible";
        }
    }
}

