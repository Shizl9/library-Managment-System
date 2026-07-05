using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagmentSystem.Models
{
    public class Author
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Required]
        public int authorCode { get; set; }//system generated

        [StringLength(20)]
        public string ?authorName { get; set; }//user input

        [StringLength(100)]
        public string ?authorSubject { get; set; }//user input
    }
}
