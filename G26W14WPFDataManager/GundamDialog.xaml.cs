using System.IO;
using System.Windows;
namespace G26W14WPFDataManager;
public partial class GundamDialog:Window {
    public GundamDialog(GundamDialogViewModel vm){InitializeComponent();DataContext=vm;vm.CloseRequested+=OnClose;Closed+=(_,_)=>vm.CloseRequested-=OnClose;}
    void OnClose(bool accepted)=>DialogResult=accepted;
    public bool ConfirmEnabled=>OkButton.IsEnabled;
}
