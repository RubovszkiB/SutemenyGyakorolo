using System;

namespace cUKRASZDA
{
    public class Sutemeny
    {
        public string Nev { get; set; }
        public double Ar { get; set; }
        public bool IsSelected { get; set; }
        public int Mennyiseg { get; set; }

        public Sutemeny(string nev, double ar)
        {
            Nev = nev;
            Ar = ar;
            IsSelected = false;
            Mennyiseg = 0;
        }
    }
}
