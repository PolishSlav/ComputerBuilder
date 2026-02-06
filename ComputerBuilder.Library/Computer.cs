using System.Text;

namespace ComputerBuilder.Library
{
    /// <summary>
    /// Клас Computer - продукт, який створюється будівельником
    /// Представляє комп'ютер з усіма комплектуючими
    /// </summary>
    public class Computer
    {
        public string Processor { get; set; }
        public string Motherboard { get; set; }
        public string RAM { get; set; }
        public string Storage { get; set; }
        public string GraphicsCard { get; set; }
        public string PowerSupply { get; set; }
        public string Case { get; set; }
        public string ComputerType { get; set; }

        public Computer(string computerType)
        {
            ComputerType = computerType;
        }

        /// <summary>
        /// Отримати повну специфікацію комп'ютера
        /// </summary>
        public string GetSpecifications()
        {
            StringBuilder specs = new StringBuilder();
            specs.AppendLine($"({ComputerType})");
            specs.AppendLine($"Процесор: {Processor}");
            specs.AppendLine($"Материнська плата: {Motherboard}");
            specs.AppendLine($"Оперативна пам'ять: {RAM}");
            specs.AppendLine($"Накопичувач: {Storage}");
            specs.AppendLine($"Відеокарта: {GraphicsCard}");
            specs.AppendLine($"Блок живлення: {PowerSupply}");
            specs.AppendLine($"Корпус: {Case}");
            return specs.ToString();
        }

        /// <summary>
        /// Перевірка, чи всі компоненти встановлені
        /// </summary>
        public bool IsComplete()
        {
            return !string.IsNullOrEmpty(Processor) &&
                   !string.IsNullOrEmpty(Motherboard) &&
                   !string.IsNullOrEmpty(RAM) &&
                   !string.IsNullOrEmpty(Storage) &&
                   !string.IsNullOrEmpty(GraphicsCard) &&
                   !string.IsNullOrEmpty(PowerSupply) &&
                   !string.IsNullOrEmpty(Case);
        }
    }
}