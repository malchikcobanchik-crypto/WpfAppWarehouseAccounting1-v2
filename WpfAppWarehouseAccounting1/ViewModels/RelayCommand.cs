using System;
using System.Windows.Input;

namespace WpfAppWarehouseAccounting1.ViewModels
{
    /// <summary>
    /// Универсальная реализация интерфейса <see cref="ICommand"/> для использования в паттерне MVVM.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Класс позволяет привязывать действия (методы) к элементам управления WPF
    /// (кнопкам, меню, горячим клавишам) через команды, вместо обработчиков событий.
    /// </para>
    /// <para>
    /// Поддерживает два делегата:
    /// <list type="bullet">
    ///   <item><description><see cref="Execute"/> — действие, выполняемое при активации команды</description></item>
    ///   <item><description><see cref="CanExecute"/> — предикат, определяющий, доступна ли команда в данный момент</description></item>
    /// </list>
    /// </para>
    /// <para>
    /// Событие <see cref="CanExecuteChanged"/> подписывается на
    /// <see cref="CommandManager.RequerySuggested"/>, что позволяет WPF автоматически
    /// проверять доступность команды при изменении фокуса, вводе текста и других действиях пользователя.
    /// </para>
    /// </remarks>
    /// <example>
    /// Использование в ViewModel:
    /// <code>
    /// public ICommand SaveCommand { get; }
    ///
    /// public MyViewModel()
    /// {
    ///     SaveCommand = new RelayCommand(
    ///         execute: _ => SaveData(),
    ///         canExecute: _ => !string.IsNullOrEmpty(Name)
    ///     );
    /// }
    /// </code>
    /// Использование в XAML:
    /// <code>
    /// &lt;Button Content="Сохранить" Command="{Binding SaveCommand}"/&gt;
    /// </code>
    /// </example>
    public class RelayCommand : ICommand
    {
        /// <summary>
        /// Делегат действия, выполняемого при активации команды.
        /// Принимает параметр команды (обычно <c>null</c> для простых кнопок).
        /// </summary>
        private readonly Action<object> _execute;

        /// <summary>
        /// Делегат-предикат, определяющий доступность команды.
        /// Возвращает <c>true</c>, если команда может быть выполнена, иначе <c>false</c>.
        /// Если не задан — команда всегда доступна.
        /// </summary>
        private readonly Func<object, bool> _canExecute;

        /// <summary>
        /// Инициализирует новый экземпляр команды с указанным действием и необязательным предикатом доступности.
        /// </summary>
        /// <param name="execute">
        /// Делегат действия, выполняемого при вызове команды.
        /// Не может быть <c>null</c>.
        /// </param>
        /// <param name="canExecute">
        /// Делегат-предикат, определяющий доступность команды.
        /// Если не передан (<c>null</c>), команда считается всегда доступной.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Если параметр <paramref name="execute"/> равен <c>null</c>.
        /// </exception>
        /// <example>
        /// <code>
        /// // Команда без проверки доступности (всегда активна)
        /// var command = new RelayCommand(_ => DoSomething());
        ///
        /// // Команда с проверкой доступности
        /// var command = new RelayCommand(
        ///     execute: _ => Save(),
        ///     canExecute: _ => HasChanges
        /// );
        /// </code>
        /// </example>
        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>
        /// Определяет, может ли команда быть выполнена в текущий момент.
        /// </summary>
        /// <param name="parameter">
        /// Параметр команды, передаваемый из XAML (обычно <c>null</c>).
        /// </param>
        /// <returns>
        /// <c>true</c>, если команда доступна для выполнения; иначе <c>false</c>.
        /// Если предикат <see cref="_canExecute"/> не задан, всегда возвращает <c>true</c>.
        /// </returns>
        /// <remarks>
        /// WPF автоматически вызывает этот метод для определения состояния элемента управления
        /// (например, делает кнопку серой, если команда недоступна).
        /// Вызов происходит при каждом событии <see cref="CanExecuteChanged"/>.
        /// </remarks>
        public bool CanExecute(object parameter) => _canExecute?.Invoke(parameter) ?? true;

        /// <summary>
        /// Выполняет действие, связанное с командой.
        /// </summary>
        /// <param name="parameter">
        /// Параметр команды, передаваемый из XAML (обычно <c>null</c>).
        /// </param>
        /// <remarks>
        /// Вызывается WPF при активации команды (клике по кнопке, нажатии горячей клавиши и т.д.).
        /// Перед вызовом WPF автоматически проверяет <see cref="CanExecute"/>.
        /// </remarks>
        public void Execute(object parameter) => _execute?.Invoke(parameter);

        /// <summary>
        /// Событие, уведомляющее WPF об изменении доступности команды.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Реализация подписывается на статическое событие
        /// <see cref="CommandManager.RequerySuggested"/>, которое WPF вызывает автоматически
        /// при различных действиях пользователя:
        /// <list type="bullet">
        ///   <item><description>Изменение фокуса между элементами управления</description></item>
        ///   <item><description>Ввод текста в поля</description></item>
        ///   <item><description>Клик мышью</description></item>
        ///   <item><description>Нажатие клавиш</description></item>
        /// </list>
        /// </para>
        /// <para>
        /// Это означает, что состояние кнопок (активна/неактивна) обновляется автоматически
        /// без необходимости вручную вызывать <c>CommandManager.InvalidateRequerySuggested()</c>.
        /// </para>
        /// <para>
        /// Если требуется принудительное обновление (например, после изменения свойства ViewModel),
        /// можно вызвать:
        /// <code>
        /// CommandManager.InvalidateRequerySuggested();
        /// </code>
        /// </para>
        /// </remarks>
        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}