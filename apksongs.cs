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
using System.Collections.ObjectModel;
using System.Text;
using System.Xml.Linq;
using System.Linq;

namespace tamilbible
{
    [Activity(Label = "CSI-Kodambakkam", Icon = "@drawable/icon")]
    public class Apksongs : AppCompatActivity
    {
        DrawerLayout drawerLayout;
        StringBuilder result = new StringBuilder();
        private WebView localWebView;
        public float webw, _viewX;
        XDocument xelement;
        public int id_book;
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
            if (x == "Prev")
            {
                Prevsong();
            }

            if (x == "Next")
            {
                Nextsong();
            }
            return base.OnOptionsItemSelected(item);
        }
        void Prevsong()
        {
            Class1.aarathango = Class1.aarathango - 1;
            StartActivity(typeof(Apkmethod));

        }
        void Nextsong()
        {
            Class1.aarathango = Class1.aarathango + 1;
            StartActivity(typeof(Apkmethod));

        }
        private void Spinner_ItemSelected(object sender, AdapterView.ItemSelectedEventArgs e)
        {
            Spinner spinner = (Spinner)sender;
            // string toast = string.Format("தேர்வு செய்த புத்தகம்", spinner.GetItemAtPosition(e.Position));
            var t = spinner.GetItemAtPosition(e.Position);
            for (int i = 0; i < 4; i++)
            {
                if (t.ToString() == "பாமாலைகள்")
                {
                    id_book = 1;
                    xelement = XDocument.Load(Assets.Open("CLSPAMALAI.xml"));
                }
                else if (t.ToString() == "கீர்த்தனைகள்")
                {
                    id_book = 1;
                    xelement = XDocument.Load(Assets.Open("CLSKEER.xml"));
                }
                else if (t.ToString() == "புத்தெழுச்சி")
                {
                    id_book = 1;
                    xelement = XDocument.Load(Assets.Open("CLSPUTH.xml"));
                }
                else if (t.ToString() == "மங்களம்")
                {
                    id_book = 4;
                    xelement = XDocument.Load(Assets.Open("mangalam.xml"));
                }
                else if (t.ToString() == "முடிவுபாடல்")
                {
                    id_book = 4;
                    xelement = XDocument.Load(Assets.Open("mudivu.xml"));
                }
                else if (t.ToString() == "English")
                {
                    id_book = 4;
                    xelement = XDocument.Load(Assets.Open("Englishsongs.xml"));
                }
            }
        }
        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);

            // Create UI
            SetContentView(global::corr_new.Resource.Layout.apksongs);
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
            var drawerToggle = new ActionBarDrawerToggle(this, drawerLayout, toolbar, global::corr_new.Resource.String.open_drawer, global::corr_new.Resource.String.close_drawer);
            drawerLayout.AddDrawerListener(drawerToggle);
            drawerToggle.SyncState();

            TextView tx = FindViewById<TextView>(global::corr_new.Resource.Id.textview); 
            tx.Text = Class1.aarastri;
            
            EditText songno = FindViewById<EditText>(global::corr_new.Resource.Id.songno);
            Button btnSearch = FindViewById<Button>(global::corr_new.Resource.Id.btnSearch);
            // Create your application here
            result.Clear();
            localWebView = FindViewById<WebView>(global::corr_new.Resource.Id.webView1);
            localWebView.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            localWebView.Settings.DisplayZoomControls = true;
            localWebView.Settings.BuiltInZoomControls = true;

            xelement = XDocument.Load(Assets.Open("CLSPAMALAI.xml"));

            Spinner spinner = FindViewById<Spinner>(global::corr_new.Resource.Id.spinner1);
            //spinner.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            var ccc = Array<string>.Empty(6);
            ccc[0] = "பாமாலைகள்";
            ccc[1] = "கீர்த்தனைகள்";
            ccc[2] = "புத்தெழுச்சி";
            ccc[3] = "மங்களம்";
            ccc[4] = "முடிவுபாடல்";
            ccc[5] = "English";

            var adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerItem, ccc);
            adapter.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            spinner.Adapter = adapter;

            spinner.ItemSelected += new EventHandler<AdapterView.ItemSelectedEventArgs>(Spinner_ItemSelected);

            btnSearch.Click += delegate
            {
                result.Clear();
                if (String.IsNullOrEmpty(songno.Text))
                {
                    Toast.MakeText(this, "பாடல் எண் உள்ளிடவும்", ToastLength.Short);
                }
                else
                {
                    int y1 = Convert.ToInt16(songno.Text);
                    
                    var query1 = from c in xelement.Descendants("BIBLEBOOK")
                                 from d in c.Elements("LETTER")
                                 from e in d.Elements("VERS")
                                 where (int)e.Element("SID") == y1
                                 select new
                                 {
                                     b2 = (string)e.Element("SID"),
                                     c2 = (string)e.Element("SONG"),
                                 };
                    if (query1.Any())
                          {
                            foreach (var name in query1)
                            {
                                //tx.Text = "கீர்த்தனை எண் :" + name.cd;
                                result = result.AppendLine(name.c2);
                            }
                        //text = "<html>" + "<body  style=\"text-align: justify;\"><font size=\"" + Class1.otherfz + "\" color =\"" + Class1.ctextid1 + "\">" + result + " </font></body>  </ html > ";
                        //                localWebView.LoadData(text, "text/html", "Unicode");
                        var sstart = "<html><head><style type=\"text/css\">@font-face {font-family: MyFont;src: url(\"file:///android_asset/font/Bamini.ttf\")}body {font-family: MyFont;text-align: justify;}</style></head><body>";
                        var send = "</body></html>";
                        var myHtmlString1 = sstart + "<font size=\"" + Class1.otherfz + "\" color =\"" + Class1.ctextid1 + "\">" + result + "</font>" + send;
                        localWebView.LoadDataWithBaseURL(null, myHtmlString1, "text/html", "UTF-8", null);
                        }
                        else
                        Toast.MakeText(this, "பாடல் எண் சரிபார்க்கவும்", ToastLength.Short);
                }
            };
            _gestureListener = new GestureListener();
            _gestureListener.LeftEvent += GestureRight;
            _gestureListener.RightEvent += GestureLeft;
            _gestureDetector = new GestureDetector(this, _gestureListener);
        }
        void GestureLeft()
        {
            //Toast.MakeText(this, "Gesture Left", ToastLength.Short).Show();
            Prevsong();
        }
        void GestureRight()
        {
            //Toast.MakeText(this, "Gesture Right", ToastLength.Short).Show();
            Nextsong();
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