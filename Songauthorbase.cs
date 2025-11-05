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
using tamilbible;
using AndroidX.DrawerLayout.Widget;

namespace corr_new
{
    [Activity(Label = "CSI-Kodambakkam", Icon = "@drawable/icon")]
    public class Songauthorbase : AppCompatActivity
    {
        DrawerLayout drawerLayout;
        ListView mainList;

        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);

            // Create UI
            SetContentView(_Microsoft.Android.Resource.Designer.ResourceConstant.Layout.keerthanai);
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

            //     TextView tx = FindViewById<TextView>(global::corr_new.Resource.Id.tx);
            //     tx.Text = "பாடல்கள்";
            var as1 = Class1.authorid.Length;
            var b1 = Array<string>.Empty(as1);
            for (int i = 0; i < as1; i++)
            {
                b1[i] = Class1.authorid[i];
            }
            mainList = (ListView)FindViewById<ListView>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.keerthanailist);
            //mainList.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            //mainList.
            mainList.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleListItem1, b1);
            mainList.ItemClick += (s, e) =>
            {
                var t = b1[e.Position];
                //var t1 = b1[e.Id];
                for (int i = 0; i < as1; i++)
                {
                    if (t == Class1.authorid[i])
                    {
                        Class1.authoref = i + 1;
                    }
                }

                StartActivity(typeof(SongAuthor));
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