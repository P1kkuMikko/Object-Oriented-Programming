namespace BaseConsoleApp.Models // Nimiavaruus (helpottaa koodin organisointia)
{
    // Subject-enum kuvaa oppiaineen vaihtoehdot
    public enum Subject
    {
        Programming, // Ohjelmointi
        Mathematics, // Matematiikka
        Networks,    // Tietoverkot
        Databases,   // Tietokannat
        UX           // Käyttökokemus / käyttöliittymä
    }

    // Grade-enum kuvaa arvosanat numeerisine arvoineen
    public enum Grade
    {
        Fail = 0,        // Hylätty, arvo 0
        Sufficient = 1,  // Välttävä, arvo 1
        Satisfactory = 2,// Tyydyttävä, arvo 2
        Good = 3,        // Hyvä, arvo 3
        VeryGood = 4,    // Kiitettävä, arvo 4
        Excellent = 5    // Erinomainen, arvo 5
    }
}