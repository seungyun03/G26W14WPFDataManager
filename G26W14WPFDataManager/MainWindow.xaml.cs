using System.IO;
using System.Windows;
using System.Windows.Threading;
namespace G26W14WPFDataManager;
public partial class MainWindow:Window {
    public MainWindow():this(Environment.GetCommandLineArgs().Contains("--sql")?new SqlGundamRepository(DbLocation.Default):new EfGundamRepository(DbLocation.Default)){}
    public MainWindow(IGundamRepository repo){InitializeComponent();DataContext=new GundamViewModel(repo,()=>{var vm=new GundamDialogViewModel();var dlg=new GundamDialog(vm){Owner=this};return dlg.ShowDialog()==true?vm.Result:null;});}
    public int RowCount=>Grid.Items.Count;
}
static class SelfTest {
    public static void Run(){
        string dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());Directory.CreateDirectory(dir);
        try{
            string path=Path.Combine(dir,"gundams.db");IGundamRepository ef=new EfGundamRepository(path),sql=new SqlGundamRepository(path);
            ef.Add(new(0,"건담","RX-78-2","연방군",null));
            Check.That(sql.GetAll().Single().Name=="건담","SQL reads row persisted by EF Core");
            sql.Add(new(0,"O'Brien; DROP TABLE Gundams; --","MS-06","지온군",null));
            Check.That(ef.GetAll().Count==2&&ef.GetAll()[1].ImageUrl is null,"parameterized SQL and DBNull round-trip through EF Core");
            var vm=new GundamViewModel(sql,()=>new(0,"건탱크","RX-75-4","연방군",null));
            Check.That(!vm.RemoveCommand.CanExecute(null),"delete disabled without selection");
            vm.AddCommand.Execute(null);Check.That(vm.Gundams.Count==3,"add command persists and reloads");
            vm.SelectedMS=vm.Gundams[0];Check.That(vm.RemoveCommand.CanExecute(null),"selection enables delete");vm.RemoveCommand.Execute(null);
            Check.That(new EfGundamRepository(path).GetAll().Count==2 && vm.SelectedMS is null,"delete persists and clears selection");
            var w=new MainWindow(sql);w.Dispatcher.Invoke(()=>{},DispatcherPriority.DataBind);Check.That(w.RowCount==2,"DataGrid displays repository rows");w.Close();
            string second=Path.Combine(dir,"sql-first.db");new SqlGundamRepository(second).Add(new(0,"자쿠","MS-06","지온군",null));Check.That(new EfGundamRepository(second).GetAll().Count==1,"EF Core opens SQL-created schema");
        }finally{Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();Directory.Delete(dir,true);}
    }
}
