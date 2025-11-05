using System;
using Android.App;
using Android.Content;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Android.OS;
using AndroidX.DrawerLayout.Widget;
using AndroidX.AppCompat.App;
using AndroidX.AppCompat.Widget;
using Google.Android.Material.Navigation;
using Android.Webkit;
using System.IO;
using AndroidX.Core.App;
using System.Text;


namespace tamilbible
{
    [Activity(Label = "CSI-Kodambakkam", Icon = "@drawable/icon")]
    public class Apkmethod : AppCompatActivity
    {
        TextView tx;
        public String temp_cont;
        DrawerLayout drawerLayout;
        StringBuilder result = new StringBuilder();
        private WebView localWebView;
        public float webw, _viewX;
        public Stream stream;
        GestureDetector _gestureDetector;
        GestureListener _gestureListener;

        public override bool OnCreateOptionsMenu(IMenu menu)
        {
            MenuInflater.Inflate(global::corr_new.Resource.Menu.home, menu);
            return base.OnCreateOptionsMenu(menu);
        }
        public override bool OnOptionsItemSelected(IMenuItem item)
        {
            //   Toast.MakeText(this, "Top ActionBar pressed: " + item.ItemId.ToString(), ToastLength.Short).Show();
            string x = item.ToString();
            if (x == "Home")
            {
                StartActivity(typeof(Oldlayout));
            }
            if (x == "Prev")
            {
                Prevmethod();
            }
            if (x == "Next")
            {
                Nextmethod();    
            }
            return base.OnOptionsItemSelected(item);
        }
        void Prevmethod()
        {
            Class1.aarathango = Class1.aarathango - 1;
            MyMethod();

        }
        void Nextmethod()
        {
            Class1.aarathango = Class1.aarathango + 1;
            MyMethod();
        }
        public void MyMethod()
        {
            // காலை ஆராதனை
            if (Class1.aarathanid == 1) 
            {
                switch (Class1.aarathango)
                {
                    case 1:
                        Class1.aarastri = "ஆரம்ப பாடல்";
                        StartActivity(typeof(Apksongs));
                        break;
                    case 2:
                        tx.Text = "துதி";
                        Class1.aarathancc = "c1.txt";
                        Showstring();
                        break;
                    case 3:
                        tx.Text = "திரியேக தேவனைப் போற்றுதல்-1";
                        Class1.aarathancc = "c2.txt";
                        Showstring();
                        break;
                    case 4:
                        tx.Text = "திரியேக தேவனைப் போற்றுதல்-2";
                        Class1.aarathancc = "c3.txt";
                        Showstring();
                        break;
                    case 5:
                        tx.Text = "பாவ அறிக்கை";
                        Class1.aarathancc = "c4.txt";
                        Showstring();
                        break;
                    case 6:
                        Class1.tamilorenglish = 1;
                        StartActivity(typeof(Apkcsi1));
                        break;
                    case 7:
                        Class1.aarathbibid = 4;
                        StartActivity(typeof(apkbible));
                        break;
                    case 8:
                        Class1.aarathbibid = 1;
                        StartActivity(typeof(apkbible));
                        break;
                    case 9:
                        Class1.tamilorenglish = 1;
                        StartActivity(typeof(Apkcsi2));
                        break;
                    case 10:
                        Class1.aarathbibid = 2;
                        StartActivity(typeof(apkbible));
                        break;
                    case 11:
                        Class1.tamilorenglish = 1;
                        StartActivity(typeof(Apkcsi3));
                        break;
                    case 12:
                        Class1.aarastri = "சந்தா - காணிக்கை பாடல்";
                        StartActivity(typeof(Apksongs));
                        break;
                    case 13:
                        tx.Text = "அருளுரை ஆயத்த பாடல்";
                        Class1.aarathancc = "a56.txt";
                        Showstring();
                        break;
                    case 14:
                        Class1.aarathbibid = 6;
                        StartActivity(typeof(apktitle));
                        break;
                    case 15:
                        Class1.tamilorenglish = 1;
                        StartActivity(typeof(Apkvisu));
                        break;
                    case 16:
                        Class1.aarathbibid = 7;
                        StartActivity(typeof(apktitle));
                        break;
                    case 17:
                        Class1.aarastri = "காணிக்கை பாடல்";
                        StartActivity(typeof(Apksongs));
                        break;
                    case 18:
                        tx.Text = "ஜெபங்கள்";
                        Class1.aarathancc = "j1.txt";
                        Showstring();
                        break;
                    case 19:
                        tx.Text = "இயேசுவின் ஜெபம்";
                        Class1.aarathancc = "a13.txt";
                        Showstring();
                        break;
                    case 20:
                        tx.Text = "ஜெபம் மறுமொழியாக";
                        Class1.aarathancc = "c5.txt";
                        Showstring();
                        break;
                    case 21:
                        tx.Text = "சமாதானத்திற்கான ஜெபம்";
                        Class1.aarathancc = "a14.txt";
                        Showstring();
                        break;
                    case 22:
                        tx.Text = "தேவ கிருபைக்காக ஜெபம்";
                        Class1.aarathancc = "a15.txt";
                        Showstring();
                        break;
                    case 23:
                        tx.Text = "பொதுவான ஸ்தோத்திர ஜெபம்";
                        Class1.aarathancc = "a12.txt";
                        Showstring();
                        break;
                    case 24:
                        tx.Text = "நிறைவு ஜெபம்";
                        Class1.aarathancc = "endprayer.txt";
                        Showstring();
                        break;
                    case 25:
                        tx.Text = "குரு ஆசிர்வாதம்";
                        Class1.aarathancc = "a58.txt";
                        Showstring();
                        break;
                    case 26:
                        Class1.aarastri = "முடிவு பாடல்";
                        StartActivity(typeof(Apksongs));
                        break;
                    default:
                        Class1.aarathango = 1;
                        Class1.aarastri = "ஆரம்ப பாடல்";
                        StartActivity(typeof(Apksongs));
                        break;
                };
            }
            // நற்கருணை முதல் ஆராதனை
            else if (Class1.aarathanid==2) 
                {
                switch (Class1.aarathango)
                {
                    case 1:
                        Class1.aarastri = "ஆரம்ப பாடல்";
                        StartActivity(typeof(Apksongs));
                        break;
                    case 2:
                        tx.Text = "ஜெபம்";
                        Class1.aarathancc = "a60.txt";
                        Showstring();
                        break;
                    case 3:
                        tx.Text = "திரியேக தேவனைப் போற்றுதல்";
                        Class1.aarathancc = "a61.txt";
                        Showstring();
                        break;
                    case 4:
                        tx.Text = "நியாயப்பிரமாணங்கள்";
                        Class1.aarathancc = "a62.txt";
                        Showstring();
                        break;
                    case 5:
                        tx.Text = "பாவ மன்னிப்பு - அழைப்பு";
                        Class1.aarathancc = "a64.txt";
                        Showstring();
                        break;
                    case 6:
                        tx.Text = "பாவ மன்னிப்பு ஜெபம்";
                        Class1.aarathancc = "a65.txt";
                        Showstring();
                        break;
                    case 7:
                        tx.Text = "பாவ மன்னிப்பை உறுதி செய்தல்";
                        Class1.aarathancc = "a66.txt";
                        Showstring();
                        break;
                    case 8:
                        Class1.aarathbibid = 1;
                        StartActivity(typeof(apkbible));
                        break;
                    case 9:
                        Class1.aarathbibid = 2;
                        StartActivity(typeof(apkbible));
                        break;
                    case 10:
                        Class1.aarathbibid = 4;
                        StartActivity(typeof(apkbible));
                        break;
                    case 11:
                        Class1.aarathbibid = 3;
                        StartActivity(typeof(apkbible));
                        break;
                    case 12:
                        Class1.aarastri = "சந்தா - காணிக்கை பாடல்";
                        StartActivity(typeof(Apksongs));
                        break;
                    case 13:
                        tx.Text = "அருளுரை ஆயத்த பாடல்";
                        Class1.aarathancc = "a56.txt";
                        Showstring();
                        break;
                    case 14:
                        Class1.aarathbibid = 6;
                        StartActivity(typeof(apktitle));
                        break;
                    case 15:
                        tx.Text = "நிசேயா விசுவாசப் பிரமாணம்";
                        Class1.aarathancc = "a34.txt";
                        Showstring();
                        break;
                    case 16:
                        Class1.aarathbibid = 7;
                        StartActivity(typeof(apktitle));
                        break;
                    case 17:
                        Class1.aarastri = "காணிக்கை பாடல்";
                        StartActivity(typeof(Apksongs));
                        break;
                    case 18:
                        tx.Text = "இரண்டாம் லித்தானியா";
                        Class1.aarathancc = "a17.txt";
                        Showstring();
                        break;
                    case 19:
                        tx.Text = "ஆசிர்வாதம்";
                        Class1.aarathancc = "a68.txt";
                        Showstring();
                        break;
                    case 20:
                        tx.Text = "அப்பம் பிட்குதல்";
                        Class1.aarathancc = "a71.txt";
                        Showstring();
                        break;
                    case 21:
                        tx.Text = "இயேசு பிரசன்னமாக ஜெபம்";
                        Class1.aarathancc = "a72.txt";
                        Showstring();
                        break;
                    case 22:
                        tx.Text = "மனிதனை மீட்டல்";
                        Class1.aarathancc = "a73.txt";
                        Showstring();
                        break;
                    case 23:
                        tx.Text = "நன்றி செலுத்தல்";
                        Class1.aarathancc = "a74.txt";
                        Showstring();
                        break;
                    case 24:
                        tx.Text = "நினைவு கூறல்";
                        Class1.aarathancc = "a75.txt";
                        Showstring();
                        break;
                    case 25:
                        tx.Text = "நினைவு கூறல்";
                        Class1.aarathancc = "a76.txt";
                        Showstring();
                        break;
                    case 26:
                        tx.Text = "நன்றி செலுத்தல்";
                        Class1.aarathancc = "a77.txt";
                        Showstring();
                        break;
                    case 27:
                        tx.Text = "இயேசுவின் ஜெபம்";
                        Class1.aarathancc = "a13.txt";
                        Showstring();
                        break;
                    case 28:
                        tx.Text = "தாழ்மையின் ஜெபம்";
                        Class1.aarathancc = "a79.txt";
                        Showstring();
                        break;
                    case 29:
                        tx.Text = "அப்பம் பிட்குதல்";
                        Class1.aarathancc = "a80.txt";
                        Showstring();
                        break;
                    case 30:
                        tx.Text = "ஸ்தோத்திர ஜெபம்";
                        Class1.aarathancc = "a18.txt";
                        Showstring();
                        break;
                    case 31:
                        tx.Text = "ஆசிர்வாதம்";
                        Class1.aarathancc = "a81.txt";
                        Showstring();
                        break;
                    case 32:
                        Class1.aarastri = "முடிவு பாடல்";
                        StartActivity(typeof(Apksongs));
                        break;
                    default:
                        Class1.aarathango = 1;
                        Class1.aarastri = "ஆரம்ப பாடல்";
                        StartActivity(typeof(Apksongs));
                        break;
                };
            } //நற்கருணை ஆராதனை
            else if(Class1.aarathanid==3) // நற்கருணை ஆராதனை
            {
                switch (Class1.aarathango)
                {
                    case 1:
                        tx.Text = "அப்பம் பிட்குதல்";
                        Class1.aarathancc = "a71.txt";
                        Showstring();
                        break;
                    case 2:
                        tx.Text = "இயேசு பிரசன்னமாக ஜெபம்";
                        Class1.aarathancc = "a72.txt";
                        Showstring();
                        break;
                    case 3:
                        tx.Text = "மனிதனை மீட்டல்";
                        Class1.aarathancc = "a73.txt";
                        Showstring();
                        break;
                    case 4:
                        tx.Text = "நன்றி செலுத்தல்";
                        Class1.aarathancc = "a74.txt";
                        Showstring();
                        break;
                    case 5:
                        tx.Text = "நினைவு கூறல்";
                        Class1.aarathancc = "a75.txt";
                        Showstring();
                        break;
                    case 6:
                        tx.Text = "நினைவு கூறல்";
                        Class1.aarathancc = "a76.txt";
                        Showstring();
                        break;
                    case 7:
                        tx.Text = "நன்றி செலுத்தல்";
                        Class1.aarathancc = "a77.txt";
                        Showstring();
                        break;
                    case 8:
                        tx.Text = "இயேசுவின் ஜெபம்";
                        Class1.aarathancc = "a13.txt";
                        Showstring();
                        break;
                    case 9:
                        tx.Text = "தாழ்மையின் ஜெபம்";
                        Class1.aarathancc = "a79.txt";
                        Showstring();
                        break;
                    case 11:
                        tx.Text = "அப்பம் பிட்குதல்";
                        Class1.aarathancc = "a80.txt";
                        Showstring();
                        break;
                    case 12:
                        Class1.aarastri = "நற்கருணை பாடல்";
                        StartActivity(typeof(Apksongs));
                        break;
                    case 13:
                        tx.Text = "ஸ்தோத்திர ஜெபம்";
                        Class1.aarathancc = "a18.txt";
                        Showstring();
                        break;
                    case 14:
                        tx.Text = "ஆசிர்வாதம்";
                        Class1.aarathancc = "a81.txt";
                        Showstring();
                        break;
                    case 15:
                        Class1.aarastri = "பின் பவனி பாடல்";
                        StartActivity(typeof(Apksongs));
                        break;
                    default:
                        Class1.aarathango = 1;
                        tx.Text = "அப்பம் பிட்குதல்";
                        Class1.aarathancc = "a71.txt";
                        Showstring();
                        break;
                };
            }
            else if (Class1.aarathanid == 4) // Morning Service
            {
                switch (Class1.aarathango)
                {
                    case 1:
                        Class1.aarastri = "Opening Song";
                        StartActivity(typeof(ApkEnglishsongs));
                        break;
                    case 2:
                        tx.Text = "Praising";
                        Class1.aarathancc = "Engser1.txt";
                        Showstring();
                        break;
                    case 3:
                        tx.Text = "Praising Tirinity - 1";
                        Class1.aarathancc = "Engser2.txt";
                        Showstring();
                        break;
                    case 4:
                        tx.Text = "Praising Trinity - 2";
                        Class1.aarathancc = "Engser3.txt";
                        Showstring();
                        break;
                    case 5:
                        tx.Text = "Confession";
                        Class1.aarathancc = "Engser4.txt";
                        Showstring();
                        break;
                    case 6:
                        Class1.tamilorenglish = 2;
                        StartActivity(typeof(Apkcsi1));
                        break;
                    case 7:
                        Class1.aarathbibid = 4;
                        StartActivity(typeof(ApkEnglishBible));
                        break;
                    case 8:
                        Class1.aarathbibid = 1;
                        StartActivity(typeof(ApkEnglishBible));
                        break;
                    case 9:
                        Class1.tamilorenglish = 2;
                        StartActivity(typeof(Apkcsi2));
                        break;
                    case 10:
                        Class1.aarathbibid = 2;
                        StartActivity(typeof(ApkEnglishBible));
                        break;
                    case 11:
                        Class1.tamilorenglish = 2;
                        StartActivity(typeof(Apkcsi3));
                        break;
					case 12:
                        Class1.aarastri = "Song for Message";
                        StartActivity(typeof(ApkEnglishsongs));
                        break;
					case 13:
                        Class1.aarastri = "Offerty Song";
                        StartActivity(typeof(ApkEnglishsongs));
                        break;
                    case 14:
                        Class1.tamilorenglish = 2;
                        StartActivity(typeof(Apkvisu));
                        break;
                    case 15:
                        tx.Text = "Prayer";
                        Class1.aarathancc = "Engser5.txt";
                        Showstring();
                        break;
                    case 16:
                        tx.Text = "Lord's Prayer";
                        Class1.aarathancc = "Lordsprayer.txt";
                        Showstring();
                        break;
                    case 17:
                        tx.Text = "Responsive Prayer";
                        Class1.aarathancc = "Engser16.txt";
                        Showstring();
                        break;
                    case 18:
                        tx.Text = "Collect for Peace";
                        Class1.aarathancc = "Engser17.txt";
                        Showstring();
                        break;
                    case 19:
                        tx.Text = "Collect for Grace";
                        Class1.aarathancc = "Engser18morn.txt";
                        Showstring();
                        break;
                    case 20:
                        tx.Text = "General Thanksgiving Prayer";
                        Class1.aarathancc = "Engser19.txt";
                        Showstring();
                        break;
                    case 21:
                        tx.Text = "End Prayer";
                        Class1.aarathancc = "Endmornprayer.txt";
                        Showstring();
                        break;
                    case 22:
                        tx.Text = "Blessing";
                        Class1.aarathancc = "Engendben.txt";
                        Showstring();
                        break;
                    case 23:
                        Class1.aarastri = "End Song";
                        StartActivity(typeof(ApkEnglishsongs));
                        break;
                    default:
                        Class1.aarathango = 1;
                        Class1.aarastri = "Opening Song";
                        StartActivity(typeof(ApkEnglishsongs));
                        break;
                };
            }
            else if (Class1.aarathanid == 5) // English Comm Service
            {
                switch (Class1.aarathango)
                {
					case 1:
                        Class1.aarastri = "Opening Song";
                        StartActivity(typeof(ApkEnglishsongs));
                        break;
                    case 2:
                        tx.Text = "Opening Prayer";
                        Class1.aarathancc = "E1.txt";
                        Showstring();
                        break;
                    case 3:
                        tx.Text = "Glory to God";
                        Class1.aarathancc = "E2.txt";
                        Showstring();
                        break;
                    case 4:
                        tx.Text = "Summary of Law";
                        Class1.aarathancc = "E3.txt";
                        Showstring();
                        break;
                    case 5:
                        tx.Text = "Call for Confession";
                        Class1.aarathancc = "E4.txt";
                        Showstring();
                        break;
                    case 6:
                        tx.Text = "Prayer for forgiveness";
                        Class1.aarathancc = "E5.txt";
                        Showstring();
                        break;
                    case 7:
                        Class1.aarathbibid = 1;
                        StartActivity(typeof(ApkEnglishBible));
                        break;
                    case 8:
                        Class1.aarathbibid = 2;
                        StartActivity(typeof(ApkEnglishBible));
                        break;
                    case 9:
                        Class1.aarathbibid = 3;
                        StartActivity(typeof(ApkEnglishBible));
                        break;
					case 10:
                        Class1.aarastri = "Song for Message";
                        StartActivity(typeof(ApkEnglishsongs));
                        break;
					case 11:
                        Class1.aarastri = "Offerty Song";
                        StartActivity(typeof(ApkEnglishsongs));
                        break;
                    case 12:
                        tx.Text = "Creed";
                        Class1.tamilorenglish = 2;
                        StartActivity(typeof(Apkvisu));
                        Showstring();
                        break;
                    case 13:
                        tx.Text = "Second Lithany";
                        Class1.aarathancc = "E8.txt";
                        Showstring();
                        break;
                    case 14:
                        tx.Text = "The Breaking of Bread";
                        Class1.aarathancc = "E9.txt";
                        Showstring();
                        break;
                    case 15:
                        tx.Text = "Call for Praising";
                        Class1.aarathancc = "E10.txt";
                        Showstring();
                        break;
                    case 16:
                        tx.Text = "Prasing";
                        Class1.aarathancc = "E11.txt";
                        Showstring();
                        break;
                    case 17:
                        tx.Text = "Acceptance";
                        Class1.aarathancc = "E12.txt";
                        Showstring();
                        break;
                    case 18:
                        tx.Text = "Prayer with hubmleness";
                        Class1.aarathancc = "E13.txt";
                        Showstring();
                        break;
                    case 19:
                        tx.Text = "Jesus's Prayer";
                        Class1.aarathancc = "E14.txt";
                        Showstring();
                        break;
                    case 20:
                        tx.Text = "The Breaking of Bread";
                        Class1.aarathancc = "E16.txt";
                        Showstring();
                        break;
                    case 21:
                        Class1.aarastri = "Song";
                        StartActivity(typeof(ApkEnglishsongs));
                        break;
                    case 22:
                        tx.Text = "Thanksgiving Prayer";
                        Class1.aarathancc = "E17.txt";
                        Showstring();
                        break;
                    case 23:
                        tx.Text = "Benediction";
                        Class1.aarathancc = "E18.txt";
                        Showstring();
                        break;
                    case 24:
                        Class1.aarastri = "End Song";
                        StartActivity(typeof(ApkEnglishsongs));
                        break;
                    default:
                        Class1.aarathango = 1;
                        Class1.aarastri = "Opening Song";
                        StartActivity(typeof(ApkEnglishsongs));
                        break;
                };
            }
            else if (Class1.aarathanid == 6) // வழிபாட்டு முறைமை
            {
                switch (Class1.aarathango)
                {
                    case 1:
                        Class1.aarastri = "தனிப்பாடல்";
                        StartActivity(typeof(Apksongs));
                        break;
                    case 2:
                        tx.Text = "மும்மை வாழ்த்து";
                        Class1.aarathancc = "v1vali1.txt";
                        Showstring();
                        break;
                    case 3:
                        tx.Text = "இறைமாட்சி";
                        Class1.aarathancc = "v1vali4.txt";
                        Showstring();
                        break;
                    case 4:
                        tx.Text = "அருள்வேண்டல்";
                        Class1.aarathancc = "v1vali5.txt";
                        Showstring();
                        break;
                    case 5:
                        tx.Text = "வானக வாழ்த்து";
                        Class1.aarathancc = "v1vali6.txt";
                        Showstring();
                        break;
                    case 6:
                        tx.Text = "பாவ அறிக்கை";
                        Class1.aarathancc = "v1vali7.txt";
                        Showstring();
                        break;
                    case 7:
                        tx.Text = "பாவமன்னிப்பை உறுதிசெய்தல்";
                        Class1.aarathancc = "v1vali8.txt";
                        Showstring();
                        break;
                    case 8:
                        tx.Text = "திருமறை வாக்கு ஏற்பு";
                        Class1.aarathancc = "v1vali9.txt";
                        Showstring();
                        break;
                    case 9:
                        Class1.aarathbibid = 5;
                        StartActivity(typeof(apktitle));
                        break;
                    case 10:
                        Class1.aarastri ="விசுவாச அறிக்கை";
                        StartActivity(typeof(Apksongs));
                        break;
                    case 11:
                        Class1.aarastri = "நன்றி";
                        StartActivity(typeof(Apksongs));
                        break;
                    case 12:
                        Class1.aarastri = "இறைவேண்டல்";
                        StartActivity(typeof(Apksongs));
                        break;
                    case 13:
                        Class1.aarastri = "ஒப்படைத்தல்";
                        StartActivity(typeof(Apksongs));
                        break;
                    case 14:
                        tx.Text = "இறையாசி";
                        Class1.aarathancc = "v1vali17.txt";
                        Showstring();
                        break;
                    case 15:
                        Class1.aarastri = "மங்களம்";
                        StartActivity(typeof(Apksongs));
                        break;
                    default:
                        Class1.aarathango = 1;
                        Class1.aarastri = "தனிப்பாடல்";
                        StartActivity(typeof(Apksongs));
                        break;
                };
            }
            else if (Class1.aarathanid == 7) // வழிபாட்டு முறைமை
            {
                switch (Class1.aarathango)
                {
                    case 1:
                        Class1.aarastri = "தனிப்பாடல்";
                        StartActivity(typeof(Apksongs));
                        Showstring();
                        break;
                    case 2:
                        tx.Text = "தொழுகைக்கு அழைப்பு";
                        Class1.aarathancc = "v2vali2.txt";
                        Showstring();
                        break;
                    case 3:
                        tx.Text = "போற்றுதல்";
                        Class1.aarathancc = "v2vali3.txt";
                        Showstring();
                        break;
                    case 4:
                        tx.Text = "அருள்வேண்டல்";
                        Class1.aarathancc = "v2vali4.txt";
                        Showstring();
                        break;
                    case 5:
                        tx.Text = "பாவ அறிக்கைக்கு அழைப்பு";
                        Class1.aarathancc = "v2vali51.txt";
                        Showstring();
                        break;
                    case 6:
                        tx.Text = "பாவ அறிக்கை பாடல்";
                        Class1.aarathancc = "v2vali5.txt";
                        Showstring();
                        break;
                    case 7:
                        tx.Text = "பாவமன்னிப்பை ஏற்றல்";
                        Class1.aarathancc = "v2vali7.txt";
                        Showstring();
                        break;

                    case 8:
                        tx.Text = "அருள்மறை வேண்டல்";
                        Class1.aarathancc = "v2vali8.txt";
                        Showstring();
                        break;
                    case 9:
                        Class1.aarathbibid = 5;
                        StartActivity(typeof(apktitle));
                        break;
                    case 10:
                        Class1.aarastri = "பற்றுறுதி அறிக்கை";
                        StartActivity(typeof(Apksongs));
                        break;
                    case 11:
                        Class1.aarastri = "நன்றி";
                        StartActivity(typeof(Apksongs));
                        break;
                    case 12:
                        Class1.aarastri = "இறை வேண்டல்";
                        StartActivity(typeof(Apksongs));
                        break;
                    case 13:
                        tx.Text = "உறுதியேற்றல்";
                        Class1.aarathancc = "v2vali16.txt";
                        break;
                    case 14:
                        tx.Text = "இறையாசி";
                        Class1.aarathancc = "v2vali17.txt";
                        Showstring();
                        break;
                    case 15:
                        Class1.aarastri = "மங்களம்";
                        StartActivity(typeof(Apksongs));
                        break;
                    default:
                        Class1.aarathango = 1;
                        Class1.aarastri = "தனிப்பாடல்";
                        StartActivity(typeof(Apksongs));
                        break;
                };
            }
            else if (Class1.aarathanid == 8) // வழிபாட்டு முறைமை
            {
                switch (Class1.aarathango)
                {
                    case 1:
                        Class1.aarastri = "தனிப்பாடல்";
                        StartActivity(typeof(Apksongs));
                        break;
                    case 2:
                        tx.Text = "மும்மை வாழ்த்து";
                        Class1.aarathancc = "v3vali2.txt";
                        Showstring();
                        break;
                    case 3:
                        tx.Text = "இறை வாழ்த்து";
                        Class1.aarathancc = "v3vali3.txt";
                        Showstring();
                        break;
                    case 4:
                        tx.Text = "அருள்வேண்டல்";
                        Class1.aarathancc = "v3vali4.txt";
                        Showstring();
                        break;
                    case 5:
                        Class1.aarastri = "பாவ அறிக்கை";
                        StartActivity(typeof(Apksongs));
                        break;
                    case 6:
                        tx.Text = "பாவ அறிக்கை கூறல்";
                        Class1.aarathancc = "v3vali6.txt";
                        Showstring();
                        break;
                    case 7:
                        tx.Text = "மன்னிப்பின் மகிழ்ச்சி";
                        Class1.aarathancc = "v2vali7.txt";
                        Showstring();
                        break;
                    case 8:
                        Class1.aarathbibid = 5;
                        StartActivity(typeof(apktitle));
                        break;
                    case 9:
                        tx.Text = "பாக்கிய வசனங்கள்";
                        StartActivity(typeof(Apksongs));
                        Showstring();
                        break;
                    case 10:
                        tx.Text = "பற்றுறுதி அறிக்கை";
                        StartActivity(typeof(Apksongs));
                        Showstring();
                        break;
                    case 11:
                        tx.Text = "நன்றி";
                        StartActivity(typeof(Apksongs));
                        Showstring();
                        break;
                    case 12:
                        tx.Text = "இறைவேண்டல்";
                        StartActivity(typeof(Apksongs));
                        break;
                    case 13:
                        tx.Text = "இறையாசி";
                        Class1.aarathancc = "v3vali16.txt";
                        Showstring();
                        break;
                    case 14:
                        Class1.aarastri = "மங்களம்";
                        StartActivity(typeof(Apksongs));
                        break;
                    default:
                        Class1.aarathango = 1;
                        Class1.aarastri = "தனிப்பாடல்";
                        StartActivity(typeof(Apksongs));
                        break;
                };
            }
			else  if (Class1.aarathanid == 9) // மூன்றாம் ஆராதனை
            {
                switch (Class1.aarathango)
                {
                    case 1:
                        Class1.aarastri = "ஆரம்ப பாடல்";
                        StartActivity(typeof(Apksongs));
                        break;
                    case 2:
                        tx.Text = "துதி-1";
                        Class1.aarathancc = "a52.txt";
                        Showstring();
                        break;
                    case 3:
                        tx.Text = "துதி-2";
                        Class1.aarathancc = "a3v2.txt";
                        Showstring();
                        break;
                    case 4:
                        tx.Text = "ஜெபம்";
                        Class1.aarathancc = "a3v3.txt";
                        Showstring();
                        break;
                    case 5:
                        tx.Text = "பாவ அறிக்கை";
                        Class1.aarathancc = "a3v4.txt";
                        Showstring();
                        break;
                    case 6:
                        tx.Text = "பாவமன்னி்ப்பு";
                        Class1.aarathancc = "a3v5.txt";
                        Showstring();
                        break;
                    case 7:
                        tx.Text = "பொதுவான ஸ்தோத்திர ஜெபம்";
                        Class1.aarathancc = "a12.txt";
                        Showstring();
                        break;
                    case 8:
                        Class1.aarathbibid = 1;
                        StartActivity(typeof(apkbible));
                        break;
                    case 9:
                        Class1.aarathbibid = 4;
                        StartActivity(typeof(apkbible));
                        break;
                    case 10:
                        Class1.aarathbibid = 2;
                        StartActivity(typeof(apkbible));
                        break;
                    case 11:
                        Class1.aarastri = "சந்தா - காணிக்கை பாடல்";
                        StartActivity(typeof(Apksongs));
                        break;
                    case 12:
                        tx.Text = "அருளுரை ஆயத்த பாடல்";
                        Class1.aarathancc = "a56.txt";
                        Showstring();
                        break;
                    case 13:
                        Class1.aarathbibid = 6;
                        StartActivity(typeof(apktitle));
                        break;
                    case 14:
                        Class1.tamilorenglish = 1;
                        StartActivity(typeof(Apkvisu));
                        break;
                    case 15:
                        Class1.aarathbibid = 7;
                        StartActivity(typeof(apktitle));
                        break;
                    case 16:
                        Class1.aarastri = "காணிக்கை பாடல்";
                        StartActivity(typeof(Apksongs));
                        break;
                    case 17:
                        tx.Text = "இயேசுவின் ஜெபம்";
                        Class1.aarathancc = "a13.txt";
                        Showstring();
                        break;
                    case 18:
                        tx.Text = "ஜெபங்கள்";
                        Class1.aarathancc = "a3v5.txt";
                        Showstring();
                        break;
                    case 19:
                        tx.Text = "குரு ஆசிர்வாதம்";
                        Class1.aarathancc = "a58.txt";
                        Showstring();
                        break;
                    case 20:
                        Class1.aarathango = 1;
                        Class1.aarastri = "முடிவு பாடல்";
                        StartActivity(typeof(Apksongs));
                        break;
                    default:
                        Class1.aarathango = 1;
                        Class1.aarastri = "ஆரம்ப பாடல்";
                        StartActivity(typeof(Apksongs));
                        break;
                };
            }
			else if (Class1.aarathanid == 10) // Third Service
            {
                switch (Class1.aarathango)
                {
					case 1:
                        Class1.aarastri = "Opening Song";
                        StartActivity(typeof(ApkEnglishsongs));
                        break;
                    case 2:
                        tx.Text = "Praising-1";
                        Class1.aarathancc = "e3v1.txt";
                        Showstring();
                        break;
                    case 3:
                        tx.Text = "Praising-2";
                        Class1.aarathancc = "e3v2.txt";
                        Showstring();
                        break;
                    case 4:
                        tx.Text = "Prayer";
                        Class1.aarathancc = "e3v3.txt";
                        Showstring();
                        break;
                    case 5:
                        tx.Text = "Confession";
                        Class1.aarathancc = "e3v4.txt";
                        Showstring();
                        break;
                    case 6:
                        tx.Text = "Prayer";
                        Class1.aarathancc = "e3v5.txt";
                        Showstring();
                        break;
                    case 7:
                        tx.Text = "Prayer for pardon";
                        Class1.aarathancc = "e3v6.txt";
                        Showstring();
                        break;
                    case 8:
                        tx.Text = "General Thanksgiving Prayer";
                        Class1.aarathancc = "Engser19.txt";
                        Showstring();
                        break;
                    case 9:
                        Class1.aarathbibid = 1;
                        StartActivity(typeof(ApkEnglishBible));
                        break;
                    case 10:
                        Class1.aarathbibid = 4;
                        StartActivity(typeof(ApkEnglishBible));
                        break;
                    case 11:
                        Class1.aarathbibid = 2;
                        StartActivity(typeof(ApkEnglishBible));
                        break;
					case 12:
                        Class1.aarastri = "Song for Message";
                        StartActivity(typeof(ApkEnglishsongs));
                        break;
					case 13:
                        Class1.aarastri = "Offerty Song";
                        StartActivity(typeof(ApkEnglishsongs));
                        break;
                    case 14:
                        Class1.tamilorenglish = 2;
                        StartActivity(typeof(Apkvisu));
                        break;
                    case 15:
                        tx.Text = "Lord's Prayer";
                        Class1.aarathancc = "Lordsprayer.txt";
                        Showstring();
                        break;
                    case 16:
                        tx.Text = "Offerty dedication";
                        Class1.aarathancc = "e3v7.txt";
                        Showstring();
                        break;
                    case 17:
                        tx.Text = "Blessing";
                        Class1.aarathancc = "e3v8.txt";
                        Showstring();
                        break;
                    case 18:
                        Class1.aarastri = "End Song";
                        StartActivity(typeof(ApkEnglishsongs));
                        break;
                    default:
                        Class1.aarathango = 1;
                        Class1.aarastri = "Opening Song";
                        StartActivity(typeof(ApkEnglishsongs));
                        break;
                };
            }
        }
        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);

            // Create UI
            SetContentView(global::corr_new.Resource.Layout.apkmodel);
            drawerLayout = FindViewById<DrawerLayout>(global::corr_new.Resource.Id.drawer_layout);

            // Init toolbar
            var toolbar = FindViewById<AndroidX.AppCompat.Widget.Toolbar>(global::corr_new.Resource.Id.toolbar);
            SetSupportActionBar(toolbar);

            // Attach item selected handler to navigation view
            var navigationView = FindViewById<NavigationView>(global::corr_new.Resource.Id.nav_view);
            navigationView.NavigationItemSelected += NavigationView_NavigationItemSelected;

            // Create ActionBarDrawerToggle button and add it to the toolbar
            var drawerToggle = new ActionBarDrawerToggle(this, drawerLayout, toolbar, global::corr_new.Resource.String.open_drawer, global::corr_new.Resource.String.close_drawer);
            drawerLayout.AddDrawerListener(drawerToggle);
            drawerToggle.SyncState();

            RelativeLayout ll7 = FindViewById<RelativeLayout>(global::corr_new.Resource.Id.mail);
            ll7.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            tx = FindViewById<TextView>(global::corr_new.Resource.Id.tx);

            result.Clear();
            localWebView = FindViewById<WebView>(global::corr_new.Resource.Id.webView1);
            localWebView.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            localWebView.Settings.DisplayZoomControls = true;
            localWebView.Settings.BuiltInZoomControls = true;
            localWebView.Settings.AllowFileAccess = true;
            _gestureListener = new GestureListener();
            _gestureListener.LeftEvent += GestureRight;
            _gestureListener.RightEvent += GestureLeft;
            MyMethod();
            _gestureDetector = new GestureDetector(this, _gestureListener);

        }
        void GestureLeft()
        {
            //Toast.MakeText(this, "Gesture Left", ToastLength.Short).Show();
            Prevmethod();
        }
        void GestureRight()
        {
            //Toast.MakeText(this, "Gesture Right", ToastLength.Short).Show();
            Nextmethod();
        }
        public override bool DispatchTouchEvent(MotionEvent ev)
        {
            _gestureDetector.OnTouchEvent(ev);
            return base.DispatchTouchEvent(ev);
        }
        public void Showstring()
        {
            result.Clear();
            localWebView.ScrollTo(0, 0);
            String c1;
            if (Class1.aaratemp != 1)
            {
                stream = Android.App.Application.Context.Assets.Open(Class1.aarathancc);
                StreamReader sr = new StreamReader(stream);
                c1 = sr.ReadToEnd();
                sr.Close();
            }
            else
            { 
                c1 = temp_cont;
                Class1.aaratemp = 0;
            }

            var sstart = "<html><head><style type=\"text/css\">@font-face {font-family: MyFont;src: url(\"file:///android_asset/font/Bamini.ttf\")}body {font-family: MyFont;text-align: justify;}p.t1{background-color:#FC4A1A;text-align:center;color:black;}p.t2{background-color:#4ABDAC;text-align:center;color:white;}p.t3{background-color:#F7B733;text-align:center;color:black;}p.m1{font-weight: bold;color:black;}p.all{font-weight: bold;color:black;}</style></head><body>";
            var send = "</body></html>";
            var myHtmlString1 = sstart + "<font size=\"" + Class1.otherfz + "\" color =\"" + Class1.ctextid1 + "\">" + c1 + "</font>" + send;
            localWebView.LoadDataWithBaseURL(null, myHtmlString1, "text/html", "UTF-8", null);
        }
        void NavigationView_NavigationItemSelected(object sender, NavigationView.NavigationItemSelectedEventArgs e)
        {
            switch (e.MenuItem.ItemId)
            {
                case (global::corr_new.Resource.Id.nav_bible):
                    // fragment = Fragment1.NewInstance();
                    StartActivity(typeof(Mainbilenew));
                    break;
                case (global::corr_new.Resource.Id.nav_messages):
                    //fragment = Fragment2.NewInstance();
                    StartActivity(typeof(MainSongnewnew));
                    break;
                case (global::corr_new.Resource.Id.nav_friends):
                    StartActivity(typeof(MainAaranew));
                    break;
                case (global::corr_new.Resource.Id.nav_others1):
                    StartActivity(typeof(Settings));
                    // React on 'Discussion' selection
                    break;
                case (global::corr_new.Resource.Id.Contact):
                    Class1.aara = 49;
                    StartActivity(typeof(webview));
                    break;
            }
            drawerLayout.CloseDrawers();
        }
    }
}