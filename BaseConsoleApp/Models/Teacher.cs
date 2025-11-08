using System; // Tarvitaan poikkeuksia ja perustyökaluja varten

namespace BaseConsoleApp.Models
{
    /// <summary>
    /// Luokka, joka mallintaa opettajaa ohjelman sisällä.
    /// Sisältää opettajan nimen ja opetettavan aineen.
    /// </summary>
    public class Teacher
    {
        /// <summary>Opettajan nimi.</summary>
        public string Name { get; }

        /// <summary>Aine, jota opettaja opettaa (enum Subject).</summary>
        public Subject Subject { get; }

        /// <summary>
        /// Konstruktori: suoritetaan aina, kun luodaan uusi Teacher-olio.
        /// Täällä asetetaan nimen ja aineen arvot ja varmistetaan, että tiedot ovat oikein.
        /// </summary>
        public Teacher(string name, Subject subject)
        {
            // Tarkistetaan, että nimi ei ole tyhjä
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required.", nameof(name));

            // Tallennetaan puhdistettu nimi ja opetettava aine
            Name = name.Trim();
            Subject = subject;
        }

        /// <summary>
        /// ToString-metodi palauttaa opettajan tiedot helposti luettavassa muodossa.
        /// Tätä käytetään, kun opettaja tulostetaan esim. Console.WriteLine(teacher);
        /// </summary>
        public override string ToString()
        {
            // Käytetään merkkijonointerpolaatiota ($) selkeään tulostukseen
            return $"Teacher: {Name}, Subject: {Subject}";
        }
    }
}