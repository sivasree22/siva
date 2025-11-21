using System.Collections;
using System.Formats.Asn1;
namespace ListSort.StudentClass
{
    public class Student : IComparable<Student>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Marks {  get; set; }
        public string Branch { get; set; }

        public Student(int Id,string Name,string Branch,int Marks) { 
            this.Branch = Branch;
            this.Id = Id;
            this.Name = Name;
            this.Marks = Marks;
        }


        public  async Task Display()
        {
            for (int i = 0; i < 100; i++) {
                Console.WriteLine(i);
                Thread.Sleep(1000);
            }
        }

       
    }
}