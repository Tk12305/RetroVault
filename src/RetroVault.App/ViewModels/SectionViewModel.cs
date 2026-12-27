
namespace RetroVault.App.ViewModels;

public class SectionViewModel : ViewModelBase
{
    public string PageName { get; }

    public SectionViewModel(string pageName)
    {
        PageName = pageName;
    }
}
