using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MPDataAccess;

namespace MPBusiness
{
    public class clsPayment
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public clsPaymentDTO PaymentDTO
        {
            get
            {
                return new clsPaymentDTO(this.PaymentID, this.Amount, this.TransactionDate, this.OrderID, PaymentMethod);
            }
        }

        public int PaymentID { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public int OrderID { get; set; }
        public enPaymentMethod PaymentMethod { get; set; }

        public clsPayment(clsPaymentDTO PaymentDTO, enMode Mode = enMode.AddNew)
        {
            this.PaymentID = PaymentDTO.PaymentID;
            this.Amount = PaymentDTO.Amount;
            this.TransactionDate = PaymentDTO.TransactionDate;
            this.OrderID = PaymentDTO.OrderID;
            this.PaymentMethod = PaymentDTO.PaymentMethod;

            this.Mode = Mode;
        }

        private async Task<bool> _AddPayment()
        {
            this.PaymentID = await clsPayments.AddPayment(PaymentDTO);
            return (this.PaymentID != -1);
        }

        private async Task<bool> _UpdatePayment()
        {
            return await clsPayments.UpdatePayment(PaymentDTO);
        }

        public static async Task<List<clsPaymentDTO>> GetAllPayments()
        {
            return await clsPayments.GetAllPayments();
        }
        public static async Task<List<clsPaymentMethodsDTO>> GetAllPaymentMethods()
        {
            return await clsPayments.GetAllPaymentMethods();
        }
        public static async Task<clsPayment> Find(int ID)
        {
            clsPaymentDTO PaymentDTO = await clsPayments.GetPaymentByID(ID);

            if (PaymentDTO != null)
                return new clsPayment(PaymentDTO, enMode.Update);
            else
                return null;
        }

        public async Task<bool> Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (await _AddPayment())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return await _UpdatePayment();
            }

            return false;
        }

        public static async Task<bool> DeletePayment(int ID)
        {
            return await clsPayments.DeletePayment(ID);
        }
    }
}