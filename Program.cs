using System;
using System.Collections.Generic;
using WyszukiwarkaUczniow;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Klasa klasa = new Klasa(@"C:\Users\kdondzik\Desktop\probnyinf04\konsolowa\KonsolaUczniowie\uczniowie.txt");

Console.WriteLine("Wszyscy uczniowie:");
klasa.WyswietlWszystkich();

Console.WriteLine();
Console.WriteLine("Uczniowie zagrożeni:");
List<Uczen> zagrozeni = klasa.PobierzZagrozonych();
if (zagrozeni.Count == 0)
{
    Console.WriteLine("Brak uczniów zagrożonych.");
}
else
{
    foreach (Uczen uczen in zagrozeni)
    {
        uczen.WyswietlDane();
    }
}