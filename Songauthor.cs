using System;
using Android.App;
using Android.Content;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Android.OS;
using AndroidX.AppCompat.Widget;
using AndroidX.AppCompat.App;
using AndroidX.DrawerLayout.Widget;
using Google.Android.Material.Navigation;
using Android.Webkit;
using System.IO;
using AndroidX.Core.App;
using System.Xml.Linq;
using System.Linq;
using tamilbible;

namespace corr_new
{
    [Activity(Label = "CSI-Kodambakkam", Icon = "@drawable/icon")]
    public class SongAuthor : AppCompatActivity
    {
        DrawerLayout drawerLayout;
        XDocument xkeerthanai, xputheluchi;
        string[] fff1, fff2, ccc;
        ListView mainList;
        public int i = 0, soi = 1, t_qid = 1;

        private void Spinner_ItemSelected(object sender, AdapterView.ItemSelectedEventArgs e)
        {
            Spinner spinner = (Spinner)sender;
            // string toast = string.Format("தேர்வு செய்த புத்தகம்", spinner.GetItemAtPosition(e.Position));
            var t = spinner.GetItemAtPosition(e.Position);

            if (t.ToString() == "கீர்த்தனைகள்")
            {
                t_qid = 1;
                mainList.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleListItem1, fff1);

            }
            else if (t.ToString() == "புத்தெழுச்சி")
            {
                t_qid = 2;
                mainList.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleListItem1, fff2);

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

            xkeerthanai = XDocument.Load(Assets.Open("CLSKEER.xml"));
            xputheluchi = XDocument.Load(Assets.Open("CLSPUTH.xml"));

            mainList = (ListView)FindViewById<ListView>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.keerthanailist);

            i = 0;
            var query1 = from c in xkeerthanai.Descendants("BIBLEBOOK")
                         from d in c.Elements("LETTER")
                         from e in d.Elements("VERS")
                         where (string)e.Element("AUTHOR") == Class1.authoref.ToString()
                         select new
                         {
                             b2 = (string)e.Element("SID"),
                             c2 = (string)e.Element("DISP"),
                         };
            var cnt1 = query1.Count();
            if (cnt1 != 0)
            {
                fff1 = Array<string>.Empty(cnt1);
                foreach (var name in query1)
                {
                    fff1[i] = name.b2 + name.c2;
                    i++;
                }
            }
            i = 0;
            var query2 = from c in xputheluchi.Descendants("BIBLEBOOK")
                         from d in c.Elements("LETTER")
                         from e in d.Elements("VERS")
                         where (string)e.Element("AUTHOR") == Class1.authoref.ToString()
                         select new
                         {
                             b2 = (string)e.Element("SID"),
                             c2 = (string)e.Element("DISP"),
                         };
            var cnt2 = query2.Count();
            if (cnt2 != 0)
            {
                fff2 = Array<string>.Empty(cnt2);
                foreach (var name in query2)
                {
                    fff2[i] = name.b2 + name.c2;
                    i++;
                }
            }

            if (cnt1 != 0 && cnt2 != 0)
            {
                ccc = Array<string>.Empty(2);

                ccc[0] = "கீர்த்தனைகள்";
                ccc[1] = "புத்தெழுச்சி";
            }
            else
            {
                if (cnt1 != 0)
                {
                    ccc = Array<string>.Empty(1);
                    ccc[0] = "கீர்த்தனைகள்";
                }
                else
                {
                    ccc = Array<string>.Empty(1);
                    ccc[0] = "புத்தெழுச்சி";
                }
            }

            var adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerItem, ccc);
            adapter.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            spinner.Adapter = adapter;

            spinner.ItemSelected += new EventHandler<AdapterView.ItemSelectedEventArgs>(Spinner_ItemSelected);

            mainList.ItemClick += (s, e) =>
            {
                string x = "";
                switch (t_qid)
                {
                    case 1:
                        var t1 = fff1[e.Position];
                        x = t1.ToString();
                        Class1.queryid = 2;
                        break;
                    case 2:
                        var t2 = fff2[e.Position];
                        x = t2.ToString();
                        Class1.queryid = 3;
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