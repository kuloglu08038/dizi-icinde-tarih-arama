namespace dizi_icinde_tarih_arama
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //  Aşağıda tanımlanan dizi içersin de bir tarih aranacaktır. Eğer aranılan tarih varsa “Aranılan tarih vardır” yoksa “Aranılan tarih yoktur” yazan bir uyarı gösterecek programı yazınız
            int[] dizi = { 1961, 1461, 1967, 1453, 1981, 1938 };
                Console.Write("Lütfen aramak istediğiniz tarihi giriniz:");
                int tarih = Convert.ToInt32(Console.ReadLine());
                int sayaç = 0;
                for (int i = 0; i<dizi.Length; i++)
                {
                    if (dizi[i]==tarih)
                    {
                        sayaç++;
                    }
                }
                if (sayaç>0)
                {
                    Console.WriteLine("Aranılan tarih vardır.");
                }
                else
                {
                    Console.WriteLine("Aranılan tarih yoktur.");
                }
           
        }
    }
}
