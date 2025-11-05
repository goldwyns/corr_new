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
using System.Xml.Linq;
using System.Linq;
using System.Text;

namespace tamilbible
{
    [Activity(Label = "CSI-Kodambakkam", Icon = "@drawable/icon")]
    public class Showsong : AppCompatActivity
    {
        DrawerLayout drawerLayout;
        // Stream stream;
        // ListView mainList;
        TextView Tx1;
        WebView LocalWebView;
        StringBuilder result = new StringBuilder();
        XDocument xelement;

        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);

            // Create UI
            SetContentView(global::corr_new.Resource.Layout.songdisplay);
            drawerLayout = FindViewById<DrawerLayout>(global::corr_new.Resource.Id.drawer_layout);

            // Init toolbar
            // Now uses the correct AndroidX namespace and relies on the 'using AndroidX.AppCompat.Widget;'
            var toolbar = FindViewById<AndroidX.AppCompat.Widget.Toolbar>(global::corr_new.Resource.Id.toolbar);
            SetSupportActionBar(toolbar);

            // Attach item selected handler to navigation view
            var navigationView = FindViewById<NavigationView>(global::corr_new.Resource.Id.nav_view);
            navigationView.NavigationItemSelected += NavigationView_NavigationItemSelected;

            // Create ActionBarDrawerToggle button and add it to the toolbar
            var drawerToggle = new ActionBarDrawerToggle(this, drawerLayout, toolbar, global::corr_new.Resource.String.open_drawer, global::corr_new.Resource.String.close_drawer);
            drawerLayout.AddDrawerListener(drawerToggle);
            drawerToggle.SyncState();

            Tx1 = FindViewById<TextView>(global::corr_new.Resource.Id.tx);
            LocalWebView = FindViewById<WebView>(global::corr_new.Resource.Id.webView1);
            LocalWebView.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            LocalWebView.Settings.DisplayZoomControls = true;
            LocalWebView.Settings.BuiltInZoomControls = true;

            // Create your application here
            if (Class1.searchid == 1)
            {
                xelement = XDocument.Load(Assets.Open("CLSPAMALAI.xml"));
               // tx.Text = "பாமாலை பாடல் ";
            }

            if (Class1.searchid == 2)
            {
                xelement = XDocument.Load(Assets.Open("CLSKEER.xml"));
              //  tx.Text = "கீர்த்தனை பாடல் ";
            }
            if (Class1.searchid == 3)
            {
                xelement = XDocument.Load(Assets.Open("CLSPUTH.xml"));
             //   tx.Text = "புத்தெழுச்சி பாடல் ";
            }
            if (Class1.searchid == 4)
            {
                xelement = XDocument.Load(Assets.Open("Englishsongs.xml"));
                //   tx.Text = "புத்தெழுச்சி பாடல் ";
            }

            Showsongfun();
        }

        private void Showsongfun()
        {
            result.Clear();
            int y1 = Convert.ToInt16(Class1.song);
            Class1.song = y1.ToString();
                var query1 = from c in xelement.Descendants("BIBLEBOOK")
                             from d in c.Elements("LETTER")
                             from e in d.Elements("VERS")
                             where (int)e.Element("SID") == y1
                             select new
                             {
                                 b2 = (string)e.Element("SID"),
                                 c2 = (string)e.Element("DISP"),
                                 c3 = (string)e.Element("SONG")
                             };

                foreach (var name in query1)
                {
                    Tx1.Text = name.b2 + " " + name.c2;
                    result = result.AppendLine(name.c3);
                }
                var sstart = "<html><head><style type=\"text/css\">@font-face {font-family: MyFont;src: url(\"file:///android_asset/font/Bamini.ttf\")}body {font-family: MyFont;text-align: justify;background-image:linear-gradient(to bottom right, white ,lightblue );}</style></head><body>";
                var send = "</body></html>";
                var myHtmlString1 = sstart + "<font size=\"" + Class1.otherfz + "\" color =\"" + Class1.ctextid1 + "\">" + result + "</font>" + send;
                LocalWebView.LoadDataWithBaseURL(null, myHtmlString1, "text/html", "UTF-8", null);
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