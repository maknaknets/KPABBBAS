using System;
using System.Data;
using System.Linq;

namespace WpfApp1
{
    public static class Reports
    {
        public static DataTable Revenue(DateTime from, DateTime to)
        {
            DataTable table = new DataTable();
            table.Columns.Add("Дата оплаты", typeof(string));
            table.Columns.Add("Заказ", typeof(string));
            table.Columns.Add("Клиент", typeof(string));
            table.Columns.Add("Тип груза", typeof(string));
            table.Columns.Add("Способ оплаты", typeof(string));
            table.Columns.Add("Сумма", typeof(int));

            var payments = Core.DB.Payment.ToList().Where(p => p.PayDate >= from && p.PayDate <= to).OrderBy(p => p.PayDate);
            foreach (Payment p in payments)
            {
                table.Rows.Add(p.PayDate.ToString("dd.MM.yyyy"), p.Shipment.Name, p.Shipment.Client.Name,
                    p.Shipment.CargoType.Name, p.Method, p.Amount);
            }
            return table;
        }

        public static DataTable Fleet(DateTime from, DateTime to)
        {
            DataTable table = new DataTable();
            table.Columns.Add("Транспорт", typeof(string));
            table.Columns.Add("Тип", typeof(string));
            table.Columns.Add("Заказов", typeof(int));
            table.Columns.Add("Вес", typeof(int));
            table.Columns.Add("Стоимость", typeof(int));

            var shipments = Core.DB.Shipment.ToList()
                .Where(s => s.VehicleID != null && s.ShipDate >= from && s.ShipDate <= to && s.OrderStatus.Name != "Отменён")
                .ToList();
            foreach (Vehicle v in Core.DB.Vehicle.ToList().OrderBy(v => v.PlateNumber))
            {
                var list = shipments.Where(s => s.VehicleID == v.ID).ToList();
                table.Rows.Add(v.PlateNumber, v.VehicleType.Name, list.Count, list.Sum(s => s.Weight), list.Sum(s => s.Price));
            }
            return table;
        }
    }
}
