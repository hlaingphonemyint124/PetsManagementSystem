using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace PetsMVC.Models
{
    public class PetsViewModel
    {
        public int Id { get; set; }
        public string PetName { get; set; } = "";

        [DisplayName("Date Of Birth")]

        public string? PhotoFileName { get; set; }

        [DisplayName("Sex")]

        public string? Gender { get; set; }

        [DisplayName("ImageFileName")]

        public string? DateOfBirth{ get; set; }
    }
}