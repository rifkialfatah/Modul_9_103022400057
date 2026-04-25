using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Text.Json;

public class CovidData
{
    public string satuan_suhu { get; set; }
    public int batas_hari_demam { get; set; }
    public string pesan_ditolak { get; set; }
    public string pesan_diterima { get; set; }

    public class CovidConfig
    {
        public CovidData data;
        private const string filePath = "covid_config.json";

        public CovidConfig()
        {
            try
            {
                Load();
            }
            catch
            {
                SetDefault();
                Save();
            }
        }

        public void Load()
        {
            string json = File.ReadAllText(filePath);
            data = JsonSerializer.Deserialize<CovidData>(json);
        }

        public void Save()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(filePath, json);
        }

        public void SetDefault()
        {
            data = new CovidData
            {
                satuan_suhu = "celcius",
                batas_hari_demam = 14,
                pesan_ditolak = "Anda tidak diperbolehkan masuk ke dalam gedung ini",
                pesan_diterima = "Anda dipersilahkan untuk masuk ke dalam gedung ini"
            };
        }

        public void UbahSatuan()
        {
            if (data.satuan_suhu == "celcius")
                data.satuan_suhu = "fahrenheit";
            else
                data.satuan_suhu = "celcius";

            Save();
        }
    }
}