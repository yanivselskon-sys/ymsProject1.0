using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class People
    {
        private int id;
        private string pass;
        private string username;

        public int Id { get => id; set => id = value; }
        public string Pass { get => pass; set => pass = value; }
        public string Username { get => username; set => username = value; }
    }
}
