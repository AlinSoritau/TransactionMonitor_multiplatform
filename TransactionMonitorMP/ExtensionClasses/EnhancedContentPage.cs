namespace TransactionMonitorMP.ExtensionClasses
{
    public partial class EnhancedContentPage : ContentPage
    {
        /// <summary>
        /// Discards the current page and loads the page given via the parameter.
        /// </summary>
        /// <param name="page">The desired page to be loaded.</param>
        protected async Task PushNewPage(Page page)
        {
            var pageToRemove = Navigation.NavigationStack.Last();
            if (pageToRemove != null)
            {
                Navigation.RemovePage(pageToRemove);
            }
            await Navigation.PushAsync(page);
        }

        /// <summary>
        /// Discards the previous page (at index lengtg -1)
        /// </summary>
        protected void DiscardPreviousPage()
        {
            var stack = Navigation.NavigationStack;
            var pageToRemove = Navigation.NavigationStack.Last();
            if (pageToRemove != null)
            {
                Navigation.RemovePage(pageToRemove);
            }
        }
    }
}
