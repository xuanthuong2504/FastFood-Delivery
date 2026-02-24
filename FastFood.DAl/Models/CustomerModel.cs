using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.DAL.Models
{
    public class CustomerModel
    {
        [Key]
        public int Id { get; set; }
        

        [ForeignKey("User")]
        public string UserId { get; set; }
      //  public int OrderCount { get; set; } = 0;
       
        public AppUserModel User { get; set; }
        public ICollection<AddressModel> Addresses { get; set; }
        public ICollection<OrderModel> Orders { get; set; }

    }
}
