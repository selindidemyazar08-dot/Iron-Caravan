
public class Inventory
{
    int maks_tasıma_kapasitesi = 100;
    int yuk_miktarı = 0;
    public void yük_ekle(int miktar)
    {
        if (yuk_miktarı + miktar <= maks_tasıma_kapasitesi && miktar > 0)


        {
            yuk_miktarı = yuk_miktarı + miktar;
        }
    }
    public void yük_cıkar(int miktar)
    {
        if (miktar <= yuk_miktarı && miktar > 0)
        {
            yuk_miktarı = yuk_miktarı - miktar;
        }
    }
    public int yuk_ogren()
    {
        return yuk_miktarı;
    }
}
