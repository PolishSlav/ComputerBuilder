using ComputerBuilder.Library.Interfaces;

namespace ComputerBuilder.Library.Builders
{
    /// <summary>
    /// Конкретний будівельник для бюджетного домашнього комп'ютера
    /// </summary>
    public class BudgetComputerBuilder : IComputerBuilder
    {
        private Computer _computer;

        public BudgetComputerBuilder()
        {
            _computer = new Computer("Бюджетний домашній комп'ютер");
        }

        public void BuildProcessor()
        {
            _computer.Processor = "AMD Ryzen 5 5600G (6 ядер, 4.4 GHz)";
        }

        public void BuildMotherboard()
        {
            _computer.Motherboard = "ASRock B550M-HDV (AM4, DDR4)";
        }

        public void BuildRAM()
        {
            _computer.RAM = "Crucial 8GB (1x8GB) DDR4-3200";
        }

        public void BuildStorage()
        {
            _computer.Storage = "WD Blue 500GB SATA SSD";
        }

        public void BuildGraphicsCard()
        {
            _computer.GraphicsCard = "Інтегрована AMD Radeon Graphics";
        }

        public void BuildPowerSupply()
        {
            _computer.PowerSupply = "EVGA 500W 80+ White";
        }

        public void BuildCase()
        {
            _computer.Case = "Aerocool Cylon Mini (MicroATX)";
        }

        public Computer GetComputer()
        {
            Computer result = _computer;
            _computer = new Computer("Бюджетний домашній комп'ютер");
            return result;
        }
    }
}