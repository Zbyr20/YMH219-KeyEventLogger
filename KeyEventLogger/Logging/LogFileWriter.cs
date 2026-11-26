using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace KeyEventLogger.Logging
{
    /// <summary>
    /// Kayıtları yerel bir .txt dosyasına yazar. Yalnızca kullanıcı "Kaydet" dediğinde
    /// ve kendi seçtiği konuma yazılır; otomatik/gizli bir kayıt yapılmaz.
    /// </summary>
    public static class LogFileWriter
    {
        public static void Save(string path, IEnumerable<KeyEventRecord> records)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Dosya yolu boş olamaz.", "path");
            if (records == null)
                throw new ArgumentNullException("records");

            // using bloğu, hata olsa bile dosyanın kapatılmasını garanti eder.
            using (var writer = new StreamWriter(path, false, new UTF8Encoding(true)))
            {
                writer.WriteLine("# YMH219 Key Event Logger - kayıt dosyası");
                writer.WriteLine("# Oluşturulma: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                writer.WriteLine("# Biçim: Zaman | Olay | Tuş | [Değiştiriciler]");
                writer.WriteLine();

                int count = 0;
                foreach (KeyEventRecord r in records)
                {
                    writer.WriteLine(r.ToLogLine());
                    count++;
                }

                writer.WriteLine();
                writer.WriteLine("# Toplam kayıt: " + count);
            }
        }
    }
}
