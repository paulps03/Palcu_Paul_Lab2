using Palcu_Paul_Lab2.Models;

namespace Palcu_Paul_Lab2.Models.ViewModels // Am ajustat namespace-ul
{
    public class PublisherIndexData
    {
        public IEnumerable<Publisher>? Publishers { get; set; }
        public IEnumerable<Book>? Books { get; set; }
    }
}