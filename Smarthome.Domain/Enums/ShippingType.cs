namespace Smarthome.Domain.Enums;

public enum ShippingType
{
    Standard = 0, // Giao hàng tiêu chuẩn (Phí thấp, 2-3 ngày)
    Express = 1,  // Giao hàng hỏa tốc (Phí cao, nhận ngay trong ngày)
    StorePickup = 2 // Nhận tại cửa hàng (Phí 0đ)
}