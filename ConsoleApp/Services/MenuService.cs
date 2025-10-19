namespace Infrastructure.Services
{
    public class MenuService
    {
        public void MainMenu()
        {
            while (true)
            {
                Console.WriteLine("Välkommen till Produktlistan! Var god skriv in ett menyval." +
                "\n[1] Lägg till en produkt i listan." +
                "\n[2] Visa produktlista." +
                "\n[3] Importera en textfil till listan." +
                "\n[4] Exportera listan till en textfil." +
                "\n[5] Avsluta programmet.");
                string menu = Console.ReadLine()!;

                switch(menu)
                {
                    case "1":
                        break;

                    case "2":
                        break;

                    case "3":
                        break;

                    case "4":
                        break;

                    case "5":
                        break;

                    default:
                        break;
                }
            }


        }

    }
}
