/*
 Uzdevuma apraksts
Digitālais aģents vieglā un saprotamā veidā nodod informāciju sabiedrībai,
tai skaitā konsultē par drošu darbošanos internetā, iedrošina un palīdz uzsākt valsts e‑pakalpojumu lietošanu,
lai persona aktuālo dzīves situāciju varētu atrisināt digitālā veidā, piemēram,
ar bērna gaidīšanu un piedzimšanu saistītie jautājumi, dzīvesvietas maiņa, rīcība saslimšanas gadījumā.
Tāpat digitālie aģenti sniedz atgriezenisko saikni e‑pārvaldei, kā uzlabot valsts saziņu ar iedzīvotājiem.

Datnē agenti.csv (dati iegūti no data.gov.lv) apkopota informācija par vietām (iestādes tips, nosaukums, adrese),
kurās meklēt sev tuvāko digitālo aģentu. Izmantojot šo datni, izveido programmu, kurā secīgi izpildīti visi dotie uzdevumi!

Uzdevumi
Lejupielādē, atver datni un datu struktūrā saglabā datus turpmākai izmantošanai. (2 punkti)
Balstoties uz kolonnu “TIPS”, nofiltrē nederīgos datus, proti, ir jāpaliek tikai datiem,
kas atbilst jebkuram no šiem tipiem: (3 punkti) · Izglītības iestāde; · Valsts iestāde.
Atlasi tikai tādu iestāžu nosaukumus un adreses, kas atrodas Rīgā. (3 punkti)
Sakārto datus pēc kolonnas “NOSAUKUMS” alfabēta secībā. (2 punkti)
Pēc katra uzdevuma izpildes pārskatāmi izvadi iegūto rezultātu. (2 punkti)
 * */
using System;

namespace Agenti
{
    class Program
    {
        public class Agenti// klase ar trim īpašībām(objektiem), kas atbilst datu kolonnām: Tips, Nosaukums un Adrese. Šī klase kalpo kā datu modelis, lai saglabātu un apstrādātu informāciju par katru aģentu.
        {
            public string Tips { get; set; }//get un set metodes ļauj lasīt un rakstīt šo īpašību vērtības, kas ir nepieciešams, lai ielādētu datus no CSV datnes un manipulētu ar tiem programmas gaitā.
            public string Nosaukums { get; set; }
            public string Adrese { get; set; }
        }
        public class DataLoader// klase kas atbild par datu ielādi no CSV datnes. Šī klase satur vienu statisku metodi LoadData, kas pieņem datnes ceļu kā argumentu un atgriež sarakstu ar Agenti objektiem, kas ir ielādēti no datnes.
        {
            public static List<Agenti> LoadData(string filePath)
            {
                var agentiList = new List<Agenti>();
                using (var reader = new StreamReader(filePath))
                {
                    // izlaižam pirmo rindu, jo tā satur kolonu nosaukumus, bet citrezi jāskatās vai šo vajag
                    reader.ReadLine();
                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                        var values = line.Split(';');// citreiz varētu būt komats atkarībā no datu formāta
                        agentiList.Add(new Agenti
                        {
                            Tips = values[0],// trīs vērtības tiek piešķirtas atbilstošajām īpašībām, kur Tips tiek piešķirts pirmajai vērtībai (values[0]), Nosaukums otrajai (values[1]) un Adrese trešajai (values[2]) no CSV datnes rindas, kas ir sadalīta ar Split metodi.
                            Nosaukums = values[1],
                            Adrese = values[2]
                        });
                    }
                }
                return agentiList;// atgriežam ielādēto datu sarakstu turpmākai apstrādei. Šis ir lista, kurā katrs elements ir Agenti objekts ar trim īpašībām: Tips, Nosaukums un Adrese.
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("\nNotiek datu apstrāde...");
            // 1. Lejupielādē, atver datni un datu struktūrā saglabā datus turpmākai izmantošanai.
            var data = DataLoader.LoadData("agenti.csv");// šī rinda izsauc LoadData metodi, lai ielādētu datus no "agenti.csv" datnes un saglabātu tos "data" mainīgajā, kas ir saraksts ar Agenti objektiem.
            Console.WriteLine("\nDati ielādēti:");
            foreach (var agent in data)
            {
                Console.WriteLine($"{agent.Tips} - {agent.Nosaukums} - {agent.Adrese}");
            }

            // 2. Balstoties uz kolonnu “TIPS”, nofiltrē nederīgos datus, proti, ir jāpaliek tikai datiem,
            // kas atbilst jebkuram no šiem tipiem: (3 punkti) · Izglītības iestāde; · Valsts iestāde.
            var filteredData = data.Where(a => a.Tips == "Izglītības iestāde" || a.Tips == "Valsts iestāde").ToList();
            Console.WriteLine("\nNederīgie dati izfiltrēti:");
           // Console.WriteLine("Dati kas tika izfiltrēti:");
           // foreach (var agent in data.Except(filteredData))
           // {
           //     Console.WriteLine($"{agent.Tips} - {agent.Nosaukums} - {agent.Adrese}");
           // }
            // 3. Atlasi tikai tādu iestāžu nosaukumus un adreses, kas atrodas Rīgā. (3 punkti)
            //var rigaData = filteredData.Where(a => a.Adrese.Contains("Rīga")).ToList();
            var rigaData = filteredData.Where(a => a.Adrese.Contains("Rīga", StringComparison.OrdinalIgnoreCase)).ToList();// šī rinda filtrē "filteredData" sarakstu, lai atlasītu tikai tos ierakstus, kuru "Adrese" satur vārdu "Rīga", neņemot vērā lielo un mazo burtu atšķirību. Rezultāts tiek saglabāts "rigaData" sarakstā.

            Console.WriteLine("\nIestādes Rīgā:");
            foreach (var agent in rigaData)
            {
                Console.WriteLine($"{agent.Nosaukums} - {agent.Adrese}");
            }
            // 4. Sakārto datus pēc kolonnas “NOSAUKUMS” alfabēta secībā. (2 punkti)
            var sortedData = rigaData.OrderBy(a => a.Nosaukums).ToList();
            Console.WriteLine("\nSakārtoti dati pēc nosaukuma:");
            foreach (var agent in sortedData)
            {
                Console.WriteLine($"{agent.Nosaukums} - {agent.Adrese}");
            }
        }
    }
}