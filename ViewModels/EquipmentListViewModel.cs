using EquipmentLoan.Models;

namespace EquipmentLoan.ViewModels;

public class EquipmentListViewModel
{
    public List<Equipment> Items { get; set; } = new();
    public int AvailableCount => Items.Count(e => e.IsAvailable);
    public int BorrowedCount => Items.Count(e => !e.IsAvailable);
}
