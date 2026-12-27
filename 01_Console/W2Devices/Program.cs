using System;
namespace W2Devices;

class Program
{
    static void Main(string[] args)
    {
        // 创建管理器，并添加两台具体设备
        DeviceManager manager = new DeviceManager();
        manager.Add(new PlcDevice("PLC-01", "192.168.1.10", "S7-1200"));
        manager.Add(new ModbusDevice("电表-01", "192.168.1.20", 1));

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("===== W2 设备管理 =====");
            Console.WriteLine("1. 查看全部设备");
            Console.WriteLine("2. 全部连接");
            Console.WriteLine("3. 全部断开");
            Console.WriteLine("4. 读取全部设备（模拟）");
            Console.WriteLine("0. 退出");
            Console.Write("请选择：");

            string? choice = Console.ReadLine();

            // 输入流结束时，ReadLine 返回 null，不能让菜单死循环
            if (choice is null)
            {
                Console.WriteLine("输入已结束。");
                return;
            }

            Console.WriteLine();

            // 根据用户选择调用管理器的不同方法
            switch (choice)
            {
                case "1":
                    manager.ShowAll();
                    break;
                case "2":
                    manager.ConnectAll();
                    break;
                case "3":
                    manager.DisconnectAll();
                    break;
                case "4":
                    manager.ReadAll();
                    break;
                case "0":
                    Console.WriteLine("程序结束。");
                    return;
                default:
                    Console.WriteLine("输入无效，请输入 0 到 4。");
                    break;
            }
        }
    }
}
