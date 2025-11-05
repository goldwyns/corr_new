using System;
using Android.App;
using Android.Content;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Android.OS;
using AndroidX.AppCompat.Widget;
using AndroidX.AppCompat.App;
using Android.Webkit;
using System.IO;
using AndroidX.Core.App;
using System.Xml.Linq;
using System.Linq;
using System.Text;
using tamilbible;
using AndroidX.DrawerLayout.Widget;
using Google.Android.Material.Navigation;

namespace corr_new
{
    [Activity(Label = "CSI-Kodambakkam", Icon = "@drawable/icon")]
    public class wordsearch2 : AppCompatActivity
    {
        DrawerLayout drawerLayout;
        //  Stream stream;
        public void callm()
        {
            WebView localWebView = FindViewById<WebView>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.webView1);
            localWebView.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            localWebView.Settings.DisplayZoomControls = true;
            localWebView.Settings.BuiltInZoomControls = true;

            StringBuilder result = new StringBuilder();
            result.Clear();
            int t = 1;
            int b1, b2;
            b1 = Class1.bookid;
            b2 = Class1.bookid2;
            //b2 = 35;
            if (b2 < b1)
                b2 = b1;
            //result = result.AppendLine("தேடிய வார்த்தை :" + Class1.sword + "<br>");
            XDocument doc = XDocument.Load(Assets.Open("bible.xml"));
            var query = from c in doc.Descendants("BIBLEBOOK")
                        where (int)c.Attribute("bnumber") >= b1 && (int)c.Attribute("bnumber") <= b2
                        from d in c.Elements("CHAPTER")
                        from e1 in d.Elements("VERS")
                        where e1.Value.Contains(Class1.sword)
                        select new
                        {
                            b2 = (int)c.Attribute("bnumber") - 1,
                            c2 = (int)d.Attribute("cnumber"),
                            vi = (int)e1.Attribute("vnumber"),
                            v2 = e1.Value
                        };
            if (query.Any())
            {
                foreach (var name in query)
                {
                    result = result.AppendLine(t.ToString());
                    result = result.AppendLine("<b><u>" + Class1.bo[name.b2]);
                    result = result.Append("<br>அதி: " + name.c2);
                    result = result.Append("   வசனம்: " + name.vi + "</b></u>");
                    result = result.AppendLine("<br>");
                    result = result.AppendLine(name.v2);
                    result = result.AppendLine("<br>");
                    result = result.AppendLine("<br>");
                    t = t + 1;
                }
                var sstart = "<html><head><style type=\"text/css\">@font-face {font-family: MyFont;src: url(\"file:///android_asset/font/Bamini.ttf\")}body {font-family: MyFont;text-align: justify;}</style></head><body>";
                var send = "</body></html>";
                var myHtmlString1 = sstart + "<font size=\"" + Class1.otherfz + "\" color =\"" + Class1.ctextid1 + "\">" + result + "</font>" + send;
                localWebView.LoadDataWithBaseURL(null, myHtmlString1, "text/html", "UTF-8", null);
            }
            else
            {
                var sstart = "<html><head><style type=\"text/css\">@font-face {font-family: MyFont;src: url(\"file:///android_asset/font/Bamini.ttf\")}body {font-family: MyFont;text-align: justify;}</style></head><body>";
                var send = "</body></html>";
                var myHtmlString1 = sstart + "<font size=\"" + Class1.otherfz + "\" color =\"" + Class1.ctextid1 + "\">" + result + "  கொடுத்த வார்த்தை புத்தகங்களில் இல்லை" + "</font>" + send;
                localWebView.LoadDataWithBaseURL(null, myHtmlString1, "text/html", "UTF-8", null);
            }
        }
        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);

            // Create UI
            SetContentView(_Microsoft.Android.Resource.Designer.ResourceConstant.Layout.item_list2);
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

            RelativeLayout ll7 = FindViewById<RelativeLayout>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.ite);
            ll7.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));

            TextView tx = FindViewById<TextView>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.tx);
            tx.Text = "தேடிய வார்த்தை" + Class1.sword;

            callm();
        }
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
    }
}