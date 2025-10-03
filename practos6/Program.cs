Console.WriteLine("ввведите числа.Если подряд два одинаковых, то программа остановится");
double prev = 999999; //любое число, лишь бы не совпало с первым 
while (true)
{
    double.TryParse(Console.ReadLine(), out double x); 
    //проверяем на одинаковые числа
    if (x == prev)
    {
        Console.WriteLine("Введите два одинаковых числа подряд.Конец.");
        break;
    }
    if (x > 0)
        Console.WriteLine("корень числа:" + Math.Sqrt(x));
    else if (x < 0)
        Console.WriteLine("Квуадрат числа:" + (x * x));
    else
        Console.WriteLine("Ноль-нечего не считает.");
    //запоминаем текущее число
    prev = x;
}
