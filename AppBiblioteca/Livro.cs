using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppBiblioteca
{
    public class Livro
    { 
        public int id_livro { get; set; }

        public long isbn_livro { get; set; }

        public string nome_livro { get; set; }

        public string tempo_livro { get; set; }

        public int fk_id_autor_livro { get; set; }

        public int fk_id_genero_livro { get; set; }

    }
}
