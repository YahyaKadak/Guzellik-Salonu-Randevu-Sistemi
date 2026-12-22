namespace Proje
{
    public class OrnekVeriService
    {
        private readonly OrnekVeriRepository repo = new OrnekVeriRepository();
        public void Hazirla() => repo.Hazirla();
    }
}
