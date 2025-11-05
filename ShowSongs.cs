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
    public class Showpamalai : AppCompatActivity
    {
        WebView localWebView;
        TextView tx;
        DrawerLayout drawerLayout;
        StringBuilder result1 = new StringBuilder();
        StringBuilder result = new StringBuilder();
        GestureDetector _gestureDetector;
        GestureListener _gestureListener;
        XDocument xpamalai, xkeerthanai, xputheluchi, xmudivu, xmangalam, xenglish;
        string au, tt, ra1, ra2;

        public override bool OnCreateOptionsMenu(IMenu menu)
        {
            MenuInflater.Inflate(global::corr_new.Resource.Menu.home, menu);
            return base.OnCreateOptionsMenu(menu);
        }
        public override bool OnOptionsItemSelected(IMenuItem item)
        {

            string x = item.ToString();
            //Toast.MakeText(this, "Top ActionBar pressed: " + item.ToString(), ToastLength.Short).Show();
            if (x == "Home")
            {
                StartActivity(typeof(Oldlayout));
            }
            if (x == "+")
            {
                Class1.fz = Class1.fz + 1;
                StartActivity(typeof(Showpamalai));
            }
            if (x == "-")
            {
                Class1.fz = Class1.fz - 1;
                StartActivity(typeof(Showpamalai));
            }
            if (x == "Prev")
            {
                Prevpamalai();
            }
            if (x == "Next")
            {
                Nextpamalai();
            }

            return base.OnOptionsItemSelected(item);
        }

        void Prevpamalai()
        {
            int y1 = Convert.ToInt16(Class1.song);
            y1 = y1 - 1;
            if (y1 == 0 && (Class1.queryid == 1 || Class1.queryid == 7))
            {
                Class1.song = "410";
            }
            else if (y1 == 0 && (Class1.queryid == 2 || Class1.queryid == 8))
            {
                Class1.song = "335";
            }
            else if (y1 == 335 && (Class1.queryid == 3 || Class1.queryid == 9))
            {
                Class1.song = "448";
            }
            else if (y1 == 0 && (Class1.queryid == 4 || Class1.queryid == 10))
            {
                Class1.song = "7";
            }
            else if (y1 == 0 && (Class1.queryid == 5 || Class1.queryid == 11))
            {
                Class1.song = "4";
            }
            else if (y1 == 0 && (Class1.queryid == 6 || Class1.queryid == 12))
            {
                Class1.song = "10";
            }
            else
                Class1.song = y1.ToString();
            Showpamalaifun();

        }
        void Nextpamalai()
        {
            int y1 = Convert.ToInt16(Class1.song);
            y1 = y1 + 1;
                if (y1 == 411 && (Class1.queryid == 1 || Class1.queryid == 7))
                {
                    Class1.song = "1";
                }
                else if (y1 == 336 && (Class1.queryid == 2 || Class1.queryid == 8))
                {
                    Class1.song = "1";
                }
                else if (y1 == 449 && (Class1.queryid == 3 || Class1.queryid == 9))
                {
                    Class1.song = "1";
                }
                else if (y1 == 8 && (Class1.queryid == 4 || Class1.queryid == 10))
                {
                    Class1.song = "1";
                }
                else if (y1 == 5 && (Class1.queryid == 5 || Class1.queryid == 11))
                {
                    Class1.song = "1";
                }
                else if (y1 == 11 && (Class1.queryid == 6 || Class1.queryid == 12))
                {
                    Class1.song = "1";
                }
                else
                    Class1.song = y1.ToString();
            //StartActivity(typeof(showpamalai));
            Showpamalaifun();
        }
        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);

            // Create UI
            SetContentView(global::corr_new.Resource.Layout.songdisplay);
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

            tx = FindViewById<TextView>(global::corr_new.Resource.Id.tx);
            localWebView = FindViewById<WebView>(global::corr_new.Resource.Id.webView1);
            localWebView.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
           // localWebView.Settings.DisplayZoomControls = true;
            localWebView.Settings.BuiltInZoomControls = true;

            xpamalai = XDocument.Load(Assets.Open("CLSPAMALAI.xml"));
            xkeerthanai = XDocument.Load(Assets.Open("CLSKEER.xml"));
            xputheluchi = XDocument.Load(Assets.Open("CLSPUTH.xml"));
            xmangalam = XDocument.Load(Assets.Open("mangalam.xml"));
            xmudivu = XDocument.Load(Assets.Open("mudivu.xml"));
            xenglish = XDocument.Load(Assets.Open("Englishsongs.xml"));


            // Create your application here
            _gestureListener = new GestureListener();
            _gestureListener.LeftEvent += GestureRight;
            _gestureListener.RightEvent += GestureLeft;
            
            Showpamalaifun();    
        }
        void GestureLeft()
        {
            //Toast.MakeText(this, "Gesture Left", ToastLength.Short).Show();
            Prevpamalai();
        }
        void GestureRight()
        {
            //Toast.MakeText(this, "Gesture Right", ToastLength.Short).Show();
            Nextpamalai();
        }
        public override bool DispatchTouchEvent(MotionEvent ev)
        {
            _gestureDetector.OnTouchEvent(ev);
            return base.DispatchTouchEvent(ev);
        }
        private void Showpamalaifun()
        {
            result.Clear();
            localWebView.ScrollTo(0, 0);
            int y1 = Convert.ToInt16(Class1.song);
            Class1.song = y1.ToString();

            if (Class1.queryid == 1)
            {
                var query1 = from c in xpamalai.Descendants("BIBLEBOOK")
                             from d in c.Elements("LETTER")
                             from e in d.Elements("VERS")
                             where (int)e.Element("SID") == y1
                             select new
                             {
                                 b2 = (string)e.Element("SID"),
                                 c2 = (string)e.Element("SONG"),
                                 a = (string)e.Element("TITLE"),
                                 b = (string)e.Element("RA1"),
                                 c = (string)e.Element("RA2"),
                                 d = (string)e.Element("AUTHOR"),
                             };
                foreach (var name in query1)
                {
                    tx.Text = "பாமாலை எண் :" + name.b2;
                    tt = name.a;
                    ra1 = name.b;
                    ra2 = name.c;
                    au = name.d;
                    result = result.AppendLine(name.c2);
                }
            }
            else if (Class1.queryid == 2)
            {
                var query2 = from c in xkeerthanai.Descendants("BIBLEBOOK")
                             from d in c.Elements("LETTER")
                             from e in d.Elements("VERS")
                             where (int)e.Element("SID") == y1
                             select new
                             {
                                 b2 = (string)e.Element("SID"),
                                 c2 = (string)e.Element("SONG"),
                                 a = (string)e.Element("TITLE"),
                                 b = (string)e.Element("RA1"),
                                 c = (string)e.Element("RA2"),
                                 d = (string)e.Element("AUTHOR"),
                             };
                foreach (var name in query2)
                {
                    tx.Text = "கீர்த்தனை எண் :" + name.b2;
                    tt = name.a;
                    ra1 = name.b;
                    ra2 = name.c;
                    au = name.d;
                    result = result.AppendLine(name.c2);
                }
            }
            else if (Class1.queryid == 3)
            {
                var query3 = from c in xputheluchi.Descendants("BIBLEBOOK")
                             from d in c.Elements("LETTER")
                             from e in d.Elements("VERS")
                             where (int)e.Element("SID") == y1
                             select new
                             {
                                 b2 = (string)e.Element("SID"),
                                 c2 = (string)e.Element("SONG"),
                                 a = (string)e.Element("TITLE"),
                                 b = (string)e.Element("RA1"),
                                 c = (string)e.Element("RA2"),
                                 d = (string)e.Element("AUTHOR"),
                             };
            //   var cnt = query3.Count();
                foreach (var name in query3)
                {
                    tx.Text = "புத்தெழுச்சி எண் :" + name.b2;
                    tt = name.a;
                    ra1 = name.b;
                    ra2 = name.c;
                    au = name.d;
                    result = result.AppendLine(name.c2);
                }
            }
            else if (Class1.queryid == 4)
            {
                var query4 = from c in xmangalam.Descendants("BIBLEBOOK")
                             from d in c.Elements("LETTER")
                             from e in d.Elements("VERS")
                             where (int)e.Element("SID") == y1
                             select new
                             {
                                 b2 = (string)e.Element("SID"),
                                 c2 = (string)e.Element("SONG"),
                                 a = (string)e.Element("TITLE"),
                                 b = (string)e.Element("RA1"),
                                 c = (string)e.Element("RA2"),
                                 d = (string)e.Element("AUTHOR"),
                             };
                foreach (var name in query4)
                {
                    tx.Text = "மங்கள எண் :" + name.b2;
                    tt = name.a;
                    ra1 = name.b;
                    ra2 = name.c;
                    au = name.d;
                    result = result.AppendLine(name.c2);
                }
            }
            else if (Class1.queryid == 5)
            {
                var query5 = from c in xmudivu.Descendants("BIBLEBOOK")
                             from d in c.Elements("LETTER")
                             from e in d.Elements("VERS")
                             where (int)e.Element("SID") == y1
                             select new
                             {
                                 b2 = (string)e.Element("SID"),
                                 c2 = (string)e.Element("SONG"),
                                 a = (string)e.Element("TITLE"),
                                 b = (string)e.Element("RA1"),
                                 c = (string)e.Element("RA2"),
                                 d = (string)e.Element("AUTHOR"),
                             };
                foreach (var name in query5)
                {
                    tx.Text = "முடிவுபாடல் :" + name.b2;
                    tt = name.a;
                    ra1 = name.b;
                    ra2 = name.c;
                    au = name.d;
                    result = result.AppendLine(name.c2);
                }
            }
            else if (Class1.queryid == 6)
            {
                var query6 = from c in xenglish.Descendants("BIBLEBOOK")
                             from d in c.Elements("LETTER")
                             from e in d.Elements("VERS")
                             where (int)e.Element("SID") == y1
                             select new
                             {
                                 b2 = (string)e.Element("SID"),
                                 c2 = (string)e.Element("SONG"),
                                 a = (string)e.Element("TITLE"),
                                 b = (string)e.Element("RA1"),
                                 c = (string)e.Element("RA2"),
                                 d = (string)e.Element("AUTHOR"),
                             };
                foreach (var name in query6)
                {
                    tx.Text = "GOLDEN BELLS :" + name.b2;
                    tt = name.a;
                    ra1 = name.b;
                    ra2 = name.c;
                    au = name.d;
                    result = result.AppendLine(name.c2);
                }
            }
            else if (Class1.queryid == 7)
            {
                var query7 = from c in xpamalai.Descendants("BIBLEBOOK")
                             from d in c.Elements("LETTER")
                             from e in d.Elements("VERS")
                             where (int)e.Element("SID") == y1
                             select new
                             {
                                 b2 = (string)e.Element("SID"),
                                 c2 = (string)e.Element("SONG"),
                                 a = (string)e.Element("TITLE"),
                                 b = (string)e.Element("RA1"),
                                 c = (string)e.Element("RA2"),
                                 d = (string)e.Element("AUTHOR"),
                             };
                foreach (var name in query7)
                {
                    tx.Text = "பாமாலை எண் :" + name.b2;
                    tt = name.a;
                    ra1 = name.b;
                    ra2 = name.c;
                    au = name.d;
                    result = result.AppendLine(name.c2);
                }
            }
            else if (Class1.queryid == 8)
            {
                var query8 = from c in xkeerthanai.Descendants("BIBLEBOOK")
                             from d in c.Elements("LETTER")
                             from e in d.Elements("VERS")
                             where (int)e.Element("SID") == y1
                             select new
                             {
                                 b2 = (string)e.Element("SID"),
                                 c2 = (string)e.Element("SONG"),
                                 a = (string)e.Element("TITLE"),
                                 b = (string)e.Element("RA1"),
                                 c = (string)e.Element("RA2"),
                                 d = (string)e.Element("AUTHOR"),
                             };
                foreach (var name in query8)
                {
                    tx.Text = "கீர்த்தனை எண் :" + name.b2;
                    tt = name.a;
                    ra1 = name.b;
                    ra2 = name.c;
                    au = name.d;
                    result = result.AppendLine(name.c2);
                }
            }
            else if (Class1.queryid == 9)
            {
                var query9 = from c in xputheluchi.Descendants("BIBLEBOOK")
                             from d in c.Elements("LETTER")
                             from e in d.Elements("VERS")
                             where (int)e.Element("SID") == y1
                             select new
                             {
                                 b2 = (string)e.Element("SID"),
                                 c2 = (string)e.Element("SONG"),
                                 a = (string)e.Element("TITLE"),
                                 b = (string)e.Element("RA1"),
                                 c = (string)e.Element("RA2"),
                                 d = (string)e.Element("AUTHOR"),
                             };
                foreach (var name in query9)
                {
                    tx.Text = "புத்தெழுச்சி எண் :" + name.b2;
                    tt = name.a;
                    ra1 = name.b;
                    ra2 = name.c;
                    au = name.d;
                    result = result.AppendLine(name.c2);
                }
            }
            else if (Class1.queryid == 10)
            {
                var query10 = from c in xmangalam.Descendants("BIBLEBOOK")
                              from d in c.Elements("LETTER")
                              from e in d.Elements("VERS")
                              where (int)e.Element("SID") == y1
                              select new
                              {
                                  b2 = (string)e.Element("SID"),
                                  c2 = (string)e.Element("SONG"),
                                  a = (string)e.Element("TITLE"),
                                  b = (string)e.Element("RA1"),
                                  c = (string)e.Element("RA2"),
                                  d = (string)e.Element("AUTHOR"),
                              };
                foreach (var name in query10)
                {
                    tx.Text = "மங்கள எண் :" + name.b2;
                    tt = name.a;
                    ra1 = name.b;
                    ra2 = name.c;
                    au = name.d;
                    result = result.AppendLine(name.c2);
                }
            }
            else if (Class1.queryid == 11)
            {
                var query11 = from c in xmudivu.Descendants("BIBLEBOOK")
                              from d in c.Elements("LETTER")
                              from e in d.Elements("VERS")
                              where (int)e.Element("SID") == y1
                              select new
                              {
                                  b2 = (string)e.Element("SID"),
                                  c2 = (string)e.Element("SONG"),
                                  a = (string)e.Element("TITLE"),
                                  b = (string)e.Element("RA1"),
                                  c = (string)e.Element("RA2"),
                                  d = (string)e.Element("AUTHOR"),
                              };
                foreach (var name in query11)
                {
                    tx.Text = "முடிவுபாடல் :" + name.b2;
                    tt = name.a;
                    ra1 = name.b;
                    ra2 = name.c;
                    au = name.d;
                    result = result.AppendLine(name.c2);
                }
            }
            else if (Class1.queryid == 12)
            {
                var query12 = from c in xenglish.Descendants("BIBLEBOOK")
                              from d in c.Elements("LETTER")
                              from e in d.Elements("VERS")
                              where (int)e.Element("SID") == y1
                              select new
                              {
                                  b2 = (string)e.Element("SID"),
                                  c2 = (string)e.Element("SONG"),
                                  a = (string)e.Element("TITLE"),
                                  b = (string)e.Element("RA1"),
                                  c = (string)e.Element("RA2"),
                                  d = (string)e.Element("AUTHOR"),
                              };
                foreach (var name in query12)
                {
                    tx.Text = "முடிவுபாடல் :" + name.b2;
                    tt = name.a;
                    ra1 = name.b;
                    ra2 = name.c;
                    au = name.d;
                    result = result.AppendLine(name.c2);
                }
            }
            result1.Clear();
                        
            if (tt != "NA")
            {
                var local_string1 = "<p class=\"tt\">" + tt + "</p>";
                result1 = result1.Append(local_string1);
            }
            if (ra1!="NA")
            { 
                var local_string2 = "<p class=\"ra1\">" + ra1 + "</p>";
                result1 = result1.Append(local_string2);
            }
            if (ra2 != "NA")
            {
                var local_string3 = "<p class=\"ra2\">" + ra2 + "</p>";
                result1 = result1.Append(local_string3);
            }
            if (au != "NA")
            {
                var authro = Convert.ToInt16(au)-1;
                var local_string4 = "<p class=\"au\">" + Class1.authorid[authro] + "</p>";
                result1 = result1.Append(local_string4);
            }

            var sstart = "<html><head><style type=\"text/css\">@font-face {font-family: MyFont;src: url(\"file:///android_asset/font/Bamini.ttf\")}body {font-family: MyFont;text-align: justify;background-image:linear-gradient(to bottom right, white ,lightblue );} p.tt{background-color:#FC4A1A;text-align:center;color:black;} p.ra1{background-color:#4ABDAC;text-align:center;color:white;} p.ra2{background-color:#F7B733;text-align:center;color:black;} p.au{background-color:#E37222;text-align:right;color:white;}</style></head><body>";
            var send = "</body></html>";
            var myHtmlString1 = sstart + "<font size=\"" + Class1.otherfz + "\" color =\"" + Class1.ctextid1 + "\">" + result + result1 + "</font>" + send;
            localWebView.LoadDataWithBaseURL(null, myHtmlString1, "text/html", "UTF-8", null);
            
            _gestureDetector = new GestureDetector(this, _gestureListener);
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