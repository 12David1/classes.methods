using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace classes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //create object
            students david=new students();
            david.fname = "david";
            david.lname = "perry";
            david.course = "diploma";
            david.studentNumber = 1;
            david.age = 20;
            david.phon = 0123412312;
            Console.WriteLine($"{david.fname} {david.lname}is attending{ david.course}");
            //second student
            students s2 = new students();
            s2.fname = "john";
            s2.lname = "pork";
            s2.attendLecturer(s2.fname,s2.lname,s2.course);

        }

       
    }
}


