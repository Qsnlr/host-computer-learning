using System;

namespace W2Devices;

public class ModbusDevice : Device
{
    public int StationId { get; }//Modbus 特有属性：从站站号

    public ModbusDevice (string name ,string address, int stationId) : base (name, address)//构造函数：先调用父类构造函数，再保存站号
    {
        StationId = stationId;
    }

    public override void ShowInfo()// 重写 ShowInfo，增加 Modbus 自己的信息
    {
        base.ShowInfo();
        Console.WriteLine($"[{Name}] 设备类型：Modbus，从站站号：{StationId}");
    }
    public void ReadHoldingRegister(int registerAddress)//模拟读取保持寄存器，目前还不是真实 Modbus 通信
    {
        if (!IsConnected)
        {
            Console.WriteLine($"[{Name}] 尚未连接，无法读取保持寄存器。");
            return;
        }

        int value = 1234;  // 固定的假数据，只用于模拟
        Console.WriteLine($"[{Name}] 保持寄存器 {registerAddress} = {value}（模拟）");
    }
    
}
