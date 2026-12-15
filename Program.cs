namespace CSTutorial;
using CSTutorial.Models;

public class Program {
    public static void Main() {
        Pessoa pessoa1 = new Pessoa(
            nome: "Gabriel", 
            idade: 23, 
            saldoInicial: 1000.00m
        );
        
        pessoa1.Apresentar();
        pessoa1.Depositar(500.00m);
        var saldo = pessoa1.ConsultarSaldo();
        System.Console.WriteLine(saldo);
    }
}