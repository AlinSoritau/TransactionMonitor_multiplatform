namespace TransactionMonitorMP.Context
{
    internal static class PagesContext
    {
        internal static AccountsList AccountsList { get; private set; }

        internal static AddAccount AddAccount { get; private set; }

        internal static MainPage MainActivity { get; private set; }

        static PagesContext()
        {
            AccountsList = new AccountsList();
            AddAccount = new AddAccount();
            MainActivity = new MainPage();
        }

        public static void Initialize()
        {
            AccountsList = new AccountsList();
            AddAccount = new AddAccount();
            MainActivity = new MainPage();
        }
    }
}
