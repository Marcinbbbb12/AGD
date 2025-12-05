using System;


namespace AGD
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Testowanie Pralki");
            Pralka pralka = new Pralka();

     
            pralka.UstawProgram(3);
            
            pralka.UstawProgram(15);
           
            pralka.UstawProgram(1);

            Console.WriteLine("Testowanie Odkurzacza");
            Odkurzacz odkurzacz = new Odkurzacz();

         
            odkurzacz.WlaczOdkurzacz();
            odkurzacz.WylaczOdkurzacz();

         

            Console.WriteLine();
        }
    }

 
    class Urzadzenie
    {
        public void Komunikat(string tekst)
        {
            Console.WriteLine($"[URZĄDZENIE] {tekst}");
        }

    }

    
    class Odkurzacz : Urzadzenie
    {
        private string wlaczonyKomunikat = "Odkurzacz WŁĄCZONY";
        private string wylaczonyKomunikat = "Odkurzacz WYŁĄCZONY";
        private bool czyWlaczony = false; 

        public void WlaczOdkurzacz()
        {
            if (!czyWlaczony)
            {
                czyWlaczony = true;
                Komunikat(wlaczonyKomunikat);
            }
            else
            {
                Komunikat("Odkurzacz jest już włączony.");
            }
        }

        public void WylaczOdkurzacz()
        {
            if (czyWlaczony)
            {
                czyWlaczony = false;
                Komunikat(wylaczonyKomunikat);
            }
            else
            {
                Komunikat("Odkurzacz jest już wyłączony.");
            }
        }
    }

    
    class Pralka : Urzadzenie
    {
        private int numerProgramu = 0;
        private const int MIN_PROGRAM = 1;
        private const int MAX_PROGRAM = 12;

        public void UstawProgram(int nr)
        {
            Komunikat($"PRALKA: Próba ustawienia programu na numer: {nr}");

            if (nr >= MIN_PROGRAM && nr <= MAX_PROGRAM)
            {
                numerProgramu = nr;
                Komunikat($"PRALKA: Program ustawiony pomyślnie. Aktualny numer programu: {numerProgramu}");
            }
            else
            {
                Komunikat($"PRALKA: BŁĄD! Podano niepoprawny numer programu. Podaj numer od {MIN_PROGRAM} do {MAX_PROGRAM}.");
            }
        }


    }
}