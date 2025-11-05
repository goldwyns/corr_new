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
using AndroidX.AppCompat.Widget;
using Google.Android.Material.Navigation;
using Android.Webkit;
using tamilbible;
using AndroidX.DrawerLayout.Widget;

namespace corr_new
{
    [Activity(Label = "CSI-Kodambakkam")]
    public class Versego : AppCompatActivity
    {
        DrawerLayout drawerLayout;
        StringBuilder Result = new StringBuilder();
        void NavigationView_NavigationItemSelected(object sender, NavigationView.NavigationItemSelectedEventArgs e)
        {
            switch (e.MenuItem.ItemId)
            {
                case _Microsoft.Android.Resource.Designer.ResourceConstant.Id.nav_bible:
                    // fragment = Fragment1.NewInstance();
                    StartActivity(typeof(Mainbilenew));
                    break;
                case _Microsoft.Android.Resource.Designer.ResourceConstant.Id.nav_messages:
                    //fragment = Fragment2.NewInstance();
                    StartActivity(typeof(MainSongnewnew));
                    break;
                case _Microsoft.Android.Resource.Designer.ResourceConstant.Id.nav_friends:
                    StartActivity(typeof(MainAaranew));
                    break;
                case _Microsoft.Android.Resource.Designer.ResourceConstant.Id.nav_others1:
                    StartActivity(typeof(Settings));
                    // React on 'Discussion' selection
                    break;
                case _Microsoft.Android.Resource.Designer.ResourceConstant.Id.Contact:
                    Class1.aara = 49;
                    StartActivity(typeof(webview));
                    break;
            }
            drawerLayout.CloseDrawers();
        }

        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);
            SetContentView(_Microsoft.Android.Resource.Designer.ResourceConstant.Layout.versego);

            drawerLayout = FindViewById<DrawerLayout>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.drawer_layout);

            // Init toolbar
            var toolbar = FindViewById<AndroidX.AppCompat.Widget.Toolbar>(global::corr_new.Resource.Id.toolbar);
            SetSupportActionBar(toolbar);

            // Attach item selected handler to navigation view
            var navigationView = FindViewById<NavigationView>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.nav_view);
            navigationView.NavigationItemSelected += NavigationView_NavigationItemSelected;

            // Create ActionBarDrawerToggle button and add it to the toolbar
            var drawerToggle = new ActionBarDrawerToggle(this, drawerLayout, toolbar, _Microsoft.Android.Resource.Designer.ResourceConstant.String.open_drawer, _Microsoft.Android.Resource.Designer.ResourceConstant.String.close_drawer);
            drawerLayout.AddDrawerListener(drawerToggle);
            drawerToggle.SyncState();

            TextView tx = FindViewById<TextView>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.tx);
            TextView tx1 = FindViewById<TextView>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.textView1);
            TextView tx2 = FindViewById<TextView>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.textView3);
            //TextView tx3 = FindViewById<TextView>(global::corr_new.Resource.Id.thead);
            tx.Text = "புத்தகம்";
            tx1.Text = "அதிகாரம்";
            tx2.Text = "வசனம்";
            //tx3.Text = "வசனம் வாசிக்க";
            RelativeLayout ll7 = FindViewById<RelativeLayout>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.vsgo);
            ll7.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            var ccc = Array<string>.Empty(66);
            for (int i = 0; i <= 65; i++)
            {
                ccc[i] = Class1.bo[i];
            }
            Spinner spinner = FindViewById<Spinner>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.spinner1);
            //spinner.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));

            EditText versegochap = FindViewById<EditText>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.editText1);
            EditText versegoverse = FindViewById<EditText>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.editText2);
            Button versego = FindViewById<Button>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.versego);
            //Button versego1 = FindViewById<Button>(global::corr_new.Resource.Id.versego1);
            TableLayout t1 = FindViewById<TableLayout>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.vr1);
            t1.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            var adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerItem, ccc);
            adapter.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            spinner.Adapter = adapter;
            spinner.ItemSelected += new EventHandler<AdapterView.ItemSelectedEventArgs>(Spinner_ItemSelected);
            WebView localWebView = FindViewById<WebView>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.webView1);
            localWebView.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            localWebView.Settings.DisplayZoomControls = true;
            localWebView.Settings.BuiltInZoomControls = true;
            int y1, y2, y3;

            XDocument xelement = XDocument.Load(Assets.Open("bible.xml"));
            versego.Click += delegate
            {
                Result.Clear();
                if (string.IsNullOrEmpty(versegochap.Text))
                    Class1.chapid = 1;
                else
                    Class1.chapid = Convert.ToInt16(versegochap.Text);

                if (string.IsNullOrEmpty(versegoverse.Text))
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
                if (query1.Any())
                {
                    foreach (string name in query1)
                    {
                        Result = Result.AppendLine(name.ToString());
                    }
                }
                else
                {
                    Result = Result.AppendLine("சரியான அதிகாரம் அல்லது வசன எண்ணை உள்ளீடவும்");
                }
                var sstart = "<html><head><style type=\"text/css\">@font-face {font-family: MyFont;src: url(\"file:///android_asset/font/Bamini.ttf\")}body {font-family: MyFont;text-align: justify;}</style></head><body>";
                var send = "</body></html>";
                var myHtmlString1 = sstart + "<font size=\"" + Class1.otherfz + "\" color =\"" + Class1.ctextid1 + "\">" + Result + "</font>" + send;
                localWebView.LoadDataWithBaseURL(null, myHtmlString1, "text/html", "UTF-8", null);
            };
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
                    //Class1.chapid = Class1.cid[i];
                }
            }
            // Toast.MakeText(this,t.ToString(), ToastLength.Long).Show();
        }
    }
}