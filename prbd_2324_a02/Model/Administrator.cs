using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prbd_2324_a02.Model
{
    public class Administrator : User 
    {
        protected Administrator() {
            Role = Role.Administrator;
        }

        public Administrator(string email, string hashPassword, string fullName) 
            : base(email, hashPassword, fullName) { 
            Role = Role.Administrator;
        } 

    }
}
