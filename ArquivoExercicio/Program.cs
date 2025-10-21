using ArquivoExercicio;

List<Livro> livro = new List<Livro>();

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

StreamReader reader = new StreamReader(fullPath);

using (reader)
{
    string linha;

    while((linha = reader.ReadLine()) != null)
    {
        var dados = linha.Split(',');
        string titulo = dados[0];
        string autor = dados[1];
        string categoria = dados[2];
        string disponivel = dados[3];
        if (disponivel == "true")
        {
            bool disponibilidade = true;
            Livro l = new Livro(titulo, autor, categoria, disponibilidade);
            livro.Add(l);
        }
        else
        {
            bool disponibilidade = false;
            Livro l = new Livro(titulo, autor, categoria, disponibilidade);
            livro.Add(l);
        }
    }
}





#region Cadastrando livros
//livro.Add(new Livro("O Senhor dos Anéis", "J.R.R. Tolkien", "Fantasia", true));
//livro.Add(new Livro("1984", "George Orwell", "Distopia", true));
//livro.Add(new Livro("O Pequeno Príncipe", "Antoine de Saint-Exupéry", "Infantil", true));
//livro.Add(new Livro("A Guerra dos Tronos", "George R.R. Martin", "Fantasia", true));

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
            livro.Add(new Livro(titulo, autor, categoria, true));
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
        writer.WriteLine($"{l.Titulo},{l.Autor},{l.Categoria},true");
    }
    else
    {
        writer.WriteLine($"{l.Titulo},{l.Autor},{l.Categoria},false");
    }
}

writer.Close();