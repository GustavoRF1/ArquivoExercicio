using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArquivoExercicio
{
    public class Livro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Categoria { get; set; }
        public bool Disponivel { get; set; } = true;
        public Livro(string titulo, string autor, string categoria, bool disponivel)
        {
            Titulo = titulo;
            Autor = autor;
            Categoria = categoria;
            Disponivel = disponivel;
        }




    }
}
