namespace Smarthome.Domain.Enums
{
    public enum InventoryChangeReason
    {
        Import = 0,           // Nhập kho từ nhà cung cấp
        Sale = 1,             // Bán hàng (Trừ kho)
        Return = 2,           // Khách trả hàng (Cộng lại kho)
        Adjustment = 3,       // Kiểm kê/Điều chỉnh thủ công
        Damaged = 4,          // Hàng hư hỏng
        Cancellation = 5,     // Huỷ đơn hàng
        SupplierDeactivated = 6,  // Đóng băng do nhà cung cấp bị vô hiệu hóa
        SupplierReactivated = 7   // Giải phóng do nhà cung cấp được kích hoạt lại
    }
}
