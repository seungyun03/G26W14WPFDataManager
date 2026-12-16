using System.IO;
using System.Windows;
namespace G26W14WPFDataManager;
public partial class App : Application {
    protected override void OnStartup(StartupEventArgs e) {
        base.OnStartup(e);
        if(e.Args.Contains("--self-test")) {
            int result=Check.Run(SelfTest.Run, e.Args);
            Shutdown(result);
        } else new MainWindow().Show();
    }
}
