using System;
using System.Security.Cryptography.X509Certificates;

namespace CSharpDay34_OOP_Warmup_;

internal class RegularMember : Member
{
    public RegularMember(string name, int age, decimal baseFee)
    : base(name, age)
    {
        if (baseFee < 0)
        {
            Console.WriteLine("Please enter valid amount.");
        }
        else
        {
            baseFee = 1000;
        }
        BaseFee = baseFee;
    }

    public override decimal CalculateMonthlyFee()
    {
        return BaseFee;
    }

}
