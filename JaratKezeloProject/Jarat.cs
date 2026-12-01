using System;
using System.Collections.Generic;
using System.Text;

namespace JaratKezeloProject
{
    internal class Jarat
    {
        string JaratSzam;
        string Honnanrepter;
        string HovaRepter;
        DateTime Indulas;
        int Keses;

        public Jarat(string jaratSzam, string honnanrepter, string hovaRepter, DateTime indulas, int keses)
        {
            JaratSzam = jaratSzam;
            Honnanrepter = honnanrepter;
            HovaRepter = hovaRepter;
            Indulas = indulas;
            Keses = keses;
        }

        public string JaratSzam1 { get => JaratSzam; set => JaratSzam = value; }
        public string Honnanrepter1 { get => Honnanrepter; set => Honnanrepter = value; }
        public string HovaRepter1 { get => HovaRepter; set => HovaRepter = value; }
        public DateTime Indulas1 { get => Indulas; set => Indulas = value; }
        public int Keses1 { get => Keses; set => Keses = value; }
    }
}
