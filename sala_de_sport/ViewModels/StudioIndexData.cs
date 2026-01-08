using sala_de_sport.Models;

namespace sala_de_sport.ViewModels
{
    public class StudioIndexData
    {
        public IEnumerable<Studio> Studios { get; set; }
        public IEnumerable<GymClass> GymClasses { get; set; }
    }
}
