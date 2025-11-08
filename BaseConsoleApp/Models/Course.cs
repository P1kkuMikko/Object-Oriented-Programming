using System;                     // Console ja poikkeukset
using System.Collections.Generic; // List<T>-tietorakennetta varten
using System.Linq;                // LINQ: Average, Any jne.

namespace BaseConsoleApp.Models
{
    /// <summary>
    /// Luokka, joka mallintaa koulun kurssia.
    /// Kurssilla on nimi, vastuuopettaja ja lista opiskelijoista.
    /// </summary>
    public class Course
    {
        /// <summary>Kurssin nimi.</summary>
        public string Name { get; }

        /// <summary>Kurssin vastuuopettaja.</summary>
        public Teacher Teacher { get; }

        // Sisäinen muokattava lista opiskelijoista (ei pääsyä ulkopuolelta)
        private readonly List<Student> _students = new();

        /// <summary>
        /// Julkinen, vain luettava näkymä opiskelijoista.
        /// Ulkoinen koodi voi lukea listaa, muttei muuttaa sitä.
        /// </summary>
        public IReadOnlyList<Student> Students => _students;

        /// <summary>
        /// Konstruktori, joka varmistaa että kurssilla on nimi ja opettaja.
        /// Heittää poikkeuksen, jos tiedot ovat puutteellisia.
        /// </summary>
        public Course(string name, Teacher teacher)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Course name is required.", nameof(name));

            if (teacher == null)
                throw new ArgumentNullException(nameof(teacher), "Teacher cannot be null.");

            Name = name.Trim();
            Teacher = teacher;
        }

        /// <summary>
        /// Lisää opiskelijan kurssille.
        /// Estää duplikaatit opiskelijanumeron perusteella.
        /// </summary>
        public void AddStudent(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student), "Student cannot be null.");

            // Tarkistetaan, ettei sama opiskelija ole jo listalla
            foreach (Student existingStudent in _students)
            {
                if (existingStudent.StudentNumber == student.StudentNumber)
                    throw new InvalidOperationException("Student is already enrolled in this course.");
            }

            _students.Add(student);
        }

        /// <summary>
        /// Laskee kurssin opiskelijoiden arvosanojen keskiarvon (0–5).
        /// Enum muunnetaan numeroksi castauksella (int).
        /// </summary>
        public double GetAverageNumericGrade()
        {
            if (_students.Count == 0)
                return 0.0; // Ei opiskelijoita, palautetaan 0

            return _students.Average(s => (int)s.Grade);
        }

        /// <summary>
        /// Tulostaa kurssin yhteenvetotiedot konsoliin.
        /// Näyttää kurssin nimen, opettajan, opiskelijat ja keskiarvon.
        /// </summary>
        public void PrintSummary()
        {
            Console.WriteLine($"\nCourse: {Name}");
            Console.WriteLine(Teacher);

            if (_students.Count == 0)
            {
                Console.WriteLine("No students enrolled.");
                return;
            }

            Console.WriteLine("Students:");
            foreach (Student s in _students)
            {
                Console.WriteLine($" - {s}");
            }

            Console.WriteLine($"Average (0–5): {GetAverageNumericGrade():F1}");
        }
    }
}