using System;
using Android.App;
using Android.Content;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Android.OS;
using AndroidX.DrawerLayout.Widget;
using AndroidX.AppCompat.App;
using AndroidX.AppCompat.Widget;
using Google.Android.Material.Navigation;
using Android.Webkit;
using System.IO;
using AndroidX.Core.App;
using System.Text;
using System.Xml.Linq;
using System.Linq;

namespace tamilbible
{
    [Activity(Label = "CSI Church Kodambakkam", Icon = "@drawable/icon", Theme = "@style/MyTheme.Base")]
    public class Oldlayout : AppCompatActivity
    {
        DrawerLayout drawerLayout;
        Stream stream;
        StringBuilder result = new StringBuilder();
        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);

            // Create UI
            SetContentView(global::corr_new.Resource.Layout.frontold);
            drawerLayout = FindViewById<DrawerLayout>(global::corr_new.Resource.Id.drawer_layout);

            var prefs = Application.Context.GetSharedPreferences("Mysettings", FileCreationMode.Private);
            if (!prefs.Contains("FirstExecution"))
            {
                //Do your stuff on first execution here...
                var prefEditor = prefs.Edit();
                prefEditor.PutString("TextColor", "#000000");
                prefEditor.Commit();
                var prefEditor1 = prefs.Edit();
                prefEditor1.PutString("BackColor", "#FFFFFF");
                prefEditor1.Commit();
                var prefEditor2 = prefs.Edit();
                prefEditor2.PutInt("TextSize", 4);
                prefEditor2.Commit();

                var editor = prefs.Edit();
                editor.PutBoolean("FirstExecution", false);
                editor.Commit();
            }
            var prefs1 = Application.Context.GetSharedPreferences("Mysettings", FileCreationMode.Private);
            var somePref1 = prefs1.GetString("BackColor", null);
            var somePref2 = prefs1.GetString("TextColor", null);
            var somePref3 = prefs1.GetInt("TextSize", 4);
            Class1.cbackid1 = somePref1;
            Class1.ctextid1 = somePref2;
            Class1.otherfz = somePref3;

            //   Toast.MakeText(this, "Called once", ToastLength.Long).Show();
            WebView localWebView = FindViewById<WebView>(global::corr_new.Resource.Id.webView1);
            localWebView.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));
            localWebView.Settings.JavaScriptEnabled = true;
            localWebView.Settings.DisplayZoomControls = true;
            localWebView.Settings.BuiltInZoomControls = true;
            stream = Android.App.Application.Context.Assets.Open("webshow.txt");
            StreamReader sr1 = new StreamReader(stream);
            String text = sr1.ReadToEnd();
            sr1.Close();
            localWebView.LoadDataWithBaseURL("file:///android_asset/", text, "text/html", "utf-8", null);
            // Init toolbar
            var toolbar = FindViewById<AndroidX.AppCompat.Widget.Toolbar>(global::corr_new.Resource.Id.toolbar);
            SetSupportActionBar(toolbar);

            // Attach item selected handler to navigation view
            var navigationView = FindViewById<NavigationView>(global::corr_new.Resource.Id.nav_view);
            navigationView.NavigationItemSelected += NavigationView_NavigationItemSelected;

            // Create ActionBarDrawerToggle button and add it to the toolbar
            var drawerToggle = new ActionBarDrawerToggle(this, drawerLayout, toolbar, global::corr_new.Resource.String.open_drawer, global::corr_new.Resource.String.close_drawer);
            drawerLayout.AddDrawerListener(drawerToggle);
            drawerToggle.SyncState();
            Button versego = FindViewById<Button>(global::corr_new.Resource.Id.main1);
            versego.Click += delegate
                {
                    StartActivity(typeof(Mainbilenew));
                };
            Button versego2 = FindViewById<Button>(global::corr_new.Resource.Id.main2);
            versego2.Click += delegate
            {
                StartActivity(typeof(MainSongnewnew));
            };
            Button versego3 = FindViewById<Button>(global::corr_new.Resource.Id.main3);
            versego3.Click += delegate
            {
                StartActivity(typeof(MainAaranew));
            };
            Button versego4 = FindViewById<Button>(global::corr_new.Resource.Id.main4);
            versego4.Click += delegate
            {
                Class1.aara = 60;
                StartActivity(typeof(webview));
            };
            Button versego5 = FindViewById<Button>(global::corr_new.Resource.Id.main5);
            versego5.Click += delegate
            {
                Class1.aara = 61;
                StartActivity(typeof(webview));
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