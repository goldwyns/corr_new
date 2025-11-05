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
using System.Xml.Linq;
using System.Linq;
using tamilbible;
using AndroidX.DrawerLayout.Widget;

namespace corr_new
{
    [Activity(Label = "CSI-Kodambakkam", Icon = "@drawable/icon")]
    public class SongList : AppCompatActivity
    {
        DrawerLayout drawerLayout;
        XDocument xpamalai, xkeerthanai, xputheluchi, xmudivu, xmangalam, xenglish;
        //int ddd1[]; 
        ListView mainList;
        public int i = 0, soi = 1;
        string[] fff1 = Array<string>.Empty(410);
        string[] fff2 = Array<string>.Empty(335);
        string[] fff3 = Array<string>.Empty(113);
        string[] fff4 = Array<string>.Empty(7);
        string[] fff5 = Array<string>.Empty(4);
        string[] fff6 = Array<string>.Empty(738);
        string[] fff7 = Array<string>.Empty(410);
        string[] fff8 = Array<string>.Empty(335);
        string[] fff9 = Array<string>.Empty(113);
        string[] fff10 = Array<string>.Empty(7);
        string[] fff11 = Array<string>.Empty(4);
        string[] fff12 = Array<string>.Empty(738);

        public override bool OnCreateOptionsMenu(IMenu menu)
        {
            MenuInflater.Inflate(_Microsoft.Android.Resource.Designer.ResourceConstant.Menu.homesong, menu);
            return base.OnCreateOptionsMenu(menu);
        }
        public override bool OnOptionsItemSelected(IMenuItem item)
        {
            //   Toast.MakeText(this, "Top ActionBar pressed: " + item.ItemId.ToString(), ToastLength.Short).Show();
            string x = item.ToString();
            if (x == "OTT")
            {
                if (Class1.queryid == 1)
                    Class1.queryid = 7;
                else if (Class1.queryid == 2)
                    Class1.queryid = 8;
                else if (Class1.queryid == 3)
                    Class1.queryid = 9;
                else if (Class1.queryid == 4)
                    Class1.queryid = 10;
                else if (Class1.queryid == 5)
                    Class1.queryid = 11;
                else if (Class1.queryid == 6)
                    Class1.queryid = 12;

                ShowList();
            }
            else
            {
                if (Class1.queryid == 7)
                    Class1.queryid = 1;
                else if (Class1.queryid == 8)
                    Class1.queryid = 2;
                else if (Class1.queryid == 9)
                    Class1.queryid = 3;
                else if (Class1.queryid == 10)
                    Class1.queryid = 4;
                else if (Class1.queryid == 11)
                    Class1.queryid = 5;
                else if (Class1.queryid == 12)
                    Class1.queryid = 6;
                ShowList();
            }

            return base.OnOptionsItemSelected(item);
        }
        public void ShowList()
        {

            switch (Class1.queryid)
            {
                case 1:
                    mainList.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleListItem1, fff1);
                    break;
                case 2:
                    mainList.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleListItem1, fff2);
                    break;
                case 3:
                    mainList.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleListItem1, fff3);
                    break;
                case 4:
                    mainList.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleListItem1, fff4);
                    break;
                case 5:
                    mainList.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleListItem1, fff5);
                    break;
                case 6:
                    mainList.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleListItem1, fff6);
                    break;
                case 7:
                    mainList.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleListItem1, fff7);
                    break;
                case 8:
                    mainList.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleListItem1, fff8);
                    break;
                case 9:
                    mainList.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleListItem1, fff9);
                    break;
                case 10:
                    mainList.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleListItem1, fff10);
                    break;
                case 11:
                    mainList.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleListItem1, fff11);
                    break;
                case 12:
                    mainList.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleListItem1, fff12);
                    break;
                default:
                    mainList.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleListItem1, fff1);
                    break;
            }
            // Create your application here
        }
        private void Spinner_ItemSelected(object sender, AdapterView.ItemSelectedEventArgs e)
        {
            Spinner spinner = (Spinner)sender;
            // string toast = string.Format("தேர்வு செய்த புத்தகம்", spinner.GetItemAtPosition(e.Position));
            var t = spinner.GetItemAtPosition(e.Position);

            if (t.ToString() == "பாமாலைகள்")
            {

                if (soi == 1)
                    Class1.queryid = 1;
                else
                    Class1.queryid = 7;
                ShowList();
            }
            else if (t.ToString() == "கீர்த்தனைகள்")
            {
                if (soi == 1)
                    Class1.queryid = 2;
                else
                    Class1.queryid = 8;
                ShowList();
            }
            else if (t.ToString() == "புத்தெழுச்சி")
            {
                if (soi == 1)
                    Class1.queryid = 3;
                else
                    Class1.queryid = 9;
                ShowList();
            }
            else if (t.ToString() == "மங்களகவி")
            {
                if (soi == 1)
                    Class1.queryid = 4;
                else
                    Class1.queryid = 10;
                ShowList();
            }
            else if (t.ToString() == "முடிவுகவி")
            {
                if (soi == 1)
                    Class1.queryid = 5;
                else
                    Class1.queryid = 11;
                ShowList();
            }
            else if (t.ToString() == "English")
            {
                if (soi == 1)
                    Class1.queryid = 6;
                else
                    Class1.queryid = 12;
                ShowList();
            }
            else
            {
                if (soi == 1)
                    Class1.queryid = 1;
                else
                    Class1.queryid = 7;
                ShowList();
            }

        }
        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);

            // Create UI
            SetContentView(_Microsoft.Android.Resource.Designer.ResourceConstant.Layout.Songlist);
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

            //  RelativeLayout ll7 = FindViewById<RelativeLayout>(global::corr_new.Resource.Id.lm1);
            //   ll7.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));

            //TextView tx = FindViewById<TextView>(global::corr_new.Resource.Id.tx);
            //tx.Text = "பாமாலைகள்";

            Spinner spinner = FindViewById<Spinner>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.spinner1);
            //spinner.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            var ccc = Array<string>.Empty(6);
            ccc[0] = "பாமாலைகள்";
            ccc[1] = "கீர்த்தனைகள்";
            ccc[2] = "புத்தெழுச்சி";
            ccc[3] = "மங்களகவி";
            ccc[4] = "முடிவுகவி";
            ccc[5] = "English";
            var adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerItem, ccc);
            adapter.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            spinner.Adapter = adapter;

            xpamalai = XDocument.Load(Assets.Open("CLSPAMALAI.xml"));
            xkeerthanai = XDocument.Load(Assets.Open("CLSKEER.xml"));
            xputheluchi = XDocument.Load(Assets.Open("CLSPUTH.xml"));
            xmangalam = XDocument.Load(Assets.Open("mangalam.xml"));
            xmudivu = XDocument.Load(Assets.Open("mudivu.xml"));
            xenglish = XDocument.Load(Assets.Open("Englishsongs.xml"));

            mainList = (ListView)FindViewById<ListView>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.keerthanailist);
            i = 0;
            var query1 = from c in xpamalai.Descendants("BIBLEBOOK")
                         from d in c.Elements("LETTER")
                         from e in d.Elements("VERS")
                         orderby (string)e.Element("AID") ascending
                         select new
                         {
                             b2 = (string)e.Element("SID"),
                             c2 = (string)e.Element("DISP"),
                         };
            foreach (var name in query1)
            {
                fff1[i] = name.b2 + " " + name.c2;
                i++;
            }

            i = 0;
            var query2 = from c in xkeerthanai.Descendants("BIBLEBOOK")
                         from d in c.Elements("LETTER")
                         from e in d.Elements("VERS")
                         orderby (string)e.Element("AID") ascending
                         select new
                         {
                             b2 = (string)e.Element("SID"),
                             c2 = (string)e.Element("DISP"),
                         };
            foreach (var name in query2)
            {
                fff2[i] = name.b2 + " " + name.c2;
                i++;
            }
            i = 0;
            var query3 = from c in xputheluchi.Descendants("BIBLEBOOK")
                         from d in c.Elements("LETTER")
                         from e in d.Elements("VERS")
                         orderby (string)e.Element("AID") ascending
                         select new
                         {
                             b2 = (string)e.Element("SID"),
                             c2 = (string)e.Element("DISP"),
                         };
            var cnt = query3.Count();
            foreach (var name in query3)
            {
                fff3[i] = name.b2 + name.c2;
                i++;
            }
            i = 0;
            var query4 = from c in xmangalam.Descendants("BIBLEBOOK")
                         from d in c.Elements("LETTER")
                         from e in d.Elements("VERS")
                         orderby (string)e.Element("AID") ascending
                         select new
                         {
                             b2 = (string)e.Element("SID"),
                             c2 = (string)e.Element("DISP"),
                         };
            foreach (var name in query4)
            {
                fff4[i] = name.b2.ToString() + name.c2.ToString();
                i++;
            }
            i = 0;
            var query5 = from c in xmudivu.Descendants("BIBLEBOOK")
                         from d in c.Elements("LETTER")
                         from e in d.Elements("VERS")
                         orderby (string)e.Element("AID") ascending
                         select new
                         {
                             b2 = (string)e.Element("SID"),
                             c2 = (string)e.Element("DISP"),
                         };
            foreach (var name in query5)
            {
                fff5[i] = name.b2.ToString() + name.c2.ToString();
                i++;
            }
            i = 0;
            var query6 = from c in xenglish.Descendants("BIBLEBOOK")
                         from d in c.Elements("LETTER")
                         from e in d.Elements("VERS")
                         orderby (string)e.Element("DISP") ascending
                         select new
                         {
                             b2 = (string)e.Element("SID"),
                             c2 = (string)e.Element("DISP"),
                         };
            foreach (var name in query6)
            {
                fff6[i] = name.b2.ToString() + name.c2.ToString();
                i++;
            }
            i = 0;
            var query7 = from c in xpamalai.Descendants("BIBLEBOOK")
                         from d in c.Elements("LETTER")
                         from e in d.Elements("VERS")
                         orderby (string)e.Element("SID") ascending
                         select new
                         {
                             b2 = (string)e.Element("SID"),
                             c2 = (string)e.Element("DISP"),
                         };
            foreach (var name in query7)
            {
                fff7[i] = name.b2 + name.c2;
                i++;
            }

            i = 0;
            var query8 = from c in xkeerthanai.Descendants("BIBLEBOOK")
                         from d in c.Elements("LETTER")
                         from e in d.Elements("VERS")
                         orderby (string)e.Element("SID") ascending
                         select new
                         {
                             b2 = (string)e.Element("SID"),
                             c2 = (string)e.Element("DISP"),
                         };
            foreach (var name in query8)
            {
                fff8[i] = name.b2 + name.c2;
                i++;
            }
            i = 0;
            var query9 = from c in xputheluchi.Descendants("BIBLEBOOK")
                         from d in c.Elements("LETTER")
                         from e in d.Elements("VERS")
                         orderby (string)e.Element("SID") ascending
                         select new
                         {
                             b2 = (string)e.Element("SID"),
                             c2 = (string)e.Element("DISP"),
                         };
            foreach (var name in query9)
            {
                fff9[i] = name.b2 + name.c2;
                i++;
            }
            i = 0;
            var query10 = from c in xmangalam.Descendants("BIBLEBOOK")
                          from d in c.Elements("LETTER")
                          from e in d.Elements("VERS")
                          orderby (string)e.Element("AID") ascending
                          select new
                          {
                              b2 = (string)e.Element("SID"),
                              c2 = (string)e.Element("DISP"),
                          };
            foreach (var name in query10)
            {
                fff10[i] = name.b2.ToString() + name.c2.ToString();
                i++;
            }
            i = 0;
            var query11 = from c in xmudivu.Descendants("BIBLEBOOK")
                          from d in c.Elements("LETTER")
                          from e in d.Elements("VERS")
                          orderby (string)e.Element("AID") ascending
                          select new
                          {
                              b2 = (string)e.Element("SID"),
                              c2 = (string)e.Element("DISP"),
                          };
            foreach (var name in query11)
            {
                fff11[i] = name.b2.ToString() + name.c2.ToString();
                i++;
            }
            i = 0;
            var query12 = from c in xenglish.Descendants("BIBLEBOOK")
                          from d in c.Elements("LETTER")
                          from e in d.Elements("VERS")
                          orderby (string)e.Element("SID") ascending
                          select new
                          {
                              b2 = (string)e.Element("SID"),
                              c2 = (string)e.Element("DISP"),
                          };
            foreach (var name in query12)
            {
                fff12[i] = name.b2.ToString() + name.c2.ToString();
                i++;
            }

            spinner.ItemSelected += new EventHandler<AdapterView.ItemSelectedEventArgs>(Spinner_ItemSelected);

            mainList.ItemClick += (s, e) =>
            {
                string x;
                switch (Class1.queryid)
                {
                    case 1:
                        var t1 = fff1[e.Position];
                        x = t1.ToString();
                        break;
                    case 2:
                        var t2 = fff2[e.Position];
                        x = t2.ToString();
                        break;
                    case 3:
                        var t3 = fff3[e.Position];
                        x = t3.ToString();
                        break;
                    case 4:
                        var t4 = fff4[e.Position];
                        x = t4.ToString();
                        break;
                    case 5:
                        var t5 = fff5[e.Position];
                        x = t5.ToString();
                        break;
                    case 6:
                        var t6 = fff6[e.Position];
                        x = t6.ToString();
                        break;
                    case 7:
                        var t7 = fff7[e.Position];
                        x = t7.ToString();
                        break;
                    case 8:
                        var t8 = fff8[e.Position];
                        x = t8.ToString();
                        break;
                    case 9:
                        var t9 = fff9[e.Position];
                        x = t9.ToString();
                        break;
                    case 10:
                        var t10 = fff10[e.Position];
                        x = t10.ToString();
                        break;
                    case 11:
                        var t11 = fff11[e.Position];
                        x = t11.ToString();
                        break;
                    case 12:
                        var t12 = fff12[e.Position];
                        x = t12.ToString();
                        break;
                    default:
                        var t13 = fff1[e.Position];
                        x = t13.ToString();
                        break;
                }
                string SubString = x.Substring(0, 3);
                Class1.song = SubString;
                StartActivity(typeof(Showpamalai));
            };
            //ShowList();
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