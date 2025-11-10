namespace ETLWorkerService.Interfaces
{
    public interface IExtractor
    {
        Task<IEnumerable<dynamic>> ExtractAsync();
    }
}
