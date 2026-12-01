namespace JaratKezeloProject
{
    public class JaratKezelo
    {
        Jarat jarat;
        List<Jarat> jaratok = new List<Jarat>();



        public void UjJarat(string jaratSzam, string repterHonnan, string repterhova, DateTime indulas)
        {
            if (indulas < DateTime.Now) {
                throw new ArgumentException("Az indulas nem lehet a múltban");
            
            }
            foreach (var jarat in jaratok) {
                if (jarat.JaratSzam1 == jaratSzam)
                {
                    throw new InvalidOperationException("Ilyen járat már létezik");
                }
            }
            var j = new Jarat(jaratSzam, repterHonnan, repterhova, indulas, 0);
            jaratok.Add(j);
        }

        public void Keses(string jaratSzam, int keses)
        {
            foreach (var jarat in jaratok) { 
                if (jarat.JaratSzam1 == jaratSzam)
                {
                    jarat.Keses1 += keses;
                 
                }
                if (jarat.Keses1 < 0)
                {
                    throw new InvalidOperationException("A késés nem lehet negatív.");
                }
            }
        }

        public DateTime MikorIndul(string jaratSzam)
        {
            foreach (var jarat in jaratok)
            {
                if (jarat.JaratSzam1 == jaratSzam)
                {
                    return jarat.Indulas1.AddMinutes(jarat.Keses1);
                }
            }
            throw new InvalidOperationException();
        }

        public List<string> JaratokRepuloterrol(string repter)
        {
            List<string> repterek = new List<string>();

            foreach (var jarat in jaratok)
            {
                if (repter == jarat.Honnanrepter1)
                {
                    repterek.Add(jarat.Honnanrepter1);
                }
            }

            return repterek;
        }
    }
}
