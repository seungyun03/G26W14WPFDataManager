using System.IO;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace G26W14WPFDataManager;
public partial class GundamViewModel(IGundamRepository repository,Func<Gundam?> showDialog):ObservableObject {
    [ObservableProperty] private ObservableCollection<Gundam> _gundams=new(repository.GetAll());
    [ObservableProperty][NotifyCanExecuteChangedFor(nameof(RemoveCommand))] private Gundam? _selectedMS;
    void Reload(){Gundams=new(repository.GetAll());SelectedMS=null;}
    [RelayCommand] private void Add(){if(showDialog() is {} item){repository.Add(item);Reload();}}
    bool HasSelection()=>SelectedMS is not null;
    [RelayCommand(CanExecute=nameof(HasSelection))] private void Remove(){if(SelectedMS is {} item){repository.Remove(item.Id);Reload();}}
}
public partial class GundamDialogViewModel:ObservableObject {
    [ObservableProperty][NotifyCanExecuteChangedFor(nameof(OkCommand))] private string _name="";
    [ObservableProperty][NotifyCanExecuteChangedFor(nameof(OkCommand))] private string _model="";
    [ObservableProperty] private string _faction="연방군";
    [ObservableProperty] private string _imageUrl="";
    public string[] Factions {get;}=["연방군","지온군","기타"];
    public Gundam? Result {get;private set;}
    public event Action<bool>? CloseRequested;
    bool CanOk()=>!string.IsNullOrWhiteSpace(Name)&&!string.IsNullOrWhiteSpace(Model);
    [RelayCommand(CanExecute=nameof(CanOk))] private void Ok(){Result=new(0,Name.Trim(),Model.Trim(),Faction,string.IsNullOrWhiteSpace(ImageUrl)?null:ImageUrl.Trim());CloseRequested?.Invoke(true);}
    [RelayCommand] private void Cancel()=>CloseRequested?.Invoke(false);
}
