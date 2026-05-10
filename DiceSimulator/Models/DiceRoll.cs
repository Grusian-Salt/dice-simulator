namespace DiceSimulator.Models
{
    public class DiceRoll
    {
        public int Id { get; set; }
        public int NumberOfDice { get; set; }
        public string Result { get; set; }
        public int Sum { get; set; }
        public DateTime RollTime { get; set; }


    }

}