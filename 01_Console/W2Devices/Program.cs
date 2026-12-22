using System;

namespace W2Devices;

class Program
{
    static void Main(string[] args)
    {

        PlcDevice plc = new PlcDevice("PLC-01", "192.168.1.10","S7-1200");
        Device meter = new Device("电表-01", "192.168.1.20");

        Console.WriteLine("--- 设备信息 ---");
        plc.ShowInfo();        // 继承自 Device
        plc.ShowPlcInfo();     // PlcDevice 自己新增的方法
        meter.ShowInfo();

        Console.WriteLine("--- PLC未连接时读取 ---");
        plc.ReadInputs();

        Console.WriteLine("--- PLC连接后读取 ---");
        plc.Connect();
        plc.ShowInfo();
        plc.ReadInputs();

        Console.WriteLine("--- PLC断开后读取 ---");
        plc.Disconnect();
        plc.ShowInfo();
        plc.ReadInputs();

        Console.WriteLine("--- 电表状态 ---");
        meter.ShowInfo();
        meter.Disconnect();
    }
}