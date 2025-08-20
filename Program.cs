using System;
using System.Dynamic;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Digite 1 2 ou 3 para acessar os desafios ou digite 4 para sair!");
        Console.Write("Digite qual desafio deseja Testar:");
        int op = int.Parse(Console.ReadLine());
        if (op == 4)
        {
            Console.WriteLine("Saindo");
        }
        else
        {
            switch (op)
            {
                case 1:
                    Solucao1();
                    break;
                case 2:
                    Solucao2();
                    break;
                case 3:
                    Solucao3();
                    break;
                default:
                    break;
            }
        }

    }
    public static void Solucao1()
    {
        /*Desafio 1 – Cofre Sonoro*/
        int tentativa = 0;
        CofreSonoro CS = new CofreSonoro();
        while (tentativa != 3)
        {
            tentativa++;
            Console.Write("Digite a senha:");
            string senhadigitada = Console.ReadLine();
            senhadigitada = senhadigitada.ToUpper();
            if (CS.ConfereSenha(senhadigitada) == true)
            {
                break;
            }
        }
    }

    public static void Solucao2()
    {
        List<Criatura> Critura1 = new List<Criatura>();
        Dragao dragao1 = new Dragao();
        Fenix fenix1 = new Fenix();
        Grifo grifo1 = new Grifo();

    }
    public static void Solucao3()
    {
        Console.WriteLine("Promt utilizado:");
        Console.WriteLine("crie um codigo em C# utilizando POO para criar uma biblioteca a classe livro e biblioteca deve ter os atibutos privados: titulo, autor e anopublicaçao e que tenha os metodos publicos: adicionar novos livros, listar todos os livros e buscar livros por autor e remover livro da biblioteca");

    }

    class CofreSonoro
    {
        private string senhaCorreta;
        public string SenhaCorreta
        {
            get { return senhaCorreta; }
            set { senhaCorreta = value; }
        }
        public CofreSonoro()
        {
            senhaCorreta = "DO RE MI FA";
        }
        public bool ConfereSenha(string SenhaDigitada)
        {
            bool senhaCerta = false;
            if (SenhaDigitada == senhaCorreta)
            {
                Console.WriteLine(SenhaDigitada);
                Console.Write(" Cofre aberto com sucesso!");
                return true;
            }
            else
            {
                Console.Write("Sequência incorreta\n");
                return false;
            }
        }
    }


    abstract class Criatura
    {
        private string nome;
        private string poder;
        private int forcabase;

        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }
        public string Poder
        {
            get { return poder; }
            set { poder = value; }
        }
        public int ForcaBase
        {
            get { return forcabase; }
            set { forcabase = value; }
        }
        public Criatura() { }
        public abstract int ForcaTotal();
    }

    public class Dragao : Criatura
    {
        private int fogo;
        public int Fogo
        {
            get { return fogo; }
            set { fogo = value; }
        }

        public override int ForcaTotal()
        {
            return ForcaBase + (fogo * 2);
        }
    }
    public class Fenix : Criatura
    {
        private int renascer;

        public int Renascer
        {
            get { return renascer; }
            set { renascer = value; }
        }
        public override int ForcaTotal()
        {
            return ForcaBase + (renascer / 2);
        }

    }
    public class Grifo : Criatura
    {
        public int voar;
        public int Voar
        {
            get { return voar; }
            set { voar = value; }
        }
        public override int ForcaTotal()
        {
            return ForcaBase + (voar + 5);
        }
    }
}