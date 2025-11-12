using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _8_ПР___1_версия
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Person[] persons; // Массив для хранения записей
        int personCount; // Текущее количество записей
        const int maxCountPersons = 5; // Максимальное количество записей
        public MainWindow()
        {
            InitializeComponent();
            // Инициализации массива
            persons = new Person[maxCountPersons];
            personCount = 0;
        }
        
        
        // Вспомогательный метод для получения текста из ComboBox
        //private string GetComboBoxText(ComboBox comboBox)
        //{
        //    return comboBox.Text;
        //}
        // Обработчик события добавить объект в текстовое поле
        private void btnАddrecord_Click(object sender, RoutedEventArgs e)
        {

            // Проверка на максимальное количество записей
            if (personCount >= maxCountPersons)
            {
                MessageBox.Show($"Уже достигнуто максимальное кол/во записей {maxCountPersons}. Невозможно добавить новую запись");
                return;
            }
            else
            {
                try
                {
                    // Проверка на пустые строки
                    if (string.IsNullOrWhiteSpace(tbFIO.Text))
                    {
                        MessageBox.Show("Введите ФИО человека!!!");
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(tbplaseofbirth.Text))
                    {
                        MessageBox.Show("Введите место рождения человека !!!");
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(tbnationality.Text))
                    {
                        MessageBox.Show("Введите национальность человека !!!");
                        return;
                    }
                    // Проверка на корретную дату рождения
                    if (!int.TryParse(tbyearofbitrh.Text, out int yearofbirth))
                    {
                        MessageBox.Show("Введите корректную целочисленную дату рождения человека !!!");
                        return;
                    }
                    // Получаем пол человека
                    //string gender = GetComboBoxText(cbgender);
                    // Создаем новую запись о  человеке
                    Person newperson = new Person(tbFIO.Text.Trim(), cbgender.Text, yearofbirth, tbplaseofbirth.Text.Trim(), tbnationality.Text.Trim());
                    // Добавление в массив
                    persons[personCount] = newperson;
                    personCount++;
                    UpdateDisplay();
                    ClearInputData(); // Очищаем поля после добавления
                }
                catch(ArgumentException ex)
                {
                    MessageBox.Show($"Ошибка создания человека:  {ex.Message} ");

                }
                
            }
                
        }
        // Обновление отображения данных
        private void UpdateDisplay()
        {
            // Очищаем список
            listbox.Items.Clear();
            // Проверяем, есть ли записи для отображения
            if (personCount == 0)
            {
                listbox.Items.Add("Список пуст. Добавьте записи.");
                return;
            }
            // Заполняем список текущими записями
            for (int i = 0; i < personCount; i++)
            {
                listbox.Items.Add($"   Запись {i + 1} ");
                listbox.Items.Add(persons[i].ShowInfo());
                // listbox.Items.Add(""); // Пустая строка для разделения
            }
            // Показываем средний возраст
            double averageAge = CalculateAverageAge();
            listbox.Items.Add($"");
            listbox.Items.Add($"Средний возраст: {averageAge:F1} лет");


        }
        // Вычисление среднего возраста
        private double CalculateAverageAge()
        {
            if (personCount == 0) return 0;
            double SrAge;
            double total_age = 0;
            for (int i = 0; i < personCount; i++)
            {
                total_age = total_age +  persons[i].CalculateAge();
            }
            SrAge = total_age / personCount;
            return SrAge;
        }
        // Очистка полей ввода
        private void ClearInputData()
        {
            tbFIO.Clear();
            cbgender.SelectedIndex = 0;
            tbyearofbitrh.Clear();
            tbplaseofbirth.Clear();
            tbnationality.Clear();

        }
        // Обработчик события кнопки "Очистить данные"
        private void btnClearInputData_Click(object sender, RoutedEventArgs e)
        {
            ClearInputData();
            MessageBox.Show("Все поля ввода успешно очищены !!!");
        }
        // Обработчик события "Очистить результаты"
        private void btnClearOutputData_Click(object sender, RoutedEventArgs e)
        {
            personCount = 0;    // Обнуляем счетчик
            UpdateDisplay();    // Обновляем список
            MessageBox.Show("Все записи очищены!");
        }
        // Обработчик события кнопки "Выход"
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        // Обработчик события кнопки "О программе"
        private void btnAbout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Автор: Волков Даниил Сергеевич. \n Практическая работа №8. \n Заполнить  таблицу  анкетных  данных  на  5  человек  с  полями:  ФИО,  пол,  год рождения, место рождения, национальность. Вывести результат на экран. Вывести средний возраст.");
        }
        // Обработчик события кнопки "Удалить"
        private void btnDeleterecord_Click(object sender, RoutedEventArgs e)
        {
            // Проверка, выбрал ли пользователь запись для удаления
            if (listbox.SelectedIndex == -1) // Если нет, выведем соответсвующее сообщение. -1 означает, что ничего не выбрано
            {
                MessageBox.Show("Выберите запись для удаления!");
                return;
            }

            // Вычисляем номер записи (2 строки на запись)
            int recordNumber = listbox.SelectedIndex / 2;
            // Проверяем, что номер записи корректен
            if (recordNumber < 0 || recordNumber >= personCount)
            {
                MessageBox.Show("Ошибка: некорректный номер записи!");
                return;
            }

            // Удаляем запись путем сдвига всех последующих записей в массиве, начиная с индекса удаляемой записи до  предпоследней записи
            for (int i = recordNumber; i < personCount - 1; i++)
            {
                // Перемещаем каждую следующую запись на место текущей, стираем удаляемую запись
                persons[i] = persons[i + 1];
            }
            
            // Уменьшаем счетчик записей на 1, так как одна запись удалена
            personCount--; // Уменьшаем счетчик
            UpdateDisplay(); // Обновляем список

            MessageBox.Show("Запись удалена!");
        }
    }
}