using CMS_StreetFood.Common;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Xml.Serialization;
using Path = System.IO.Path;

namespace CMS_StreetFood.Windows
{
    /// <summary>
    /// Interaction logic for EditWindow.xaml
    /// </summary>
    public partial class EditWindow : Window
    {
        #region Initialize
        public string savedPath = "";
        public string savedImageName = "";
        public string startFileName = "";
        public User savedUser = new User();
        public ObservableCollection<Food> Foods { get; set; }
        public EditWindow(Food meal, User user)
        {
            InitializeComponent();
            savedUser = user;
            txbFilePathRtf.Text = meal.RtfFilePath;
            startFileName = meal.RtfFilePath.Trim();

            var bc = new BrushConverter();
            txbFilePathRtf.Foreground = Brushes.Black;

            txbPrice.Text = meal.Price.ToString();
            txbPrice.Foreground = Brushes.Black;

            ImagePreview.Source = new BitmapImage(new Uri(meal.ImagePath, UriKind.Relative));

            string imageName = Path.GetFileName(meal.ImagePath);
            savedImageName = meal.ImagePath;
            SelectedImageNameLabel.Content = imageName;

            try
            {
                string rtfFilePath = "../../RTF/" + meal.RtfFilePath + ".rtf";
                
                if (File.Exists(rtfFilePath))
                {
                    
                    TextRange range = new TextRange(EditorRichTextBox.Document.ContentStart, EditorRichTextBox.Document.ContentEnd);
                    using (FileStream fileStream = new FileStream(rtfFilePath, FileMode.Open))
                    {
                        range.Load(fileStream, DataFormats.Rtf);
                    }
                }
                else
                {
                    MessageBox.Show("RTF file not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading RTF file: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            FontFamilyComboBox.ItemsSource = Fonts.SystemFontFamilies.OrderBy(f => f.Source);
            ColorComboBox.ItemsSource = typeof(Colors).GetProperties()
                                            .Where(p => p.PropertyType == typeof(Color))
                                            .OrderBy(p => p.Name)
                                            .Select(p => (Color)p.GetValue(null))
                                            .ToList();
            FontSizeComboBox.ItemsSource = Enumerable.Range(1, 30).Select(i => (double)i).ToList();

            //UpdateWordCount();
            this.DataContext = this;
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }
        #endregion

        #region CancelBtn
        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Are you sure you want to cancel?", "Cancel Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                TableWindow tableWindow = new TableWindow(savedUser);
                tableWindow.Show();
                this.Close();
            }
        }
        #endregion

        #region SaveBtn
        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateFormData())
            {
                string validName = txbFilePathRtf.Text.Trim();

                string xmlFilePath = "../../DataBase/street_food.xml";

                #region Delete file from street_food.xml
                List<Food> remainingfoods = new List<Food>();
                List<Food> foodsForCheck = new List<Food>();

                if (File.Exists(xmlFilePath))
                {
                    
                    XmlSerializer serializer = new XmlSerializer(typeof(List<Food>));
                    using (FileStream fileStream = new FileStream(xmlFilePath, FileMode.Open))
                    {
                        foodsForCheck = (List<Food>)serializer.Deserialize(fileStream);
                    }
                    
                }


                foreach (Food foodItem in foodsForCheck)
                {
                    if (foodItem.RtfFilePath == startFileName)
                    {
                        string rtfFilePathForDelete = "../../RTF/" + startFileName;

                        if (!rtfFilePathForDelete.EndsWith(".rtf", StringComparison.OrdinalIgnoreCase))
                        {
                            rtfFilePathForDelete += ".rtf";
                        }

                        if (File.Exists(rtfFilePathForDelete))
                        {
                            File.Delete(rtfFilePathForDelete);
                        }

                        continue;                        
                    }
                    remainingfoods.Add(foodItem);
                }

                if (File.Exists(xmlFilePath))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(List<Food>));
                    using (FileStream fileStream = new FileStream(xmlFilePath, FileMode.Create))
                    {
                        serializer.Serialize(fileStream, remainingfoods);
                    }

                }
                #endregion


                Food meal = new Food(
                Convert.ToInt32(txbPrice.Text),
                new TextRange(EditorRichTextBox.Document.ContentStart, EditorRichTextBox.Document.ContentEnd).Text,
                savedImageName,
                validName
            );

                if (File.Exists(xmlFilePath))
                {
                    List<Food> foods;
                    XmlSerializer serializer = new XmlSerializer(typeof(List<Food>));
                    using (FileStream fileStream = new FileStream(xmlFilePath, FileMode.Open))
                    {
                        foods = (List<Food>)serializer.Deserialize(fileStream);
                    }


                    foods.Add(meal);



                    using (FileStream fileStream = new FileStream(xmlFilePath, FileMode.Create))
                    {
                        serializer.Serialize(fileStream, foods);
                    }
                }
                else
                {

                    using (TextWriter writer = new StreamWriter(xmlFilePath))
                    {
                        XmlSerializer serializer = new XmlSerializer(typeof(List<Food>));
                        serializer.Serialize(writer, new List<Food> { meal });
                    }
                }


                string folderName = "../../RTF";
                string folderPath = Path.Combine(Environment.CurrentDirectory, folderName);


                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string rtfFilePath = Path.Combine(folderPath, validName);

                if (!rtfFilePath.EndsWith(".rtf", StringComparison.OrdinalIgnoreCase))
                {
                    rtfFilePath += ".rtf";
                }

                TextRange range = new TextRange(EditorRichTextBox.Document.ContentStart, EditorRichTextBox.Document.ContentEnd);
                using (FileStream fileStream = new FileStream(rtfFilePath, FileMode.Create))
                {
                    range.Save(fileStream, DataFormats.Rtf);
                }
            
                MessageBox.Show("Food item successfully edited", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                TableWindow tableWindow = new TableWindow(savedUser);
                tableWindow.Show();
                this.Close();
            }
        }
        #endregion

        #region AddImgBtn
        private void AddImgBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.jpg, *.jpeg, *.png, *.gif, *.svg) | *.jpg; *.jpeg; *.png; *.gif; *.svg";
            if (openFileDialog.ShowDialog() == true)
            {
                string selectedImagePath = openFileDialog.FileName;
                savedPath = selectedImagePath;
                BitmapImage bitmapImage = new BitmapImage(new Uri(openFileDialog.FileName));
                ImagePreview.Source = bitmapImage;
                //SelectedImagePathLabel.Content = selectedImagePath;
                string selectedImageName = System.IO.Path.GetFileName(selectedImagePath);
                SelectedImageNameLabel.Content = selectedImageName;
                savedImageName = "../Images/" + selectedImageName;
                //BorderForImage.BorderThickness = new Thickness(0);
                SelectedImageNameLabel.Foreground = Brushes.Black;
                BorderForImage.BorderBrush = Brushes.Black;
            }
        }
        #endregion

        #region SelectionChanged->EditorRichTextBox
        private void FontFamilyComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FontFamilyComboBox.SelectedItem != null && !EditorRichTextBox.Selection.IsEmpty)
            {
                EditorRichTextBox.Selection.ApplyPropertyValue(Inline.FontFamilyProperty, FontFamilyComboBox.SelectedItem);
            }
        }

        private void FontSizeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FontSizeComboBox.SelectedItem != null && !EditorRichTextBox.Selection.IsEmpty)
            {
                EditorRichTextBox.Selection.ApplyPropertyValue(Inline.FontSizeProperty, FontSizeComboBox.SelectedItem);
            }
        }

        private void ColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ColorComboBox.SelectedItem != null && !EditorRichTextBox.Selection.IsEmpty)
            {
                if (ColorComboBox.SelectedItem is Color selectedColor)
                {

                    SolidColorBrush brush = new SolidColorBrush(selectedColor);
                    EditorRichTextBox.Selection.ApplyPropertyValue(Inline.ForegroundProperty, brush);
                }
            }
        }

        private void EditorRichTextBox_SelectionChanged(object sender, RoutedEventArgs e)
        {
            object fontWeight = EditorRichTextBox.Selection.GetPropertyValue(Inline.FontWeightProperty);
            BoldToggleButton.IsChecked = (fontWeight != DependencyProperty.UnsetValue) && (fontWeight.Equals(FontWeights.Bold));

            object fontStyle = EditorRichTextBox.Selection.GetPropertyValue(Inline.FontStyleProperty);
            ItalicToggleButton.IsChecked = (fontStyle != DependencyProperty.UnsetValue) && (fontStyle.Equals(FontStyles.Italic));

            object textDecoration = EditorRichTextBox.Selection.GetPropertyValue(Inline.TextDecorationsProperty);
            UnderlineToggleButton.IsChecked = (textDecoration != DependencyProperty.UnsetValue) && (textDecoration.Equals(TextDecorations.Underline));

            object fontFamily = EditorRichTextBox.Selection.GetPropertyValue(Inline.FontFamilyProperty);
            FontFamilyComboBox.SelectedItem = fontFamily;

            object foregroundColor = EditorRichTextBox.Selection.GetPropertyValue(Inline.ForegroundProperty);
            if (foregroundColor is SolidColorBrush brush)
            {
                Color selectedColor = brush.Color;
                ColorComboBox.SelectedItem = selectedColor;
            }

            object fontSize = EditorRichTextBox.Selection.GetPropertyValue(Inline.FontSizeProperty);
            if (fontSize != DependencyProperty.UnsetValue)
            {
                FontSizeComboBox.SelectedItem = (double)fontSize;
            }
            
        }
        #endregion

        #region ValidateFormData
        private bool ValidateFormData()
        {
            bool isValid = true;


            string input = txbPrice.Text;
            if (!string.IsNullOrEmpty(input))
            {
                try
                {
                    int result = int.Parse(input);

                }
                catch (FormatException)
                {
                    isValid = false;
                    ActiveUsersErrorLable.Content = "Not a number!";
                    txbPrice.BorderBrush = Brushes.Red;
                }
            }

            if (txbFilePathRtf.Text.Trim().Equals(string.Empty) || txbFilePathRtf.Text.Trim().Equals("Input file name"))
            {
                isValid = false;
                FilePathRtfErrorLable.Content = "Field cannot be left empty!";
                txbFilePathRtf.BorderBrush = Brushes.Red;
            }
            else
            {
                FilePathRtfErrorLable.Content = string.Empty;
                txbFilePathRtf.BorderBrush = Brushes.Black;
            }

            if (txbPrice.Text.Trim().Equals(string.Empty) || txbPrice.Text.Trim().Equals("Input price"))
            {
                isValid = false;
                ActiveUsersErrorLable.Content = "Field cannot be left empty!";
                txbPrice.BorderBrush = Brushes.Red;
            }
            else
            {
                ActiveUsersErrorLable.Content = string.Empty;
                txbPrice.BorderBrush = Brushes.Black;
            }


            if (SelectedImageNameLabel.Content.ToString().Trim() == string.Empty || SelectedImageNameLabel.Content.ToString() == "Image must be added!")
            {
                isValid = false;
                SelectedImageNameLabel.Content = "Image must be added!";
                SelectedImageNameLabel.Foreground = Brushes.Black;
                BorderForImage.BorderBrush = Brushes.Red;
            }

            if (startFileName.Trim() != txbFilePathRtf.Text.Trim())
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

                foreach (Food meal in Foods) 
                { 
                    if(meal.RtfFilePath == txbFilePathRtf.Text.Trim())
                    {
                        txbFilePathRtf.BorderBrush = Brushes.Red;
                        FilePathRtfErrorLable.Content = "Name is already in use";
                        isValid = false;
                        break;
                    }
                }

            }

            return isValid;
        }
        #endregion

        #region GotFocus/LostFocus
        private void txbPrice_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txbPrice.Text.Trim().Equals("Input number of users"))
            {
                txbPrice.Text = "";
                txbPrice.Foreground = Brushes.Black;
            }
            ActiveUsersErrorLable.Content = "";
            txbPrice.BorderBrush = Brushes.Black;
        }

        private void txbPrice_LostFocus(object sender, RoutedEventArgs e)
        {
            if (txbPrice.Text.Trim().Equals(string.Empty))
            {
                txbPrice.Text = "Input number of users";
                var bc = new BrushConverter();
                txbPrice.Foreground = (Brush)bc.ConvertFrom("#717286");

            }
        }

        private void txbFilePathRtf_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txbFilePathRtf.Text.Trim().Equals("Input file name"))
            {
                txbFilePathRtf.Text = "";
                txbFilePathRtf.Foreground = Brushes.Black;
            }
            FilePathRtfErrorLable.Content = "";
            txbFilePathRtf.BorderBrush = Brushes.Black;
        }

        private void txbFilePathRtf_LostFocus(object sender, RoutedEventArgs e)
        {
            if (txbFilePathRtf.Text.Trim().Equals(string.Empty))
            {
                txbFilePathRtf.Text = "Input file name";
                var bc = new BrushConverter();
                txbFilePathRtf.Foreground = (Brush)bc.ConvertFrom("#717286");

            }
        }
        #endregion

        #region WordCount
        private void UpdateWordCount()
        {

            string text = new TextRange(EditorRichTextBox.Document.ContentStart, EditorRichTextBox.Document.ContentEnd).Text;
            int wordCount = text.Split(new char[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
            wordCountTextBlock.Text = $"Word Count: {wordCount}";
        }

        private void EditorRichTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateWordCount();
        }
        #endregion

        #region PreviewTextInput/Regex
        private void txbFilePathRtf_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox != null && textBox.Text.Length >= 25)
            {
                e.Handled = true;
                return;
            }

            Regex regex = new Regex("[^a-zA-Z0-9():_-]");
            if (regex.IsMatch(e.Text))
            {
                e.Handled = true;
            }
        }

        private void txbPrice_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, 0))
            {
                e.Handled = true;
                return;
            }

            TextBox textBox = (TextBox)sender;
            string newText = textBox.Text.Insert(textBox.SelectionStart, e.Text);
            int value;
            if (!int.TryParse(newText, out value))
            {
                e.Handled = true;
            }
        }
        #endregion
    }
}
