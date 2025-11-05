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
using AndroidX.AppCompat.Widget;
using Resource = corr_new.Resource;

namespace tamilbible
{
    [Activity(Label = "CSI Church Aruppukottai", Icon = "@drawable/icon")]
    public class apkbible : AppCompatActivity
    {
        DrawerLayout drawerLayout;
        XDocument xelement;
        StringBuilder result = new StringBuilder();
        private WebView localWebView;
        public float webw, _viewX;
        public int bible_choice;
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
                Prevbible();
            }

            if (x == "Next")
            {
                Nextbible();
            }
            return base.OnOptionsItemSelected(item);
        }
        void Prevbible()
        {
            Class1.aarathango = Class1.aarathango - 1;
            StartActivity(typeof(Apkmethod));

        }
        void Nextbible()
        {
            Class1.aarathango = Class1.aarathango + 1;
            StartActivity(typeof(Apkmethod));

        }

        private void Spinner_ItemSelected(object sender, AdapterView.ItemSelectedEventArgs e)
        {
            Spinner spinner = (Spinner)sender;
            // string toast = string.Format("தேர்வு செய்த புத்தகம்", spinner.GetItemAtPosition(e.Position));
            var t = spinner.GetItemAtPosition(e.Position);
            for (int i = 0; i <= 65; i++)
            {
                if (t.ToString() == Class1.bo[i])
                {
                    Class1.bookid = i + 1;
               //     Class1.chapid = Class1.cid[i];
                }
            }

         //   Toast.MakeText(this, "selected book chapters  " + t.ToString(), ToastLength.Long).Show();
        }
        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);

            // Create UI
            SetContentView(global::corr_new.Resource.Layout.apkbible);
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
            // The type is now correctly found via the 'using AndroidX.AppCompat.App;' statement
            var drawerToggle = new ActionBarDrawerToggle(this, drawerLayout, toolbar, Resource.String.open_drawer, Resource.String.close_drawer);
            drawerLayout.AddDrawerListener(drawerToggle);
            drawerToggle.SyncState();

            TextView tx = FindViewById<TextView>(global::corr_new.Resource.Id.tx);
            EditText tx1 = FindViewById<EditText>(global::corr_new.Resource.Id.spinner2);
            
            Button btnSearch = FindViewById<Button>(global::corr_new.Resource.Id.btnSearch);
            btnSearch.Text = "செல்";
            // Create your application here
            result.Clear();
            localWebView = FindViewById<WebView>(global::corr_new.Resource.Id.webView1);
            localWebView.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            //localWebView.Settings.DisplayZoomControls = true;
            localWebView.Settings.BuiltInZoomControls = true;

            Spinner spinner = FindViewById<Spinner>(global::corr_new.Resource.Id.spinner1);
            //spinner.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            //spinner.set
            var ccc = Array<string>.Empty(0);

            var adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerItem, ccc);
            //var adapter = new ArrayAdapter(this, Android.Resource.Layout.s, ccc);
            if (Class1.aarathbibid == 1)
           {
                var ccc1 = Array<string>.Empty(39);
                for (int i = 0; i <= 38; i++)
                {
                    ccc1[i] = Class1.bo[i];
                }
                tx.Text = "முதலாம் வேதபாடம்";
                adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerItem, ccc1);
            }
            else if (Class1.aarathbibid == 2)
            {
                var ccc2 = Array<string>.Empty(27);
                for (int i = 0; i <= 26; i++)
                {
                    ccc2[i] = Class1.bo[i + 39];
                }
                tx.Text = "இரண்டாம் வேதபாடம்";
                adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerItem, ccc2);
            }
            else if (Class1.aarathbibid == 3)
            {
                var ccc3 = Array<string>.Empty(4);
                for (int i = 0; i <= 3; i++)
                {
                    ccc3[i] = Class1.bo[i + 39];
                }
                tx.Text = "சுவிசேஷ வேதபாடம்";
                adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerItem, ccc3);
            }
            else if (Class1.aarathbibid == 4)
            {
                Class1.bookid = 19;
                var ccc3 = Array<string>.Empty(1);
                ccc3[0] = "சங்கீதம்";
                tx.Text = "சங்கீதம்";
                adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerItem, ccc3);
            }

            adapter.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            spinner.Adapter = adapter;
            spinner.ItemSelected += new EventHandler<AdapterView.ItemSelectedEventArgs>(Spinner_ItemSelected);
            xelement = XDocument.Load(Assets.Open("bible.xml"));

            btnSearch.Click += delegate
            {
                if (String.IsNullOrEmpty(tx1.Text))
                {
                    Toast.MakeText(this, "அதிகாரம் எண் உள்ளிடவும்", ToastLength.Short);
                }
                else
                {
                    Class1.chapid = Convert.ToInt16(tx1.Text);
                    Showbiblestring();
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
            Prevbible();
        }
        void GestureRight()
        {
            //Toast.MakeText(this, "Gesture Right", ToastLength.Short).Show();
            Nextbible();
        }
        public override bool DispatchTouchEvent(MotionEvent ev)
        {
            _gestureDetector.OnTouchEvent(ev);
            return base.DispatchTouchEvent(ev);
        }

        public void Showbiblestring()
        {
                result.Clear();
                string myData=" ";
                int y31 = 1;
                int y1 = Class1.bookid;
                int y2 = Class1.chapid;
                var query1 = from c in xelement.Descendants("BIBLEBOOK")
                         where (int)c.Attribute("bnumber") == y1
                         from d in c.Elements("CHAPTER")
                         where (int)d.Attribute("cnumber") == y2
                         from f in d.Elements("VERS")
                         select f;
            foreach (string name in query1)
            {
                result = result.Append(y31.ToString());
                result = result.Append(".");
                result = result.AppendLine(name.ToString());
                result = result.Append("<br><br>");
                y31 = y31 + 1;
            }
            if (query1.Any())
            {
                foreach (string name in query1)
                {
                    result = result.Append(y31.ToString());
                    result = result.Append(".");
                    result = result.AppendLine(name.ToString());
                    result = result.Append("<br><br>");
                    y31 = y31 + 1;
                }
                //   textView3.Text = result.ToString();
                myData = result.ToString();
                // var text = "<html>" + "<body  style=\"text-align: justify;\"><font size=\"" + Class1.otherfz + "\" color =\"" + Class1.ctextid1 + "\">" + myData + " </font></body>  </ html > ";
                //localWebView.LoadData(text, "text/html", "utf-8");            
                var sstart = "<html><head><style type=\"text/css\">@font-face {font-family: MyFont;src: url(\"file:///android_asset/font/Bamini.ttf\")}body {font-family: MyFont;text-align: justify;}</style></head><body>";
                var send = "</body></html>";
                var myHtmlString1 = sstart + "<font size=\"" + Class1.otherfz + "\" color =\"" + Class1.ctextid1 + "\">" + myData + "</font>" + send;
                localWebView.LoadDataWithBaseURL(null, myHtmlString1, "text/html", "UTF-8", null);
            }
            else
            {
                //     textView3.Text = "Invalid Input";
                myData = "சரியான அதிகாரம் எண் உள்ளிடவும்";
                var text = "<html>" + "<body  style=\"text-align: justify;\">" + myData + "</body>  </ html > ";
                localWebView.LoadData(text, "text/html", "utf-8");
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