using C50_GSatTue_OOP01;
using C50_GSatTue_OOP04;
using System;

namespace C50_GSatTue_OOP05
{
    #region OOP05,PART02,Q08
    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            if (shipment == null)
                return string.Empty;

            string shipmentType = shipment.GetType().Name.Replace("Shipment", "");
            if (string.IsNullOrWhiteSpace(shipmentType))
                shipmentType = shipment.GetType().Name;

            string statusText = shipment.TrackingStatus switch
            {
                Status.Ready => "Ready",
                Status.OutForDelivery => "Out for Delivery",
                Status.Delivered => "Delivered",
                _ => shipment.TrackingStatus.ToString()
            };

            return $"{shipment.TrackingCode} | {shipmentType} | {shipment.Weight} KG | {statusText}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            if (shipment == null)
                return false;

            return shipment.TrackingStatus == Status.Delivered;
        }
    }
    #endregion
}
