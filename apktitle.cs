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
using System.Collections.ObjectModel;
using System.Text;
using System.Xml.Linq;
using System.Linq;

namespace tamilbible
{
    [Activity(Label = "CSI Kodambakkam", Icon = "@drawable/icon")]
    public class apktitle : AppCompatActivity
    {
        DrawerLayout drawerLayout;
        GestureDetector _gestureDetector;
        GestureListener _gestureListener;

        public override bool OnCreateOptionsMenu(IMenu menu)
        {
            MenuInflater.Inflate(global::corr_new.Resource.Menu.home, menu);
            return base.OnCreateOptionsMenu(menu);
        }
        public override bool OnOptionsItemSelected(IMenuItem item)
        {
            //   Toast.MakeText(this, "Top ActionBar pressed: " + item.ItemId.ToString(), ToastLength.Short).Show();
            string x = item.ToString();
            if (x == "Home")
            {
                StartActivity(typeof(Oldlayout));
            }
            if (x == "Prev")
            {
                Prevbible();
            }

            if (x == "Next")
            {
                Nextbible();
            }
            return base.OnOptionsItemSelected(item);
        }
        void Prevbible()
        {
            Class1.aarathango = Class1.aarathango - 1;
            StartActivity(typeof(Apkmethod));

        }
        void Nextbible()
        {
            Class1.aarathango = Class1.aarathango + 1;
            StartActivity(typeof(Apkmethod));

        }
        private void Spinner_ItemSelected(object sender, AdapterView.ItemSelectedEventArgs e)
        {
            Spinner spinner = (Spinner)sender;
            // string toast = string.Format("தேர்வு செய்த புத்தகம்", spinner.GetItemAtPosition(e.Position));
            var t = spinner.GetItemAtPosition(e.Position);
            for (int i = 0; i <= 65; i++)
            {
                if (t.ToString() == Class1.bo[i])
                {
                    Class1.bookid = i + 1;
               //     Class1.chapid = Class1.cid[i];
                }
            }

         //   Toast.MakeText(this, "selected book chapters  " + t.ToString(), ToastLength.Long).Show();
        }
        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);

            // Create UI
            SetContentView(global::corr_new.Resource.Layout.Ofs);
           // RelativeLayout ll4 = FindViewById<RelativeLayout>(global::corr_new.Resource.Id.mail);
           // ll4.SetBackgroundColor(Android.Graphics.Color.ParseColor(Class1.cbackid1));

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
            
            Button tx = FindViewById<Button>(global::corr_new.Resource.Id.main1);
            
            if (Class1.aarathbibid == 1)
            {
                tx.Text = "முதலாம் வேதபாடம்";
            }
            else if (Class1.aarathbibid == 2)
            {
                tx.Text = "இரண்டாம் வேதபாடம்";
            }
            else if (Class1.aarathbibid == 3)
            {
                tx.Text = "சுவிசேஷ வேதபாடம்";
             
            }
            else if (Class1.aarathbibid == 4)
            {
                tx.Text = "சங்கீதம்";
            }
            else if (Class1.aarathbibid == 5)
            {
                tx.Text = "வேதம்";
            }
            else if (Class1.aarathbibid == 6)
            {
                tx.Text = "அருளுரை";
            }
            else if (Class1.aarathbibid == 7)
            {
                tx.Text = "அறிவிப்புகள்";
            }
            _gestureListener = new GestureListener();
            _gestureListener.LeftEvent += GestureRight;
            _gestureListener.RightEvent += GestureLeft;
            _gestureDetector = new GestureDetector(this, _gestureListener);
        }
        void GestureLeft()
        {
            //Toast.MakeText(this, "Gesture Left", ToastLength.Short).Show();
            Prevbible();
        }
        void GestureRight()
        {
            //Toast.MakeText(this, "Gesture Right", ToastLength.Short).Show();
            Nextbible();
        }
        public override bool DispatchTouchEvent(MotionEvent ev)
        {
            _gestureDetector.OnTouchEvent(ev);
            return base.DispatchTouchEvent(ev);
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