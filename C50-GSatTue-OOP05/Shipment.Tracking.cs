using C50_GSatTue_OOP04;
using System;

namespace C50_GSatTue_OOP01
{
    #region OOP05,PART02,Q09
    public abstract partial class Shipment
    {
        public Status TrackingStatus { get; private set; }

        public string GetTrackingStatus()
        {
            return TrackingStatus == Status.Delivered
                ? $"Shipment {TrackingCode} has been {GetStatusText(TrackingStatus)}."
                : $"Shipment {TrackingCode} is {GetStatusText(TrackingStatus)}.";
        }

        public void UpdateTrackingStatus(Status newStatus)
        {
            if (Enum.IsDefined(newStatus))
            {
                TrackingStatus = newStatus;
                OnTrackingStatusChanged(GetStatusText(newStatus));
            }
        }

        #region OOP05,PART02,Q10
        partial void OnTrackingStatusChanged(string newStatus);
        #endregion

        protected string GetStatusText(Status status) => status switch
        {
            Status.Ready => "Ready",
            Status.OutForDelivery => "Out for Delivery",
            Status.Delivered => "Delivered",
            _ => throw new ArgumentOutOfRangeException(nameof(status))
        };
    }
    #endregion
}
