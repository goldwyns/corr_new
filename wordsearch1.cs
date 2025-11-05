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
using tamilbible;
using AndroidX.DrawerLayout.Widget;

namespace corr_new
{
    [Activity(Label = "வசனம் தேடல்", Icon = "@drawable/icon")]
    public class Wordsearch : AppCompatActivity
    {
        DrawerLayout drawerLayout;
        EditText wordsearch;

        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);

            // Create UI
            SetContentView(_Microsoft.Android.Resource.Designer.ResourceConstant.Layout.wordsearch);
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

            RelativeLayout ll7 = FindViewById<RelativeLayout>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.w1);
            ll7.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));

            //TableLayout wr1 = FindViewById<TableLayout>(global::corr_new.Resource.Id.wr1);
            //wr1.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            var ccc = Array<string>.Empty(66);
            for (int i = 0; i <= 65; i++)
            {
                ccc[i] = Class1.bo[i];
            }
            Spinner spinner7 = FindViewById<Spinner>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.spinner7);
            Spinner spinner8 = FindViewById<Spinner>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.spinner8);
            wordsearch = FindViewById<EditText>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.wordsearch);
            Button wordsearchbutton = FindViewById<Button>(_Microsoft.Android.Resource.Designer.ResourceConstant.Id.wordsearchbutton);


            var adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerItem, ccc);
            adapter.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            spinner7.Adapter = adapter;
            spinner7.ItemSelected += new EventHandler<AdapterView.ItemSelectedEventArgs>(spinner_ItemSelected);
            var adapter2 = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerItem, ccc);
            adapter2.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            spinner8.Adapter = adapter;
            spinner8.ItemSelected += new EventHandler<AdapterView.ItemSelectedEventArgs>(spinner_ItemSelected2);
            wordsearchbutton.Click += delegate
            {
                Class1.sword = null;
                //Class1.sword = wordsearch.Text;
                //   wordsearchbutton.Text = Class1.sword;
                if (string.IsNullOrEmpty(wordsearch.Text) || string.IsNullOrWhiteSpace(wordsearch.Text))
                    Toast.MakeText(this, "வார்த்தை கொடுக்கவும்---" + Class1.sword, ToastLength.Long).Show();
                else
                {
                    Class1.sword = wordsearch.Text;
                    StartActivity(typeof(wordsearch2));
                }
            };
        }


        private void spinner_ItemSelected(object sender, AdapterView.ItemSelectedEventArgs e)
        {
            Spinner spinner = (Spinner)sender;
            // string toast = string.Format("தேர்வு செய்த புத்தகம்", spinner.GetItemAtPosition(e.Position));
            var t = spinner.GetItemAtPosition(e.Position);
            for (int i = 0; i <= 65; i++)
            {
                if (t.ToString() == Class1.bo[i])
                    Class1.bookid = i + 1;
            }
            // Toast.MakeText(this,t.ToString(), ToastLength.Long).Show();
        }
        private void spinner_ItemSelected2(object sender, AdapterView.ItemSelectedEventArgs e)
        {
            Spinner spinner = (Spinner)sender;
            // string toast = string.Format("தேர்வு செய்த புத்தகம்", spinner.GetItemAtPosition(e.Position));
            var t = spinner.GetItemAtPosition(e.Position);
            for (int i = 0; i <= 65; i++)
            {
                if (t.ToString() == Class1.bo[i])
                    Class1.bookid2 = i + 1;
            }
            // Toast.MakeText(this,t.ToString(), ToastLength.Long).Show();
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