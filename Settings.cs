using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using System.Xml.Linq;
using System.Collections.ObjectModel;
using AndroidX.Core.App;
using AndroidX.DrawerLayout.Widget;
using Google.Android.Material.Navigation;
using AndroidX.AppCompat.App;


namespace tamilbible
{
    [Activity(Label = "CSI-Kodambakkam")]
    public class Settings : AppCompatActivity
    {
        DrawerLayout drawerLayout;
        //RadioGroup radiogroup1;
        //int setbackid, settextid;
        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);
            SetContentView(global::corr_new.Resource.Layout.settings1);
            
            drawerLayout = FindViewById<DrawerLayout>(global::corr_new.Resource.Id.drawer_layout);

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

            Button button = FindViewById<Button>(global::corr_new.Resource.Id.setbutton);
            Spinner spinner10 = FindViewById<Spinner>(global::corr_new.Resource.Id.webtextsizeid);
         
            var webtextsize = Array<int>.Empty(12);
            
            for (int i = 0; i < 12; i++)
            {
                webtextsize[i] = i+1;
            }
            
            var adapter4 = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerItem, webtextsize);
            adapter4.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            spinner10.Adapter = adapter4;
            spinner10.SetSelection(Class1.otherfz-1);
           // spinner10.ItemSelected+= new EventHandler<AdapterView.ItemSelectedEventArgs>(spinner_ItemSelected4);

            
            button.Click += delegate
                {
               //     var option = FindViewById<RadioButton>(radiogroup1.CheckedRadioButtonId).Text;
                    String text3 = spinner10.SelectedItem.ToString();
                    int text4 = Int16.Parse(text3);
                    Class1.otherfz = text4;
                    var prefs = Application.Context.GetSharedPreferences("Mysettings", FileCreationMode.Private);
                    var prefEditor2 = prefs.Edit();
                    prefEditor2.PutInt("TextSize", text4);
                    prefEditor2.Commit();
                  //  Toast.MakeText(this, "Settings Saved", ToastLength.Long).Show();

                    var prefs1 = Application.Context.GetSharedPreferences("Mysettings", FileCreationMode.Private);
                    var somePref1 = prefs1.GetString("BackColor", null);
                    var somePref2 = prefs1.GetString("TextColor", null);
                    var somePref3 = prefs1.GetInt("TextSize", 4);

                    Toast.MakeText(this, "Settings Saved", ToastLength.Long).Show();
                };

            }
        
        private void spinner_ItemSelected4(object sender, AdapterView.ItemSelectedEventArgs e)
        {
            Spinner spinner = (Spinner)sender;
            // string toast = string.Format("தேர்வு செய்த புத்தகம்", spinner.GetItemAtPosition(e.Position));
            var t = spinner.GetItemAtPosition(e.Position);
            Class1.otherfz = Convert.ToInt32(t);
            // 
        }
        private void Spinner_ItemSelected2(object sender, AdapterView.ItemSelectedEventArgs e)
        {
            Spinner spinner = (Spinner)sender;
            //string toast = string.Format("Position", spinner.GetItemAtPosition(e.Position)); 
            var t = spinner.GetItemAtPosition(e.Position);
            //Toast.MakeText(this,t.ToString(), ToastLength.Long).Show();
            for (int i = 0; i < 9; i++)
            {
                if (t.ToString() == Class1.colorname1[i])
                {
                    Class1.cbackid1 = Class1.colorbackid1[i];
                }
            }
         //   Toast.MakeText(this, Class1.cbackid1, ToastLength.Long).Show();
        }
        private void Spinner_ItemSelected3(object sender, AdapterView.ItemSelectedEventArgs e)
        {
            Spinner spinner = (Spinner)sender;
            //string toast = string.Format("தேர்வு செய்த புத்தகம்", spinner.GetItemAtPosition(e.Position));
            var t = spinner.GetItemAtPosition(e.Position);
            for (int i = 0; i < 12; i++)
            {
                if (t.ToString() == Class1.colorname[i])
                {
                    Class1.ctextid1 = Class1.colortextid[i];
                }
            }
            // Toast.MakeText(this,t.ToString(), ToastLength.Long).Show();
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