using System;                    // Console ja perusluokat
using BaseConsoleApp.Models;     // Tuodaan omat luokat (Teacher, Student, Course, Grade, Subject)

namespace BaseConsoleApp
{
    internal class Program // Sovelluksen aloituspisteen luokka
    {
        // Main on konsoliohjelman käynnistyspiste
        static void Main(string[] args)
        {
            // 1) Luodaan opettaja (nimi + oppiaine enumista)
            Teacher teacher = new Teacher("Anna Virtanen", Subject.Programming);

            // 2) Luodaan kurssi ja liitetään opettaja siihen
            Course course = new Course("Ohjelmoinnin perusteet", teacher);

            // 3) Luodaan kolme opiskelijaa nimellä ja opiskelijanumerolla
            Student student1 = new Student("Matti Meikäläinen", 1001);
            Student student2 = new Student("Liisa Lahtinen", 1002);
            Student student3 = new Student("Pekka Peloton", 1003);

            // 4) Asetetaan opiskelijoille arvosanat (enum-arvot)
            student1.SetGrade(Grade.Excellent); // Arvo 5
            student2.SetGrade(Grade.Good);      // Arvo 3
            student3.SetGrade(Grade.VeryGood);  // Arvo 4

            // 5) Lisätään opiskelijat kurssille
            course.AddStudent(student1);
            course.AddStudent(student2);
            course.AddStudent(student3);

            // 6) Tulostetaan kurssin yhteenveto konsoliin
            course.PrintSummary();

            // 7) Esimerkki: miten enumista saa numeerisen arvon (cast intiksi)
            Console.WriteLine($"\nEnum example: {Subject.Databases} = {(int)Subject.Databases}");
        }
    }
}