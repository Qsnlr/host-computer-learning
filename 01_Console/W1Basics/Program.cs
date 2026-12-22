// See https://aka.ms/new-console-template for more information
using System;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        while (true)//while (true) 表示无限循环。只要没有执行 return，程序就会重复显示菜单、等待输入，并处理选择
        {
            Console.WriteLine();
            Console.WriteLine("=====W1 基础练习 ======");
            Console.WriteLine("1.温度换算");
            Console.WriteLine("2.猜数字");
            Console.WriteLine("3.九九乘法表");
            Console.WriteLine("4.成绩统计");
            Console.WriteLine("5.计算器");
            Console.WriteLine("0.退出");
            Console.Write("请选择：");


            string? choice = Console.ReadLine();//读取用户输入并存入 choice。string? 表示这个字符串变量可能为 null。
            Console.WriteLine();
            if (choice is null)
            {
                Console.WriteLine("输入已结束");
                return;
            }
           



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
                    Console.WriteLine("输入无效，请输入0到5.");
                    break;



            }



      
        }
    }
    //整体结构可以概括为：循环显示菜单 → 读取选择 → switch 分派功能 → 除选择 0 外，返回菜单继续循环。


    // 1. 温度换算
    static void TemperatureConverter()
    {
        Console.WriteLine("1.摄氏度➡华氏度");
        Console.WriteLine("2.华氏度➡摄氏度");
        Console.Write("请选择：");
        string? choice = Console.ReadLine();

        if(choice !="1"&& choice != "2")
        {
            Console.WriteLine("选择无效。");
            return;
        }

        Console.Write("请输入温度：");
        if(!double.TryParse(Console.ReadLine(), out double value))
        //•	double.TryParse 尝试把输入文本转换成 double。
        //•	out double value 声明一个用于接收转换结果的变量 value。
        //•	转换成功时 TryParse 返回 true；! 是逻辑取反，所以 !true 为 false。因此，这段 if 只会在解析失败时执行。
        //• 解析失败就提示错误并通过 return 结束方法。
        {
            Console.WriteLine("请输入有效数字。");
            return;
        }

        if (choice == "1")
        {
            double fahrenheit = value * 9 / 5 + 32;
            Console.WriteLine($"{value:F1}℃ = {fahrenheit:F1}°F");
        }
        else
        {
            double celsius = (value - 32) * 5 / 9;
            Console.WriteLine($"{value:F1}°F = {celsius:F1}℃");

        }
    }
    //整个方法的流程是：选择换算方向 → 校验选择 → 输入温度 → 校验数字 → 计算并显示结果。

    /* static void TemperatureConverter()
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
     }*/

    // 2. 猜数字

    static void GuessNumber()
    {
        Random random = new Random();//创建随机数生成器。
        int target = random.Next(1, 101);//生成目标数字。Next 的下限包含在范围内，上限不包含，所以结果是 1 到 100。
        int attempts = 0;//初始化有效猜测次数为 0。

        Console.WriteLine("猜一个1到100之间的整数。");

        while (true)
        {
            Console.Write("请输入你的猜测：");
            string? input = Console.ReadLine();
            if (input is null)
            {
                return;
            }
            if (!int.TryParse(input, out int guess))//尝试把输入转换成整数
            {
                Console.WriteLine("请输入整数。");
                continue;
            }

            attempts++;//自增语法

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
                Console.WriteLine($"猜中了！答案是{target},你用了{attempts} 次。");
                break;
            }
        }
    }
    /*static void GuessNumber()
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
    }*/

    // 3. 九九乘法表
    static void MultiplicationTable()
    {
        for (int i= 1;i <= 9; i++)
        {
            for(int j= 1; j<=i; j++)
            {
                Console.Write($"{j}*{i}={i * j,2}  ");//•	{i * j,2}：先计算 i * j，再为结果预留宽度为 2 的显示位置；这是为了让个位数结果靠右对齐。
            }
            Console.WriteLine();//换行
        }
    }
   /* static void MultiplicationTable()
    {
        for (int i = 1; i <= 9; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write($"{j}×{i}={i * j,2}  ");
            }
            Console.WriteLine();
        }
    }*/

    // 4. 成绩统计
    static void GradeStatistics()
    {
        double[] scores = new double[5];

        for (int i = 0; i< scores.Length; i++)
        {
            while (true)
            {
                Console.Write($"请输入第{i+ 1}个成绩（0到100）： ");
                string? input = Console.ReadLine();
                if (input is null)
                {
                    return;
                }
                if ( double .TryParse(input, out double value)&& value >= 0 && value <= 100)//输入能成功转换为 double，并存入 value。

                {
                    scores[i] = value;
                    break;
                }
                //检查输入是否有效

                Console.WriteLine("输入无效，请输入0到100之间的数字。");

            }
        }

        double sum = 0;
        double max = scores[0];
        double min = scores[0];
        //先用第一个成绩作为最高分和最低分的初始值。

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
        Console.WriteLine($"平均分：{sum / scores.Length:F1}");//$"..." 是字符串插值
        Console.WriteLine($"最高分：{max:F1}");
        Console.WriteLine($"最低分：{min:F1}");// F1 格式保留一位小数
    }

   /* static void GradeStatistics()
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
    }*/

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
        string? op = Console.ReadLine();//string? 表示该变量可能为 null。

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
