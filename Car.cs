using System;

public class Car
{
    private double _totalMileage; // Загальний пробіг
    private double _maxMileageLimit; // Ліміт пробігу (наприклад, до ТО)

    // Властивості для читання
    public double TotalMileage => _totalMileage;
    public double MaxMileageLimit
    {
        get => _maxMileageLimit;
        set => _maxMileageLimit = value;
    }

    // Оголошення події. Використовуємо стандартний делегат EventHandler з нашими аргументами
    public event EventHandler<MileageLimitEventArgs> LimitExceeded;

    public Car(double initialLimit)
    {
        _totalMileage = 0;
        _maxMileageLimit = initialLimit;
    }

    // Метод руху машини
    public void Drive(double kilometers)
    {
        Console.WriteLine($"[Машина]: Їдемо {kilometers} км...");
        _totalMileage += kilometers;

        // Перевірка умови Варіанту 14: Перевищення максимальної довжини пробігу
        if (_totalMileage > _maxMileageLimit)
        {
            string msg = $"УВАГА! Пробіг {_totalMileage} км перевищив ліміт ({_maxMileageLimit} км).";

            // Створюємо аргументи та викликаємо подію
            OnLimitExceeded(new MileageLimitEventArgs(msg, _totalMileage));
        }
        else
        {
            Console.WriteLine($"[Машина]: Поїздка завершена. Загальний пробіг: {_totalMileage} км.");
        }
    }

    // Захищений метод для виклику події (стандартний патерн .NET)
    protected virtual void OnLimitExceeded(MileageLimitEventArgs e)
    {
        // ?.Invoke перевіряє, чи хтось підписався на подію, перш ніж її викликати
        LimitExceeded?.Invoke(this, e);
    }
}