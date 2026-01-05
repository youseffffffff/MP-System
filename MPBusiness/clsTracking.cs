using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MPDataAccess;

namespace MPBusiness
{
    public class clsTracking
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public clsTrackingDTO TrackingDTO
        {
            get
            {
                return new clsTrackingDTO(this.TrackingID, this.EstimatedDeliveryDate, this.ActualDeliveryDate, (int)this.Status);
            }
        }
        public enum enStatus
        {
            Processing = 1, OutForDelivery = 2, Delivered = 3, ReturnToSender = 4,
            OnHold = 5, Delayed = 6, Lost = 7
        };

        public int TrackingID { get; set; }
        public DateTime EstimatedDeliveryDate { get; set; }
        public DateTime? ActualDeliveryDate { get; set; }
        public enStatus Status { get; set; }

        public clsTracking(clsTrackingDTO TrackingDTO, enMode Mode = enMode.AddNew)
        {
            this.TrackingID = TrackingDTO.TrackingID;
            this.EstimatedDeliveryDate = TrackingDTO.EstimatedDeliveryDate;
            this.ActualDeliveryDate = TrackingDTO.ActualDeliveryDate;
            this.Status = (enStatus)TrackingDTO.Status;

            this.Mode = Mode;
        }

        private async Task<bool> _AddTracking()
        {
            this.Status = enStatus.Processing;

            this.TrackingID = await clsTrackings.AddTracking(TrackingDTO);
            return (this.TrackingID != -1);
        }

        private async Task<bool> _UpdateTracking()
        {
            return await clsTrackings.UpdateTracking(TrackingDTO);
        }

        public static async Task<List<clsTrackingDTO>> GetAllTrackings()
        {
            return await clsTrackings.GetAllTrackings();
        }

        public static async Task<clsTracking> Find(int ID)
        {
            clsTrackingDTO TrackingDTO = await clsTrackings.GetTrackingByID(ID);

            if (TrackingDTO != null)
                return new clsTracking(TrackingDTO, enMode.Update);
            else
                return null;
        }

        public async Task<bool> Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (await _AddTracking())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return await _UpdateTracking();
            }

            return false;
        }

        public static async Task<bool> DeleteTracking(int ID)
        {
            return await clsTrackings.DeleteTracking(ID);
        }
    }
}