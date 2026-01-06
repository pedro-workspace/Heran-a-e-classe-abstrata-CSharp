public class iPhone:Smartphone
{
    public iPhone(string numero, string modelo, string imei, int memoria) : base(numero, modelo, imei, memoria){}
    public override void InstalarAplicativo(string nomeDoApp)
    {
        throw new NotImplementedException();
    }
}