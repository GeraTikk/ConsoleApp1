using System;

class Tourist
{
    // Свойства
    public string Name { get; set; }
    public string PassportNumber { get; set; }
    public string Phone { get; set; }
    public string Destination { get; set; }
    public decimal Price { get; set; }

    // Конструктор
    public Tourist(string name, string passport, string phone, string destination, decimal price)
    {
        Name = name;
        PassportNumber = passport;
        Phone = phone;
        Destination = destination;
        Price = price;
    }

    // Метод для вывода информации
    public void DisplayInfo()
    {
        Console.WriteLine($"Турист: {Name}");
        Console.WriteLine($"Паспорт: {PassportNumber}");
        Console.WriteLine($"Телефон: {Phone}");
        Console.WriteLine($"Направление: {Destination}");
        Console.WriteLine($"Стоимость: {Price} руб.");
    }
}

class TravelAgency
{
    static void Main()
    {
        Console.WriteLine("=== Туристическое агентство ===");

        // Создаем туристов
        Tourist tourist1 = new Tourist("Иван Иванов", "123456789", "+79161234567", "Турция", 50000);
        Tourist tourist2 = new Tourist("Мария Петрова", "987654321", "+79169876543", "Египет", 45000);
        Tourist tourist3 = new Tourist("Алексей Сидоров", "456123789", "+79161112233", "Греция", 60000);

        // Выводим информацию
        Console.WriteLine("\nСписок туристов:");
        tourist1.DisplayInfo();
        Console.WriteLine("---");
        tourist2.DisplayInfo();
        Console.WriteLine("---");
        tourist3.DisplayInfo();

        // Подсчитываем общую сумму
        decimal total = tourist1.Price + tourist2.Price + tourist3.Price;
        Console.WriteLine($"\nОбщая стоимость всех туров: {total} руб.");
    }
}
