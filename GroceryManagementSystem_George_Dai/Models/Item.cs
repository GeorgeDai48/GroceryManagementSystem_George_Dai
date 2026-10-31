using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GroceryManagementSystem_George_Dai.Models
{
    [Table("ItemsInfo")]
    public class Item
    {
       public int ItemId { get; set; }
       [Required]
       [StringLength(100)]
       public string Name { get; set; }
       [Required]
       public ItemCategory Category { get; set; }
       
       public DateTime PurchaseDate { get; set; }
       [Required]
       [Range(1, 1000)]
       public int Quantity { get; set; }
       [Required]
       [Range(0.01, 9999.99)]
       public decimal Price { get; set; }

    }
}
