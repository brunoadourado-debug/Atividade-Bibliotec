using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace bibliotec.Models
{
    public class LivroCategoria
    {
        [Required]
        public int LivroId { get; set; }
        [ForeignKey("LivroId")]

        [Required]
        public int CategoriaId { get; set; }

        [ForeignKey("CategoriaId")]

        public Livro Livro {get; set;} = null!;

        public Categoria Categoria {get; set;} = null!;
    
    }
}