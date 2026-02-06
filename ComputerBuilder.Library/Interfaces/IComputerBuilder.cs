using System.Collections;

namespace ComputerBuilder.Library.Interfaces
{
    /// <summary>
    /// Інтерфейс будівельника комп'ютера
    /// Визначає методи для покрокового створення комп'ютера
    /// </summary>
    public interface IComputerBuilder
    {
        void BuildProcessor();
        void BuildMotherboard();
        void BuildRAM();
        void BuildStorage();
        void BuildGraphicsCard();
        void BuildPowerSupply();
        void BuildCase();
        Computer GetComputer();
    }
}