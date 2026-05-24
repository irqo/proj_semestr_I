using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace proj_semestr
{
    internal class Program
    {
        private static string filePath = "harm.csv";

        static void Main(string[] args)
        {
            // tworzenie pliku
            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath,
                    "ID;TEMAT;OPIS;STATUS;ULUBIONE;DATAU;DATAAKT;DATAZ;DATAUS" + Environment.NewLine);
            }

            while (true)
            {
                Console.WriteLine("\n1. Dodaj zadanie");
                Console.WriteLine("2. Wyswietl zadania");
                Console.WriteLine("3. Pokaz konkretne zadanie");
                Console.WriteLine("4. Usun zadanie");
                Console.WriteLine("5. Edytuj zadanie");
                Console.WriteLine("6. Raport za dni");
                Console.WriteLine("0. Wyjscie");

                switch (Console.ReadLine())
                {
                    case "1": AddTask(); break;
                    case "2": ShowTasks(); break;
                    case "3": ShowOneTask(); break;
                    case "4": DeleteTask(); break;
                    case "5": EditTask(); break;
                    case "6": Report(); break;
                    case "0": return;
                    default: Console.WriteLine("Bledna opcja!"); break;
                }
            }
        }




        //---------------- ADD ----------------
        static void AddTask()
        {
            Console.Write("Podaj temat: ");
            string temat = Console.ReadLine();

            Console.Write("Ulubione (t/n): ");
            string fav = Console.ReadLine();
            while (fav != "t" && fav != "n") fav = Console.ReadLine();

            Console.Write("Opis: ");
            string opis = Console.ReadLine() ?? "";

            var lines = File.ReadAllLines(filePath).ToList();

            int newId = 1;
            if (lines.Count > 1)
            {
                newId = lines.Skip(1)
                    .Select(x => int.Parse(x.Split(';')[0]))
                    .Max() + 1;
            }

            string ulubione = (fav == "t") ? "TAK" : "NIE";
            string status = "NOWE";
            string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            string line = $"{newId};{temat};{opis};{status};{ulubione};{now};;;";

            lines.Add(line);
            File.WriteAllLines(filePath, lines);

            Console.WriteLine("Dodano zadanie.");
        }






        //---------------- LIST ----------------
        static void ShowTasks()
        {
            var lines = File.ReadAllLines(filePath);

            if (lines.Length <= 1)
            {
                Console.WriteLine("Brak danych.");
                return;
            }

            int wId = 4, wTemat = 15, wStatus = 12, wUlub = 10, wData = 19;

            Console.WriteLine();
            Console.WriteLine(
                "ID".PadRight(wId) + "|" +
                "TEMAT".PadRight(wTemat) + "|" +
                "STATUS".PadRight(wStatus) + "|" +
                "ULUBIONE".PadRight(wUlub) + "|" +
                "DATA UTWORZENIA".PadRight(wData) + "|" +
                "DATA MODYFIKACJI".PadRight(wData) + "|" +
                "DATA ZAKONCZENIA".PadRight(wData) + "|" +
                "DATA USUNIECIA".PadRight(wData)
            );

            Console.WriteLine(new string('-', wId + wTemat + wStatus + wUlub + wData * 4 + 7));

            foreach (var l in lines.Skip(1))
            {
                var p = l.Split(';').ToList();
                while (p.Count < 9) 
                { 
                    p.Add(""); 
                }

                string temat = p[1];
                if (temat.Length > wTemat - 1)
                    temat = temat.Substring(0, wTemat - 4) + "...";

                Console.WriteLine(
                    p[0].PadRight(wId) + "|" +
                    temat.PadRight(wTemat) + "|" +
                    p[3].PadRight(wStatus) + "|" +
                    p[4].PadRight(wUlub) + "|" +
                    p[5].PadRight(wData) + "|" +
                    p[6].PadRight(wData) + "|" +
                    p[7].PadRight(wData) + "|" +
                    p[8].PadRight(wData)
                );

                Console.WriteLine(
                    $"{p[0].PadRight(wId)} |" +
                    temat.PadRight(wTemat) + "|" +
                    p[3].PadRight(wStatus) + "|" +
                    p[4].PadRight(wUlub) + "|" +
                    p[5].PadRight(wData) + "|" +
                    p[6].PadRight(wData) + "|" +
                    p[7].PadRight(wData) + "|" +
                    p[8].PadRight(wData)
                );


            }
        }






        //---------------- SINGLE ----------------
        static void ShowOneTask()
        {
            Console.Write("Podaj ID: ");
            int id = int.Parse(Console.ReadLine());

            var lines = File.ReadAllLines(filePath);

            foreach (var l in lines.Skip(1))
            {
                var p = l.Split(';').ToList();
                while (p.Count < 9) p.Add("");

                if (int.Parse(p[0]) == id)
                {
                    Console.WriteLine("\n===== SZCZEGOLY =====");

                    Console.WriteLine("ID: " + p[0]);
                    Console.WriteLine("TEMAT: " + p[1]);
                    Console.WriteLine("OPIS: " + p[2]);
                    Console.WriteLine("STATUS: " + p[3]);
                    Console.WriteLine("ULUBIONE: " + p[4]);
                    Console.WriteLine("DATA UTWORZENIA: " + p[5]);

                    if (p[6] != "") Console.WriteLine("DATA MODYFIKACJI: " + p[6]);
                    if (p[7] != "") Console.WriteLine("DATA ZAKONCZENIA: " + p[7]);
                    if (p[8] != "") Console.WriteLine("DATA USUNIECIA: " + p[8]);

                    return;
                }
            }

            Console.WriteLine("Nie znaleziono.");
        }






        //---------------- DELETE ----------------
        static void DeleteTask()
        {
            Console.Write("Podaj ID: ");
            int id = int.Parse(Console.ReadLine());

            var lines = File.ReadAllLines(filePath).ToList();

            for (int i = 1; i < lines.Count; i++)
            {
                var p = lines[i].Split(';').ToList();
                while (p.Count < 9) p.Add("");

                if (int.Parse(p[0]) == id)
                {
                    // ✅ blokada
                    if (!string.IsNullOrEmpty(p[8]) || p[3] == "ZAKONCZONE")
                    {
                        Console.WriteLine("Nie mozna usunac tego zadania.");
                        return;
                    }

                    Console.Write("Na pewno usunac? (t/n): ");
                    if (Console.ReadLine() != "t") return;

                    // ✅ ustawienie statusu
                    p[3] = "USUNIETE";

                    // ✅ data usuniecia
                    p[8] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                    // ✅ data modyfikacji (warto dodać, bo zmiana danych)
                    p[6] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                    lines[i] = string.Join(";", p);
                    File.WriteAllLines(filePath, lines);

                    Console.WriteLine("Usunieto.");
                    return;
                }
            }

            Console.WriteLine("Nie znaleziono.");
        }






        //---------------- EDIT ----------------
        static void EditTask()
        {
            Console.Write("Podaj ID: ");
            int id = int.Parse(Console.ReadLine());

            var lines = File.ReadAllLines(filePath).ToList();

            for (int i = 1; i < lines.Count; i++)
            {
                var p = lines[i].Split(';').ToList();
                while (p.Count < 9) p.Add("");

                if (int.Parse(p[0]) == id)
                {
                    if (!string.IsNullOrEmpty(p[8]) || p[3] == "ZAKONCZONE")
                    {
                        Console.WriteLine("Nie mozna edytowac tego zadania.");
                        return;
                    }

                    Console.Write("Zmienic temat? t/n: ");
                    if (Console.ReadLine() == "t")
                        p[1] = Console.ReadLine();

                    Console.Write("Zmienic opis? t/n: ");
                    if (Console.ReadLine() == "t")
                        p[2] = Console.ReadLine();

                    Console.Write("Zmienic status? t/n: ");
                    if (Console.ReadLine() == "t")
                    {
                        Console.WriteLine("1 - W TOKU");
                        Console.WriteLine("2 - ZAKONCZONE");

                        string s = Console.ReadLine();
                        while (s != "1" && s != "2")
                        {
                            Console.Write("Podaj 1 lub 2: ");
                            s = Console.ReadLine();
                        }

                        if (s == "1") p[3] = "W TOKU";

                        if (s == "2")
                        {
                            p[3] = "ZAKONCZONE";
                            p[7] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        }
                    }

                    Console.Write("Zmienic ulubione? t/n: ");
                    if (Console.ReadLine() == "t")
                    {
                        Console.Write("t/n: ");
                        p[4] = (Console.ReadLine() == "t") ? "TAK" : "NIE";
                    }

                    p[6] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                    lines[i] = string.Join(";", p);
                    File.WriteAllLines(filePath, lines);

                    Console.WriteLine("Zmieniono.");
                    return;
                }
            }

            Console.WriteLine("Nie znaleziono.");
        }





        //---------------- REPORT ----------------
        static void Report()
        {
            Console.Write("Podaj date OD (rrrr-MM-dd): ");
            DateTime dateFrom;
            if (!DateTime.TryParse(Console.ReadLine(), out dateFrom))
            {
                Console.WriteLine("Bledna data.");
                return;
            }

            Console.Write("Podaj date DO (rrrr-MM-dd): ");
            DateTime dateTo;
            if (!DateTime.TryParse(Console.ReadLine(), out dateTo))
            {
                Console.WriteLine("Bledna data.");
                return;
            }

            // ✅ obejmuje caly dzien
            dateTo = dateTo.AddDays(1).AddSeconds(-1);

            var lines = File.ReadAllLines(filePath);

            if (lines.Length <= 1)
            {
                Console.WriteLine("Brak danych.");
                return;
            }

            List<List<string>> result = new List<List<string>>();

            int countCreated = 0;
            int countNowe = 0;
            int countWToku = 0;
            int countZakonczone = 0;
            int countUsuniete = 0;

            foreach (var l in lines.Skip(1))
            {
                var p = l.Split(';').ToList();
                while (p.Count < 9) p.Add("");

                DateTime dataU;
                if (!DateTime.TryParse(p[5], out dataU))
                    continue;

                if (dataU >= dateFrom && dataU <= dateTo)
                {
                    result.Add(p);
                    countCreated++;

                    string status = p[3];

                    if (status == "NOWE") countNowe++;
                    if (status == "W TOKU") countWToku++;
                    if (status == "ZAKONCZONE") countZakonczone++;

                    if (!string.IsNullOrEmpty(p[8])) countUsuniete++;
                }
            }

            // ✅ SZEROKOSCI KOLUMN
            int wId = 4, wTemat = 15, wOpis = 20, wStatus = 12, wUlub = 10, wData = 19;

            // ✅ NAGLOWEK
            Console.WriteLine("\n===== RAPORT =====\n");

            Console.WriteLine(
                "ID".PadRight(wId) + "|" +
                "TEMAT".PadRight(wTemat) + "|" +
                "OPIS".PadRight(wOpis) + "|" +
                "STATUS".PadRight(wStatus) + "|" +
                "ULUBIONE".PadRight(wUlub) + "|" +
                "DATAU".PadRight(wData) + "|" +
                "DATAAKT".PadRight(wData) + "|" +
                "DATAZ".PadRight(wData) + "|" +
                "DATAUS".PadRight(wData)
            );

            Console.WriteLine(new string('-', wId + wTemat + wOpis + wStatus + wUlub + wData * 4 + 9));

            // ✅ DANE
            foreach (var p in result)
            {
                string temat = p[1].Length > wTemat ? p[1].Substring(0, wTemat - 3) + "..." : p[1];
                string opis = p[2].Length > wOpis ? p[2].Substring(0, wOpis - 3) + "..." : p[2];

                Console.WriteLine(
                    p[0].PadRight(wId) + "|" +
                    temat.PadRight(wTemat) + "|" +
                    opis.PadRight(wOpis) + "|" +
                    p[3].PadRight(wStatus) + "|" +
                    p[4].PadRight(wUlub) + "|" +
                    p[5].PadRight(wData) + "|" +
                    p[6].PadRight(wData) + "|" +
                    p[7].PadRight(wData) + "|" +
                    p[8].PadRight(wData)
                );
            }

            // ✅ PODSUMOWANIE
            Console.WriteLine("\n===== PODSUMOWANIE =====");

            Console.WriteLine("UTWORZONE: " + countCreated);
            Console.WriteLine("NOWE: " + countNowe);
            Console.WriteLine("W TOKU: " + countWToku);
            Console.WriteLine("ZAKONCZONE: " + countZakonczone);
            Console.WriteLine("USUNIETE: " + countUsuniete);

            // ✅ EXPORT CSV
            Console.Write("\nCzy eksportowac raport? (t/n): ");
            if (Console.ReadLine() == "t")
            {
                string baseName = $"Report_{dateFrom:yyyy-MM-dd}_{dateTo:yyyy-MM-dd}";
                string fileName = baseName + ".csv";

                int counter = 2;

                while (File.Exists(fileName))
                {
                    fileName = $"Report{counter}_{dateFrom:yyyy-MM-dd}_{dateTo:yyyy-MM-dd}.csv";
                    counter++;
                }

                List<string> reportLines = new List<string>();

                reportLines.Add("ID;TEMAT;OPIS;STATUS;ULUBIONE;DATAUTWORZENIA;DATAMODYFIKACJI;DATAZAKONCZENIA;DATAUSUNIECIA");

                foreach (var p in result)
                {
                    reportLines.Add(
                        $"{p[0]};{p[1]};{p[2]};{p[3]};{p[4]};{p[5]};{p[6]};{p[7]};{p[8]}"
                    );
                }

                reportLines.Add("");
                reportLines.Add("PODSUMOWANIE");
                reportLines.Add($"UTWORZONE;{countCreated}");
                reportLines.Add($"NOWE;{countNowe}");
                reportLines.Add($"W TOKU;{countWToku}");
                reportLines.Add($"ZAKONCZONE;{countZakonczone}");
                reportLines.Add($"USUNIETE;{countUsuniete}");

                File.WriteAllLines(fileName, reportLines);

                Console.WriteLine("Zapisano raport: " + fileName);
            }
        }
    }
}