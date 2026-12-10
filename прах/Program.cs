using System;

namespace CyberpunkRpg
{
    class Program
    {
        static void Main(string[] args)
        {
            const int MaxBioShield = 100;
            const int MaxTurns = 50;

            string netrunnerAlias = "Ghost_Prakh";
            int currentShield = MaxBioShield;
            int netbax = 250;
            int droneHp = 80;
            int droneDamage = 25;
            int turnCount = 0;
            bool isRunning = true;

            Console.WriteLine("##################################################");
            Console.WriteLine("   ОБХОД СИСТЕМЫ // КИБЕР-ДЕКА АКТИВИРОВАНА v0.2 ");
            Console.WriteLine("##################################################");

            while (isRunning && currentShield > 0 && droneHp > 0 && turnCount < MaxTurns)
            {
                turnCount++;
                Console.WriteLine($"\n--- Ход #{turnCount} ---");
                Console.WriteLine($"[Юзер: {netrunnerAlias}] | [Щит: {currentShield}/{MaxBioShield} HP] | [Баланс: {netbax} netbax] | [Дрон: {droneHp} HP]");
                Console.WriteLine("1 — Протокол 'Вирус' (Атака на 35 урона)");
                Console.WriteLine("2 — Протокол 'Патч' (Восстановить +30 HP за 50 netbax)");
                Console.WriteLine("3 — Протокол 'Маскировка' (Уклонение и смена позиции)");
                Console.WriteLine("q или exit — Завершить сессию и выйти");
                Console.Write("Введите команду: ");

                string input = (Console.ReadLine() ?? "").Trim().ToLower();

                switch (input)
                {
                    case "1":
                        droneHp -= 35;
                        if (droneHp < 0)
                        {
                            droneHp = 0;
                        }
                        Console.WriteLine($"Вирус сработал! Здоровье дрона: {droneHp} HP.");

                        if (droneHp > 0)
                        {
                            currentShield -= droneDamage;
                            Console.WriteLine($"Дрон-охотник атакует в ответ на {droneDamage} урона!");
                        }
                        break;

                    case "2":
                        if (netbax >= 50)
                        {
                            netbax -= 50;
                            currentShield += 30;
                            if (currentShield > MaxBioShield)
                            {
                                currentShield = MaxBioShield;
                            }
                            Console.WriteLine($"Щит восстановлен! Текущий щит: {currentShield}/{MaxBioShield} HP. Остаток: {netbax} netbax.");
                        }
                        else
                        {
                            Console.WriteLine("Недостаточно netbax для лечения (нужно 50)!");
                        }
                        currentShield -= droneDamage;
                        Console.WriteLine($"Пока вы чинили щит, дрон нанёс {droneDamage} урона!");
                        break;

                    case "3":
                        Console.WriteLine("Маскировка активна! Вы уклонились от атаки дрона в этом ходу.");
                        break;

                    case "q":
                    case "exit":
                        isRunning = false;
                        Console.WriteLine("Выход из сети по команде пользователя...");
                        break;

                    default:
                        Console.WriteLine("Неизвестная команда! Введите 1, 2, 3 или q.");
                        continue;
                }

                // Проверка граничного условия для здоровья
                if (currentShield < 0)
                {
                    currentShield = 0;
                }

                // Проверка состояния героя (if - else if - else)
                if (currentShield <= 0)
                {
                    Console.WriteLine("\n[ПОРАЖЕНИЕ] Био-щит разрушен! Связь с кибер-декой потеряна.");
                }
                else if (currentShield < 30)
                {
                    Console.WriteLine("[ВНИМАНИЕ] Критический уровень био-щита (ниже 30%)! Рекомендуется протокол 'Патч'.");
                }
                else
                {
                    Console.WriteLine("[СТАТУС] Системы кибер-деки работают в штатном режиме.");
                }
            }

            if (droneHp <= 0)
            {
                netbax += 150;
                Console.WriteLine($"\n[ПОБЕДА] Дрон-охотник уничтожен! Начислено 150 netbax. Итоговый баланс: {netbax} netbax.");
            }

            Console.WriteLine($"\nИтог партии: ходов сделано — {turnCount}, финальный щит — {currentShield} HP, баланс — {netbax} netbax.");
            Console.WriteLine("Нажмите Enter для закрытия...");
            Console.ReadLine();
        }
    }
}