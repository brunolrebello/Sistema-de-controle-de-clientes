using System;
using System.Runtime.Intrinsics.X86;

namespace Atividade
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Informar o seu nome: ");
            string var_nome = Console.ReadLine();
            Console.WriteLine("Informar o seu endereço: ");
            string var_endereco = Console.ReadLine();
            Console.WriteLine("Pessoa Fisica (f) ou Pessoa juridica (j): ");
            string var_tipo=Console.ReadLine();

            if (var_tipo == "f")
            {
                Pessoa_Fisica pf = new Pessoa_Fisica();
                pf.nome=var_nome;
                pf.endereco=var_endereco;
                Console.WriteLine("Infomrar o CPF: ");
                pf.cpf=Console.ReadLine();
                Console.WriteLine("Infomre o RG: ");
                pf.rg=Console.ReadLine();
                Console.WriteLine("Informar o valor da comprar: ");
                float val_pag =float.Parse(Console.ReadLine());
                pf.Pagar_Imposto(val_pag);
                Console.WriteLine($"Nome: {pf.nome}, Total a pagar R${pf.total}");

            }

            else if (var_tipo == "j")
            {
                Pessoa_Juridica pj =new Pessoa_Juridica();
                pj.nome=var_nome;
                pj.endereco=var_endereco;
                Console.WriteLine("Infomrar o CNPJ: ");
                pj.CNPJ=Console.ReadLine();
                Console.WriteLine("Infomre o IE: ");
                pj.ie=Console.ReadLine();
                Console.WriteLine("Informar o valor da comprar: ");
                float val_pag =float.Parse(Console.ReadLine());
                pj.Pagar_Imposto(val_pag);
                Console.WriteLine($"Nome: {pj.nome}, Total a pagar R${pj.total} ");

            }

        }
    } 
}
