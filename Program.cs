
decimal bal = 10000;
bool t = true;

int footballka = 0;
int jeans = 0;
int kofta = 0;
int kurtka = 0;

decimal price1 = 1000;
decimal price2 = 2500;
decimal price3 = 1800;
decimal price4 = 4000;

Console.WriteLine("Добро пожаловать в магазин одежды!");

while (t)
{
    Console.WriteLine();
    Console.WriteLine("========== МАГАЗИН ОДЕЖДЫ ==========");
    Console.WriteLine("1. Купить футболку - 1000 руб");
    Console.WriteLine("2. Купить джинсы - 2500 руб");
    Console.WriteLine("3. Купить кофту - 1800 руб");
    Console.WriteLine("4. Купить куртку - 4000 руб");
    Console.WriteLine("5. Посмотреть баланс");
    Console.WriteLine("6. Пополнить баланс");
    Console.WriteLine("7. Мои покупки");
    Console.WriteLine("8. Выход");
    Console.WriteLine("===================================");
    
    Console.Write("Выберите действие: ");
    string? com = Console.ReadLine();

    switch (com)
    {
        case "1":
            if (bal >= price1)
            {
                bal -= price1;
                footballka++;
                Console.WriteLine("Вы успешно купили футболку!");
                Console.WriteLine($"Остаток на балансе: {bal} руб");
            }
            else
            {
                Console.WriteLine("Недостаточно денег!");
            }
            break;

        case "2":
            if (bal >= price2)
            {
                bal -= price2;
                jeans++;
                Console.WriteLine("Вы успешно купили джинсы!");
                Console.WriteLine($"Остаток на балансе: {bal} руб");
            }
            else
            {
                Console.WriteLine("Недостаточно денег!");
            }
            break;

        case "3":
            if (bal >= price3)
            {
                bal -= price3;
                kofta++;
                Console.WriteLine("Вы успешно купили кофту!");
                Console.WriteLine($"Остаток на балансе: {bal} руб");
            }
            else
            {
                Console.WriteLine("Недостаточно денег!");
            }
            break;

        case "4":
            if (bal >= price4)
            {
                bal -= price4;
                kurtka++;
                Console.WriteLine("Вы успешно купили куртку!");
                Console.WriteLine($"Остаток на балансе: {bal} руб");
            }
            else
            {
                Console.WriteLine("Недостаточно денег!");
            }
            break;

        case "5":
            Console.WriteLine($"Ваш баланс: {bal} руб");
            break;

        case "6":
            Console.Write("Введите сумму пополнения: ");

            if (decimal.TryParse(Console.ReadLine(), out decimal popl) && popl > 0)
            {
                bal += popl;
                Console.WriteLine($"Баланс пополнен! Новый баланс: {bal} руб");
            }
            else
            {
                Console.WriteLine("Ошибка! Введите правильную сумму.");
            }
            break;

        case "7":
            Console.WriteLine("========== МОИ ПОКУПКИ ==========");
            Console.WriteLine($"Футболки: {footballka}");
            Console.WriteLine($"Джинсы: {jeans}");
            Console.WriteLine($"Кофты: {kofta}");
            Console.WriteLine($"Куртки: {kurtka}");
            Console.WriteLine("=================================");
            break;

        case "8":
            Console.WriteLine("Спасибо за покупку! До свидания!");
            t = false;
            break;

        default:
            Console.WriteLine("Неверный пункт меню! Попробуйте снова.");
            break;
    }
}
