using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json; 

public class Program
{
    
    private static Dictionary<int, List<Holiday>> AllHolidays = new Dictionary<int, List<Holiday>>();
    private static readonly HttpClient client = new HttpClient();
    private static readonly int[] targetYears = { 2023, 2024, 2025 };

    public static void Main(string[] args)
    {
        Console.WriteLine("🇹🇷 Resmi Tatil Takip Uygulaması Başlatılıyor...");

        LoadAllHolidaysAsync().Wait();

        if (AllHolidays.Count == 0)
        {
            Console.WriteLine("❗ Veri yükleme başarısız oldu. Uygulama sonlandırılıyor.");
            Console.ReadKey();
            return;
        }

        RunMenu();
    }

    private static async Task LoadAllHolidaysAsync()
    {
        Console.WriteLine("API'den tatil verileri yükleniyor...");
        foreach (var year in targetYears)
        {
            string url = $"https://date.nager.at/api/v3/PublicHolidays/{year}/TR";
            try
            {
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string jsonString = await response.Content.ReadAsStringAsync();

               
                var holidays = JsonConvert.DeserializeObject<List<Holiday>>(jsonString);

                if (holidays != null)
                {
                    AllHolidays[year] = holidays;
                    Console.WriteLine($"✅ {year} yılı için {holidays.Count} tatil başarıyla yüklendi.");
                }
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine($"\n❌ {year} yılı için API isteği hatası: {e.Message}");
            }
            catch (JsonException e)
            {
                Console.WriteLine($"\n❌ JSON dönüştürme hatası: {e.Message}");
            }
        }
    }

    private static void RunMenu()
    {
        bool running = true;
        while (running)
        {
            Console.WriteLine("\n====================================");
            Console.WriteLine("===== PublicHolidayTracker (TR) =====");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Tatil listesini göster (yıl seçmeli)");
            Console.WriteLine("2. Tarihe göre tatil ara (GG-AA formatı)");
            Console.WriteLine("3. İsme göre tatil ara");
            Console.WriteLine("4. Tüm tatilleri 3 yıl boyunca göster (2023–2025)");
            Console.WriteLine("5. Çıkış");
            Console.WriteLine("====================================");
            Console.Write("Seçiminiz: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    ShowHolidaysByYear();
                    break;
                case "2":
                    SearchHolidayByDate();
                    break;
                case "3":
                    SearchHolidayByName();
                    break;
                case "4":
                    ShowAllHolidays();
                    break;
                case "5":
                    running = false;
                    Console.WriteLine("Uygulamadan çıkılıyor. Güle güle!");
                    break;
                default:
                    Console.WriteLine("Geçersiz seçim. Lütfen 1-5 arasında bir rakam girin.");
                    break;
            }
        }
    }

    private static void ShowHolidaysByYear()
    {
        Console.Write($"Lütfen bir yıl girin ({string.Join(", ", targetYears)}): ");
        if (int.TryParse(Console.ReadLine(), out int year) && targetYears.Contains(year))
        {
            if (AllHolidays.ContainsKey(year))
            {
                Console.WriteLine($"\n*** {year} Yılı Resmi Tatilleri ***");
                foreach (var holiday in AllHolidays[year].OrderBy(h => h.Date))
                {
                    Console.WriteLine(holiday);
                }
            }
            else
            {
                Console.WriteLine($"❗ {year} yılı için veri bulunamadı.");
            }
        }
        else
        {
            Console.WriteLine("❗ Geçersiz veya kapsam dışı yıl girişi.");
        }
    }

    private static void SearchHolidayByDate()
    {
        Console.Write("Lütfen aramak istediğiniz tarihi GG-AA formatında girin (Örn: 01-01): ");
        string searchDatePart = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(searchDatePart) || searchDatePart.Length != 5 || searchDatePart[2] != '-')
        {
            Console.WriteLine("❗ Geçersiz tarih formatı. Lütfen GG-AA formatını kullanın.");
            return;
        }

    
        var matchingHolidays = AllHolidays.Values
            .SelectMany(list => list)
            .Where(h => h.Date.Substring(5, 5).Replace('-', '/') == searchDatePart.Replace('-', '/'))
            .OrderBy(h => h.Date)
            .ToList();

        if (matchingHolidays.Any())
        {
            Console.WriteLine($"\n*** {searchDatePart} Tarihindeki Tatiller ***");
            foreach (var holiday in matchingHolidays)
            {
                Console.WriteLine(holiday);
            }
        }
        else
        {
            Console.WriteLine($"❗ {searchDatePart} tarihinde herhangi bir resmi tatil bulunamadı.");
        }
    }

    private static void SearchHolidayByName()
    {
        Console.Write("Lütfen aramak istediğiniz tatilin isminin bir kısmını girin: ");
        string searchText = Console.ReadLine()?.Trim().ToLowerInvariant();

        if (string.IsNullOrEmpty(searchText))
        {
            Console.WriteLine("❗ Arama metni boş olamaz.");
            return;
        }

        var matchingHolidays = AllHolidays.Values
            .SelectMany(list => list)
            .Where(h => h.LocalName.ToLowerInvariant().Contains(searchText) ||
                        h.Name.ToLowerInvariant().Contains(searchText))
            .OrderBy(h => h.Date)
            .ToList();

        if (matchingHolidays.Any())
        {
            Console.WriteLine($"\n*** '{searchText}' İçeren Tatiller ***");
            foreach (var holiday in matchingHolidays)
            {
                Console.WriteLine(holiday);
            }
        }
        else
        {
            Console.WriteLine($"❗ '{searchText}' ile eşleşen bir tatil bulunamadı.");
        }
    }

    private static void ShowAllHolidays()
    {
        Console.WriteLine("\n*** 2023, 2024 ve 2025 Yıllarının Tüm Resmi Tatilleri ***");

        var allList = AllHolidays.Values
            .SelectMany(list => list)
            .OrderBy(h => h.Date)
            .ToList();

        foreach (var holiday in allList)
        {
            Console.WriteLine(holiday);
        }
    }
}


public class Holiday
{
    public string Date { get; set; }
    public string LocalName { get; set; }
    public string Name { get; set; }
    public string CountryCode { get; set; }
    public bool Fixed { get; set; }
    public bool Global { get; set; }

    public override string ToString()
    {
        return $"{Date.Split('T')[0]} - Yerel Ad: {LocalName,-30} | Genel Ad: {Name}";
    }
}