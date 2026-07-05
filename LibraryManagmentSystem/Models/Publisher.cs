using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagmentSystem.Models
{
    public class Publisher
    {
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int publisherCode { get; set; }//system generated

        [Required]
        [MaxLength(100)]
        public string publisherName { get; set; }//user input

        [Required]
        [MaxLength(100)]
        public string publisherCountry { get; set; }//user input
    }
}
