using TelebeQiymetSistemi;

List<Telebe> telebeler = new List<Telebe>()
{
    new Telebe
    {
        Id=1.2025,Ad="Ali",ortalama=85,Yas=17
    },
    new Telebe
    {
        Id=2.2025,Ad="Leyla",ortalama=92,Yas=18
    },
    new Telebe
    {
        Id=3.2025,Ad="Rauf",Yas=16,ortalama=74
    },
    new Telebe
    {
        Id=4.2025,Ad="Aysel",Yas=17,ortalama=60
    },
    new Telebe
    {
        Id=5.2025,Ad="Murad",Yas=19,ortalama=98
    }
};
int n;
while (true) 
{ 
Console.WriteLine("Yerine yetirilecek emeliyyati secin: ");
Console.WriteLine("1 - Bütün telebeleri göster\r\n2 - 80 baldan yuxarı olan telebeleri göster\r\n" +
    "3 - En yüksek bal alan telebeni tap\r\n4 - En aşağı bal alan telebeni tap\r\n5 - Orta balı hesabla\r\n" +
    "6 - Telebeleri bala göre azalan sırada göster\r\n");
n = Convert.ToInt32(Console.ReadLine());
    switch (n)
    {
        case 1:
            foreach (Telebe telebe in telebeler)
            {
                Console.WriteLine($"{telebe.Id}. {telebe.Ad} yas {telebe.Yas} ortalama {telebe.ortalama}");
            }
            Console.WriteLine();
            break;
        case 2:
            var yuksekballar = telebeler.Where(tel => tel.ortalama > 80);
            foreach (var yukballar in yuksekballar)
            {
                Console.WriteLine($"{yukballar.Id}. {yukballar.Ad} yas {yukballar.Yas} ortalama {yukballar.ortalama}");
            }
            Console.WriteLine();
            break;
        case 3:
            var max = telebeler.Max(tel => tel.ortalama);
            var yukbal = telebeler.Where(telebe => telebe.ortalama == max);
            foreach (var yukbalesas in yukbal)
            {
                Console.WriteLine($"{yukbalesas.Id}. {yukbalesas.Ad} yas {yukbalesas.Yas} ortalama {yukbalesas.ortalama}");
            }
            Console.WriteLine();
            break;
            
        case 4:
            var min = telebeler.Min(tel => tel.ortalama);
            var asagibal = from telebe in telebeler
                           where telebe.ortalama == min
                           select telebe;
            foreach (var yukbalesas in asagibal)
            {
                Console.WriteLine($"{yukbalesas.Id}. {yukbalesas.Ad} yas {yukbalesas.Yas} ortalama {yukbalesas.ortalama}");
            }
            Console.WriteLine();
            break;
        case 5:
            Console.WriteLine($"Ortalama bal {telebeler.Average(tel => tel.ortalama)}");
            Console.WriteLine();
            break;
        
        case 6:
            var siralama = telebeler.OrderByDescending(ort => ort.ortalama);
            foreach (var telebe in siralama)
            {
                Console.WriteLine($"{telebe.Id}. {telebe.Ad} yas {telebe.Yas} ortalama {telebe.ortalama}");
            }
            Console.WriteLine();
            break;
        
        case 7:
            break;
        default:
            break;
    }
    Console.WriteLine();
    Console.WriteLine("Menuya qayit (h) programdan cix (y) secin");
    string secim = Console.ReadLine();
    if( secim == "y")
    {
        break;
    }
    else if(secim != "h")
    {
        Console.WriteLine("Xetali secim");
        break;
    }
    

}