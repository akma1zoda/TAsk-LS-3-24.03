using System;

namespace LS_3;

public class Laptop : Computer
{

    public double Weight { get; set; }
    public double CheckWeight()
    {
        return Weight;
    }
    public Laptop(int ram, decimal storage, double weight) : base(ram, storage)
    {
        Weight = weight;
    }
}