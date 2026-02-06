using ComputerBuilder.Library.Interfaces;

namespace ComputerBuilder.Library.Builders
{
    /// <summary>
    /// Конкретний будівельник для високопродуктивного ігрового комп'ютера
    /// </summary>
    public class GamingComputerBuilder : IComputerBuilder
    {
        private Computer _computer;

        public GamingComputerBuilder()
        {
            _computer = new Computer("Ігровий комп'ютер");
        }

        public void BuildProcessor()
        {
            _computer.Processor = "AMD Ryzen 9 7950X (16 ядер, 5.7 GHz)";
        }

        public void BuildMotherboard()
        {
            _computer.Motherboard = "ASUS ROG Crosshair X670E Hero (AM5, DDR5)";
        }

        public void BuildRAM()
        {
            _computer.RAM = "G.Skill Trident Z5 RGB 32GB (2x16GB) DDR5-6000";
        }

        public void BuildStorage()
        {
            _computer.Storage = "Samsung 990 PRO 2TB NVMe SSD + Seagate 4TB HDD";
        }

        public void BuildGraphicsCard()
        {
            _computer.GraphicsCard = "NVIDIA GeForce RTX 4090 24GB GDDR6X";
        }

        public void BuildPowerSupply()
        {
            _computer.PowerSupply = "Corsair RM1000x 1000W 80+ Gold Modular";
        }

        public void BuildCase()
        {
            _computer.Case = "Lian Li O11 Dynamic EVO RGB (ATX, Tempered Glass)";
        }

        public Computer GetComputer()
        {
            Computer result = _computer;
            _computer = new Computer("Ігровий комп'ютер");
            return result;
        }
    }
}