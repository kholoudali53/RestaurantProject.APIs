using System.Runtime.Serialization;
namespace RestaurantProject.APIs.Data.Entities.Orders;

public enum OrderStatus
{
    [EnumMember(Value = "Pending")] // return int and i want to convert it to string
    Pending,
    [EnumMember(Value = "Pending Received")]
    PaymentReceived,
    [EnumMember(Value = "Pending Failed")]
    PaymentFailed
}
