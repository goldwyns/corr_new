using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using System.Xml.Linq;
using AndroidX.AppCompat.App;
using AndroidX.DrawerLayout.Widget;
using Google.Android.Material.Navigation;
using Android.Webkit;

namespace tamilbible
{
    [Activity(Label = "CSI-Kodambakkam")]
    public class ApkVersego : AppCompatActivity
    {
        DrawerLayout drawerLayout;
        StringBuilder Result = new StringBuilder();
        GestureDetector _gestureDetector;
        GestureListener _gestureListener;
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
                Prevversego();
            }

            if (x == "Next")
            {
                Nextversego();
            }
            return base.OnOptionsItemSelected(item);
        }
        void Prevversego()
        {
            Class1.aarathango = Class1.aarathango - 1;
            StartActivity(typeof(Apkmethod));
        }
        void Nextversego()
        {
            Class1.aarathango = Class1.aarathango + 1;
            StartActivity(typeof(Apkmethod));
        }
        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);
            SetContentView(global::corr_new.Resource.Layout.versego);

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
            TextView tx = FindViewById<TextView>(global::corr_new.Resource.Id.tx);
            TextView tx1 = FindViewById<TextView>(global::corr_new.Resource.Id.textView1);
            TextView tx2 = FindViewById<TextView>(global::corr_new.Resource.Id.textView3);
            //TextView tx3 = FindViewById<TextView>(global::corr_new.Resource.Id.thead);

            RelativeLayout ll7 = FindViewById<RelativeLayout>(global::corr_new.Resource.Id.vsgo);
            ll7.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            var ccc = Array<string>.Empty(66);
            if(Class1.tamilorenglish==1)
            { 
                for (int i = 0; i <= 65; i++)
                {
                    ccc[i] = Class1.bo[i];
                }
            }
            else
            {
                for (int i = 0; i <= 65; i++)
                {
                    ccc[i] = Class1.boeng[i];
                }
            }
            Spinner spinner = FindViewById<Spinner>(global::corr_new.Resource.Id.spinner1);
            //spinner.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));

            EditText versegochap = FindViewById<EditText>(global::corr_new.Resource.Id.editText1);
            EditText versegoverse = FindViewById<EditText>(global::corr_new.Resource.Id.editText2);
            Button versego = FindViewById<Button>(global::corr_new.Resource.Id.versego);
            
            //Button versego1 = FindViewById<Button>(global::corr_new.Resource.Id.versego1);
            TableLayout t1 = FindViewById<TableLayout>(global::corr_new.Resource.Id.vr1);
            t1.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            var adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerItem, ccc);
            adapter.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            spinner.Adapter = adapter;
            spinner.ItemSelected += new EventHandler<AdapterView.ItemSelectedEventArgs>(Spinner_ItemSelected);
            WebView localWebView = FindViewById<WebView>(global::corr_new.Resource.Id.webView1);
            localWebView.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            localWebView.Settings.DisplayZoomControls = true;
            localWebView.Settings.BuiltInZoomControls = true;
            int y1, y2,y3;
            XDocument xelement;
            if (Class1.tamilorenglish == 1)
            {
                tx.Text = "புத்தகம்";
                tx1.Text = "அதிகாரம்";
                tx2.Text = "வசனம்";
              //  tx3.Text = "வசனம் செல்";
                versego.Text = "செல்";
                xelement = XDocument.Load(Assets.Open("bible.xml"));
            }
            else
            {
                tx.Text = "Book";
                tx1.Text = "Chapter";
                tx2.Text = "Verse";
              //  tx3.Text = "Reference of Sermon";
                versego.Text = "Go";
                xelement = XDocument.Load(Assets.Open("ENGLISHBIBLE.xml"));
            }
            versego.Click += delegate
            {
                Result.Clear();
                if (String.IsNullOrEmpty(versegochap.Text))
                    Class1.chapid = 1;
                else
                    Class1.chapid = Convert.ToInt16(versegochap.Text);

                if (String.IsNullOrEmpty(versegoverse.Text))
                    Class1.chapid = 1;
                else
                    Class1.v1 = Convert.ToInt16(versegoverse.Text);

                y1 = Class1.bookid;
                y2 = Class1.chapid;
                y3 = Class1.v1;
                
                //tx.Text = Class1.bo[Class1.bookid - 1] + "\n அதிகாரம்: " + y2.ToString() + " வசனம்: " + y3.ToString();
                var query1 = from c in xelement.Descendants("BIBLEBOOK")
                             where (int)c.Attribute("bnumber") == y1
                             from d in c.Elements("CHAPTER")
                             where (int)d.Attribute("cnumber") == y2
                             from f in d.Elements("VERS")
                             where (int)f.Attribute("vnumber") == y3
                             select f;
                foreach (string name in query1)
                {
                    if (string.IsNullOrEmpty(name.ToString()) || (String.IsNullOrWhiteSpace(name.ToString())))
                        Result = Result.AppendLine("Please Enter Valid Number");
                    else
                    {
                        // result = result.Append(Class1.bo[y1] +" அதிகாரம்"+ y2.ToString() + " வசனம்" +y3.ToString());
                        Result = Result.AppendLine(name.ToString());
                    }
                }
                var sstart = "<html><head><style type=\"text/css\">@font-face {font-family: MyFont;src: url(\"file:///android_asset/font/Bamini.ttf\")}body {font-family: MyFont;text-align: justify;}</style></head><body>";
                var send = "</body></html>";
                var myHtmlString1 = sstart + "<font size=\"" + Class1.otherfz + "\" color =\"" + Class1.ctextid1 + "\">" + Result + "</font>" + send;
                localWebView.LoadDataWithBaseURL(null, myHtmlString1, "text/html", "UTF-8", null);

            };
            _gestureListener = new GestureListener();
            _gestureListener.LeftEvent += GestureRight;
            _gestureListener.RightEvent += GestureLeft;
            _gestureDetector = new GestureDetector(this, _gestureListener);
        }
        void GestureLeft()
        {
            //Toast.MakeText(this, "Gesture Left", ToastLength.Short).Show();
            Prevversego();
        }
        void GestureRight()
        {
            //Toast.MakeText(this, "Gesture Right", ToastLength.Short).Show();
            Nextversego();
        }
        public override bool DispatchTouchEvent(MotionEvent ev)
        {
            _gestureDetector.OnTouchEvent(ev);
            return base.DispatchTouchEvent(ev);
        }
        private void Spinner_ItemSelected(object sender, AdapterView.ItemSelectedEventArgs e)
        {
            Spinner spinner = (Spinner)sender;
           // string toast = string.Format("தேர்வு செய்த புத்தகம்", spinner.GetItemAtPosition(e.Position));
            var t = spinner.GetItemAtPosition(e.Position);
            for(int i=0;i<=65;i++)
            {
                if (Class1.tamilorenglish == 1)
                {
                    if (t.ToString() == Class1.bo[i])
                    {
                        Class1.bookid = i + 1;
                        //Class1.chapid = Class1.cid[i];
                    }
                }
                else
                {
                    if (t.ToString() == Class1.boeng[i])
                    {
                        Class1.bookid = i + 1;
                        //Class1.chapid = Class1.cid[i];
                    }
                }
            }
           // Toast.MakeText(this,t.ToString(), ToastLength.Long).Show();
        }
    }
}