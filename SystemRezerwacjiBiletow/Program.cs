namespace SystemRezerwacjiBiletow
{
    public class Program
    {
		class Wydarzenie
		{
			public string Nazwa;
			public DateTime Data;
			public int LiczbaMiejsc;
			public int ZarezerwowaneMiejsca;

			public Wydarzenie(string nazwa, DateTime data, int liczbaMiejsc)
			{
				Nazwa = nazwa;
				Data = data;
				LiczbaMiejsc = liczbaMiejsc;
				ZarezerwowaneMiejsca = 0;
			}

			public bool Rezerwuj(int liczba)
			{
				if (liczba <= 0 || liczba > WolneMiejsca())
					return false;

				ZarezerwowaneMiejsca += liczba;
				return true;
			}

			public bool Anuluj(int liczba)
			{
				if (liczba <= 0 || liczba > ZarezerwowaneMiejsca)
					return false;

				ZarezerwowaneMiejsca -= liczba;
				return true;
			}

			public int WolneMiejsca()
			{
				return LiczbaMiejsc - ZarezerwowaneMiejsca;
			}

			public string Informacje()
			{
				return $"{Nazwa} | {Data:dd.MM.yyyy} | " +
					   $"Wolne miejsca: {WolneMiejsca()} | " +
					   $"Zarezerwowane: {ZarezerwowaneMiejsca}";
			}
		}

		static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
