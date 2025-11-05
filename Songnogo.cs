using System;
using Android.App;
using Android.Content;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Android.OS;
using AndroidX.AppCompat.Widget;
using AndroidX.AppCompat.App;
using Google.Android.Material.Navigation;
using Android.Webkit;
using System.IO;
using AndroidX.Core.App;
using System.Collections.ObjectModel;
using System.Text;
using System.Xml.Linq;
using System.Linq;
using tamilbible;
using AndroidX.DrawerLayout.Widget;

namespace corr_new
{
    [Activity(Label = "CSI-Kodambakkam", Icon = "@drawable/icon")]
    public class Songnogo : AppCompatActivity
    {
        DrawerLayout drawerLayout;
        StringBuilder result = new StringBuilder();
        private WebView localWebView;
        public float webw, _viewX;
        XDocument xelement;
        public int id_book;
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
            SetContentView(_Microsoft.Android.Resource.Designer.ResourceConstant.Layout.apksongs);
            RelativeLayout ll4 = FindViewById<RelativeLayout>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.mail);
            ll4.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));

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

            TextView tx = FindViewById<TextView>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.textview);
            tx.Text = "பாடல்கள்";

            EditText songno = FindViewById<EditText>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.songno);
            Button btnSearch = FindViewById<Button>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.btnSearch);
            // Create your application here
            result.Clear();
            localWebView = FindViewById<WebView>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.webView1);
            localWebView.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            localWebView.Settings.DisplayZoomControls = true;
            localWebView.Settings.BuiltInZoomControls = true;

            xelement = XDocument.Load(Assets.Open("CLSPAMALAI.xml"));

            Spinner spinner = FindViewById<Spinner>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.spinner1);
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
                if (string.IsNullOrEmpty(songno.Text))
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