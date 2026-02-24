using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.DTOS
{
    public class CreateRestaurantDTO
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Address { get; set; }

        public string UserName { get; set; }
        public string PhoneNumber { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
