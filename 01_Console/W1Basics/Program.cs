// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("===== W1 基础练习 =====");
            Console.WriteLine("1. 温度换算");
            Console.WriteLine("2. 猜数字");
            Console.WriteLine("3. 九九乘法表");
            Console.WriteLine("4. 成绩统计");
            Console.WriteLine("5. 计算器");
            Console.WriteLine("0. 退出");
            Console.Write("请选择：");

            string? choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    TemperatureConverter();
                    break;
                case "2":
                    GuessNumber();
                    break;
                case "3":
                    MultiplicationTable();
                    break;
                case "4":
                    GradeStatistics();
                    break;
                case "5":
                    Calculator();
                    break;
                case "0":
                    Console.WriteLine("程序结束。");
                    return;
                default:
                    Console.WriteLine("输入无效，请输入 0 到 5。");
                    break;
            }
        }
    }

    // 1. 温度换算
    static void TemperatureConverter()
    {
        Console.WriteLine("1. 摄氏度 → 华氏度");
        Console.WriteLine("2. 华氏度 → 摄氏度");
        Console.Write("请选择：");
        string? choice = Console.ReadLine();

        if (choice != "1" && choice != "2")
        {
            Console.WriteLine("选择无效。");
            return;
        }

        Console.Write("请输入温度：");
        if (!double.TryParse(Console.ReadLine(), out double value))
        {
            Console.WriteLine("请输入有效数字。");
            return;
        }

        if (choice == "1")
        {
            double fahrenheit = value * 9 / 5 + 32;
            Console.WriteLine($"{value:F1}°C = {fahrenheit:F1}°F");
        }
        else
        {
            double celsius = (value - 32) * 5 / 9;
            Console.WriteLine($"{value:F1}°F = {celsius:F1}°C");
        }
    }

    // 2. 猜数字
    static void GuessNumber()
    {
        Random random = new Random();
        int target = random.Next(1, 101);
        int attempts = 0;

        Console.WriteLine("猜一个 1 到 100 之间的整数。");

        while (true)
        {
            Console.Write("请输入你的猜测：");
            if (!int.TryParse(Console.ReadLine(), out int guess))
            {
                Console.WriteLine("请输入整数。");
                continue;
            }

            attempts++;

            if (guess < target)
            {
                Console.WriteLine("小了，再试试。");
            }
            else if (guess > target)
            {
                Console.WriteLine("大了，再试试。");
            }
            else
            {
                Console.WriteLine($"猜中了！答案是 {target}，你用了 {attempts} 次。");
                break;
            }
        }
    }

    // 3. 九九乘法表
    static void MultiplicationTable()
    {
        for (int i = 1; i <= 9; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write($"{j}×{i}={i * j,2}  ");
            }
            Console.WriteLine();
        }
    }

    // 4. 成绩统计
    static void GradeStatistics()
    {
        double[] scores = new double[5];

        for (int i = 0; i < scores.Length; i++)
        {
            while (true)
            {
                Console.Write($"请输入第 {i + 1} 个成绩（0 到 100）：");
                if (double.TryParse(Console.ReadLine(), out double value) &&
                    value >= 0 && value <= 100)
                {
                    scores[i] = value;
                    break;
                }

                Console.WriteLine("输入无效，请输入 0 到 100 之间的数字。");
            }
        }

        double sum = 0;
        double max = scores[0];
        double min = scores[0];

        foreach (double score in scores)
        {
            sum += score;

            if (score > max)
            {
                max = score;
            }

            if (score < min)
            {
                min = score;
            }
        }

        Console.WriteLine($"平均分：{sum / scores.Length:F1}");
        Console.WriteLine($"最高分：{max:F1}");
        Console.WriteLine($"最低分：{min:F1}");
    }

    // 5. 计算器
    static void Calculator()
    {
        Console.Write("请输入第一个数字：");
        if (!double.TryParse(Console.ReadLine(), out double a))
        {
            Console.WriteLine("输入无效。");
            return;
        }

        Console.Write("请输入运算符（+ - * /）：");
        string? op = Console.ReadLine();

        Console.Write("请输入第二个数字：");
        if (!double.TryParse(Console.ReadLine(), out double b))
        {
            Console.WriteLine("输入无效。");
            return;
        }

        switch (op)
        {
            case "+":
                Console.WriteLine($"{a} + {b} = {a + b}");
                break;
            case "-":
                Console.WriteLine($"{a} - {b} = {a - b}");
                break;
            case "*":
                Console.WriteLine($"{a} * {b} = {a * b}");
                break;
            case "/":
                if (b == 0)
                {
                    Console.WriteLine("除数不能为 0。");
                }
                else
                {
                    Console.WriteLine($"{a} / {b} = {a / b}");
                }
                break;
            default:
                Console.WriteLine("运算符无效。");
                break;
        }
    }
}
