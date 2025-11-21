using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ListSort.StudentClass;

class Demo
{
    static async Task Main()
    {
        List<Student> student = new List<Student>();

        student.Add(new Student(1, "Akhil", "CSM", 78));
        student.Add(new Student(2, "Vishnu", "CSE", 88));
        student.Add(new Student(3, "Chaitu", "CSM", 99));
        student.Add(new Student(4, "Jassim", "Civil", 66));
        student.Add(new Student(5, "Sujala", "ECE", 44));
        student.Add(new Student(6, "Kuldeep", "ECE", 78));
        student.Add(new Student(7, "Mohan", "EEE", 68));
        student.Add(new Student(8, "Sree", "CSE", 99));
        student.Add(new Student(1, "Kavya", "EEE", 98));

        var sortedStudentsByMarsksDesc = student
                                        .Where(s => s.Branch == "CSM" || s.Branch == "CSE" && s.Marks > 75)
                                        .OrderByDescending(s => s.Marks)
                                        .ToList();


        foreach (var stud in sortedStudentsByMarsksDesc)

        {
            await stud.Display();
            Console.WriteLine("Hi hello You Are Super Today");
        }

    }
}