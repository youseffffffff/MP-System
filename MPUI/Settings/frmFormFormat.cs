using System.Drawing.Imaging;
using System.Windows.Forms;
using MPUI.AllDTOs;
using MPUI.Settings;

namespace MPUI
{
    public partial class frmFormFormat : Form
    {

        public frmFormFormat()
        {

            InitializeComponent();

            ImageScreen.Image = SetImageOpacity(ImageScreen.Image, 0.2f);

            this.BackColor = clsFormat.FormColor;
            lblTitle.ForeColor = clsFormat.TitleColor;
            lblTitle.Font = clsFormat.TitleFont;




        }

        private void frmFormFormat_FormClosing(object sender, FormClosingEventArgs e)
        {
            clsFormat.OutSound.Play();
        }
    }
}
