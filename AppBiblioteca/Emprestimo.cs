using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppBiblioteca
{
    public class Emprestimo
    {
        public int id_emprestimo { get; set; }

        public string data_empre { get; set; }

        public string data_empre_dev { get; set; }

        public int fk_id_leitor_emprestimo { get; set; }

        public int fk_id_livro_emprestimo { get; set; }
    }
}
