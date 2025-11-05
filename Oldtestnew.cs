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
using System.Collections.ObjectModel;
using Android.Webkit;
using System.IO;
using AndroidX.AppCompat.App;
using AndroidX.AppCompat.Widget;
using Android.Gestures;
using AndroidX.DrawerLayout.Widget;
using Google.Android.Material.Navigation;

namespace tamilbible
{
    [Activity(Label = "CSI-Kodambakkam")]
    public class Oldtestnew : AppCompatActivity 
    {
        int xxx,tnoren = 1;
        DrawerLayout drawerLayout;
        StringBuilder result = new StringBuilder();
        XDocument xelement;
        String myData;
        WebView localWebView;
        public Spinner spinner2;
        public Spinner spinner1;
        GestureDetector _gestureDetector;
        GestureListener _gestureListener;
        String[] b = Array<string>.Empty(66);
        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);
            SetContentView(global::corr_new.Resource.Layout.Showbibile);
            RelativeLayout am = FindViewById<RelativeLayout>(global::corr_new.Resource.Id.ite);
            //   am.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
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

            localWebView = FindViewById<WebView>(global::corr_new.Resource.Id.webView1);
            localWebView.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            localWebView.Settings.DisplayZoomControls = true;
            localWebView.Settings.BuiltInZoomControls = true;

            if(Class1.tamilorenglish == 1)
                xelement = XDocument.Load(Assets.Open("bible.xml"));
            else
                xelement = XDocument.Load(Assets.Open("ENGLISHBIBLE.xml"));

            spinner1 = FindViewById<Spinner>(global::corr_new.Resource.Id.spinner1);
            spinner2 = FindViewById<Spinner>(global::corr_new.Resource.Id.spinner2);

            SpinnerLoad();

            _gestureListener = new GestureListener();
            _gestureListener.LeftEvent += GestureRight;
            _gestureListener.RightEvent += GestureLeft;
            _gestureDetector = new GestureDetector(this, _gestureListener);
            spinner1.ItemSelected += new EventHandler<AdapterView.ItemSelectedEventArgs>(Spinner_ItemSelected1);
            spinner2.ItemSelected += new EventHandler<AdapterView.ItemSelectedEventArgs>(Spinner_ItemSelected2);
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
                Prevchap();
                //Showbible();
                //StartActivity(typeof(Hellolist1));
            }
            if (x == "Next")
            {
                Nextchap();
                //Showbible();
                //StartActivity(typeof(Hellolist1));
            }
            if (x == "TA")
            {
                if (tnoren == 2)
                {
                    tnoren = 1;
                    Class1.tamilorenglish = 1;
                    xelement = XDocument.Load(Assets.Open("bible.xml"));
                    SpinnerLoad();
                }
            }
            if (x == "EN")
            {
                if (tnoren == 1)
                {
                    tnoren = 2;
                    Class1.tamilorenglish = 2;
                    xelement = XDocument.Load(Assets.Open("ENGLISHBIBLE.xml"));
                    SpinnerLoad();
                }
            }
            return base.OnOptionsItemSelected(item);
        }
        public void Prevchap()
        {
            int y1 = Class1.bookid;
            int y2 = Class1.chapid;
            y2 = y2 - 1;
            if (y2 == 0)
            {
                y1 = y1 - 1;
                if (y1 == 0)
                {
                    Class1.bookid = 66;
                    Class1.chapid = 1;
                    spinner1.SetSelection(65);
                    spinner2.SetSelection(0);
                }
                else
                {
                    Class1.bookid = y1 - 1;
                    Class1.chapid = 1;
                    spinner1.SetSelection(y1 - 1);
                    spinner2.SetSelection(0);
                }
            }
            else
            {
                spinner2.SetSelection(y2 - 1);
                Class1.chapid = y2 - 1;
            }
            
        }
        public void Nextchap()
        {
            int y1 = Class1.bookid;
            int y2 = Class1.chapid;
            y2 = y2 + 1;
            if (y2 > Class1.cid[y1 - 1])
            {
                y1 = y1 + 1;
                if (y1 == 67 & y2 == 23)
                {
                    Class1.bookid = 1;
                    Class1.chapid = 0;
                    spinner1.SetSelection(0);
                    spinner2.SetSelection(0);
                }
                else
                {
                    Class1.bookid = y1 - 1;
                    Class1.chapid = 0;
                    spinner1.SetSelection(y1 - 1);
                    spinner2.SetSelection(0);
                }
            }
            else
            {
                Class1.chapid = y2 - 1;
                spinner2.SetSelection(y2 - 1);
            }
            
        }
        void GestureLeft()
        {
            //Toast.MakeText(this, "Gesture Left", ToastLength.Short).Show();
            Prevchap();
        }
        void GestureRight()
        {
            //Toast.MakeText(this, "Gesture Right", ToastLength.Short).Show();
            Nextchap();
        }
        public override bool DispatchTouchEvent(MotionEvent ev)
        {
            _gestureDetector.OnTouchEvent(ev);
            return base.DispatchTouchEvent(ev);
        }     
        private void Spinner_ItemSelected1(object sender, AdapterView.ItemSelectedEventArgs e)
        {
            Spinner spinner = (Spinner)sender;
            //string toast = string.Format("தேர்வு செய்த புத்தகம்", spinner.GetItemAtPosition(e.Position));
            var t = spinner.GetItemAtPosition(e.Position);

            if (Class1.tamilorenglish == 1)
            {
                for (int i = 0; i < 66; i++)
                {
                    if (t.ToString() == Class1.bo[i])
                    {
                        Class1.bookid = i + 1;
                        xxx = Class1.cid[i];
                    }
                }
            }
            else
            {
                for (int i = 0; i < 66; i++)
                {
                    if (t.ToString() == Class1.boeng[i])
                    {
                        Class1.bookid = i + 1;
                        xxx = Class1.cid[i];
                    }
                }
            }
            var c = Array<string>.Empty(xxx);
            for (int i = 0; i < xxx; i++)
            {
                c[i] = (i+1).ToString();
            }
            var adapter2 = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerItem, c);
            adapter2.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            spinner2.Adapter = adapter2;
            //Toast.MakeText(this,Class1.bookid.ToString(), ToastLength.Long).Show();
            Showbible();
        }
        private void Spinner_ItemSelected2(object sender, AdapterView.ItemSelectedEventArgs e)
        {
            Spinner spinner = (Spinner)sender;
            var t = spinner.GetItemAtPosition(e.Position);
            Class1.chapid = Convert.ToInt32(t.ToString());
            Showbible();
        }
        private void SpinnerLoad()
        {
            
            if(Class1.tamilorenglish == 1)
            { 
                for (int i = 0; i < 66; i++)
                {
                    b[i] = Class1.bo[i];
                }
            }
            else
            {
                for (int i = 0; i < 66; i++)
                {
                    b[i] = Class1.boeng[i];
                }
            }

            var adapter1 = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerItem, b);
            adapter1.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            spinner1.Adapter = adapter1;

            //int x = Convert.ToInt16(Class1.bookid);
            xxx = Class1.cid[Class1.bookid-1];
            var c = Array<string>.Empty(xxx);
            for (int i = 0; i < xxx; i++)
            {
                c[i] = (i + 1).ToString();
            }
            var adapter2 = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerItem, c);
            adapter2.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            spinner2.Adapter = adapter2;
            Showbible();
            
        }
        private void Showbible()
        {
            int y1 = Class1.bookid;
            int y2 = Class1.chapid;

            //TextView tx = FindViewById<TextView>(global::corr_new.Resource.Id.textView3);
            //if(tnoren==1)
            //    tx.Text = Class1.bo[Class1.bookid - 1] + " " + Class1.chapid;
            //else
            //    tx.Text = Class1.boeng[Class1.bookid - 1] + " " + Class1.chapid;
            int y31 = 1;
            result.Clear();
            var query1 = from c in xelement.Descendants("BIBLEBOOK")
                         where (int)c.Attribute("bnumber") == y1
                         from d in c.Elements("CHAPTER")
                         where (int)d.Attribute("cnumber") == y2
                         from f in d.Elements("VERS")
                         select f;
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
                var sstart = "<html><head><style type=\"text/css\">@font-face {font-family: MyFont;src: url(\"file:///android_asset/font/Bamini.ttf\")}body {font-family: MyFont;text-align: justify; word-break:break-word;background-image:linear-gradient(to bottom right, white ,lightblue );}</style></head><body>";
                var send = "</body></html>";
                var myHtmlString1 = sstart + "<font size=\"" + Class1.otherfz + "\" color =\"" + Class1.ctextid1 + "\">" + myData + "</font>" + send;
                localWebView.ScrollTo(0, 0);
                localWebView.LoadDataWithBaseURL(null, myHtmlString1, "text/html", "UTF-8", null);
                
            }
            else
            {
                //     textView3.Text = "Invalid Input";
                myData = "Invalid Input";
                var text = "<html>" + "<body  style=\"text-align: justify;\">" + myData + "</body>  </ html > ";
                localWebView.LoadData(text, "text/html", "utf-8");
            }
            
            //   Toast.MakeText(this, "bible is called", ToastLength.Long).Show();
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