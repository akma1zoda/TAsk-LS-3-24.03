using System;

namespace LS_3;

public class Computer
{
    public int RAM { get; set; }
    public decimal Storage { get; set; }
    public string? Keyboard { get; set; }
    public Computer(int ram, decimal storage)
    {
        RAM = ram;
        Storage = storage;
    }
}
