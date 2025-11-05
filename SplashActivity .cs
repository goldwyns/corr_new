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
using AndroidX.AppCompat.App;
using Android.Util;
using System.Threading.Tasks;
using AndroidX.Activity;
using tamilbible;

namespace corr_new
{
    [Activity(Theme = "@style/MyTheme.Splash", MainLauncher = true, NoHistory = true)]
    public class SplashActivity : AppCompatActivity
    {
        static readonly string TAG = "X:" + typeof(SplashActivity).Name;

        // Use the simpler OnCreate overload for initialization
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            Log.Debug(TAG, "SplashActivity.OnCreate");

            // --- START NEW CODE TO FIX WARNING ---
            // Create a callback that is permanently enabled
            var backCallback = new DisableBackPressCallback(true);

            // Register the callback to handle the back button press
            // This replaces the OnBackPressed() override
            OnBackPressedDispatcher.AddCallback(this, backCallback);
            // --- END NEW CODE ---
        }

        // Note: The OnCreate(Bundle, PersistableBundle) overload is less common and often not called.
        // It's generally best to put main logic in the simpler OnCreate(Bundle).
        public override void OnCreate(Bundle savedInstanceState, PersistableBundle persistentState)
        {
            // You can keep this one, but ensure the logic above is in the other OnCreate too.
            // For a splash screen, you likely only need the simple OnCreate(Bundle).
            base.OnCreate(savedInstanceState, persistentState);
            Log.Debug(TAG, "SplashActivity.OnCreate(with PersistableBundle)");
        }

        // ... (Remaining OnResume() and SimulateStartup() methods are unchanged) ...

        // Launches the startup task
        protected override void OnResume()
        {
            base.OnResume();
            Task startupWork = new Task(() => { SimulateStartup(); });
            startupWork.Start();
        }

        // Simulates background work that happens behind the splash screen
        async void SimulateStartup()
        {

            Log.Debug(TAG, "Performing some startup work that takes a bit of time.");
            await Task.Delay(6000); // Simulate a bit of startup work.
            Log.Debug(TAG, "Startup work is finished - starting MainActivityy.");
            StartActivity(new Intent(Application.Context, typeof(Oldlayout)));
        }
    }

    // --- NEW CLASS: Handle the back press event ---
    // Inherit from the modern OnBackPressedCallback
    public class DisableBackPressCallback : OnBackPressedCallback
    {
        public DisableBackPressCallback(bool enabled) : base(enabled) { }

        // This method is called when the user presses the back button.
        public override void HandleOnBackPressed()
        {
            // Your old code did nothing, so this modern implementation does nothing, 
            // effectively disabling the back button during the splash screen.
        }
    }
}