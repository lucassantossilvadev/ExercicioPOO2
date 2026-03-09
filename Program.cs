public class ExercicioPOO2
{
    static void Main(string[] args)
    {

        Aluno aluno = new Aluno();
        Console.Write("Digite o nome do aluno:");
        aluno.Nome = Console.ReadLine();

        Professor professor = new Professor();
        Console.Write("Digite o nome do professor:");
        professor.Nome = Console.ReadLine();

        Disciplina disciplina = new Disciplina();
        Console.Write("Digite o nome da disciplina:");
        disciplina.Nome = Console.ReadLine();

        Notas notas = new Notas();
        Console.Write("Digite a nota 1:");
        notas.Nota1 = double.Parse(Console.ReadLine());
        Console.Write("Digite a nota 2:");
        notas.Nota2 = double.Parse(Console.ReadLine());
        Console.Write("Digite a nota 3:");
        notas.Nota3 = double.Parse(Console.ReadLine());

        Boletim boletim = new Boletim();
        boletim.Aluno = aluno;
        boletim.Professor = professor;
        boletim.Disciplina = disciplina;
        boletim.Notas = notas;

        double media = (notas.Nota1 + notas.Nota2 + notas.Nota3) / 3;
        string situacao;

        if (media >= 7)
        {
            situacao = "Aprovado";
        }
        else
        {
            situacao = "Reprovado";

        }

        Console.WriteLine($"Aluno: {aluno.Nome}");
        Console.WriteLine($"Disciplina: {disciplina.Nome}");
        Console.WriteLine($"Professor: {professor.Nome}");
        Console.WriteLine($"Nota 1: {notas.Nota1}");
        Console.WriteLine($"Nota 2: {notas.Nota2}");
        Console.WriteLine($"Nota 3: {notas.Nota3}");
        Console.WriteLine($"Média: {media:F2}");
        Console.WriteLine($"Situação: {situacao}");

    }
}

