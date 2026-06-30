namespace Cabins.API.Models.Entities
{
    public class Cabin
    {
        public Guid Id { get; set; }
        public int Number { get; set; }
        public CabinStatus Status { get; set; }
        public int PercentageToiletPaper { get; set; }

        public Cabin(int number)
        {
            Id = Guid.NewGuid();
            Number = number;
            Status = CabinStatus.Free;
            PercentageToiletPaper = 100;

        }
    }
}
