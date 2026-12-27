
using Avalonia.Controls;

namespace RetroVault.App.Views;

public partial class SectionView : UserControl
{
    public SectionView()
    {
        InitializeComponent();
    }

    public void SetSection(string title, string description)
    {
        SectionTitle.Text = title;
        SectionDescription.Text = description;
    }
}