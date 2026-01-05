using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MPUI.AllDTOs;
using MPUI.Settings;

namespace MPUI.Pyments
{
    public partial class frmPayment : frmFormFormat
    {

        private clsOrder.clsOrderDTO _Order;
        List<clsPayment.clsPaymentMethodsDTO> paymentmethods;

        public frmPayment(clsOrder.clsOrderDTO Order)
        {
            InitializeComponent();

            _Order = Order;
            btnPay.BackColor = clsFormat.ColorButton;



        }


        private async void frmPyment_Load(object sender, EventArgs e)
        {
            lblTotalPriceInfo.Text = _Order.TotalAmount.ToString();
            lblOrderIDInfo.Text = _Order.OrderID.ToString();

            paymentmethods = await clsPayment.GetAllPaymentMethods();

            cmbPaymentMethodInfo.Items.Clear();

            if (paymentmethods is not null)
            {
                foreach (var status in paymentmethods)
                {
                    cmbPaymentMethodInfo.Items.Add(status.PaymentMethodText.ToString());
                }
            }

        }


        private bool isValidForm()
        {
            if (cmbPaymentMethodInfo.Items.Count == 0)
            {
                MessageBox.Show("Field To Upload Payment Methods", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if(string.IsNullOrEmpty(cmbPaymentMethodInfo.Text))
            {
                MessageBox.Show("Please Enter Payment Method", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }
        private async void btnPay_Click(object sender, EventArgs e)
        {
            if (!isValidForm()) return;

            clsFormat.InSound.Play();


            clsShippingCompany.clsShippingCompanyDTO shippingCompany =
                await clsShippingCompany.GetRandomShippingCompany();


            clsTracking.clsTrackingDTO tracking = new clsTracking.clsTrackingDTO
            (
                -1,
                DateTime.Now.AddDays(10),
                null,
                (int)clsTracking.enStatus.Processing
            );


            clsShipping.clsShippingDTO shipping = new clsShipping.clsShippingDTO
            (
                -1,
                shippingCompany.ShippingCompanyID,
                tracking.TrackingID,
                _Order.OrderID
            );



            clsPayment.enPaymentMethod PaymentMethodID = paymentmethods.Where(method => method.PaymentMethodText == cmbPaymentMethodInfo.Text).FirstOrDefault().PaymentMethodID;

            clsPayment.clsPaymentDTO payment = new clsPayment.clsPaymentDTO
            (
                -1,
                _Order.TotalAmount,
                DateTime.Now,
                _Order.OrderID,
                PaymentMethodID
            );


            var resPayment = await clsPayment.AddPayment(payment);
            if (resPayment is not null)
            {

                var resTracking = await clsTracking.AddTracking(tracking);


                if (resTracking is not null)
                {

                    shipping.TrackingID = resTracking.TrackingID;
                    var resShipping = await clsShipping.AddShipping(shipping);

                    if (resShipping is not null)
                    {
                        MessageBox.Show($"Shipping Number => {resShipping.ShippingID}\n Tracking Number => {resTracking.TrackingID}", "Success to shipping The Order", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    else
                    {
                        MessageBox.Show("Failed to Shipping. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Failed to Shipping. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Failed to Shipping. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

                
            this.Close();
        }
    }
}
