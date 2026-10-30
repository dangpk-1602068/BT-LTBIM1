using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class ClassPerson
    {
        public string name;
        public int height;
        public int weight;
        public bool isMale;
        public ClassPerson(string name, int height, int weight, bool isMale)
        {
            this.name = name;
            this.height = height;   
            this.weight = weight;
            this.isMale = isMale;
        }
    }
}
