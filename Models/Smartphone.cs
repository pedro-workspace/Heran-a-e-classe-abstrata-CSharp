public abstract class Smartphone
{
    public string Numero {get;set;}
    protected string Modelo {get;set;}
    protected string IMEI {get;set;}
    protected int Memoria {get;set;}
    public Smartphone(){}
    public Smartphone(string numero, string modelo, string imei, int memoria)
    {
        Numero = numero;
        Modelo = modelo;
        IMEI = imei;
        Memoria = memoria;
    }

    public void Ligar()
    {
        
    }
    public void ReceberLigacao()
    {
        
    }
    public abstract void InstalarAplicativo(string nomeDoApp);
}