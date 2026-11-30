using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        string plikWejsciowy = Path.Combine(AppContext.BaseDirectory, "ranking_raw.txt");
        string plikWyjsciowy = Path.Combine(AppContext.BaseDirectory, "ranking_clean.txt");

        try
        {
            if (!File.Exists(plikWejsciowy))
            {
                Console.WriteLine("Nie znaleziono pliku: " + plikWejsciowy);
                return;
            }

            string[] linie = File.ReadAllLines(plikWejsciowy);
            List<string> ranking = new List<string>();
            ranking.Add("Nick;Czas;Punkty;Status;Opis");

            for (int i = 1; i < linie.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(linie[i]))
                    continue;

                string[] pola = linie[i].Split(';');

                if (pola.Length != 5)
                {
                    Console.WriteLine("Nieprawidlowa liczba pol w wierszu: " + (i + 1));
                    continue;
                }

                if (!int.TryParse(pola[2], out _))
                    pola[2] = "0";

                if (pola[3].Trim() == "HACKER" ||
                    pola[1].Trim() == "00:00:01" ||
                    pola[1].Trim() == "0:00:01")
                    continue;

                ranking.Add(string.Join(";", pola));
            }

            if (ranking.Count == 1)
                Console.WriteLine("Brak wynikow do zapisania.");

            File.WriteAllLines(plikWyjsciowy, ranking);

            string[] oczyszczonyRanking = File.ReadAllLines(plikWyjsciowy);
            foreach (string linia in oczyszczonyRanking)
                Console.WriteLine(linia);

            Console.WriteLine("Zapisano plik: " + plikWyjsciowy);
        }
        catch (IOException ex)
        {
            Console.WriteLine("Blad odczytu lub zapisu pliku: " + ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine("Brak uprawnien do pliku: " + ex.Message);
        }
    }
}
