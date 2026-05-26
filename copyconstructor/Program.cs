
using System;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace copyconstructor
{
    class student
    {
        public int Sid;
        public string Sname;

        public student(int sid,string sname) 
        {
            Sid = sid;
            Sname = sname;
        }
        public void studentDisplay()
        {
            Console.WriteLine("student id is:" + Sid);
            Console.WriteLine("student name is:" + Sname);
        }
        public student (student stu)
        {
            Sid=stu.Sid;
            Sname=stu.Sname;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            student obj = new student(1, "abc");
            obj.studentDisplay();
            student sobj = new student(obj);
            //sobj.Sid = 2;
            //Console.WriteLine("student id is:" +sobj.Sid);

            //Console.WriteLine("student name is:" +sobj.Sname);

            sobj.studentDisplay();
        }
    }
}
