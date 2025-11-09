namespace BulkyWeb.Models
{
    public class ScopeService : IScopeService
    {
        private readonly string _guid;
        public ScopeService()
        {
            _guid = Guid.NewGuid().ToString();
        }
        public string GetGuid()
        {
            return _guid;
        }
    
    }
}
