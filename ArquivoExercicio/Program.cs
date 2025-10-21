using ArquivoExercicio;

string filePath = "C:\\Arquivos\\livros.txt";
string DirectoryPath = "C:\\Arquivos\\";

try
{
    if (!Directory.Exists(DirectoryPath))
    {
        Directory.CreateDirectory(DirectoryPath);
    }
}
catch(Exception e)
{
    Console.WriteLine(e.Message);
}

var fullPath = Path.Combine(DirectoryPath, filePath);

List<Livro> livro = new List<Livro>();

#region Cadastrando livros
livro.Add(new Livro("O Senhor dos Anéis", "J.R.R. Tolkien", "Fantasia"));
livro.Add(new Livro("1984", "George Orwell", "Distopia"));
livro.Add(new Livro("O Pequeno Príncipe", "Antoine de Saint-Exupéry", "Infantil"));
livro.Add(new Livro("A Guerra dos Tronos", "George R.R. Martin", "Fantasia"));

#endregion

int opcao;

do
{
    Console.WriteLine("=== Menu ===");
    Console.WriteLine("1. Adicionar um livro");
    Console.WriteLine("2. Listar todos os livros");
    Console.WriteLine("3. Alterar disponibilidade");
    Console.WriteLine("4. Remover um livro");
    Console.WriteLine("5. Sair");
    opcao = int.Parse(Console.ReadLine()!);
    switch (opcao)
    {
        case 1:
            Console.WriteLine("Digite o título do livro:");
            string titulo = Console.ReadLine()!;
            Console.WriteLine("Digite o autor do livro:");
            string autor = Console.ReadLine()!;
            Console.WriteLine("Digite a categoria do livro:");
            string categoria = Console.ReadLine()!;
            livro.Add(new Livro(titulo, autor, categoria));
            Console.WriteLine("Livro adicionado com sucesso!");
            break;
        case 2:
            Console.WriteLine("Lista de livros:");
            foreach (var l in livro)
            {
                if(l.Disponivel)
                {
                    Console.WriteLine($"Título: {l.Titulo}\nAutor: {l.Autor}\nCategoria: {l.Categoria}\nDisponibilidade: Livro Disponível\n");
                }
                else
                {
                    Console.WriteLine($"Título: {l.Titulo}\nAutor: {l.Autor}\nCategoria: {l.Categoria}\nDisponibilidade: Livro Indisponível\n");
                }
            }
            break;
        case 3:
            Console.WriteLine("Digite o título do livro para alterar a disponibilidade:");
            string tituloAlterar = Console.ReadLine()!;
            var livroAlterar = livro.Find(l => l.Titulo == tituloAlterar);
            if (livroAlterar != null)
            {
                livroAlterar.Disponivel = !livroAlterar.Disponivel;
                Console.WriteLine("Disponibilidade alterada com sucesso!");
            }
            else
            {
                Console.WriteLine("Livro não encontrado.");
            }
            break;
        case 4:
            Console.WriteLine("Digite o título do livro para remover do estoque: ");
            string tituloRemover = Console.ReadLine()!;

            var livroRemover = livro.Find(l => l.Titulo == tituloRemover);
            if (livroRemover != null)
            {
                livro.Remove(livroRemover);
                Console.WriteLine("Livro removido com sucesso!");
            }
            else
            {
                Console.WriteLine("Livro não encontrado.");
            }
            break;
        case 5:
            Console.WriteLine("Saindo do programa...");
            break;
    }
} while (opcao != 5);

StreamWriter writer = new StreamWriter(fullPath);

foreach (var l in livro)
{
    if (l.Disponivel)
    {
        writer.WriteLine($"Título: {l.Titulo}\nAutor: {l.Autor}\nCategoria: {l.Categoria}\nDisponibilidade: Livro Disponível\n");
    }
    else
    {
        writer.WriteLine($"Título: {l.Titulo}\nAutor: {l.Autor}\nCategoria: {l.Categoria}\nDisponibilidade: Livro Indisponível\n");
    }
}

writer.Close();