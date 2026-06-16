using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using SportEventsApp.Database;
using SportEventsApp.Models;

namespace SportEventsApp.Views.AdminViews
{
    public partial class ManageEventsView : UserControl
    {
        private DatabaseHelper _dbHelper;
        private bool _isEditing = false;
        private int _editingEventId = 0;

        public ManageEventsView()
        {
            InitializeComponent();
            _dbHelper = new DatabaseHelper();
            LoadEvents();
        }

        private void LoadEvents()
        {
            try
            {
                EventsGrid.ItemsSource = _dbHelper.GetAllEvents().DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadEvents();
            MessageBox.Show("Данные обновлены!", "Обновление", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void AddNewButton_Click(object sender, RoutedEventArgs e)
        {
            _isEditing = false;
            _editingEventId = 0;
            EditTitle.Text = "➕ Добавление мероприятия";
            ClearForm();
            EditPanel.Visibility = Visibility.Visible;
        }

        private void EditEvent_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                int eventID = Convert.ToInt32(button.Tag);
                _isEditing = true;
                _editingEventId = eventID;
                EditTitle.Text = "✏️ Редактирование мероприятия";

                DataTable events = _dbHelper.GetAllEvents();
                DataRow[] rows = events.Select($"EventID = {eventID}");
                if (rows.Length > 0)
                {
                    DataRow row = rows[0];
                    EventNameBox.Text = row["EventName"]?.ToString();
                    LocationBox.Text = row["Location"]?.ToString();
                    CapacityBox.Text = row["Capacity"]?.ToString();
                    DescriptionBox.Text = row["Description"]?.ToString();

                    DateTime eventDate = Convert.ToDateTime(row["EventDate"]);
                    EventDatePicker.SelectedDate = eventDate;
                    EventTimeBox.Text = eventDate.ToString("HH:mm");

                    string status = row["Status"]?.ToString();
                    for (int i = 0; i < StatusBox.Items.Count; i++)
                    {
                        var item = StatusBox.Items[i] as ComboBoxItem;
                        if (item != null && item.Content.ToString() == status)
                        {
                            StatusBox.SelectedIndex = i;
                            break;
                        }
                    }
                }

                EditPanel.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка редактирования: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteEvent_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                int eventID = Convert.ToInt32(button.Tag);

                if (MessageBox.Show($"Удалить мероприятие №{eventID}?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    if (_dbHelper.DeleteEvent(eventID))
                    {
                        MessageBox.Show("Мероприятие удалено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadEvents();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка удаления!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveEventButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(EventNameBox.Text))
                {
                    MessageBox.Show("Введите название мероприятия!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(LocationBox.Text))
                {
                    MessageBox.Show("Введите место проведения!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(CapacityBox.Text))
                {
                    MessageBox.Show("Введите вместимость!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(CapacityBox.Text, out int capacity))
                {
                    MessageBox.Show("Вместимость должна быть числом!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                DateTime eventDate = EventDatePicker.SelectedDate ?? DateTime.Now;
                if (!string.IsNullOrWhiteSpace(EventTimeBox.Text))
                {
                    try
                    {
                        var timeParts = EventTimeBox.Text.Split(':');
                        if (timeParts.Length == 2)
                        {
                            eventDate = new DateTime(eventDate.Year, eventDate.Month, eventDate.Day,
                                int.Parse(timeParts[0]), int.Parse(timeParts[1]), 0);
                        }
                    }
                    catch { }
                }

                string status = (StatusBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Запланировано";

                var newEvent = new Event
                {
                    EventID = _editingEventId,
                    EventName = EventNameBox.Text,
                    EventDate = eventDate,
                    Location = LocationBox.Text,
                    Capacity = capacity,
                    Description = string.IsNullOrWhiteSpace(DescriptionBox.Text) ? "" : DescriptionBox.Text,
                    Status = status
                };

                bool success;
                if (_isEditing)
                {
                    success = _dbHelper.UpdateEvent(newEvent);
                    if (success) MessageBox.Show("Мероприятие обновлено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    success = _dbHelper.CreateEvent(newEvent);
                    if (success) MessageBox.Show("Мероприятие добавлено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                if (success)
                {
                    ClearForm();
                    EditPanel.Visibility = Visibility.Collapsed;
                    LoadEvents();
                }
                else
                {
                    MessageBox.Show("Ошибка сохранения!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelEditButton_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
            EditPanel.Visibility = Visibility.Collapsed;
        }

        private void ClearForm()
        {
            EventNameBox.Text = "";
            LocationBox.Text = "";
            CapacityBox.Text = "";
            DescriptionBox.Text = "";
            EventDatePicker.SelectedDate = DateTime.Now;
            EventTimeBox.Text = "10:00";
            StatusBox.SelectedIndex = 0;
        }

        private void EventsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Не используется
        }
    }
}