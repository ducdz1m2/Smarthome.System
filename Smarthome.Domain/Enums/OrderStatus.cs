namespace Smarthome.Domain.Enums
{
    public enum OrderStatus
    {
        Pending = 0,      // Chờ xác nhận
        Confirmed = 1,    // Đã xác nhận
        Processing = 2,   // Đang chuẩn bị hàng
        Shipping = 3,     // Đang giao
        Delivered = 4,    // Đã giao thành công
        Installed = 5,    // Đã lắp đặt hoàn tất
        Cancelled = 6,    // Đã hủy
        Returned = 7      // Trả hàng
    }
}
