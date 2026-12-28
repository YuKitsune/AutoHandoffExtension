using System.Windows.Controls;
using AutoHandoff.ViewModels;

namespace AutoHandoff.Windows;

public partial class AhoStatusView : UserControl
{
    public AhoStatusView(AhoStatusViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
