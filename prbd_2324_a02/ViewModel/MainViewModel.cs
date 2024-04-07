using prbd_2324_a02.Model;

namespace prbd_2324_a02.ViewModel;

public class MainViewModel : ViewModelCommon
{
    public string Title => "Projet PRBD de Basma, Ilam et Bruno \n" + "Bonjour " + CurrentUser.FullName;
}