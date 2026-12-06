using System;

namespace HayvanSesSistemiSinif
{
    public abstract class Hayvan
    {
        public string Ad { get; set; }
        public string Tur { get; protected set; }

        protected Hayvan(string ad)
        {
            if (string.IsNullOrWhiteSpace(ad))
                throw new ArgumentException("Hayvan adı boş bırakılamaz.");

            Ad = ad;
        }

        public abstract string SesCikar();

        public override string ToString()
        {
            return $"{Tur} - {Ad}";
        }
    }

    public class Kopek : Hayvan
    {
        public Kopek(string ad) : base(ad)
        {
            Tur = "Köpek";
        }

        public override string SesCikar()
        {
            return $"{Ad} ({Tur}): Hav hav! 🐕";
        }
    }

    public class Ordek : Hayvan
    {
        public Ordek(string ad) : base(ad)
        {
            Tur = "Ördek";
        }

        public override string SesCikar()
        {
            return $"{Ad} ({Tur}): Vak vak! 🦆";
        }
    }
}