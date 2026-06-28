using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;

namespace ConnectedAnimationAOT
{
    public sealed partial class MainWindow : Window
    {
        private object? _lastClickedItem;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void OnItemClick(object sender, ItemClickEventArgs e)
        {
            _lastClickedItem = e.ClickedItem;
            var container = ItemGridView.ContainerFromItem(e.ClickedItem) as GridViewItem;
            var coverBorder = FindCoverBorder(container);
            if (coverBorder is null) return;

            ConnectedAnimationService.GetForCurrentView()
                .PrepareToAnimate("TestCover", coverBorder);

            DetailOverlay.Visibility = Visibility.Visible;

            DispatcherQueue.TryEnqueue(() =>
            {
                var anim = ConnectedAnimationService.GetForCurrentView().GetAnimation("TestCover");
                anim?.TryStart(DetailCoverBorder);
            });
        }

        private void OnDetailContentTapped(object sender, TappedRoutedEventArgs e)
        {
            e.Handled = true;
        }

        private void OnOverlayTapped(object sender, TappedRoutedEventArgs e)
        {
            if (_lastClickedItem is null)
            {
                DetailOverlay.Visibility = Visibility.Collapsed;
                return;
            }

            var container = ItemGridView.ContainerFromItem(_lastClickedItem) as GridViewItem;
            var sourceBorder = FindCoverBorder(container);

            if (sourceBorder is not null)
            {
                ConnectedAnimationService.GetForCurrentView()
                    .PrepareToAnimate("TestCover", DetailCoverBorder);
            }

            DetailOverlay.Visibility = Visibility.Collapsed;

            if (sourceBorder is not null)
            {
                DispatcherQueue.TryEnqueue(() =>
                {
                    var anim = ConnectedAnimationService.GetForCurrentView().GetAnimation("TestCover");
                    anim?.TryStart(sourceBorder);
                });
            }

            _lastClickedItem = null;
        }

        private static Border? FindCoverBorder(GridViewItem? item)
        {
            if (item is null) return null;
            return FindVisualChild<Border>(item);
        }

        private static T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T t) return t;
                var result = FindVisualChild<T>(child);
                if (result is not null) return result;
            }
            return null;
        }
    }
}
