namespace CSTutorial.Models;

public class Pessoa {
    
    // auto-implemented properties
    public string Nome { get; set; }
    public int Idade { get; set; }
    private decimal _saldoBancario;
    public decimal SaldoBancario { 
        get { return _saldoBancario; } 
        set { _saldoBancario = value; } 
    }
    
    // construtor parametrizado
    public Pessoa(string nome, int idade, decimal saldoInicial) {
        Nome=nome;
        Idade=idade;
        SaldoBancario=saldoInicial;
    }

    // métodos: comportamento
    
    // método sem retorno e sem parâmetro
    public void Apresentar() {
        System.Console.WriteLine($"Olá, meu nome é {Nome} e tenho {Idade} anos.");
    }
    // método sem retorno e com parâmetro
    public void Depositar(decimal saldo) {
        SaldoBancario += saldo;
    }
    // método com retorno e sem parâmetro
    public decimal ConsultarSaldo() {
        return SaldoBancario;
    }
}