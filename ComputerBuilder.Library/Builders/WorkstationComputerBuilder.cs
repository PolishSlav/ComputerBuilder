using ComputerBuilder.Library.Interfaces;

namespace ComputerBuilder.Library.Builders
{
    /// <summary>
    /// Конкретний будівельник для робочої станції (rendering, video editing)
    /// </summary>
    public class WorkstationComputerBuilder : IComputerBuilder
    {
        private Computer _computer;

        public WorkstationComputerBuilder()
        {
            _computer = new Computer("Професійна робоча станція");
        }

        public void BuildProcessor()
        {
            _computer.Processor = "Intel Core i9-14900K (24 ядра, 6.0 GHz)";
        }

        public void BuildMotherboard()
        {
            _computer.Motherboard = "ASUS ProArt Z790-Creator WiFi (LGA1700, DDR5)";
        }

        public void BuildRAM()
        {
            _computer.RAM = "Corsair Vengeance 64GB (2x32GB) DDR5-5600 ECC";
        }

        public void BuildStorage()
        {
            _computer.Storage = "Samsung 980 PRO 4TB NVMe SSD (x2 RAID 0)";
        }

        public void BuildGraphicsCard()
        {
            _computer.GraphicsCard = "NVIDIA RTX A5000 24GB (Professional)";
        }

        public void BuildPowerSupply()
        {
            _computer.PowerSupply = "Seasonic PRIME TX-1300 1300W 80+ Titanium";
        }

        public void BuildCase()
        {
            _computer.Case = "Corsair Obsidian 1000D (Super Tower, E-ATX)";
        }

        public Computer GetComputer()
        {
            Computer result = _computer;
            _computer = new Computer("Професійна робоча станція");
            return result;
        }
    }
}