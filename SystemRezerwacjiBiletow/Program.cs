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

			static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
