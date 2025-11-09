namespace BulkyWeb.Models
{
    public class TransientService  : ITransientService
    {
        private readonly string _duid;
        public TransientService()
        {
            _duid = Guid.NewGuid().ToString();
        }
        public string GetGuid()
        {
            return _duid;
        }
    }
}
