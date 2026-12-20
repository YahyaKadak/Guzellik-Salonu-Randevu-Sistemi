// System ad alanını kullanır.
using System;
// System.IO ad alanını kullanır.
using System.IO;
// System.Reflection ad alanını kullanır.
using System.Reflection;
// System.Runtime.CompilerServices ad alanını kullanır.
using System.Runtime.CompilerServices;
// Proje ad alanını kullanır.
using Proje;

// doğrulayıcı smoke sınıfını tanımlar.
class ValidatorSmoke
{
    // main işlemini tanımlar.
    static int Main(string[] args)
    {
        // İşlem için gereken koşulu kontrol eder.
        if (args.Length != 1) { Console.WriteLine("Proje.exe yolunu verin."); return 2; }
        // assembly path değerini hazırlar.
        string assemblyPath = Path.GetFullPath(args[0]);
        // assembly resolve olayını bağlar.
        AppDomain.CurrentDomain.AssemblyResolve += (s, e) => {
            // path değerini hazırlar.
            string path = Path.Combine(Path.GetDirectoryName(assemblyPath), new AssemblyName(e.Name).Name + ".dll");
            // İşlem için gereken koşulu kontrol eder.
            if (new AssemblyName(e.Name).Name == "Proje") return Assembly.LoadFrom(assemblyPath);
            // Hesaplanan sonucu döndürür.
            return File.Exists(path) ? Assembly.LoadFrom(path) : null;
        };
        // İşlemi hata yakalama bloğunda başlatır.
        try { Run(); Console.WriteLine("PASS: 6 doğrulama testi"); return 0; }
        // Oluşan hatayı yakalar.
        catch (Exception e) { Console.WriteLine("FAIL: " + e.Message); return 1; }
    }

    // check işlemini tanımlar.
    static void Check(bool condition, string name)
    {
        // İşlem için gereken koşulu kontrol eder.
        if (!condition) throw new InvalidOperationException(name);
    }

    // Sınıf veya yöntem özelliğini belirtir.
    [MethodImpl(MethodImplOptions.NoInlining)]
    // run işlemini tanımlar.
    static void Run()
    {
        // musteri değerini hazırlar.
        var musteri = new MusteriValidator();
        // hizmet değerini hazırlar.
        var hizmet = new HizmetValidator();
        // randevu değerini hazırlar.
        var randevu = new RandevuValidator();
        // check işlemini tanımlar.
        Check(musteri.KontrolEt(new Musteri { AdSoyad = "Test Kisi" }) == "", "Geçerli müşteri");
        // check işlemini tanımlar.
        Check(musteri.KontrolEt(new Musteri { AdSoyad = "" }) != "", "Boş müşteri adı");
        // check işlemini tanımlar.
        Check(hizmet.KontrolEt(new Hizmet { HizmetAdi = "Test", Ucret = 100, SureDakika = 30 }) == "", "Geçerli hizmet");
        // check işlemini tanımlar.
        Check(hizmet.KontrolEt(new Hizmet { HizmetAdi = "Test", Ucret = 0, SureDakika = 30 }) != "", "Geçersiz ücret");
        // check işlemini tanımlar.
        Check(randevu.KontrolEt(new Randevu { MusteriId = 1, HizmetId = 1, RandevuTarihi = DateTime.Now.AddDays(1), Durum = "Bekliyor" }) == "", "Geçerli randevu");
        // check işlemini tanımlar.
        Check(randevu.KontrolEt(new Randevu { MusteriId = 0, HizmetId = 1, RandevuTarihi = DateTime.Now.AddDays(1), Durum = "Bekliyor" }) != "", "Eksik müşteri");
    }
}
