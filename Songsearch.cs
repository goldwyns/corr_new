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
using System.Xml.Linq;
using System.Linq;
using System.Collections.Generic;
using tamilbible;
using AndroidX.DrawerLayout.Widget;
using Resource = corr_new.Resource;

namespace corr_new
{
    [Activity(Label = "CSI-Kodambakkam", Icon = "@drawable/icon")]
    public class Songsearch : AppCompatActivity
    {
        DrawerLayout drawerLayout;
        ListView mainList;
        int i = 0;
        XDocument xelement;
        EditText wordsearch;
        //string[] fff;

        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);

            // Create UI
            SetContentView(_Microsoft.Android.Resource.Designer.ResourceConstant.Layout.songsearch);
            RelativeLayout ll4 = FindViewById<RelativeLayout>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.ssearch);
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

            //  TextView tx = FindViewById<TextView>(global::corr_new.Resource.Id.tx1);
            wordsearch = FindViewById<EditText>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.wordsearch);
            //   wordsearch.TextChanged += new EventHandler<Android.Text.TextChangedEventArgs>(wordsearch_TextChanged);

            Button wordsearchbutton = FindViewById<Button>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.wordsearchbutton);
            mainList = (ListView)FindViewById<ListView>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.keerthanailist);

            Spinner spinner = FindViewById<Spinner>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.spinner1);

            var ccc = Array<string>.Empty(4);
            ccc[0] = "பாமாலைகள்";
            ccc[1] = "கீர்த்தனைகள்";
            ccc[2] = "புத்தெழுச்சி";
            ccc[3] = "English";
            var adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerItem, ccc);
            adapter.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            spinner.Adapter = adapter;
            spinner.ItemSelected += new EventHandler<AdapterView.ItemSelectedEventArgs>(Spinner_ItemSelected);

            wordsearchbutton.Click += delegate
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
                        Class1.searchid = 4;
                        xelement = XDocument.Load(Assets.Open("Englishsongs.xml"));
                        break;
                    default:
                        xelement = XDocument.Load(Assets.Open("CLSPAMALAI.xml"));
                        break;
                }

                Class1.sword = null;
                if (string.IsNullOrEmpty(wordsearch.Text) || string.IsNullOrWhiteSpace(wordsearch.Text))
                    Toast.MakeText(this, "---வார்த்தை தரவும்---" + Class1.sword, ToastLength.Long).Show();
                else
                {
                    Class1.sword = wordsearch.Text;
                    var query1 = from c in xelement.Descendants("BIBLEBOOK")
                                 from d in c.Elements("LETTER")
                                 from e in d.Elements("VERS")
                                 where e.Element("DISP").Value.Contains(Class1.sword)
                                 select new
                                 {
                                     b2 = (string)e.Element("SID"),
                                     c2 = (string)e.Element("DISP"),
                                 };
                    var cnt = query1.Count();
                    if (cnt > 0)
                    {
                        //fff = Array<string>.Empty(cnt);
                        List<string> fff = new List<string>();
                        foreach (var name in query1)
                        {
                            fff.Add(name.b2 + name.c2);
                            i++;
                        }
                        mainList.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleListItem1, fff);
                        mainList.ItemClick += (s, e) =>
                        {
                            var t = fff[e.Position];
                            string x = t.ToString();
                            string SubString = x.Substring(0, 3);
                            Class1.song = SubString;
                            StartActivity(typeof(Showsong));
                        };
                    }
                    else
                    {
                        Toast.MakeText(this, "---தேடிய வார்த்தையில் பாடல் இல்லை ---" + Class1.sword, ToastLength.Long).Show();
                        StartActivity(typeof(Songsearch));
                    }
                }
            };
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
                    Class1.searchid = 1;
                    //StartActivity(typeof(Songsearch));
                }
                else if (t.ToString() == "கீர்த்தனைகள்")
                {
                    Class1.searchid = 2;
                    //StartActivity(typeof(Songsearch));
                }
                else if (t.ToString() == "புத்தெழுச்சி")
                {
                    Class1.searchid = 3;
                    //StartActivity(typeof(Songsearch));
                }
                else if (t.ToString() == "English")
                {
                    Class1.searchid = 4;
                    //StartActivity(typeof(Songsearch));
                }

            }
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