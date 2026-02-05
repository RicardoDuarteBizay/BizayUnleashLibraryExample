namespace UnleashSolution.Library.Options
{
    public class BizayUnleashOptions
    {
        public string AppName { get; set; }
        public string ApiUrl { get; set; }
        public string ApiToken { get; set; }
        public string Environment { get; set; }
        public int FetchIntervalSeconds { get; set; } = 15;
        public bool SynchronousInitialization { get; set; }
    }
}
