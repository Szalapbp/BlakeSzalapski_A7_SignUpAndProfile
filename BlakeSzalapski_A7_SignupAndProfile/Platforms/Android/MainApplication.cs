using Android.App;
using Android.Runtime;
using BlakeSzalapski_A7_SignUpAndProfile;

namespace BlakeSzalapski_A7_SignupAndProfile
{
    [Application]
    public class MainApplication : MauiApplication
    {
        public MainApplication(IntPtr handle, JniHandleOwnership ownership)
            : base(handle, ownership)
        {
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
