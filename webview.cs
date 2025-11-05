using System;
using Android.App;
using Android.Content;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Android.OS;
using AndroidX.DrawerLayout.Widget;
using AndroidX.AppCompat.App;
using Google.Android.Material.Navigation;
using Android.Webkit;
using System.IO;
using AndroidX.Core.App;

namespace tamilbible
{
    [Activity(Label = "CSI-Kodambakkam", Icon = "@drawable/icon")]
    public class webview : AppCompatActivity
    {
        DrawerLayout drawerLayout;
        public Stream stream;
        String text;
        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);

            // Create UI
            SetContentView(global::corr_new.Resource.Layout.webview);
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

            int x = Class1.aara;
            TextView t1 = FindViewById<TextView>(global::corr_new.Resource.Id.t1);
            WebView localWebView = FindViewById<WebView>(global::corr_new.Resource.Id.webView1);
            localWebView.SetWebViewClient(new WebViewClient());
            localWebView.SetWebChromeClient(new WebChromeClient());
            localWebView.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            localWebView.Settings.JavaScriptEnabled = true;
            //localWebView.Settings.DisplayZoomControls = true;
            localWebView.Settings.BuiltInZoomControls = true;
            localWebView.ScrollTo(0, 0);
            if (x == 7)
            {
                stream = Android.App.Application.Context.Assets.Open("a7.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a7.php");
                t1.Text = "திருமண ஆராதனை";
            }
            if (x == 8)
            {
                stream = Android.App.Application.Context.Assets.Open("a8.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a8.php");
                t1.Text = "English Morning Service";
            }
            if (x == 9)
            {
                stream = Android.App.Application.Context.Assets.Open("a9.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a9.php");
                t1.Text = "English Communion Service";
            }
            if (x == 10)
            {
                stream = Android.App.Application.Context.Assets.Open("a10.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a10.php");
            }
            if (x == 11)
            {
                stream = Android.App.Application.Context.Assets.Open("a11.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a11.php");
                t1.Text = "பாவ மன்னிப்பு ஜெபம்";
            }
            if (x == 12)
            {
                stream = Android.App.Application.Context.Assets.Open("a12.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a12.php");
                t1.Text = "பொதுவான ஸ்தோத்திர ஜெபம்";
            }
            if (x == 13)
            {
                stream = Android.App.Application.Context.Assets.Open("a13.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a13.php");
                t1.Text = "இயேசுவின் ஜெபம்";
            }
            if (x == 14)
            {
                stream = Android.App.Application.Context.Assets.Open("a14.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a14.php");
                t1.Text = "சமாதானத்திற்கான ஜெபம்";
            }
            if (x == 15)
            {
                stream = Android.App.Application.Context.Assets.Open("a15.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a15.php");
                t1.Text = "தேவ கிருபைக்காக ஜெபம்";
            }
            if (x == 16)
            {
                stream = Android.App.Application.Context.Assets.Open("a16.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a16.php");
                t1.Text = "முதலாம் லித்தானியா";
            }
            if (x == 17)
            {
                stream = Android.App.Application.Context.Assets.Open("a17.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a17.php");
                t1.Text = "இரண்டாம் லித்தானியா";
            }
            if (x == 18)
            {
                stream = Android.App.Application.Context.Assets.Open("a18.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a18.php");
                t1.Text = "முதலாம் நற்கருணை நன்றி ஜெபம்";
            }
            if (x == 19)
            {
                stream = Android.App.Application.Context.Assets.Open("a19.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a19.php");
                t1.Text = "இரண்டாம் நற்கருணை நன்றி ஜெபம்";
            }
            if (x == 21)
            {
                stream = Android.App.Application.Context.Assets.Open("a21.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a21.php");
                t1.Text = "சங்கீதம் 51";
            }
            if (x == 22)
            {
                stream = Android.App.Application.Context.Assets.Open("a22.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a22.php");
                t1.Text = "சங்கீதம் 67";
            }
            if (x == 23)
            {
                stream = Android.App.Application.Context.Assets.Open("a23.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a23.php");
                t1.Text = "சங்கீதம் 95";
            }
            if (x == 24)
            {
                stream = Android.App.Application.Context.Assets.Open("a24.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a24.php");
                t1.Text = "சங்கீதம் 98";
            }
            if (x == 25)
            {
                stream = Android.App.Application.Context.Assets.Open("a25.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a25.php");
                t1.Text = "சங்கீதம் 100";
            }
            if (x == 26)
            {
                stream = Android.App.Application.Context.Assets.Open("a26.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a26.php");
                t1.Text = "சகரியாவின் கீதம்";
            }
            if (x == 27)
            {
                stream = Android.App.Application.Context.Assets.Open("a27.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a27.php");
                t1.Text = "மரியாளின் கீதம்";
            }
            if (x == 28)
            {
                stream = Android.App.Application.Context.Assets.Open("a28.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a28.php");
                t1.Text = "திருச்சபையின் கீதம்";
            }
            if (x == 29)
            {
                stream = Android.App.Application.Context.Assets.Open("a29.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a29.php");
                t1.Text = "சிமியோனின் கீதம்";
            }
            if (x == 30)
            {
                stream = Android.App.Application.Context.Assets.Open("a30.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a30.php");
                t1.Text = "உலகும் வானும் செய்தாலும்";
            }
            if (x == 31)
            {
                stream = Android.App.Application.Context.Assets.Open("a31.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a31.php");
                t1.Text = "வாலிபர் மூவரின் கீதம்";
            }
            if (x == 32)
            {
                stream = Android.App.Application.Context.Assets.Open("a32.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a32.php");
                t1.Text = "வானகம் வாழ்ந்திடும்";
            }
            if (x == 33)
            {
                stream = Android.App.Application.Context.Assets.Open("a33.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a33.php");
                t1.Text = "ஈஸ்டர் தின ஆராதனைமுறை பாடல்";
            }
            if (x == 34)
            {
                stream = Android.App.Application.Context.Assets.Open("a34.txt");

                //localWebView.LoadUrl("file:///android_asset/Content/a34.php");
                t1.Text = "நிசேயா விசுவாச பிரமாணம்";
            }

            if (x == 35)
            {
                stream = Android.App.Application.Context.Assets.Open("a35.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a35.php");
                t1.Text = "அப்போஸ்தலர் விசுவாச பிரமாணம்";
            }
            if (x == 36)
            {
                stream = Android.App.Application.Context.Assets.Open("a36.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a36.php");
                t1.Text = "அதானிசியஸ் விசுவாச பிரமாணம்";
            }
            if (x == 41)
            {
                //english service 1
                stream = Android.App.Application.Context.Assets.Open("a41.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a41.php");
                t1.Text = "English Service";
            }
            if (x == 42)
            {
                //english service 2
                stream = Android.App.Application.Context.Assets.Open("englishservice.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a42.php");
                t1.Text = "English Communion Service";

            }
            if (x == 43)
            {
                //adakka aarathanai
                stream = Android.App.Application.Context.Assets.Open("a43.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a43.php");
                t1.Text = "அடக்க ஆராதனை";
            }
            if (x == 44)
            {
                //deva kobakkinai kooral
                stream = Android.App.Application.Context.Assets.Open("a44.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a44.php");
                t1.Text = "தேவ கோபாக்கினை கூறல்";
            }
            if (x == 45)
            {
                //new year aarathanai
                stream = Android.App.Application.Context.Assets.Open("a45.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a45.php");
                t1.Text = "புத்தாண்டு ஆராதனை தொடக்கம்";
            }
            if (x == 46)
            {
                //10 commandments
                stream = Android.App.Application.Context.Assets.Open("a46.txt");
                //localWebView.LoadUrl("file:///android_asset/Content/a46.php");
                t1.Text = "பத்து கற்பனைகள்";
            }
            if (x == 49)
            {
                //contact

                stream = Android.App.Application.Context.Assets.Open("a49.txt");
                StreamReader sr1 = new StreamReader(stream);
                String c2 = sr1.ReadToEnd();
                sr1.Close();
                text = "<html>"  + c2 + " </body>  </ html > ";
                localWebView.LoadDataWithBaseURL("file:///android_asset/", text, "text/html", "utf-8", null);
                //localWebView.LoadUrl("file:///android_asset/Content/a49.php");
                t1.Text = "தொடர்பு கொள்க";
            }
            if (x == 60)
            {
                t1.Text = "YouTube Channel";
                localWebView.LoadUrl("https://www.youtube.com/channel/UCLyZ8y85dkZ5t5JydpzHgmg");
            }
            if (x == 61)
            {
                t1.Text = "Website";
                localWebView.LoadUrl("http://www.csirisenredeemerchurch.com");
            }
            if (x != 49 && x != 60 && x!=61 && x != 101 && x != 102)
            {
                StreamReader sr = new StreamReader(stream);
                String c1 = sr.ReadToEnd();
                sr.Close();
                var sstart = "<html><head><style type=\"text/css\">@font-face {font-family: MyFont;src: url(\"file:///android_asset/font/Bamini.ttf\")}body {font-family: MyFont;text-align: justify; overflow-break:break-word;}</style></head><body>";
                var send = "</body></html>";
                var myHtmlString1 = sstart + "<font size=\"" + Class1.otherfz + "\" color =\"" + Class1.ctextid1 + "\">" + c1 + "</font>" + send;
                localWebView.LoadDataWithBaseURL(null, myHtmlString1, "text/html", "UTF-8", null);
            }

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