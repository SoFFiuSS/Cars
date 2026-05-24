using System;

class Car
{
    // 15 полей класса

    // Идентификация
    public string brand;
    public string model;
    public int year;
    public string vinNumber;
    public string color;
    public string bodyType;
    public string engineType;
    public int horsepower;
    public string transmissionType;
    public double fuelCapacity;
    public double maxSpeed;
    public double currentSpeed;
    public double fuelLevel;
    public double mileage;
    public bool isEngineOn;
    public Car(string carBrand, string carModel, int carYear, string vin, string carColor,
               string body, string engine, int hp, string transmission, double fuelCap, double maxSpd)
    {
        brand = carBrand;
        model = carModel;
        year = carYear;
        vinNumber = vin;
        color = carColor;
        bodyType = body;
        engineType = engine;
        horsepower = hp;
        transmissionType = transmission;
        fuelCapacity = fuelCap;
        maxSpeed = maxSpd;

        currentSpeed = 0;
        fuelLevel = 0;
        mileage = 0;
        isEngineOn = false;
    }

    // 10 методов класса

    //  Запуск двигателя
    public void StartEngine()
    {
        if (fuelLevel > 0)
        {
            isEngineOn = true;
            Console.WriteLine($"{brand} {model}: Двигатель заведен.");
        }
        else
        {
            Console.WriteLine($"{brand} {model}: Нет топлива! Двигатель не заводится.");
        }
    }

    //  Остановка двигателя
    public void StopEngine()
    {
        isEngineOn = false;
        currentSpeed = 0;
        Console.WriteLine($"{brand} {model}: Двигатель заглушен.");
    }

    //  Заправка
    public void Refuel(double amount)
    {
        fuelLevel += amount;
        if (fuelLevel > fuelCapacity)
        {
            fuelLevel = fuelCapacity; 
        }
        Console.WriteLine($"{brand} {model}: Заправлено. Уровень топлива: {fuelLevel} л.");
    }

    // Ускорение
    public void Accelerate(double speedIncrease)
    {
        if (isEngineOn)
        {
            currentSpeed += speedIncrease;
            if (currentSpeed > maxSpeed) currentSpeed = maxSpeed;
            fuelLevel -= 0.5; // Условный расход топлива на разгон
            Console.WriteLine($"{brand} {model}: Скорость увеличена до {currentSpeed} км/ч.");
        }
        else
        {
            Console.WriteLine($"{brand} {model}: Сначала заведите двигатель!");
        }
    }

    // Торможение
    public void Brake(double speedDecrease)
    {
        currentSpeed -= speedDecrease;
        if (currentSpeed < 0) currentSpeed = 0;
        Console.WriteLine($"{brand} {model}: Торможение. Скорость: {currentSpeed} км/ч.");
    }

    // Движение
    public void Drive(double distance)
    {
        if (isEngineOn && currentSpeed > 0 && fuelLevel > 0)
        {
            mileage += distance;
            fuelLevel -= distance * 0.1; // Условный расход топлива (0.1 л на км)
            if (fuelLevel < 0) fuelLevel = 0;
            Console.WriteLine($"{brand} {model}: Проехали {distance} км. Общий пробег: {mileage} км.");
        }
        else
        {
            Console.WriteLine($"{brand} {model}: Машина стоит на месте. Проверьте двигатель и скорость.");
        }
    }

    // Включение/выключение фар
    public void TurnLightsOnOff(bool status)
    {
        string state = status ? "ВКЛЮЧЕНЫ" : "ВЫКЛЮЧЕНЫ";
        Console.WriteLine($"{brand} {model}: Фары {state}.");
    }

    // Звуковой сигнал
    public void Honk()
    {
        Console.WriteLine($"{brand} {model}: БИП-БИП!");
    }

    // Блокировка/разблокировка дверей
    public void LockUnlockDoors(bool isLocked)
    {
        string state = isLocked ? "ЗАБЛОКИРОВАНЫ" : "РАЗБЛОКИРОВАНЫ";
        Console.WriteLine($"{brand} {model}: Центральный замок -> двери {state}.");
    }

    // Вывод информации на приборную панель
    public void ShowDashboardInfo()
    {
        Console.WriteLine($"\nПанель приборов {brand} {model}");
        Console.WriteLine($"Двигатель: {(isEngineOn ? "Заведен" : "Заглушен")}");
        Console.WriteLine($"Скорость:  {currentSpeed} км/ч");
        Console.WriteLine($"Топливо:   {fuelLevel}/{fuelCapacity} л");
        Console.WriteLine($"Пробег:    {mileage} км");
        Console.WriteLine("_________________________________________\n");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Car car1 = new Car("Toyota", "Camry", 2022, "VIN123456789", "Black", "Sedan",
                           "Gasoline", 200, "Automatic", 60.0, 220.0);

        car1.LockUnlockDoors(false); 
        car1.Refuel(40.0);           
        car1.StartEngine();          
        car1.TurnLightsOnOff(true);  
        car1.Accelerate(60);         
        car1.Drive(15);              
        car1.ShowDashboardInfo();    
        car1.Brake(60);              
        car1.StopEngine();           
        car1.LockUnlockDoors(true);  
        Console.WriteLine();

        Car car2 = new Car("Tesla", "Model S", 2023, "VIN987654321", "Red", "Sedan",
                           "Electric", 1020, "Automatic", 100.0, 320.0);

        car2.Refuel(90.0);           
        car2.StartEngine();
        car2.Honk();
        car2.Accelerate(120);
        car2.ShowDashboardInfo();
    }
}