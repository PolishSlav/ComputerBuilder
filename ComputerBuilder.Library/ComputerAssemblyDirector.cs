using ComputerBuilder.Library.Interfaces;

namespace ComputerBuilder.Library
{
    /// <summary>
    /// Клас Director - керує процесом побудови комп'ютера
    /// Визначає порядок виконання етапів збірки
    /// </summary>
    public class ComputerAssemblyDirector
    {
        private IComputerBuilder _builder;

        /// <summary>
        /// Встановити будівельника
        /// </summary>
        public void SetBuilder(IComputerBuilder builder)
        {
            _builder = builder;
        }

        /// <summary>
        /// Побудувати повну конфігурацію комп'ютера
        /// </summary>
        public void ConstructFullComputer()
        {
            _builder.BuildProcessor();
            _builder.BuildMotherboard();
            _builder.BuildRAM();
            _builder.BuildStorage();
            _builder.BuildGraphicsCard();
            _builder.BuildPowerSupply();
            _builder.BuildCase();
        }

        /// <summary>
        /// Побудувати мінімальну конфігурацію (без дискретної відеокарти)
        /// </summary>
        public void ConstructMinimalComputer()
        {
            _builder.BuildProcessor();
            _builder.BuildMotherboard();
            _builder.BuildRAM();
            _builder.BuildStorage();
            _builder.BuildPowerSupply();
            _builder.BuildCase();
            // GraphicsCard пропускається для інтегрованої графіки
        }

        /// <summary>
        /// Побудувати конфігурацію без корпусу (для тестування)
        /// </summary>
        public void ConstructTestBenchComputer()
        {
            _builder.BuildProcessor();
            _builder.BuildMotherboard();
            _builder.BuildRAM();
            _builder.BuildStorage();
            _builder.BuildGraphicsCard();
            _builder.BuildPowerSupply();
            // Case пропускається
        }
    }
}