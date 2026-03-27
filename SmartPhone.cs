using System;

namespace LS_3;

public class Smartphone : Computer
{
    public int NumsOfSelfie { get; set; }
    public void TakeSelfie()
    {
        NumsOfSelfie++;
    }
    public int GetNumsOfSelfie()
    {
        return NumsOfSelfie;
    }
    public Smartphone(int ram, decimal storage) : base(ram, storage)
    {
    }
}