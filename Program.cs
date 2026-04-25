using System;
using static CovidData;

class Program
{
    static void Main()
    {
        CovidConfig config = new CovidConfig();
        var data = config.data;

        Console.WriteLine($"Berapa suhu badan anda saat ini? Dalam nilai {data.satuan_suhu}");
        double suhu = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Berapa hari yang lalu (perkiraan) anda terakhir memiliki gejala demam?");
        int hari = Convert.ToInt32(Console.ReadLine());

        bool suhuValid = false;

        if (data.satuan_suhu == "celcius")
            suhuValid = (suhu >= 36.5 && suhu <= 37.5);
        else
            suhuValid = (suhu >= 97.7 && suhu <= 99.5);

        bool hariValid = hari < data.batas_hari_demam;

        if (suhuValid && hariValid)
            Console.WriteLine(data.pesan_diterima);
        else
            Console.WriteLine(data.pesan_ditolak);

       
        config.UbahSatuan();
       // Console.WriteLine("Satuan suhu sekarang: " + config.data.satuan_suhu);
    }
}