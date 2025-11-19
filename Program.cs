using System;

public class Program
{
    // 1. Оголошуємо делегат для першої частини завдання (Пошук індексу символу)
    // Приймає рядок і символ, повертає int (індекс)
    delegate int SearchCharDelegate(string text, char symbol);

    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // ==========================================
        // ЧАСТИНА 1: Делегат і Лямбда-вираз (Варіант 14)
        // Завдання: Знайти номер останнього заданого символу в рядку
        // ==========================================
        Console.WriteLine("--- Частина 1: Лямбда-вираз ---");

        string textData = "Hello World, Programming is cool!";
        char searchChar = 'o';

        Console.WriteLine($"Рядок: \"{textData}\"");
        Console.WriteLine($"Шукаємо останній символ: '{searchChar}'");

        // Створюємо лямбда-вираз згідно з делегатом
        // LastIndexOf - стандартний метод C#, що шукає останнє входження
        SearchCharDelegate finder = (str, c) => str.LastIndexOf(c);

        // Викликаємо делегат
        int index = finder(textData, searchChar);

        if (index != -1)
            Console.WriteLine($"Результат: Останній символ '{searchChar}' знайдено на позиції {index}.");
        else
            Console.WriteLine($"Результат: Символ '{searchChar}' не знайдено.");

        Console.WriteLine();

        // ==========================================
        // ЧАСТИНА 2: Клас і Подія (Варіант 14)
        // Завдання: Подія "Перевищення максимальної довжини пробігу"
        // ==========================================
        Console.WriteLine("--- Частина 2: Подія (Перевищення пробігу) ---");

        // Створюємо машину з лімітом пробігу 100 км (наприклад, гарантійний термін)
        Car myCar = new Car(initialLimit: 100);

        // ПІДПИСУЄМОСЯ НА ПОДІЮ
        // Коли станеться LimitExceeded, виконається метод Car_LimitExceeded_Handler
        myCar.LimitExceeded += Car_LimitExceeded_Handler;

        // Симулюємо поїздки

        // 1. Їдемо 40 км (Всього 40. Ліміт 100. Все ок)
        myCar.Drive(40);

        Console.WriteLine();

        // 2. Їдемо 50 км (Всього 90. Ліміт 100. Все ок)
        myCar.Drive(50);

        Console.WriteLine();

        // 3. Їдемо 20 км (Всього 110. Ліміт 100. МАЄ СПРАЦЮВАТИ ПОДІЯ!)
        Console.WriteLine("[Симуляція]: Спроба проїхати ще 20 км...");
        myCar.Drive(20);

        Console.ReadKey();
    }

    // Метод-обробник події
    // Він має відповідати сигнатурі EventHandler<MileageLimitEventArgs>
    private static void Car_LimitExceeded_Handler(object sender, MileageLimitEventArgs e)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("!!!  ПОДІЯ: ПЕРЕВИЩЕННЯ ЛІМІТУ ПРОБІГУ 🚨 !!!");

        // sender - це об'єкт, який викликав подію (наша Car)
        Console.WriteLine($"Джерело події: {sender.GetType().Name}");

        // Виводимо дані, які прийшли з класу MileageLimitEventArgs
        Console.WriteLine($"Повідомлення: {e.Message}");
        Console.WriteLine($"Поточний пробіг: {e.CurrentMileage} км");
        Console.WriteLine($"Час фіксації: {e.TimeOfEvent}");

        Console.WriteLine("[Сервісний центр]: Рекомендуємо пройти технічний огляд!");
        Console.ResetColor();
        Console.WriteLine();
    }
}