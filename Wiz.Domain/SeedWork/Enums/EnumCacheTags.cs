using System;

namespace Wiz.Domain.SeedWork.Enums
{
    public static class EnumCacheTags
    {
        public static string WizCoPrefix => "WizCo:";

        // ===============================
        // Users
        // ===============================
        public static string UsersPrefix => $"{WizCoPrefix}Users:";
        public static string AllUsers => $"{UsersPrefix}All";
        public static string UserId(int id) => $"{UsersPrefix}Id:{id}";

        // ===============================
        // Orders (Pedidos)
        // ===============================
        public static string OrdersPrefix => $"{WizCoPrefix}Orders:";
        public static string AllOrders => $"{OrdersPrefix}All";
        public static string OrderId(Guid id) => $"{OrdersPrefix}Id:{id}";
        public static string OrderStatus(string status) => $"{OrdersPrefix}Status:{status}";
    }
}