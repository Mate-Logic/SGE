using System.ComponentModel.DataAnnotations;

namespace SGE.Data.Enums
{
    public enum TypeItem
    {
        [Display(Name = "Retornable")]
        ReturnableItem = 1,
        [Display(Name = "Consumible")]
        ConsumableItem = 2
    }
}
