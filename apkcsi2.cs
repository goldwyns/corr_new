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
using System.Collections.ObjectModel;
using System.Text;
using System.Xml.Linq;
using System.Linq;

namespace tamilbible
{
    [Activity(Label = "CSI Kodambakkam", Icon = "@drawable/icon")]
    public class Apkcsi2 : AppCompatActivity
    {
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
                Prevcsi2();
            }

            if (x == "Next")
            {
                Nextcsi2();
            }
            return base.OnOptionsItemSelected(item);
        }
        void Prevcsi2()
        {
            Class1.aarathango = Class1.aarathango - 1;
            StartActivity(typeof(Apkmethod));

        }
        void Nextcsi2()
        {
            Class1.aarathango = Class1.aarathango + 1;
            StartActivity(typeof(Apkmethod));

        }
        private void Spinner_ItemSelected(object sender, AdapterView.ItemSelectedEventArgs e)
        {
            Spinner spinner = (Spinner)sender;
            // string toast = string.Format("தேர்வு செய்த புத்தகம்", spinner.GetItemAtPosition(e.Position));
            var t = spinner.GetItemAtPosition(e.Position);
            if (Class1.tamilorenglish == 1)
            {
                for (int i = 0; i < 3; i++)
                {
                    if (t.ToString() == "சகரியாவின் கீதம்")
                    {
                        stream = Android.App.Application.Context.Assets.Open("a26.txt");
                    }
                    if (t.ToString() == "வாலிபர் மூவரின் கீதம்")
                    {
                        stream = Android.App.Application.Context.Assets.Open("a31.txt");
                    }
                    if (t.ToString() == "கன்னிமரியாளின் கீதம்")
                    {
                        stream = Android.App.Application.Context.Assets.Open("a27.txt");
                    }

                    StreamReader sr = new StreamReader(stream);
                    String c1 = sr.ReadToEnd();
                    sr.Close();
                    var sstart = "<html><head><style type=\"text/css\">@font-face {font-family: MyFont;src: url(\"file:///android_asset/font/Bamini.ttf\")}body {font-family: MyFont;text-align: justify;}</style></head><body>";
                    var send = "</body></html>";
                    var myHtmlString1 = sstart + "<font size=\"" + Class1.otherfz + "\" color =\"" + Class1.ctextid1 + "\">" + c1 + "</font>" + send;
                    localWebView.LoadDataWithBaseURL(null, myHtmlString1, "text/html", "UTF-8", null);
                }
            }
            else
            {
                for (int i = 0; i < 3; i++)
                {

                    if (t.ToString() == "Song of Zahariah")
                    {
                        stream = Android.App.Application.Context.Assets.Open("Benedictus.txt");
                    }
                    if (t.ToString() == "Three Youngmen")
                    {
                        stream = Android.App.Application.Context.Assets.Open("Threeyoungmen.txt");
                    }
                    if (t.ToString() == "Song of Virgin Mary")
                    {
                        stream = Android.App.Application.Context.Assets.Open("VirginMary.txt");
                    }

                    StreamReader sr = new StreamReader(stream);
                    String c1 = sr.ReadToEnd();
                    sr.Close();
                    var sstart = "<html><head><style type=\"text/css\">@font-face {font-family: MyFont;src: url(\"file:///android_asset/font/Bamini.ttf\")}body {font-family: MyFont;text-align: justify;}</style></head><body>";
                    var send = "</body></html>";
                    var myHtmlString1 = sstart + "<font size=\"" + Class1.otherfz + "\" color =\"" + Class1.ctextid1 + "\">" + c1 + "</font>" + send;
                    localWebView.LoadDataWithBaseURL(null, myHtmlString1, "text/html", "UTF-8", null);
                }
            }
        }
        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);

            // Create UI
            SetContentView(global::corr_new.Resource.Layout.apkvisu);
            RelativeLayout ll4 = FindViewById<RelativeLayout>(global::corr_new.Resource.Id.mail);
            ll4.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));

            drawerLayout = FindViewById<DrawerLayout>(global::corr_new.Resource.Id.drawer_layout);

            // Init toolbar
            var toolbar = FindViewById<AndroidX.AppCompat.Widget.Toolbar>(global::corr_new.Resource.Id.toolbar);
            SetSupportActionBar(toolbar);

            // Attach item selected handler to navigation view
            var navigationView = FindViewById<NavigationView>(global::corr_new.Resource.Id.nav_view);
            navigationView.NavigationItemSelected += NavigationView_NavigationItemSelected;

            // Create ActionBarDrawerToggle button and add it to the toolbar
            var drawerToggle = new AndroidX.AppCompat.App.ActionBarDrawerToggle(this, drawerLayout, toolbar, global::corr_new.Resource.String.open_drawer, global::corr_new.Resource.String.close_drawer);
            drawerLayout.AddDrawerListener(drawerToggle);
            drawerToggle.SyncState();

            TextView tx = FindViewById<TextView>(global::corr_new.Resource.Id.textview);
            
            
            // Create your application here
            result.Clear();
            localWebView = FindViewById<WebView>(global::corr_new.Resource.Id.webView1);
            localWebView.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            localWebView.Settings.DisplayZoomControls = true;
            localWebView.Settings.BuiltInZoomControls = true;

            Spinner spinner = FindViewById<Spinner>(global::corr_new.Resource.Id.spinner1);
            //spinner.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            String[] ccc;
            if (Class1.tamilorenglish == 1)
            {
                tx.Text = "கீதங்கள்";
                ccc = Array<string>.Empty(3);
                ccc[0] = "சகரியாவின் கீதம்";
                ccc[1] = "வாலிபர் மூவரின் கீதம்";
                ccc[2] = "கன்னிமரியாளின் கீதம்";
            }
            else
            {
                tx.Text = "Songs";
                ccc = Array<string>.Empty(3);
                ccc[0] = "Song of Zahariah";
                ccc[1] = "Three Youngmen";
                ccc[2] = "Song of Virgin Mary";
            }
            var adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerItem, ccc);
            adapter.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            spinner.Adapter = adapter;
            spinner.ItemSelected += new EventHandler<AdapterView.ItemSelectedEventArgs>(Spinner_ItemSelected);
            _gestureListener = new GestureListener();
            _gestureListener.LeftEvent += GestureRight;
            _gestureListener.RightEvent += GestureLeft;
            _gestureDetector = new GestureDetector(this, _gestureListener);

        }
        void GestureLeft()
        {
            //Toast.MakeText(this, "Gesture Left", ToastLength.Short).Show();
            Prevcsi2();
        }
        void GestureRight()
        {
            //Toast.MakeText(this, "Gesture Right", ToastLength.Short).Show();
            Nextcsi2();
        }
        public override bool DispatchTouchEvent(MotionEvent ev)
        {
            _gestureDetector.OnTouchEvent(ev);
            return base.DispatchTouchEvent(ev);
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