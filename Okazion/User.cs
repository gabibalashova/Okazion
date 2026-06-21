using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Okazion
{
    public class User
    {
        private int id;
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        private int password;
        public int Password
        {
            get { return password; }
            set { password = value; }
        }
        private int budget;
        public int Budget
        {
            get { return budget; }
            set { budget = value; }
        }
        public User(string name, int id, int pass, int budget)
        {
            this.Name = name;
            this.Id = id;
            this.Password = pass;
            this.Budget = budget;
        }
        public User()
        {
            this.Name = "Unknown";
            this.Id = 0;
            this.Password = 0;
            this.Budget = 0;
        }
    }
}
