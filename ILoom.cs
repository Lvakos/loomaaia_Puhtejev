using System;
using System.Collections.Generic;
using System.Text;

namespace loomaaia_Puhtejev
{
    public interface ILoom
    {
        string Nimi { get; }
        string ToiduTuup { get; }
        int Kogus { get; set; }
        double ArvutaToiduvajadus();
        void KuvaInfo();
        string ToFileString();
    }
}
