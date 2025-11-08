using System; // Tuodaan peruskirjasto esim. poikkeuksia varten

namespace BaseConsoleApp.Models
{
    /// <summary>
    /// Luokka, joka mallintaa yksittäistä opiskelijaa.
    /// Sisältää nimen, opiskelijanumeron ja arvosanan.
    /// </summary>
    public class Student
    {
        /// <summary>Opiskelijan nimi.</summary>
        public string Name { get; }

        /// <summary>Opiskelijanumero (uniikki tunniste).</summary>
        public int StudentNumber { get; }

        /// <summary>
        /// Arvosana (enum Grade). private set = vain luokan sisäiset metodit voivat muuttaa.
        /// Oletusarvo on Hylätty.
        /// </summary>
        public Grade Grade { get; private set; } = Grade.Fail;

        /// <summary>
        /// Konstruktori: asetetaan opiskelijan nimi ja opiskelijanumero.
        /// Heittää poikkeuksen, jos nimi on tyhjä tai numero on virheellinen.
        /// </summary>
        public Student(string name, int studentNumber)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required.", nameof(name));

            if (studentNumber <= 0)
                throw new ArgumentOutOfRangeException(nameof(studentNumber), "Student number must be positive.");

            Name = name.Trim();
            StudentNumber = studentNumber;
        }

        /// <summary>
        /// Metodi, jonka kautta arvosana asetetaan (kapselointi).
        /// </summary>
        public void SetGrade(Grade grade)
        {
            Grade = grade; // Voit myöhemmin lisätä validoinnin tähän
        }

        /// <summary>
        /// ToString-metodi palauttaa opiskelijan tiedot helposti luettavassa muodossa.
        /// </summary>
        public override string ToString()
        {
            // Käytetään merkkijonointerpolaatiota ($) selkeyden vuoksi
            return $"{StudentNumber} - {Name} (Grade: {Grade} [{(int)Grade}])";
        }
    }
}