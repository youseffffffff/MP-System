using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;


namespace MPUI.Settings
{
    public class clsFormat
    {
        public static string DateFormat
        {
            get { return "yyyy-MM-dd"; }
        }
       
        public static Color FormColor
        {
            get { return Color.FromArgb(26, 42, 79); }
        }

        public static Color TitleColor
        {
            get { return Color.FromArgb(255, 248, 212); }
        }

        public static Font TitleFont
        {
            get { return new Font("Comic Sans MS", 30F, FontStyle.Bold); }
        }

        
        public static Color ColorButton
        {
            get { return FormColor; }
        }


        public static SoundPlayer InSound = new SoundPlayer(@"C:\Users\youse\Downloads\مقطع-فيديو-بدون-عنوان-تم-تصميمه-باستخدام-Clipchamp-_1_.wav");
        public static SoundPlayer OutSound = new SoundPlayer(@"C:\Users\youse\Downloads\مقطع-فيديو-بدون-عنوان-تم-تصميمه-باستخدام-Clipchamp-_2_.wav");



    }
}
