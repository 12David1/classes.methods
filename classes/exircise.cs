using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace classes
{
    internal class students
    {
        public string fname;
        public string lname;
        public int studentNumber;
        public string course;
        public int age;
        public int phon;
        public void attendLecturer(string name,string surname,string cource)
        {
            Console.WriteLine(name+surname+"is attending"+cource);
        }
        public void study()
        {
            Console.WriteLine("study module");
        }
        public void writeTest()
        {
            Console.WriteLine("write test");
        }
        public void writeAssignment()
        {
            Console.WriteLine("write assignment");
        }
        public void writeexam()
        {
            Console.WriteLine("write exam");
        }
        
    }
   
}
