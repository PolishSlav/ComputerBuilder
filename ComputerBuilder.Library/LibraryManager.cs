namespace ComputerBuilder.Library
{
    /// <summary>
    /// Singleton патерн для управління підключенням до бібліотеки
    /// Забезпечує створення рівно одного екземпляру об'єкта-підключення
    /// </summary>
    public sealed class LibraryManager
    {
        private static LibraryManager _instance;
        private static readonly object _lock = new object();
        private int _computersBuilt;

        private LibraryManager()
        {
            _computersBuilt = 0;
            InitializationTime = DateTime.Now;
        }

        /// <summary>
        /// Отримати єдиний екземпляр LibraryManager
        /// </summary>
        public static LibraryManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new LibraryManager();
                        }
                    }
                }
                return _instance;
            }
        }

        public DateTime InitializationTime { get; private set; }

        /// <summary>
        /// Реєстрація нового зібраного комп'ютера
        /// </summary>
        public void RegisterComputerBuilt()
        {
            lock (_lock)
            {
                _computersBuilt++;
            }
        }

        /// <summary>
        /// Отримати кількість зібраних комп'ютерів
        /// </summary>
        public int GetComputersBuiltCount()
        {
            return _computersBuilt;
        }

        /// <summary>
        /// Отримати статистику роботи бібліотеки
        /// </summary>
        public string GetStatistics()
        {
            return $"Бібліотека ініціалізована: {InitializationTime:dd.MM.yyyy HH:mm:ss}\n" +
                   $"Зібрано комп'ютерів: {_computersBuilt}";
        }
    }
}