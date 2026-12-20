using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using Proje;

class ValidatorSmoke
{
    static int Main(string[] args)
    {
        if (args.Length != 1) { Console.WriteLine("Proje.exe yolunu verin."); return 2; }
        string assemblyPath = Path.GetFullPath(args[0]);
        AppDomain.CurrentDomain.AssemblyResolve += (s, e) => {
            string path = Path.Combine(Path.GetDirectoryName(assemblyPath), new AssemblyName(e.Name).Name + ".dll");
            if (new AssemblyName(e.Name).Name == "Proje") return Assembly.LoadFrom(assemblyPath);
            return File.Exists(path) ? Assembly.LoadFrom(path) : null;
        };
        try { Run(); Console.WriteLine("PASS: 6 doğrulama testi"); return 0; }
        catch (Exception e) { Console.WriteLine("FAIL: " + e.Message); return 1; }
    }

    static void Check(bool condition, string name)
    {
        if (!condition) throw new InvalidOperationException(name);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Run()
    {
        var musteri = new MusteriValidator();
        var hizmet = new HizmetValidator();
        var randevu = new RandevuValidator();
        Check(musteri.KontrolEt(new Musteri { AdSoyad = "Test Kisi" }) == "", "Geçerli müşteri");
        Check(musteri.KontrolEt(new Musteri { AdSoyad = "" }) != "", "Boş müşteri adı");
        Check(hizmet.KontrolEt(new Hizmet { HizmetAdi = "Test", Ucret = 100, SureDakika = 30 }) == "", "Geçerli hizmet");
        Check(hizmet.KontrolEt(new Hizmet { HizmetAdi = "Test", Ucret = 0, SureDakika = 30 }) != "", "Geçersiz ücret");
        Check(randevu.KontrolEt(new Randevu { MusteriId = 1, HizmetId = 1, RandevuTarihi = DateTime.Now.AddDays(1), Durum = "Bekliyor" }) == "", "Geçerli randevu");
        Check(randevu.KontrolEt(new Randevu { MusteriId = 0, HizmetId = 1, RandevuTarihi = DateTime.Now.AddDays(1), Durum = "Bekliyor" }) != "", "Eksik müşteri");
    }
}
