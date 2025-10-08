using CMS_StreetFood.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Xml.Serialization;

namespace CMS_StreetFood.Windows
{
    /// <summary>
    /// Interaction logic for TableWindow.xaml
    /// </summary>
    public partial class TableWindow : Window
    {
        #region Initialize
        public ObservableCollection<Food> Foods { get; set; }
        public User savedUser = new User();
        public TableWindow(User user)
        {
            InitializeComponent();
            savedUser = user;
            if(user.Role == UserRole.Admin)
            {
                ADDBtn.Visibility = Visibility.Visible;
                DeleteBtn.Visibility = Visibility.Visible;
                FoodsDataGrid.Columns[0].Visibility = Visibility.Visible;
                AddBtnLabel.Visibility = Visibility.Visible;
                DeleteBtnLabel.Visibility = Visibility.Visible;
            }
            else
            {
                ADDBtn.Visibility = Visibility.Hidden;
                DeleteBtn.Visibility = Visibility.Hidden;
                FoodsDataGrid.Columns[0].Visibility = Visibility.Hidden; 
                AddBtnLabel.Visibility = Visibility.Hidden;
                DeleteBtnLabel.Visibility = Visibility.Hidden;
            }

            DataContext = this;
            LoadFoodsFromXml();

        }

        private void LoadFoodsFromXml()
        {
            string xmlFilePath = "../../DataBase/street_food.xml";

            if (File.Exists(xmlFilePath))
            {
                XmlSerializer serializer = new XmlSerializer(typeof(ObservableCollection<Food>));
                using (FileStream fileStream = new FileStream(xmlFilePath, FileMode.Open))
                {
                    Foods = (ObservableCollection<Food>)serializer.Deserialize(fileStream);
                }
            }
            else
            {

                Foods = new ObservableCollection<Food>();
            }
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            FoodsDataGrid.Items.SortDescriptions.Add(new SortDescription("DateAdded", ListSortDirection.Descending));
        }
        #endregion

        #region LogOutBtn/ADDBtn
        private void LogOutBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Are you sure you want to sign out?", "Sing out Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
        }

        private void ADDBtn_Click(object sender, RoutedEventArgs e)
        {
            AddWindow addWindow = new AddWindow(savedUser);
            addWindow.Show();
            this.Close();
        }
        #endregion

        #region Hyperlink
        private void Hyperlink_Click(object sender, RoutedEventArgs e)
        {

            var textBlock = (TextBlock)sender;

            var item = textBlock.DataContext as Food;

            if (item != null)
            {
                if(savedUser.Role == UserRole.Admin)
                {
                    EditWindow editWindow = new EditWindow(item, savedUser);
                    editWindow.Show();
                    this.Close();
                }
                else
                {
                    ViewWindow viewWindow = new ViewWindow(item, savedUser);
                    viewWindow.Show();
                    this.Close();
                }
                
            }
            else
            {
                MessageBox.Show("Item not found.");
            }

        }
        #endregion

        #region DeleteBtn
        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            // proveri da li postoji bar jedan selektovan
            bool anySelected = false;
            foreach (var meal in Foods)
            {
                if (meal.IsSelected)
                {
                    anySelected = true;
                    break;
                }
            }

            if (!anySelected)
            {
                MessageBox.Show("No item from the table is selected", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBoxResult result = MessageBox.Show("Are you sure you want to remove items?",
                                                      "Delete Items Confirmation",
                                                      MessageBoxButton.YesNo,
                                                      MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // kopija
                var mealsToDelete = new List<Food>(Foods);

                foreach (var meal in mealsToDelete)
                {
                    if (meal.IsSelected)
                    {
                        string rtfFilePath = "../../RTF/" + meal.RtfFilePath;
                        if (!rtfFilePath.EndsWith(".rtf", StringComparison.OrdinalIgnoreCase))
                        {
                            rtfFilePath += ".rtf";
                        }

                        if (File.Exists(rtfFilePath))
                        {
                            File.Delete(rtfFilePath);
                        }

                        Foods.Remove(meal); // ukloni iz ObservableCollection
                    }
                }

                // snimi u XML
                XmlSerializer serializer = new XmlSerializer(typeof(ObservableCollection<Food>));
                using (TextWriter writer = new StreamWriter("../../DataBase/street_food.xml"))
                {
                    serializer.Serialize(writer, Foods);
                }

                MessageBox.Show("All selected items have been successfully deleted", "Success",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        #endregion

        private void SelectAllCheckBox_Click(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox chk)
            {
                bool selectAll = chk.IsChecked == true;
                foreach (var food in Foods)
                    food.IsSelected = selectAll;
            }
        }



    }
}

