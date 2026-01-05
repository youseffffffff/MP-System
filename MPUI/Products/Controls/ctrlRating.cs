using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MPUI.Products
{
    public partial class ctrlRating : UserControl
    {
        public ctrlRating()
        {
            InitializeComponent();

            this.Mode = enMode.ReadOnly;

        }


        

        //imageList1.Images["icons8-star-48.png"];

        //imageList1.Images["icons8-star-50.png"];

        public enum enMode
        {
            ReadOnly,
            Adjustable
        }
        public enMode Mode = enMode.ReadOnly;


        private int _RateCount = 0;
        public int Rating
        {
            get
            {
                return _RateCount;
            }


            
        }

        public void SetRating(int rating)
        {
            pictureBox1.Image = rating >= 1 ? Properties.Resources.icons8_star_48 : Properties.Resources.icons8_star_50;
            pictureBox2.Image = rating >= 2 ? Properties.Resources.icons8_star_48 : Properties.Resources.icons8_star_50;
            pictureBox3.Image = rating >= 3 ? Properties.Resources.icons8_star_48 : Properties.Resources.icons8_star_50;
            pictureBox4.Image = rating >= 4 ? Properties.Resources.icons8_star_48 : Properties.Resources.icons8_star_50;
            pictureBox5.Image = rating >= 5 ? Properties.Resources.icons8_star_48 : Properties.Resources.icons8_star_50;

            this.Mode = enMode.ReadOnly;
            _RateCount = rating;

            
        }


        private void _SetRating(List<PictureBox> Fillstars , List<PictureBox> EmptyStars)
        {
            foreach (var fillStar in Fillstars)
            {
                fillStar.Image = Properties.Resources.icons8_star_48;
            }
            foreach (var emptyStar in EmptyStars)
            {
                emptyStar.Image = Properties.Resources.icons8_star_50;
            }

            _RateCount = Fillstars.Count;
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {

            if (Mode == enMode.ReadOnly)
                return;


            List<PictureBox> Fillstars = new List<PictureBox>() { pictureBox1 };
            List<PictureBox> EmptyStars = new List<PictureBox>() { pictureBox2, pictureBox3, pictureBox4, pictureBox5 };
            _SetRating(Fillstars, EmptyStars);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (Mode == enMode.ReadOnly)
                return;

            List<PictureBox> Fillstars = new List<PictureBox>() { pictureBox1, pictureBox2 };
            List<PictureBox> EmptyStars = new List<PictureBox>() { pictureBox3, pictureBox4, pictureBox5 }; 
            _SetRating(Fillstars, EmptyStars);
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if (Mode == enMode.ReadOnly)
                return;


            List<PictureBox> Fillstars = new List<PictureBox>() { pictureBox1, pictureBox2, pictureBox3 };
            List<PictureBox> EmptyStars = new List<PictureBox>() { pictureBox4, pictureBox5 };
            _SetRating(Fillstars, EmptyStars);


        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            if (Mode == enMode.ReadOnly)
                return;

            List<PictureBox> Fillstars = new List<PictureBox>() { pictureBox1, pictureBox2, pictureBox3, pictureBox4 };
            List<PictureBox> EmptyStars = new List<PictureBox>() { pictureBox5 };

            _SetRating(Fillstars, EmptyStars);

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            if (Mode == enMode.ReadOnly)
                return;

            List<PictureBox> Fillstars = new List<PictureBox>() { pictureBox1, pictureBox2, pictureBox3, pictureBox4, pictureBox5 };
            List<PictureBox> EmptyStars = new List<PictureBox>();


            _SetRating(Fillstars, EmptyStars);

        }
    }
}
