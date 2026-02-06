using ComputerBuilder.Library.Interfaces;

namespace ComputerBuilder.Library.Builders
{
    /// <summary>
    /// Конкретний будівельник для офісного комп'ютера
    /// </summary>
    public class OfficeComputerBuilder : IComputerBuilder
    {
        private Computer _computer;

        public OfficeComputerBuilder()
        {
            _computer = new Computer("Офісний комп'ютер");
        }

        public void BuildProcessor()
        {
            _computer.Processor = "Intel Core i5-13400 (10 ядер, 4.6 GHz)";
        }

        public void BuildMotherboard()
        {
            _computer.Motherboard = "MSI PRO B760M-A (LGA1700, DDR4)";
        }

        public void BuildRAM()
        {
            _computer.RAM = "Kingston ValueRAM 16GB (2x8GB) DDR4-3200";
        }

        public void BuildStorage()
        {
            _computer.Storage = "Kingston NV2 500GB NVMe SSD";
        }

        public void BuildGraphicsCard()
        {
            _computer.GraphicsCard = "Інтегрована Intel UHD Graphics 730";
        }

        public void BuildPowerSupply()
        {
            _computer.PowerSupply = "be quiet! System Power 10 450W 80+ Bronze";
        }

        public void BuildCase()
        {
            _computer.Case = "Fractal Design Core 1100 (MicroATX, чорний)";
        }

        public Computer GetComputer()
        {
            Computer result = _computer;
            _computer = new Computer("Офісний комп'ютер");
            return result;
        }
    }
}