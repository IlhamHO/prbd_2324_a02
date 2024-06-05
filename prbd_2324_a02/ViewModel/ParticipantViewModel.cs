using prbd_2324_a02.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prbd_2324_a02.ViewModel
{
    public class ParticipantViewModel : ViewModelCommon
    {
        public User User { get; set; }
        public bool IsCreator { get; set; }

        public string DisplayFullName => IsCreator ? $"{User.FullName} (creator)" : User.FullName;

        public ParticipantViewModel(User user, bool isCreator) {
            User = user;
            IsCreator = isCreator;
        }
    }
}
