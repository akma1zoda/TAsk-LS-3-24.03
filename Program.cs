using LS_3;

Smartphone smartphone1 = new(4, 3000);
Smartphone smartphone2 = new(256, 2000);
smartphone1.TakeSelfie();
smartphone1.TakeSelfie();

smartphone2.TakeSelfie();
smartphone2.TakeSelfie();
System.Console.WriteLine(smartphone1.GetNumsOfSelfie());
System.Console.WriteLine(smartphone2.GetNumsOfSelfie());

Laptop laptop1 = new(64, 10000, 2.9);
Laptop laptop2 = new(128, 5000, 3.3);
System.Console.WriteLine(laptop1.CheckWeight());
System.Console.WriteLine(laptop2.CheckWeight());