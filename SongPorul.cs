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
using System.Collections.Generic;
using tamilbible;
using AndroidX.DrawerLayout.Widget;

namespace corr_new
{
    [Activity(Label = "CSI-Kodambakkam", Icon = "@drawable/icon")]
    public class SongPorul : AppCompatActivity
    {
        DrawerLayout drawerLayout;
        XDocument xkeerthanai, xputheluchi, xpamalai, xelement;
        string[] fff1, fff2, fff3, ccc;
        ListView mainList;
        List<string> fff;
        string x = "";
        public int i = 0, soi = 1, tformain = 1;
        private void Spinner_ItemSelected(object sender, AdapterView.ItemSelectedEventArgs e)
        {
            tformain = 1;
            Spinner spinner = (Spinner)sender;
            // string toast = string.Format("தேர்வு செய்த புத்தகம்", spinner.GetItemAtPosition(e.Position));
            var t = spinner.GetItemAtPosition(e.Position);
            if (t.ToString() == "பாமாலைகள்")
            {
                Class1.searchid = 1;
                mainList.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleListItem1, fff1);

            }
            else if (t.ToString() == "கீர்த்தனைகள்")
            {
                Class1.searchid = 2;
                mainList.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleListItem1, fff2);

            }
            else if (t.ToString() == "புத்தெழுச்சி")
            {
                Class1.searchid = 3;
                mainList.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleListItem1, fff3);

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

            Spinner spinner = FindViewById<Spinner>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.spinner1);
            ccc = Array<string>.Empty(3);
            ccc[0] = "பாமாலைகள்";
            ccc[1] = "கீர்த்தனைகள்";
            ccc[2] = "புத்தெழுச்சி";

            var adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerItem, ccc);
            adapter.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            spinner.Adapter = adapter;
            spinner.ItemSelected += new EventHandler<AdapterView.ItemSelectedEventArgs>(Spinner_ItemSelected);

            xpamalai = XDocument.Load(Assets.Open("CLSPAMALAI.xml"));
            xkeerthanai = XDocument.Load(Assets.Open("CLSKEER.xml"));
            xputheluchi = XDocument.Load(Assets.Open("CLSPUTH.xml"));

            mainList = (ListView)FindViewById<ListView>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.keerthanailist);

            i = 0;
            var query1 = from c in xpamalai.Descendants("BIBLEBOOK")
                         from d in c.Elements("LETTER")
                         from e in d.Elements("VERS")
                         group e by (string)e.Element("GROUP") into sgroup
                         select sgroup;
            var cnt1 = query1.Count();
            fff1 = Array<string>.Empty(cnt1);
            foreach (var sgroup in query1)
            {
                fff1[i] = sgroup.Key.ToString();
                i++;
            }
            i = 0;
            var query2 = from c in xkeerthanai.Descendants("BIBLEBOOK")
                         from d in c.Elements("LETTER")
                         from e in d.Elements("VERS")
                         group e by (string)e.Element("GROUP") into sgroup
                         select sgroup;
            var cnt2 = query2.Count();
            fff2 = Array<string>.Empty(cnt2);
            foreach (var sgroup in query2)
            {
                fff2[i] = sgroup.Key.ToString();
                i++;
            }
            i = 0;
            var query3 = from c in xputheluchi.Descendants("BIBLEBOOK")
                         from d in c.Elements("LETTER")
                         from e in d.Elements("VERS")
                         group e by (string)e.Element("GROUP") into sgroup
                         select sgroup;
            var cnt3 = query3.Count();
            fff3 = Array<string>.Empty(cnt3);
            foreach (var sgroup in query3)
            {
                fff3[i] = sgroup.Key.ToString();
                i++;
            }

            mainList.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleListItem1, fff1);

            mainList.ItemClick += (s, e) =>
            {
                if (tformain == 1)
                {
                    string t1 = "";
                    switch (Class1.searchid)
                    {
                        case 1:
                            t1 = fff1[e.Position];
                            break;
                        case 2:
                            t1 = fff2[e.Position];
                            break;
                        case 3:
                            t1 = fff3[e.Position];
                            break;
                    }

                    x = t1.ToString();
                    Toast.MakeText(this, x, ToastLength.Long).Show();
                    tformain = 2;
                    Select_Porul();
                }
                else
                {
                    var t = fff[e.Position];
                    string x = t.ToString();
                    string SubString = x.Substring(0, 3);
                    Class1.song = SubString;
                    Toast.MakeText(this, SubString, ToastLength.Long).Show();
                    StartActivity(typeof(Showsong));
                }

            };
        }
        void Select_Porul()
        {
            switch (Class1.searchid)
            {
                case 1:
                    Class1.searchid = 1;
                    xelement = XDocument.Load(Assets.Open("CLSPAMALAI.xml"));
                    break;
                case 2:
                    Class1.searchid = 2;
                    xelement = XDocument.Load(Assets.Open("CLSKEER.xml"));
                    break;
                case 3:
                    Class1.searchid = 3;
                    xelement = XDocument.Load(Assets.Open("CLSPUTH.xml"));
                    break;
                case 4:
                    xelement = XDocument.Load(Assets.Open("Englishsongs.xml"));
                    break;
                default:
                    xelement = XDocument.Load(Assets.Open("CLSPAMALAI.xml"));
                    break;
            }
            var query4 = from c1 in xelement.Descendants("BIBLEBOOK")
                         from d1 in c1.Elements("LETTER")
                         from e1 in d1.Elements("VERS")
                         where (string)e1.Element("GROUP") == x
                         select new
                         {
                             b2 = (string)e1.Element("SID"),
                             c2 = (string)e1.Element("DISP"),
                         };
            var cnt = query4.Count();

            fff = new List<string>();
            foreach (var name in query4)
            {
                fff.Add(name.b2 + name.c2);
                i++;
            }
            mainList.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleListItem1, fff);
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