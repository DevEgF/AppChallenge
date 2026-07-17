using Countries.Presentation.ViewModels;

namespace Countries.Views;

public partial class BlockGeneratorPage : ContentPage
{
    public BlockGeneratorPage(BlockGeneratorViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
