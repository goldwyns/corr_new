using System;
using Android.App;
using Android.Content;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Android.OS;
using AndroidX.DrawerLayout.Widget;
using AndroidX.AppCompat.App;
using Android.Webkit;
using System.IO;
using AndroidX.Core.App;
using System.Text;
using System.Xml.Linq;
using System.Linq;
using corr_new;
using Google.Android.Material.Navigation;

namespace tamilbible
{
    [Activity(Label = "CSI Church Kodambakkam", Icon = "@drawable/icon", Theme = "@style/MyTheme.Base")]
    public class Mainbilenew : AppCompatActivity
    {
        DrawerLayout drawerLayout;
     //   Stream stream;
        StringBuilder result = new StringBuilder();
        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);

            // Create UI
            SetContentView(global::corr_new.Resource.Layout.frontformenu);
            drawerLayout = FindViewById<DrawerLayout>(global::corr_new.Resource.Id.drawer_layout);

            var toolbar = FindViewById<AndroidX.AppCompat.Widget.Toolbar>(global::corr_new.Resource.Id.toolbar);
            SetSupportActionBar(toolbar);

            // Attach item selected handler to navigation view
            var navigationView = FindViewById<NavigationView>(global::corr_new.Resource.Id.nav_view);
            navigationView.NavigationItemSelected += NavigationView_NavigationItemSelected;

            // Create ActionBarDrawerToggle button and add it to the toolbar
            var drawerToggle = new ActionBarDrawerToggle(this, drawerLayout, toolbar, Resource.String.open_drawer, Resource.String.close_drawer);
            drawerLayout.AddDrawerListener(drawerToggle);
            drawerToggle.SyncState();
            Button versego = FindViewById<Button>(global::corr_new.Resource.Id.main1);
            versego.Text = "வேதம்";
            versego.Click += delegate
                {
                    Class1.tamilorenglish = 1;
                    StartActivity(typeof(Oldtestnew));
                };
            Button versego2 = FindViewById<Button>(global::corr_new.Resource.Id.main2);
            versego2.Text = "BIBLE";
            versego2.Click += delegate
            {
                Class1.tamilorenglish = 2;
                StartActivity(typeof(Oldtestnew));
            };
            Button versego3 = FindViewById<Button>(global::corr_new.Resource.Id.main3);
            versego3.Text = "தேடல்";
            versego3.Click += delegate
            {
                StartActivity(typeof(Wordsearch));
            };
         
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